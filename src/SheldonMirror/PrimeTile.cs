using static System.Math;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("MirrorBands")]

// A value interval (Low, High]. Ranks are global, offsets are local.
// The two active intervals can be regenerated from a checkpoint without
// materializing the full prime table. Each page holds 2^18 offsets.
internal sealed class PrimeTile(long low, long high, long before)
{
    const int Bits = 18, Size = 1 << Bits;
    readonly List<int[]> pages = [];
    readonly long origin = low;
    long sieved = low;
    int count;
    // Half-open value intervals for blocks of consecutive local ranks.
    // Filled once before the tile is shared by the search lanes.
    const int RankBits = 10;
    int[] cuts = [];
    public long First => before + 1;
    public long Last => before + count;
    public long High => high;
    public bool Ready => sieved == high;

    public long At(long rank)
    {
        int i = (int)(rank - First);
        return origin + pages[i >> Bits][i & (Size - 1)];
    }

    internal (long Low, long High) RankBlock(long rank)
    {
        int block = (int)(rank-First) >> RankBits;
        return (origin+cuts[block], origin+cuts[block+1]-1);
    }

    internal bool InRankBlock(long rank, long value)
    {
        int block = (int)(rank-First) >> RankBits;
        long offset = value-origin;
        return offset >= cuts[block] && offset < cuts[block+1];
    }

    // The caller knows that At(right) >= value.
    internal long LowerBound(long left, long right, long value)
    {
        while (left < right)
        {
            long mid = left + (right-left)/2;
            if (At(mid) < value) left = mid+1;
            else right = mid;
        }
        return left;
    }

    public void Extend(bool[] composite)
    {
        long start = Max(2, sieved + 1), end = Min(high, sieved + composite.Length);
        Array.Clear(composite);
        var pi = Numbers.Pi.Value;
        for (int d = 2; (long)d*d <= end; d++)
        {
            if (pi[d] == pi[d-1]) continue;
            for (long j = Max((long)d*d, (start+d-1)/d*d); j <= end; j += d)
                composite[j-start] = true;
        }
        for (long x = start; x <= end; x++)
        {
            if (composite[x-start]) continue;
            if ((count & (Size-1)) == 0) pages.Add(new int[Size]);
            pages[count >> Bits][count & (Size-1)] = (int)(x-origin);
            count++;
        }
        sieved = end;
        if (Ready && count > 0)
        {
            int blocks = ((count-1) >> RankBits)+1;
            cuts = new int[blocks+1];
            for (int i=0; i<blocks; i++)
                cuts[i] = (int)(At(First+((long)i << RankBits))-origin);
            cuts[blocks] = (int)(At(Last)-origin+1);
        }
    }
}

public sealed partial class MirrorSweep
{
    PrimeTile? larger, smaller;

    void TileStep(List<Candidate> found, int workers, TimeSpan duration, CancellationToken token)
    {
        var c = Cursor;
        long width = c.Width;
        larger ??= new(c.Done, Min(c.Target, c.Done + width), c.DoneRank);
        if (!larger.Ready) { larger.Extend(composite); return; }
        if (c.Low == c.Done)
        {
            if (c.Before != c.DoneRank) throw new InvalidDataException("Mirror rank boundary");
            smaller = larger;
        }
        smaller ??= new(c.Low, Min(c.Done, c.Low + width), c.Before);
        if (!smaller.Ready) { smaller.Extend(composite); return; }

        long b = c.Base;
        long top = larger.Last;
        // m < 2b implies either reverse(m) >= m or n=1, p=2 <= b.
        if (b > top/2 || larger.First > top || smaller.First > smaller.Last)
        {
            if (smaller != larger)
                Cursor = c with { Low = smaller.High, Before = smaller.Last, Base = 2, Rank = 1, Lanes = null };
            else
            {
                long done = larger.High;
                long target = done == c.Target ? Min(limit, done*10) : c.Target;
                Cursor = new(done, target, DoneRank: top, Width: width);
                larger = null;
            }
            smaller = null;
            return;
        }

        Scan(found, top, workers, duration, token);
    }

    SweepLane TileChunk(SweepLane lane, int stride, List<Candidate> found)
        => ScanWithJumps(larger!, smaller!, lane, stride, found);

    internal static SweepLane ScanWithJumps(PrimeTile large, PrimeTile small, SweepLane lane,
        int stride, List<Candidate> found)
    {
        long b = lane.Base;
        long next = BaseFloor(large, small, b);
        if (next > b)
        {
            long steps = (next-b+stride-1)/stride;
            return new(b+steps*stride, 1);
        }
        return ScanTile(large, small, lane, stride, found);
    }

    // Called with b <= top/2, top <= pi(10^11). No solution in [b, result).
    internal static long BaseFloor(PrimeTile large, PrimeTile small, long b)
    {
        long top = large.Last;
        // Avoid divisions while both rank windows are still wide.
        if ((b <= top-large.First && b <= small.Last-small.First) || b*b <= top) return b;
        // At every B >= b, m=eB+d and n=dB+e, where 0<=d<e and e>=2.
        long stop = top/2+1;
        if (b-1 > top-small.First) return stop;
        long eMax = top/b, dMax = Min(eMax-1, (small.Last-2)/b);
        // m <= eMax*(B+1)-1. Also n <= dMax*B+eMax.
        long next = Max(b, large.First/eMax);
        if (dMax > 0) return Max(next, (small.First-eMax+dMax-1)/dMax);
        // d=0 is permitted. Then n=e and P_n must exceed B.
        long last = Min(small.Last, eMax);
        return last < small.First || small.At(last) <= b ? stop : next;
    }

