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
    bool ResidueBlock(Box box, long l, long h, long j, long t)
    {
        var x = box.Axes;
        long b = x[0].L, volume = 1;
        for (int i = 1; i < x.Length; i++)
        {
            volume *= x[i].Width + 1;
            if (volume > 1024) return false;
        }
        long w = 1;
        while (w <= l / b) w *= b;
        if (h / b >= w) return false;
        Mark("residue block");
        long low = j / w, high = Math.Min(b - 1, t / w);
        if (low <= high) Walk(1, 1, stackalloc long[box.K]);

        void Walk(int i, long product, Span<long> digits)
        {
            long end = Math.Min(x[i].H, h / product);
            for (long v = x[i].L; v <= end; v++)
            {
                long n = product * v;
                digits[i - 1] = v;
                if (i < box.K) { Walk(i + 1, n, digits); continue; }
                if (n < l) continue;
                if (ReversedInRange(n, b, low, high, j, t)) Evaluate(box, b, digits.ToArray());
            }
        }
        return true;
    }
}
