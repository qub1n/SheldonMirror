public readonly record struct Range64(long L, long H)
{
    public long Width => H - L;
    public long Mid => L + Width / 2;
    public bool Has(Z x) => x >= L && x <= H;
}
public record Box(long From, long To, Range64[] Axes, int K = 0);
public record Candidate(long B, long P, long Q, long N, long M);

public partial class Search(Action<Candidate> submit, bool lattice = true, bool rankDigits = true, bool residues = true,
    bool productBands = false, bool rankCuts = true, bool localBands = true, bool tables = true,
    bool transfers = true)
{
    public Dictionary<string, long> Stats = new();
    int skips;
    // The tight equality-only accelerators are unsafe when ranks can decrease.
    internal static Search ForSkips(Action<Candidate> submit, int budget) =>
        new(submit, lattice:false, residues:false, tables:false) { skips = budget };

    Range64 Density(long lo, long hi)
    {
        var r = RankDigits.Density(lo,hi);
        return skips == 0 ? r : new(Math.Max(0,r.L - ((long)skips*RankDigits.Unit+lo-1)/lo), r.H);
    }
    public void Mark(string reason) => Stats[reason] = Stats.GetValueOrDefault(reason) + 1;

    // Axes = base, digits from most significant, and (only for K2) leading rank digit.
    public static IEnumerable<Box> Plan(long max)
    {
        if (max < 2 || max > Max) throw new ArgumentOutOfRangeException(nameof(max));
        yield return new(2, max, []);
        for (long from = 17; from <= max;)
        {
            long to = Math.Min(max, from == 17 ? 99 : from == Max ? Max : from * 10 - 1);
            for (int k = 2; Z.Pow(2, k - 1) <= to; k++)
            {
                long l = Root(from, k) + 1, h = Math.Min(Root(42 * (Z)to - 1, k), Root(to, k - 1));
                if (l > h || 42 * Z.Pow(h - 1, k - 1) <= Z.Pow(h, k - 1)) continue;
                long top = Math.Min(h - 1, (long)(to / Z.Pow(l, k - 1)));
                if (k == 2) top = Math.Min(top, Root(to, 2));
                if (top < (k == 2 ? 2 : 1)) continue;
                var a = new Range64[k == 2 ? 4 : k + 1];
                a[0] = new(l, h);
                for (int i = 1; i <= k; i++) a[i] = new(k == 2 ? 2 : 1, i == 1 || i == k ? top : h - 1);
                if (k == 2) a[3] = new(1, top - 1);
                yield return new(from, to, a, k);
            }
            from = to + 1;
        }
    }

    public void Step(Box box, List<Box> stack)
    {
        Mark("boxes");
        var x = box.Axes;
        if (x.Length == 0)
        {
            for (long small = 2; small <= Math.Min(16, box.To); small++)
                for (long b = 2; b < small; b++) Check(box, b, small, Reverse(small, b), Product(small, b));
            return;
        }
        int k = box.K;
        bool Trim(int i, Z lo, Z hi)
        {
            lo = Z.Max(lo, x[i].L); hi = Z.Min(hi, x[i].H);
            if (lo > hi) return false;
            x[i] = new((long)lo, (long)hi);
            return true;
        }
        var basis = x[0];
        Z p, P, q, Q;
        long l,h,j,t;
        if (tables && (basis.Width==0 || k==2 && basis.H<=6_500_000_000 &&
                x[1].H<=1_000_000_000 && x[2].H<=1_000_000_000))
        {
            if (!NarrowDomain(box,out var domain)) return;
            (p,P,q,Q) = (domain.Pmin,domain.Pmax,domain.Qmin,domain.Qmax);
            (l,h,j,t) = (domain.L,domain.H,domain.J,domain.T);
        }
        else
        {
            Z top = box.To / Z.Pow(basis.L, k - 1);
            for (int i = 1; i <= k; i++)
            {
                if (!Trim(i, i == 1 || skips != 0 ? 1 : basis.L / 42 + 1, i == 1 || i == k ? Z.Min(top, basis.H - 1) : basis.H - 1))
                {
                    Mark("digits"); return;
                }
                if ((i == 1 || i == k) && basis.Width == 0 && x[i].Width == 0 && Z.GreatestCommonDivisor(basis.L, x[i].L) != 1)
                {
                    Mark("gcd"); return;
                }
            }
            p = P = q = Q = 0; Z n = 1, N = 1;
            for (int i = 1; i <= k; i++)
            {
                var a = x[i]; var c = x[k + 1 - i];
                p = p * basis.L + a.L; P = P * basis.H + a.H;
                q = q * basis.L + c.L; Q = Q * basis.H + c.H;
                n *= a.L; N *= a.H;
            }
            p = Z.Max(17, p); P = Z.Min(P, box.To); Q = Z.Min(Q, box.To);
            if (P < box.From) q = Z.Max(q, box.From);
            if (Q < box.From) p = Z.Max(p, box.From);
            if (p > P || q > Q || N < basis.L) { Mark("domain"); return; }
            l = Math.Max(basis.L, Bounds.Rank((long)p).Low-skips); h = Bounds.Rank((long)P).High;
            if (n > h || N < l) { Mark("product"); return; }
            l = Math.Max(l, (long)n); h = (long)Z.Min(h, N);
            j = Math.Max(1,Bounds.Rank((long)q).Low-skips); t = Bounds.Rank((long)Q).High;
            for (int i = 1; i <= k; i++)
                if (!Trim(i, Ceil(l, N / x[i].H), h / (n / x[i].L))) { Mark("inverse"); return; }
        }

        if (k == 2)
        {
            if (!Trim(3, l / basis.H, Z.Min(h / basis.L, x[1].H - 1))) { Mark("rank digit"); return; }
            Z emin = Z.Max(1, j / basis.H), emax = Z.Min(t / basis.L, x[2].H - 1);
            if (rankDigits && emin <= emax)
            {
                var e = new Range64((long)emin, (long)emax);
                var rp = Density((long)p, (long)P);
                var rq = Density((long)q, (long)Q);
                if (!RankDigits.Contract(x, ref e, rp, rq)) { Mark("rank density"); return; }
                (emin, emax) = (e.L, e.H);
                if (residues && ResiduePairs(box,l,h,j,t,e.L,e.H)) return;
                if (rankCuts && residues && RankCut.SingleTail(x, e, rp, rq))
                {
                    Mark("inverse cut");
                    RankCut.Invert(x, e, rp, rq, l, h, j, t, (b,a,c,n) =>
                        Check(box, b, a*b+c, c*b+a, n));
                    return;
                }
                if (localBands && rankCuts && residues && RankCut.Sparse(x,e,rp,rq,l,h,j,t,
                    (b,a,c,n) => Check(box,b,a*b+c,c*b+a,n)))
                {
                    Mark("sparse cut");
                    return;
                }
                if (rankCuts && (residues || skips != 0) && RankCut.Fits(x, e, rp, rq))
                {
                    Mark("rank cut");
                    RankCut.Visit(x, e, rp, rq, l, h, j, t, (b,a,c,n) =>
                        Check(box, b, a*b+c, c*b+a, n));
                    return;
                }
                if (productBands && ProductBand(box,l,h,j,t,e.L,e.H,rp,rq)) return;
            }
            if (emin > emax || !(transfers ? Polytope.Fixed(x,l,h,(long)emin,(long)emax)
                                           : Polytope.Contract(x,l,h,emin,emax))) { Mark("polytope"); return; }
            var (b, a, c, d) = (x[0], x[1], x[2], x[3]);
            if (a.Width == 0 && d.Width == 0)
            {
                Strip strip = new(d.L, emin, emax, a.L);
                if (strip.Count(b.L, b.H) <= 32)
                {
                    Mark("strip");
                    foreach (var (bb, cc) in strip.Points(b.L, b.H))
                    {
                        if (!c.Has(cc) || cc >= bb || a.L >= bb || a.L * cc / bb != d.L) continue;
                        Check(box, bb, (Z)a.L * bb + cc, cc * bb + a.L, a.L * cc);
                    }
                    return;
                }
            }
            if (lattice && (a.Width != 0 || d.Width != 0) &&
                b.Width < 64 && (b.Width + 1) * (a.Width + 1) <= 64 &&
                LatticeLeaf(box, (long)p, (long)P, (long)q, (long)Q, (long)emin, (long)emax))
                return;
        }
        else
        {
            var rho = rankDigits ? Density((long)p, (long)P) : default;
            if (rankDigits && !RankDigits.Digits(x, rho)) { Mark("digit density"); return; }
            if (basis.Width == 0)
            {
                if (residues && rankDigits && ResidueBlock(box, l, h, j, t, rho)) return;
                if (Blocks(box, k, l, h, j, t)) return;
            }
        }

        int axis = 0;
        for (int i = 1; i < x.Length; i++) if (x[i].Width > x[axis].Width) axis = i;
        var r = x[axis];
        if (r.Width == 0)
        {
            // Both the density and polytope passes can move the lower base.
            long b = x[0].L;
            if (k == 2 && (x[1].L >= b || x[2].L >= b || x[1].L * x[2].L / b != x[3].L))
                return;
            Evaluate(box, b, x.Skip(1).Take(k).Select(v => v.L));
            return;
        }
        var right = (Range64[])x.Clone();
        right[axis] = new(r.Mid + 1, r.H); x[axis] = new(r.L, r.Mid);
        stack.Add(box with { Axes = right }); stack.Add(box);
    }


    bool LatticeLeaf(Box box, long p, long P, long q, long Q, long emin, long emax)
    {
        var (f, g) = Lattice4.Build(box.Axes, p, P, q, Q, emin, emax);
        Span<Lattice4.Point> points = stackalloc Lattice4.Point[64];
        int count = Lattice4.Enumerate(box.Axes, f, g, points, 192);
        if (count < 0) { Mark("lattice split"); return false; }
        Mark(count == 0 ? "lattice empty" : "lattice solved");
        Stats["lattice points"] = Stats.GetValueOrDefault("lattice points") + count;
        foreach (var (b, a, c, d) in points[..count])
        {
            if (a >= b || c >= b || a == c || d >= a) continue;
            Z n = (Z)a * c, e = n - (Z)b * d;
            if (e < emin || e > emax || e >= c || e >= b) continue;
            Check(box, b, (Z)a * b + c, (Z)c * b + a, n);
        }
        return true;
    }

    bool Blocks(Box box, int k, long l, long h, long j, long t)
    {
        var x = box.Axes; long b = x[0].L;
        var free = x.Skip(1).Where(r => r.Width > 0).ToArray();
        if (free.Length == 0) { Evaluate(box, b, x.Skip(1).Select(a => a.L)); return true; }
        Z fixedPart = x.Skip(1).Where(r => r.Width == 0).Aggregate(Z.One, (v, a) => v * a.L);
        if (free.Length == 1 && x[k].Width > 0 && fixedPart >= 2)
        {
            long prefix = 0;
            for (int i = 1; i < k; i++) prefix = prefix * b + x[i].L;
            long p0 = prefix * b;
            if (skips == 0 && p0 + x[k].H <= Limit)
            {
                long lo = x[k].L, hi = x[k].H;
                while (lo < hi)
                {
                    long mid = (lo + hi) / 2;
                    if (fixedPart * mid < Pi.Value[p0 + mid]) lo = mid + 1; else hi = mid;
                }
                Mark("last digit");
                Evaluate(box, b, x.Skip(1).Take(k - 1).Select(r => r.L).Append(lo));
                return true;
            }
        }
        var targets = new List<Z>();
        Z cost = 1;
        foreach (var f in free.SkipLast(1)) cost *= f.Width + 1;
        bool any = false;
        for (int r = 2; Z.Pow(b, r - 1) <= h; r++)
        {
            Z size = Z.Pow(b, r), low = Z.Max(l, size / b), high = Z.Min(h, size - 1);
            if (Ranks.Count(b, r, low, high, j, t) == 0) continue;
            any = true;
            if (cost > 128) return false;
            // Longest padded prefix with a bounded number of values.
            int len = r; Z w = 1;
            while (len > 1 && t / w - j / w > 8) { w *= b; len--; }
            if (t / w - j / w > 8) return false;
            for (Z prefix = j / w; prefix <= Z.Min(t, size - 1) / w; prefix++)
            {
                var prog = Ranks.Progression(fixedPart, Reverse(prefix, b, len), size / w, Ceil(low, fixedPart));
                if (prog is not { } seq) continue;
                for (Z u = seq.First; u * fixedPart <= high; u += seq.Step)
                {
                    targets.Add(u);
                    if (targets.Count * cost > 128) return false;
                }
            }
        }
        Mark(any ? "factor" : "reverse DP");
        foreach (Z u in targets)
            foreach (var factors in Ranks.Factors(u, free))
            {
                int i = 0;
                Evaluate(box, b, x.Skip(1).Select(v => v.Width == 0 ? v.L : factors[i++]));
            }
        return true;
    }

    void Evaluate(Box box, long b, IEnumerable<long> digits)
    {
        Z p = 0, q = 0, w = 1, n = 1;
        foreach (long d in digits) { p = p * b + d; q += d * w; w *= b; n *= d; }
        Check(box, b, p, q, n);
    }
    void Check(Box box, long b, Z p, Z q, Z n)
    {
        if (p > box.To || q > box.To || Z.Max(p, q) < box.From || p == q || n < b || q < 2 ||
           (box.Axes.Length != 0 && p < 17)) return;
        Z m = Reverse(n, b);
        if (m == n || m == p || m == q || n == p || n == q) return;
        var a = Bounds.Rank((long)p); var c = Bounds.Rank((long)q);
        if (n < a.Low-skips || n > a.High || m < c.Low-skips || m > c.High) return;
        Mark("analytic");
        if (!Prime((long)p) || !Prime((long)q)) return;
        if (p > Limit)
        {
            var exact = Bounds.Analytic((long)p);
            if (n < exact.Low-skips || n > exact.High) return;
        }
        if (q > Limit)
        {
            var exact = Bounds.Analytic((long)q);
            if (m < exact.Low-skips || m > exact.High) return;
        }
        Mark("prime pair");
        submit(new(b, (long)p, (long)q, (long)n, (long)m));
    }
}

