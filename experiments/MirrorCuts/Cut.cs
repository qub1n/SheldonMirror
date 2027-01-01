// p = a*B + U + c, q = c*B + V + a, n = T*a*c + Shift = D*b + e.
// Shift != 0 is for replay only. The strip requires 0 <= e < T*c.
readonly record struct Cut(long b, long B, long U, long V, long T, long D, long Shift = 0)
{
    public long W { get; } = Weight(D, b);
    public long v { get; } = (long)Reverse(D, b);
    public Z S => (Z)b * D - Shift;
    public Z K => (Z)W * D * b - v;
    static long Weight(long d, long radix)
    {
        long w = 1;
        while (d > 0) { w *= radix; d /= radix; }
        return w;
    }

    public delegate (long low, long high) Rank(long x);

    // At a split h the two sides have opposite order in p and q.
    // Test a given side independently, even if the bounds are not monotone.
    public (bool left, bool right) Sides(long h, Rank rank)
    {
        Z col = Ceil(S, (Z)h * T);
        if (col >= b) return (false, true);
        if (col <= 1) return (true, false);
        Z p = (Z)(h + 1) * B + U, q = col * B + V;
        if (p >= Max || q >= Max) return (q < Max, p < Max);
        var (l, u) = rank((long)p);
        var (j, t) = rank((long)q);
        return (W * (Z)u - j - K >= 1, W * (Z)l - t - K <= -W);
    }

    public (long lo, long hi) Rows(Rank rank)
    {
        long lo = 1, hi = b - 1;
        long end = hi;
        while (lo < end)
        {
            long h = (lo + end) / 2;
            if (Sides(h, rank).left) end = h;
            else lo = h + 1;
        }
        long start = 1;
        while (start < hi)
        {
            long h = (start + hi) / 2;
            if (Sides(h, rank).right) start = h + 1;
            else hi = h;
        }
        return (lo, hi);
    }

    public (long lo, long hi) Columns(long a, Rank rank)
    {
        Z step = (Z)a * T, p0 = (Z)a * B + U;
        Z lo = Z.Max(1, Ceil(S, step)), hi = Z.Min(b - 1, Floor(S + b - 1, step));
        if (a > 1) hi = Z.Min(hi, Floor(S - 1, step - T));
        hi = Z.Min(hi, Z.Min(Max - p0, Floor(Max - V - a, B)));
        if (lo > hi) return (1, 0);
        // step*c + Shift - pi(p0+c) is nondecreasing, including step=1.
        Z end = hi, start = lo;
        while (lo < end)
        {
            Z c = (lo + end) / 2;
            if (step * c + Shift < rank((long)(p0 + c)).low) lo = c + 1;
            else end = c;
        }
        while (start < hi)
        {
            Z c = (start + hi + 1) / 2;
            if (step * c + Shift > rank((long)(p0 + c)).high) hi = c - 1;
            else start = c;
        }
        return ((long)lo, (long)hi);
    }

    // Unknown internal digits. The required rank of q moves by W*a*T
    // while q stays in a column of width B. Bounds need not be monotone.
    public (long lo, long hi) BlockColumns(long a, Rank rank)
    {
        Z step = (Z)a * T, weight = W, suffix = v, offset = S;
        if (weight * step < B) throw new ArgumentOutOfRangeException(nameof(a));
        Z Target(Z c) => weight * (step * c - offset) + suffix;
        Z lo = Z.Max(1, Ceil(offset, step)), hi = Z.Min(b - 1, Floor(offset + b - 1, step));
        if (a > 1) hi = Z.Min(hi, Floor(offset - 1, step - T));
        hi = Z.Min(hi, (Max - 1) / B);
        if (lo > hi) return (1, 0);
        Z start = lo, end = hi;
        while (lo < end)
        {
            Z c = (lo + end) / 2;
            if (Target(c) <= rank((long)(c * B)).low) lo = c + 1;
            else end = c;
        }
        while (start < hi)
        {
            Z c = (start + hi + 1) / 2;
            if (Target(c) > rank((long)Z.Min(Max, (c + 1) * B - 1)).high) hi = c - 1;
            else start = c;
        }
        return ((long)lo, (long)hi);
    }
}
