[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Tests")]

public partial class Search
{
    // n = ac = bd+e, m = be+d. For each (b,c,d) a valid e lies in
    // [1,c-1], so there is at most one multiple of c in the interval.
    internal static long FirstDigit(long offset, long last) => offset / last + 1;

    bool ResiduePairs(Box box, long l, long h, long j, long t, long emin, long emax)
    {
        var x = box.Axes;
        var (bases, a, c, d) = (x[0], x[1], x[2], x[3]);
        if (bases.Width >= 16 || c.Width >= 256 || d.Width >= 256 ||
            (bases.Width + 1) * (c.Width + 1) * (d.Width + 1) > 256) return false;
        Mark("residue pairs");
        for (long b = bases.L; b <= bases.H; b++)
        {
            long end = Math.Min(c.H, b - 1);
            for (long digit = d.L; digit <= Math.Min(d.H, b - 1); digit++)
            {
                long offset = b * digit;
                long lo = Math.Max(l, offset + Math.Max(emin, (j - digit + b - 1) / b));
                long hi = Math.Min(h, offset + Math.Min(emax, (t - digit) / b));
                if (hi < lo) continue;
                for (long last = c.L; last <= end; last++)
                {
                    long first = FirstDigit(offset, last);
                    if (first < a.L || first > a.H || first >= b || first <= digit || first == last) continue;
                    long n = first * last;
                    if (n < lo || n > hi || n - offset >= last) continue;
                    Check(box, b, first * b + last, last * b + first, n);
                }
            }
        }
        return true;
    }

    internal static bool ReversedInRange(long n, long b, long low, long high, long j, long t)
    {
        long last = n % b;
        if (last < low || last > high) return false;
        Int128 m = last;
        for (long z = n / b; z > 0; z /= b) m = m * b + z % b;
        return m >= j && m <= t;
    }

    // Only the small fixed-base leaves use this shortcut. Check the
    // leading digit of the padded reversed rank before forming p and q.
    bool ResidueBlock(Box box, long l, long h, long j, long t, Range64 rho)
    {
        var x = box.Axes;
        long b = x[0].L, volume = 1;
        if (tables && localBands && rankCuts &&
            ProductTable.TryVisit(box,l,h,j,t,rho,digits=>Evaluate(box,b,digits),transfers))
        {
            Mark("product table");
            return true;
        }
        for (int i = 1; i < box.K; i++)
        {
            volume *= x[i].Width + 1;
            if (volume > (localBands && rankCuts ? 4096 : 2048)) return false;
        }
        var last = x[box.K];
        if (localBands && rankCuts && volume*(last.Width+1)>1024 &&
            LocalPairs(box, l, h, j, t, rho, volume, digits => Evaluate(box,b,digits)))
        {
            Mark("local pairs");
            return true;
        }
        if (volume > 2048) return false;
        bool cut = volume * (last.Width + 1) > 1024;
        if (cut)
        {
            if (!rankCuts) return false;
            // Sieve lookups are cheaper than wide density arithmetic.
            if (box.To > Limit && (volume > 1024 || last.Width < 16)) return false;
            long minPrefix = 1;
            for (int i = 1; i < box.K; i++) minPrefix *= x[i].L;
            Int128 spread = box.To <= Limit ? last.Width :
                ((Int128)rho.Width * box.To + rho.H * last.Width) >> 32;
            if (spread / minPrefix >= 4096 / volume) return false;
        }
        long w = 1;
        while (w <= l / b) w *= b;
        if (h / b >= w) return false;
        Mark(cut ? "prefix cut" : "residue block");
        long low = j / w, high = Math.Min(b - 1, t / w);
        if (low <= high) Walk(1, 1, 0, stackalloc long[box.K]);

        void Walk(int i, long product, long prefix, Span<long> digits)
        {
            if (i < box.K)
            {
                long first = x[i].L, end = Math.Min(x[i].H, h / product);
                if (cut && i == box.K-1)
                {
                    // Bound x from l <= product*x*c <= h before visiting a prefix.
                    long minPair = (l+product-1)/product;
                    first = Math.Max(first, (minPair+last.H-1)/last.H);
                    end = Math.Min(end, h/product/last.L);
                }
                for (long v = first; v <= end; v++)
                {
                    digits[i-1] = v;
                    Walk(i+1, product*v, prefix*b+v, digits);
                }
                return;
            }
            // p = p0+c, n = product*c. A prefix can have a much
            // narrower rank window than the entire original box.
            Range64 range = cut ? PrefixRange(prefix*b, product, last, rho, l, h)
                                : new(last.L, Math.Min(last.H, h/product));
            for (long v = range.L; v <= range.H; v++)
            {
                long n = product * v;
                if (n < l || !ReversedInRange(n, b, low, high, j, t)) continue;
                digits[i-1] = v;
                Evaluate(box, b, digits.ToArray());
            }
        }
        return true;
    }

    internal static Range64 PrefixRange(long p0, long product, Range64 c, Range64 rho, long l, long h)
    {
        if (p0+c.H <= Limit)
        {
            l = Math.Max(l, Pi.Value[p0+c.L]);
            h = Math.Min(h, Pi.Value[p0+c.H]);
        }
        else
        {
            l = Math.Max(l, (long)(((Int128)(p0+c.L)*rho.L + RankDigits.Unit-1)>>32));
            h = Math.Min(h, (long)(((Int128)(p0+c.H)*rho.H)>>32));
        }
        return new(Math.Max(c.L, (l+product-1)/product), Math.Min(c.H, h/product));
    }
}
