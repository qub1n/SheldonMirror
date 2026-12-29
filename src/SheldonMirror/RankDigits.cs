using System.Numerics;

// Fixed-point enclosures for prime density pi(x)/x and the two rank digits.
// The general branch also uses the product ratio. See docs/rank-digits.md.
public static class RankDigits
{
    public const long Unit = 1L << 32;
    const int Block = 256;
    static long Up(long n, long d) => (n + d - 1) / d;
    static long Scaled(long n, long d) => (long)(((Int128)n << 32) / d);
    static long ScaledUp(long n, long d) => (long)((((Int128)n << 32) + d - 1) / d);
    static Range64 Union(Range64 a, Range64 b) => new(Math.Min(a.L, b.L), Math.Max(a.H, b.H));

    // Sparse range-min/max table over the existing exact sieve. Overlap of
    // the two queried blocks is harmless for minimum and maximum.
    static readonly Lazy<Range64[][]> Small = new(() =>
    {
        int count = Limit / Block + 1;
        var rows = new Range64[BitOperations.Log2((uint)count) + 1][];
        rows[0] = new Range64[count];
        int[] pi = Pi.Value;
        for (int i = 0; i < count; i++)
        {
            long l = Unit, h = 0;
            int end = Math.Min(Limit, (i + 1) * Block - 1);
            for (int x = Math.Max(2, i * Block); x <= end; x++)
            {
                long f = pi[x] * Unit / x;
                l = Math.Min(l, f); h = Math.Max(h, f + 1);
            }
            rows[0][i] = new(l, h);
        }
        for (int level = 1; level < rows.Length; level++)
        {
            int half = 1 << (level - 1);
            var row = rows[level] = new Range64[count - 2 * half + 1];
            for (int i = 0; i < row.Length; i++) row[i] = Union(rows[level - 1][i], rows[level - 1][i + half]);
        }
        return rows;
    });

    // Above the sieve both li(x)/x and (li(x)-E(x))/x are decreasing.
    // Rank returns integer-rounded enclosures, so undo one unit at each end.
    public static Range64 Density(long lo, long hi)
    {
        if (lo > Limit) return new(Scaled(Bounds.Rank(hi).Low - 1, hi), ScaledUp(Bounds.Rank(lo).High + 1, lo));
        int left = (int)lo / Block, right = (int)Math.Min(hi, Limit) / Block;
        int k = BitOperations.Log2((uint)(right - left + 1));
        var row = Small.Value[k];
        var exact = Union(row[left], row[right + 1 - (1 << k)]);
        return hi > Limit ? Union(exact, Density(Limit + 1, hi)) : exact;
    }

    // rank = digit * primary + weight * (primary - secondary),
    // where weight is the opposite prime / (b^2-1), in [0,1].
    // Contract both the rank digit and the original digit.
    public static bool Pair(ref Range64 digit, ref Range64 rank, Range64 primary, Range64 secondary)
    {
        long minus = Math.Max(0, secondary.H - primary.L);
        long plus = Math.Max(0, primary.H - secondary.L);
        long low = Math.Max(rank.L, (digit.L * primary.L - minus + Unit - 1) >> 32);
        long high = Math.Min(rank.H, (digit.H * primary.H + plus) >> 32);
        if (low > high) return false;
        rank = new(low, high);
        long l = Math.Max(digit.L, Up(low * Unit - plus, primary.H));
        long h = primary.L == 0 ? digit.H : Math.Min(digit.H, (high * Unit + minus) / primary.L);
        digit = new(l, h);
        return l <= h;
    }

    // pi(ab+c)=ac gives c/b = rho/(1-rho/a). Round the denominator
    // upwards for the lower bound and downwards for the upper bound.
    public static bool Product(ref Range64 b, Range64 a, ref Range64 c, Range64 rho)
    {
        long slow = Scaled(rho.L, Unit - rho.L / a.H);
        long fast = ScaledUp(rho.H, Unit - Up(rho.H, a.L));
        long l = Math.Max(c.L, (long)(((Int128)b.L * slow + Unit - 1) >> 32));
        long h = Math.Min(c.H, (long)(((Int128)b.H * fast) >> 32));
        if (l > h) return false;
        c = new(l, h);
        long bl = Math.Max(b.L, Up(l * Unit, fast));
        long bh = slow == 0 ? b.H : Math.Min(b.H, h * Unit / slow);
        b = new(bl, bh);
        return bl <= bh;
    }

    public static bool Contract(Range64[] x, ref Range64 e, Range64 rp, Range64 rq)
    {
        return Pair(ref x[1], ref x[3], rp, rq)
            && Product(ref x[0], x[1], ref x[2], rp)
            && Pair(ref x[2], ref e, rq, rp);
    }

    // At fixed b the digit product divided by p increases strictly in
    // each positive digit. At fixed digits it decreases with b. For the
    // digit at weight w, solve A*x/(P0+w*x) in the two opposite corners.
    public static bool Digits(Range64[] x, Range64 rho)
    {
        Int128 lowValue = 0, highValue = 0, lowProduct = 1, highProduct = 1;
        long bLow = x[0].L, bHigh = x[0].H;
        for (int i = 1; i < x.Length; i++)
        {
            lowValue = lowValue * bHigh + x[i].L;
            highValue = highValue * bLow + x[i].H;
            lowProduct *= x[i].L;
            highProduct *= x[i].H;
        }
        // The entire corners must bracket the feasible density.
        Int128 slackHi = rho.H * lowValue - lowProduct * Unit;
        Int128 slackLo = highProduct * Unit - rho.L * highValue;
        if (slackLo < 0 || slackHi < 0) return false;
        Int128 wLow = 1, wHigh = 1;
        for (int i = x.Length - 1; i >= 1; i--)
        {
            var r = x[i];
            if (r.Width > 0)
            {
                Int128 slopeLo = highProduct / r.H * Unit - rho.L * wLow;
                Int128 slopeHi = lowProduct / r.L * Unit - rho.H * wHigh;
                long l = r.L, h = r.H;
                if (slopeLo * r.Width > slackLo) l = r.H - (long)(slackLo / slopeLo);
                if (slopeHi * r.Width > slackHi) h = r.L + (long)(slackHi / slopeHi);
                if (l > h) return false;
                x[i] = new(l, h);
            }
            wLow *= bLow; wHigh *= bHigh;
        }
        return true;
    }
}
