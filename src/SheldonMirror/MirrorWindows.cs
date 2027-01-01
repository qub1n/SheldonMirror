using static System.Math;

public sealed partial class MirrorSweep
{
    // q = cb+a, p = a*place+reverse(c). The digit a belongs to the
    // leading digits of the small tile, even when p has more digits than m.
    static SweepLane ScanRankRows(PrimeTile large, PrimeTile small, long b, long m, long top,
        long place, int stride, List<Candidate> found, int budget, bool crossings)
    {
        long lo = Max(1, small.At(small.First) / place);
        long hi = Min(b - 1, Min(small.High / place, large.High / place - (place == b ? 1 : 0)));
        if (lo > hi) return new(b + stride, 1);
        long minD = small.First / b, minE = small.First - minD * b;
        long maxD = small.Last / b, maxE = small.Last - maxD * b;
        bool narrow = crossings && place==(Int128)b*b && b>=128 && hi-lo<=2;
        long bottom = small.At(small.First);
        for (long e = m / b; m <= top && e <= small.Last; e++)
        {
            if (budget-- <= 0) return new(b, m);
            // m=eb+d, n=db+e. Intersect the two rank windows with 0<=d<e.
            long start = e * b;
            long first = Max(m - start, minD + (e < minE ? 1 : 0));
            long last = Min(Min(e - 1, top - start), maxD - (e > maxE ? 1 : 0));
            m = start + b;
            if (first > last) continue;

            // Read only compact cuts until an interval [cb+lo,cb+hi]
            // intersects the enclosure of this entire row of primes.
            var (lower, upper) = large.Window(start + first, start + last);
            long c = (lower + b - 1 - hi) / b;
            long origin = c * b;
            if (origin + lo > upper) continue;
            if (narrow)
            {
                // q = (u*b+v)*b+a. Test the very few possible values
                // before paying for any random access to the prime pages.
                for (; origin+lo<=upper; origin+=b,c++)
                {
                    if (c<b || c>=place) continue;
                    long u = c/b, tail = (c-u*b)*b+u;
                    for (long a=lo; a<=hi; a++)
                    {
                        long target = origin+a, reverse = a*place+tail;
                        if (target<lower || target>upper || reverse<bottom || reverse>small.High ||
                            !Coprime[target%Wheel] || !Coprime[reverse%Wheel]) continue;
                        long r = large.LowerBound(start+first,start+last,target);
                        if (large.At(r)!=target) continue;
                        long index = (r-start)*b+e;
                        if (!small.InRankBlock(index,reverse) || small.At(index)!=reverse) continue;
                        Candidate candidate = new(b,reverse,target,index,r);
                        if (Qualifies(candidate)) found.Add(candidate);
                    }
                }
                continue;
            }
            for (long d = first; d <= last; d++)
            {
                long rank = start + d;
                if (budget-- <= 0 && d != first) return new(b, rank);
                long q = large.At(rank);
                if (q > origin + hi)
                {
                    c = (q + b - 1 - hi) / b;
                    origin = c * b;
                    if (origin + lo > upper) break;
                }
                if (q < origin + lo)
                {
                    if (large.At(start + last) < origin + lo) break;
                    d = large.LowerBound(rank + 1, start + last, origin + lo) - start - 1;
                    continue;
                }
                long n = d * b + e;
                long p = (q - origin) * place + (place == b ? c : Rev(c, b));
                if (!small.InRankBlock(n, p) || small.At(n) != p) continue;
                Candidate hit = new(b, p, q, n, rank);
                if (Qualifies(hit)) found.Add(hit);
            }
        }
        return new(b + stride, 1);
    }

    const int Wheel = 2*3*5*7*11*13;
    static readonly bool[] Coprime = Enumerable.Range(0,Wheel)
        .Select(i=>i%2!=0 && i%3!=0 && i%5!=0 && i%7!=0 && i%11!=0 && i%13!=0).ToArray();

    // m=h*s+z, s=b^t. Reversing t digits WITH padding gives
    // n=u*w+reverse(h), w=b^digits(h). Iterate the intersection in n
    // order, then use the inverse permutation to recover the exact m.
    internal static int[] SuffixMap(int b, int s)
    {
        var map = new int[s];
        for (int i = 1; i < s; i++) map[i] = map[i / b] / b + (i % b) * (s / b);
        return map;
    }

    internal static Range64 SuffixRange(long low, long high, long end, long v, long w)
    {
        // v < w, so rounding up low-v works even when it is negative.
        long limit = Min(high, end - 1);
        return new((low - v + w - 1) / w, v > limit ? -1 : (limit - v) / w);
    }

    [ThreadStatic] static (long Base, int[]? Map) lastSuffix;

    static SweepLane ScanRankSuffixes(PrimeTile large, PrimeTile small, long b, long m, long top,
        long place, int stride, List<Candidate> found, int budget)
    {
        long s = b;
        while (s <= 4096 / b && s <= m / b) s *= b;
        if (s != b && (lastSuffix.Base != b || lastSuffix.Map?.Length != s))
            lastSuffix = (b, SuffixMap((int)b, (int)s));
        var map = s == b ? null : lastSuffix.Map;
        // The same padded reversal works for the last t digits of q.
        // q > m >= s, and the length of q is fixed in this interval.
        long weight = place / (s / b);
        long lo = Max(1, small.At(small.First) / place), hi = small.High / place;
        long h = m / s, w = b;
        while (w <= h) w *= b;
        while (m <= top && budget > 0)
        {
            if (h == w) w *= b;
            long start = h * s, v = Rev(h, b);
            // Clip by n<m using the largest m of the group, then check
            // n<rank individually. Integer ceiling here may start at zero.
            long end = Min(top, start + s - 1);
            var (first, last) = SuffixRange(small.First, small.Last, end, v, w);
            budget--;
            for (long u = first; u <= last; u++)
            {
                budget--;
                long rank = start + (map == null ? u : map[u]), n = u * w + v;
                if (rank < m || rank > end || n >= rank) continue;
                long q = large.At(rank), a = q % b;
                if (a < lo || a > hi) continue;
                long p = map == null ? a * place + Rev(q / b, b) : map[q % s] * weight + Rev(q / s, b);
                if (!small.InRankBlock(n, p) || small.At(n) != p) continue;
                Candidate hit = new(b, p, q, n, rank);
                if (Qualifies(hit)) found.Add(hit);
            }
            // A permuted group is atomic. Persist only the first unvisited
            // rank after the group, never its largest visited permutation.
            m = end + 1;
            h++;
        }
        return m > top ? new(b + stride, 1) : new(b, m);
    }
}
