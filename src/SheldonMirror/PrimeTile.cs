using static System.Math;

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
    public long First => before + 1;
    public long Last => before + count;
    public long High => high;
    public bool Ready => sieved == high;

    public long At(long rank)
    {
        int i = (int)(rank - First);
        return origin + pages[i >> Bits][i & (Size - 1)];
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
    {
        long b = lane.Base, m = Max(Max(lane.Rank, larger!.First), 2*b);
        long top = larger.Last;
        var small = smaller!;
        // For each prefix h of m=h*b+d, n=d*w+v, where w=b^digits(h)
        // and v=reverse(h). Intersect the interval of d with this p tile.
        // n<m is automatic for d below the leading digit; check ties exactly.
        int budget = 32768;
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
            for (long d = first; d <= last; d++)
            {
                long n = d*w+v, rank = start+d;
                if (n >= rank) break;
                if (budget-- <= 0) return new(b, rank);
                long p = small.At(n), q = larger.At(rank);
                if (p <= b || (q-p)%(b-1) != 0 || Rev(p,b) != q) continue;
                Candidate hit = new(b,p,q,n,rank);
                if (Qualifies(hit)) found.Add(hit);
            }
            m = start+b;
        }
        return m > top ? new(b+stride, 1) : new(b, m);
    }
}