// Integral polytope propagation. Linearize ac and ac-bd at integer midpoints.
// The omitted cross terms are bounded by the product of the two radii.
public static class Polytope
{
    // Same two rows as Contract. Under the plan every coordinate is
    // below 6.5e9, so even the sums of products fit comfortably in Int128.
    internal static bool Fixed(Range64[] x, long low, long high, long min, long max)
    {
        long b=x[0].Mid, a=x[1].Mid, c=x[2].Mid, d=x[3].Mid;
        Int128 center=(Int128)a*c, err=(Int128)(x[1].H-a)*(x[2].H-c);
        if (!Clip(x,[0,c,a,0],low+center-err,high+center+err)) return false;
        err+=(Int128)(x[0].H-b)*(x[3].H-d);
        center-=(Int128)b*d;
        return Clip(x,[-d,c,a,-b],min+center-err,max+center+err);
    }

    static bool Clip(Range64[] x, ReadOnlySpan<long> coefficients, Int128 low, Int128 high)
    {
        for (int i=0; i<4; i++)
        {
            long v=coefficients[i];
            if (v==0) continue;
            Int128 l=low, h=high;
            for (int j=0; j<4; j++) if (i!=j)
            {
                Int128 u=coefficients[j];
                l-=u*(u>0 ? x[j].H : x[j].L);
                h-=u*(u>0 ? x[j].L : x[j].H);
            }
            if (v<0) { (l,h)=(-h,-l); v=-v; }
            // Divide only when a positive digit bound actually moves.
            if (l>(Int128)v*x[i].H || h<(Int128)v*x[i].L) return false;
            long first=l>(Int128)v*x[i].L ? (long)((l+v-1)/v) : x[i].L;
            long last=h<(Int128)v*x[i].H ? (long)(h/v) : x[i].H;
            if (first>last) return false;
            x[i]=new(first,last);
        }
        return true;
    }

