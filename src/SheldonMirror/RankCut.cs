using static System.Math;
using static RankDigits;

// Project a short part of the (a,d) density strip onto the (c,b) lattice.
// The cost test only selects a solver. A larger box stays in the original tree.
internal static class RankCut
{
    // At fixed b a strip narrower than one unit gives at most one e per c.
    // Since p = ab+c is prime and exceeds b, c must be invertible modulo b.
    internal static bool SingleTail(Range64[] x, Range64 e, Range64 rp, Range64 rq)
        => x[0].Width == 0 && x[2].Width < 2048 &&
           (e.Width == 0 || x[2].H * rq.Width + Max(0, rp.H - rq.L) + Max(0, rq.H - rp.L) < Unit);

    internal static void Invert(Range64[] x, Range64 e, Range64 rp, Range64 rq,
        long l, long h, long j, long t, Action<long, long, long, long> emit)
    {
        long b = x[0].L;
        for (long c = x[2].L; c <= Min(x[2].H, b - 1); c++)
        {
            var digit = new Range64(c, c);
            var tail = e;
            if (!Pair(ref digit, ref tail, rq, rp) || tail.L >= c) continue;
            if (tail.Width != 0) throw new InvalidOperationException("Ambiguous rank digit");
            long inv = Search.InverseDigit(c, b);
            if (inv == 0) continue;
            long a = inv * tail.L % b;
            if (a < x[1].L || a > x[1].H || a == c) continue;
            long n = a * c, d = n / b;
            if (n < l || n > h || d < x[3].L || d > x[3].H || d == tail.L) continue;
            long m = tail.L * b + d;
            if (m >= j && m <= t) emit(b, a, c, n);
        }
    }

    internal static bool Fits(Range64[] x, Range64 e, Range64 rp, Range64 rq, int eligible = int.MaxValue)
    {
        const int budget = 2048;
        var (b, a, c, d) = (x[0], x[1], x[2], x[3]);
        if (d.Width >= budget || rp.L == 0) return false;
        // At fixed d, the extreme a's differ by at most the density
        // uncertainty plus the two corrections in RankDigits.Pair, / rp.L.
        long slack = a.H * rp.Width + Max(0, rp.H - rq.L) + Max(0, rq.H - rp.L);
        long perD = 1 + Min(a.Width, slack / rp.L);
        long perA = Min(eligible, 1 + Min(c.Width, (b.Width * d.H + e.Width) / a.L));
        long perC = 1 + Min(b.Width, e.Width / d.L);
        return (d.Width + 1) * perD <= budget / perA / perC;
    }

    // The q-density bounds depend on c alone. Save the next admissible c
    // at each offset from c.L. Intersect this list with every (d,a) strip.
    internal static bool Sparse(Range64[] x, Range64 e, Range64 rp, Range64 rq,
        long l, long h, long j, long t, Action<long, long, long, long> emit)
    {
        var (b,a,c,d) = (x[0],x[1],x[2],x[3]);
        if (c.Width < 8 || c.Width >= 1024 || d.Width < 2 || d.Width >= 512 ||
            b.Width*d.H < 6*a.L || !Fits(x,e,rp,rq,1)) return false;
        long minus = Max(0,rp.H-rq.L), plus = Max(0,rq.H-rp.L);
        int size = (int)c.Width+1, eligible = 0;
        Span<int> next = stackalloc int[size+1];
        next[size] = size;
        for (int i=size-1; i>=0; i--)
        {
            long v = c.L+i;
            long lo = Max(e.L,(v*rq.L-minus+Unit-1)>>32);
            long hi = Min(Min(e.H,v-1),(v*rq.H+plus)>>32);
            if (lo <= hi) { next[i] = i; eligible++; }
            else next[i] = next[i+1];
        }
        if (eligible == 0) return true;
        if (!Fits(x,e,rp,rq,eligible)) return false;
        Visit(x,e,rp,rq,l,h,j,t,emit,next);
        return true;
    }

    internal static void Visit(Range64[] x, Range64 e, Range64 rp, Range64 rq,
        long l, long h, long j, long t, Action<long, long, long, long> emit, ReadOnlySpan<int> next = default)
    {
        var bases = x[0];
        long minus = Max(0, rp.H - rq.L), plus = Max(0, rq.H - rp.L);
        for (long d = x[3].L; d <= x[3].H; d++)
        {
            var digits = x[1];
            var rank = new Range64(d, d);
            if (!Pair(ref digits, ref rank, rp, rq)) continue;
            long low = Max(l, bases.L * d + e.L), high = Min(h, bases.H * d + e.H);
            for (long a = Max(d + 1, digits.L); a <= digits.H; a++)
            {
                long first = Max(x[2].L, (low + a - 1) / a), last = Min(x[2].H, high / a);
                for (long c = first; c <= last; c++)
                {
                    if (!next.IsEmpty)
                    {
                        c = x[2].L + next[(int)(c-x[2].L)];
                        if (c > last) break;
                    }
                    if (a == c) continue;
                    // Same outward rounding as Pair, now for this particular c.
                    long lo = Max(e.L, (c * rq.L - minus + Unit - 1) >> 32);
                    long hi = Min(Min(e.H, c - 1), (c * rq.H + plus) >> 32);
                    if (lo > hi) continue;
                    long n = a * c;
                    // lo <= ac-bd <= hi. Clip to canonical digits and the box.
                    long start = Max(Max(bases.L, Max(a, c) + 1), (n - hi + d - 1) / d);
                    long end = Min(bases.H, (n - lo) / d);
                    for (long b = start; b <= end; b++)
                    {
                        long tail = n - b * d;
                        if (tail == d) continue;
                        long m = tail * b + d;
                        if (m >= j && m <= t) emit(b, a, c, n);
                    }
                }
            }
        }
    }
}
