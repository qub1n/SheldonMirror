using I = System.Int128;

// Exact triangular lattice for K2. Coordinates are offsets from the box centre.
// H maps (b,a,c,d) to (b,a,F,G). F has no d term, G has a nonzero d term.
// Instead of enclosing Hx in a sphere, intersect its integer fibres directly.
public static class Lattice4
{
    const long Unit = 1L << 20;
    public readonly record struct Point(long B, long A, long C, long D);
    public readonly record struct Band(I B, I A, I C, I D, I Low, I High)
    {
        public bool Contains(long b, long a, long c, long d)
        {
            I y = B * b + A * a + C * c + D * d;
            return Low <= y && y <= High;
        }
    }

    // For all feasible v, Low <= Unit*pi(v) - S*(v-centre) <= High.
    // Cached monotone slopes bound the two ends. One unit covers rounding.
    static (I S, I Low, I High) RankBand(long lo, long hi, I centre)
    {
        I s = Bounds.LowerSlope(lo, hi);
        I extra = s == 0 ? 0 : 1;
        return (s, (Bounds.Rank(lo).Low - extra) * Unit - s * (lo - centre),
            (Bounds.Rank(hi).High + extra) * Unit - s * (hi - centre));
    }

    public static (Band F, Band G) Build(Range64[] x, long pMin, long pMax, long qMin, long qMax, long emin, long emax)
    {
        I b = x[0].Mid, a = x[1].Mid, c = x[2].Mid, d = x[3].Mid;
        I wb = x[0].H - b, wa = x[1].H - a, wc = x[2].H - c, wd = x[3].H - d;
        I e = (emin + emax) / 2, u = Unit;
        var p = RankBand(pMin, pMax, a * b + c);
        var q = RankBand(qMin, qMax, b * c + a);
        // F = Unit*ac - slope_p*(ab+c-p0)
        I err = u * wa * wc + p.S * wa * wb;
        I offset = u * a * c;
        Band f = new(-p.S * a, u * c - p.S * b, u * a - p.S, 0, p.Low - offset - err, p.High - offset + err);
        // m = b0*(ac-bd) + e0*delta_b + d + (e-e0)*delta_b.
        // Using the known e interval avoids a large cubic Taylor remainder.
        err = u * (b * (wa * wc + wb * wd) + (emax - e) * wb) + q.S * wb * wc;
        offset = u * (b * (a * c - b * d) + d);
        Band g = new(u * (e - b * d) - q.S * c, u * b * c - q.S, u * b * a - q.S * b, u * (1 - b * b),
            q.Low - offset - err, q.High - offset + err);
        return (f, g);
    }

    static T Down<T>(T n, T m) where T : System.Numerics.IBinaryInteger<T> => n >= T.Zero ? n / m : -T.One - ((-T.One - n) / m);

    // Intersect a coordinate with the preimage of a closed interval.
    static bool Clip<T>(ref long lo, ref long hi, T v, T l, T h) where T : System.Numerics.IBinaryInteger<T>
    {
        if (v == T.Zero) return l <= T.Zero && h >= T.Zero;
        if (v < T.Zero) (v, l, h) = (-v, -h, -l);
        if (h < v * T.CreateChecked(lo) || l > v * T.CreateChecked(hi)) return false;
        if (l > v * T.CreateChecked(lo)) lo = long.CreateChecked(-Down(-l, v));
        if (h < v * T.CreateChecked(hi)) hi = long.CreateChecked(Down(h, v));
        return lo <= hi;
    }

    // A negative result discards all provisional points. The caller must split.
    public static int Enumerate(Range64[] x, Band f, Band g, Span<Point> output, int budget)
    {
        if (f.D != 0 || f.C == 0 || g.D == 0) throw new ArgumentException("Singular or non-triangular K2 map");

        // Bound every partial sum, subtraction and negation in Clip and Walk.
        bool Small(Band v) =>
            I.Max(I.Abs(v.Low), I.Abs(v.High)) +
            I.Abs(v.B) * (x[0].Width + 1) + I.Abs(v.A) * (x[1].Width + 1) +
            I.Abs(v.C) * (x[2].Width + 1) + I.Abs(v.D) * (x[3].Width + 1) <= long.MaxValue;
        return Small(f) && Small(g) ? Walk<long>(x, f, g, output, budget) : Walk<I>(x, f, g, output, budget);
    }

    static int Walk<T>(Range64[] x, Band first, Band second, Span<Point> output, int budget)
        where T : System.Numerics.IBinaryInteger<T>
    {
        static (T B, T A, T C, T D, T Low, T High) ConvertRow(Band r) =>
            (T.CreateChecked(r.B), T.CreateChecked(r.A), T.CreateChecked(r.C),
            T.CreateChecked(r.D), T.CreateChecked(r.Low), T.CreateChecked(r.High));
        var f = ConvertRow(first);
        var g = ConvertRow(second);
        var (b, a, c, d) = (x[0], x[1], x[2], x[3]);
        long r0 = d.L - d.Mid, r1 = d.H - d.Mid;
        T gd0 = g.D * T.CreateChecked(r0), gd1 = g.D * T.CreateChecked(r1);
        if (gd0 > gd1) (gd0, gd1) = (gd1, gd0);
        int count = 0;
        for (long i = b.L - b.Mid; i <= b.H - b.Mid; i++)
            for (long j = a.L - a.Mid; j <= a.H - a.Mid; j++)
            {
                if (--budget < 0) return -1;
                T t = f.B * T.CreateChecked(i) + f.A * T.CreateChecked(j);
                long lo = c.L - c.Mid, hi = c.H - c.Mid;
                if (!Clip(ref lo, ref hi, f.C, f.Low - t, f.High - t)) continue;
                T s = g.B * T.CreateChecked(i) + g.A * T.CreateChecked(j);
                if (!Clip(ref lo, ref hi, g.C, g.Low - s - gd1, g.High - s - gd0)) continue;
                for (long k = lo; k <= hi; k++)
                {
                    if (--budget < 0) return -1;
                    long dl = r0, dh = r1;
                    T z = s + g.C * T.CreateChecked(k);
                    if (!Clip(ref dl, ref dh, g.D, g.Low - z, g.High - z)) continue;
                    if (dh - dl >= output.Length - count) return -1;
                    for (long m = dl; m <= dh; m++)
                        output[count++] = new(b.Mid + i, a.Mid + j, c.Mid + k, d.Mid + m);
                }
            }
        return count;
    }
}