    public static bool Contract(Range64[] x, Z low, Z high, Z min, Z max)
    {
        Z b = x[0].Mid, a = x[1].Mid, c = x[2].Mid, d = x[3].Mid;
        Z err = (Z)(x[1].H - a) * (x[2].H - c);
        if (!Row(x, [0, c, a, 0], low + a * c - err, high + a * c + err)) return false;
        err += (x[0].H - b) * (x[3].H - d);
        return Row(x, [-d, c, a, -b], min + a * c - b * d - err, max + a * c - b * d + err);
    }
    public static bool Row(Range64[] x, Z[] v, Z lo, Z hi)
    {
        for (int i = 0; i < x.Length; i++)
        {
            if (v[i] == 0) continue;
            Z l = lo, h = hi;
            for (int j = 0; j < x.Length; j++) if (j != i)
            {
                l -= v[j] * (v[j] > 0 ? x[j].H : x[j].L);
                h -= v[j] * (v[j] > 0 ? x[j].L : x[j].H);
            }
            if (v[i] < 0) (l, h) = (-h, -l);
            l = Z.Max(x[i].L, Ceil(l, Z.Abs(v[i]))); h = Z.Min(x[i].H, Floor(h, Z.Abs(v[i])));
            if (l > h) return false;
            x[i] = new((long)l, (long)h);
        }
        return true;
    }
}