    internal static SweepLane ScanTile(PrimeTile large, PrimeTile small, SweepLane lane,
        int stride, List<Candidate> found, int budget = 32768, bool bands = true, bool rankBlocks = true)
    {
        long b = lane.Base, m = Max(Max(lane.Rank, large.First), 2*b);
        long top = large.Last;
        // m >= 2b and q < b² imply two digits for both q and m.
        // The largest active b is at most pi(10^11)/2.
        if (rankBlocks && bands && m <= top && b*b > large.High)
            return ScanTwoDigits(large, small, b, m, stride, found, budget);
        long place = 0;
        // For each prefix h of m=h*b+d, n=d*w+v, where w=b^digits(h)
        // and v=reverse(h). Intersect the interval of d with this p tile.
        // n<m is automatic for d below the leading digit; check ties exactly.
        while (m <= top && budget > 0)
        {
            long h = m/b, start = h*b;
            long w = b, v = h;
            if (h >= b)
            {
                v = 0; w = 1;
                for (long x = h; x > 0; x /= b) { v = v*b+x%b; w *= b; }
            }
            long first = Max(m-start, (small.First-v+w-1)/w);
            long last = Min(Min(top-start, start/w), (small.Last-v)/w);
            // Truncation toward zero would include d=0 when v exceeds Last.
            if (v > small.Last) last = -1;
            budget--;
            // Only the leading-digit tie can have n >= rank.
            if (last >= first && last*w+v >= start+last) last--;
            long lo = 1, hi = b-1, end = long.MaxValue;
            if (bands && last-first >= 12)
            {
                if (place == 0)
                {
                    place = 1;
                    while (place <= large.High/b) place *= b;
                }
                // All q in this block must have the same number of digits.
                // Otherwise keep the original scan, including trailing zeros of m.
                if (place >= b && large.At(start+first) >= place)
                {
                    // q % b is the leading digit of p. Both ranks increase with d.
                    lo = Max(1, small.At(first*w+v)/place);
                    hi = Min(small.At(last*w+v)/place, large.At(start+last)/place-(place==b ? 1 : 0));
                    if (lo > hi) { m = start+b; continue; }
                    end = -1;
                }
            }
            for (long d = first; d <= last; d++)
            {
                long n = d*w+v, rank = start+d;
                if (budget-- <= 0) return new(b, rank);
                long q = large.At(rank);
                if (q > end)
                {
                    long origin = q-q%b;
                    if (q > origin+hi) origin += b;
                    end = origin+hi;
                    if (q < origin+lo)
                    {
                        if (large.At(start+last) < origin+lo) break;
                        // Charge every jump. Recheck the window after a prime gap.
                        d = large.LowerBound(rank+1, start+last, origin+lo)-start-1;
                        continue;
                    }
                }
                long p = small.At(n);
                if (p <= b || (q-p)%(b-1) != 0 || Rev(p,b) != q) continue;
                Candidate hit = new(b,p,q,n,rank);
                if (Qualifies(hit)) found.Add(hit);
            }
            m = start+b;
        }
        return m > top ? new(b+stride, 1) : new(b, m);
    }

    static SweepLane ScanTwoDigits(PrimeTile large, PrimeTile small, long b, long m,
        int stride, List<Candidate> found, int budget)
    {
        long top = large.Last;
        while (m <= top && budget > 0)
        {
            // m=eb+d, n=db+e, including d=0. Only d<e gives n<m.
            long e=m/b, start=e*b;
            long first=Max(m-start,(small.First-e+b-1)/b);
            long last=Min(e-1,top-start);
            budget--;
            m=start+b;
            if (e>small.Last) return new(b+stride,1);
            last=Min(last,(small.Last-e)/b);
            if (first>last) continue;

            long lo=1, hi=b-1;
            if (last-first>=12)
            {
                lo=Max(lo,small.RankBlock(first*b+e).Low/b);
                hi=Min(small.RankBlock(last*b+e).High/b,large.At(start+last)/b-1);
                if (lo>hi) continue;
            }
            long origin=0, end=-1, c=0;
            for (long d=first; d<=last; d++)
            {
                long rank=start+d;
                if (budget--<=0) return new(b,rank);
                long q=large.At(rank);
                if (q>end)
                {
                    c=q/b;
                    origin=c*b;
                    if (q>origin+hi) { origin+=b; c++; }
                    end=origin+hi;
                    if (q<origin+lo)
                    {
                        if (large.At(start+last)<origin+lo) break;
                        d=large.LowerBound(rank+1,start+last,origin+lo)-start-1;
                        continue;
                    }
                }
                long n=d*b+e, p=(q-origin)*b+c;
                // For fixed q,n,m, D-A decreases strictly with p. Testing
                // its two endpoint bounds reduces to this interval comparison.
                if (!small.InRankBlock(n,p) || small.At(n)!=p) continue;
                Candidate hit=new(b,p,q,n,rank);
                if (Qualifies(hit)) found.Add(hit);
            }
        }
        return m>top ? new(b+stride,1) : new(b,m);
    }
}
