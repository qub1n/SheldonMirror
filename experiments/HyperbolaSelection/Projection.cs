using static System.Math;

// See docs/hyperbola-selection.md. Fixed point intervals, scale S, all divisions positive.
static partial class Selection
{
    const int TMax = 210;
    const long S = 10_000_000_000_000;
    static long Down128(Int128 n, long d) => (long)(n/d);
    static long Up128(Int128 n, long d) => (long)((n+d-1)/d);

    static (long low,long high) Density(long l,long h)
    {
        if (l <= Limit || l > h || h > Numbers.Max) throw new ArgumentOutOfRangeException();
        // On this range (li-E)/x and li/x are decreasing. Undo rounding to integer ranks.
        return (Down128((Int128)(Bounds.Rank(h).Low-1)*S,h),
                Up128((Int128)(Bounds.Rank(l).High+1)*S,l));
    }

    static long boxes, rows, columns, lattice, rough, both;
    static void Project(long a, long d, long l, long h, Action<long,long,long,long> emit,
        Action<long>? propose = null)
    {
        boxes++;
        long s0 = (a-1)*S/d, s1 = Up(a*S,d); // s = b/c
        for (int pass = 0; pass < 3; pass++)
        {
            long q0 = Down128((Int128)s0*l*l,S)+a;
            long q1 = Min(Numbers.Max,Up128((Int128)s1*h*h,S)+a);
            if (q0 > q1) return;
            var (zl,zh) = Density(q0,q1);
            // z = pi(q)/q + (a*pi(q)/q-d)/(q-a)
            zl = Max(0, zl-Up(d*S,q0-a));
            zh = Min(S, zh+Up(a*S,q0-a));
            s0 = (a*S-zh)/d;
            s1 = Up(a*S-zl,d);
            long p0 = Max(Limit+1,Down128(((Int128)a*s0+S)*l,S));
            long p1 = Up128(((Int128)a*s1+S)*h,S);
            if (p0 > p1) return;
            var (pl,ph) = Density(p0,p1);
            // pi(p)/p = a/(a*s+1)
            if ((Int128)pl*(a*s0+S) > (Int128)a*S*S ||
                (Int128)ph*(a*s1+S) < (Int128)a*S*S) return;
        }
        if (h-l > (propose == null ? 96 : 0))
        {
            long mid = (l+h)/2;
            Project(a,d,l,mid,emit,propose);
            Project(a,d,mid+1,h,emit,propose);
            return;
        }
        // A forecast asks only where the density intervals overlap for real b.
        if (propose != null) { propose(l); return; }
        rows++;
        columns += h-l+1;
        for (long c = l; c <= h; c++)
        {
            long lo = Up128((Int128)s0*c,S), hi = Down128((Int128)s1*c,S);
            for (long b = lo; b <= hi; b++)
            {
                long n = a*c, e = n-d*b, p = a*b+c, q = c*b+a;
                if (b <= Max(a,c) || p <= Limit || q > Numbers.Max || e <= 0 || e >= c) continue;
                lattice++;
                var x = Bounds.Rank(p);
                if (x.Low > n || x.High < n) continue;
                long m = e*b+d;
                var y = Bounds.Rank(q);
                if (y.Low > m || y.High < m) continue;
                rough++;
                if (pilot && (!Prime(p) || !Prime(q)))
                    Console.WriteLine($"pilot n={n} c={c} b={b} factor={Factor(Prime(p) ? q : p)}");
                if (examples && a <= 219 && Prime(c))
                {
                    var xp = Bounds.Analytic(p);
                    var yq = Bounds.Analytic(q);
                    if (xp.Low <= n && n <= xp.High && yq.Low <= m && m <= yq.High)
                        Console.WriteLine($"first a={a} d={d} c={c} n={n} b={b} p={p} q={q} factor={(Prime(p) ? Prime(q) ? 1 : Factor(q) : Factor(p))}");
                }
                if (!Prime(p) || !Prime(q)) continue;
                both++;
                x = Bounds.Analytic(p);
                y = Bounds.Analytic(q);
                if (x.Low <= n && n <= x.High && y.Low <= m && m <= y.High) emit(a,d,c,b);
            }
        }
    }

    static void LowPart()
    {
        int[] pi = Pi.Value;
        int top = pi[Limit];
        var primes = new int[top+1];
        for (int i = 2; i <= Limit; i++) if (pi[i] > pi[i-1]) primes[pi[i]] = i;
        int two = 0, reverse = 0;
        var three = new HashSet<(int n,int b)>();
        var direct = new HashSet<(int n,int b)>();
        void Verify(int n, int b, int p, long q)
        {
            if (b > n || p == q || !Prime(q)) return;
            reverse++;
            long m = (long)Reverse(n,b);
            var (low,high) = Point(q);
            if (m >= low && m <= high) throw new Exception($"Verify {n} {b} {p} {q}");
        }
        void Two(int a, int c)
        {
            int n = a*c, p = primes[n], b = (p-c)/a;
            if (b <= Max(a,c) || b > n || p != a*b+c) return;
            two++;
            Verify(n,b,p,(long)c*b+a);
        }
        void Three(int a, int u, int c)
        {
            int n = a*u*c, p = primes[n], lo = Max(a,Max(u,c))+1, hi = 3162;
            if (lo > hi) return;
            while (lo < hi)
            {
                int mid = (lo+hi)/2;
                if (((long)a*mid+u)*mid+c < p) lo = mid+1; else hi = mid;
            }
            if (((long)a*lo+u)*lo+c != p) return;
            three.Add((n,lo));
            Verify(n,lo,p,((long)c*lo+u)*lo+a);
        }
        for (int i = 2; i <= TMax; i++)
        for (int j = Small/i+1; j <= top/i; j++)
        {
            Two(i,j);
            Two(j,i);
        }
        for (int t = 1; t <= TMax; t++)
        for (int r = Small/t+1; r <= Min(3161,top/t); r++)
        {
            if (pi[r] == pi[r-1]) continue;
            // Independent enumeration from the base, without a digit factorization.
            int n = t*r, p = primes[n];
            for (int b = r+1; b*b <= p; b++)
                if (p/(b*b)*(p/b%b)*(p%b) == n) direct.Add((n,b));
            for (int a = 1; a <= t; a++)
            {
                if (t%a != 0) continue;
                int rest = t/a;
                for (int i = 1; i <= rest; i++) if (rest%i == 0)
                {
                    Three(a,i*r,rest/i);
                    Three(a,rest/i,i*r);
                }
            }
        }
        if (!direct.SetEquals(three)) throw new Exception("Three-digit oracle");
        Console.WriteLine($"low two={two} three={three.Count} prime reverse={reverse}");
    }

    static void CheckProjection()
    {
        int restored = 0;
        foreach (var line in File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1))
        {
            long[] row = line.Split(',').Skip(1).Select(long.Parse).ToArray();
            long b = row[0], a = row[1], c = row[2], d = row[3];
            bool found = false;
            Project(a,d,c-400,c+400, (i,j,k,x) => found |= (i,j,k,x) == (a,d,c,b));
            if (!found) throw new Exception($"Missing {b}");
            restored++;
        }
        // Full integer sweep of the base for a small interval around a positive example.
        // Test both rank conditions independently of the ratio bounds.
        var expected = new HashSet<(long c,long b)>();
        var actual = new HashSet<(long c,long b)>();
        for (long c = 81225; c <= 81425; c++)
        for (long b = 50*c/3+1; b < 17*c; b++)
        {
            long p = 51*b+c, q = c*b+51, n = 51*c, m = (n-3*b)*b+3;
            var x = Bounds.Rank(p);
            if (n < x.Low || n > x.High) continue;
            var y = Bounds.Rank(q);
            if (m < y.Low || m > y.High || !Prime(p) || !Prime(q)) continue;
            x = Point(p); y = Point(q);
            if (x.Low <= n && n <= x.High && y.Low <= m && m <= y.High) expected.Add((c,b));
        }
        Project(51,3,81225,81425,(_,_,c,b) => actual.Add((c,b)));
        if (expected.Count == 0 || !actual.SetEquals(expected)) throw new Exception("Projection oracle");
        Console.WriteLine($"oracle examples={expected.Count} restored={restored}");
        boxes = rows = columns = lattice = rough = both = 0;
    }

    static void Projection()
    {
        var anchor = Bounds.Analytic(Limit);
        Console.WriteLine($"anchor {anchor}");
        if ((anchor.Low-1)*(anchor.Low-1) <= (long)TMax*TMax*Limit) throw new Exception("Anchor");
        CheckProjection();
        LowPart();
        int hits = 0;
        void Check(long a,long d,long c,long b)
        {
            hits++;
            long p = a*b+c, n = a*c;
            long rank = CountPrimes(p);
            Console.WriteLine($"hit a={a} d={d} c={c} b={b} p={p} n={n} delta={rank-n}");
            if (rank == n) throw new Exception("Check q");
        }
        for (int a = Cofactor+1; a <= TMax; a++)
        for (int d = (a-1)/28+1; d <= (a-1)/14; d++)
            Project(a,d,Pi.Value[Limit]/a+1,268_000_000,Check);
        Console.WriteLine($"boxes={boxes} rows={rows} columns={columns} lattice={lattice} rough={rough} both={both} hits={hits}");
    }

    static bool examples, pilot;
    static void Transfer()
    {
        // Verify the common n window by density at its endpoints (independent of exp).
        const long nl = 10_300_000_000, nh = 11_450_000_000;
        // 25.290 < T < 25.291. Outside [nl,nh] the density is too high or too low.
        var left = Density(Limit+1,Up(25291*nl,1000));
        var right = Density(25290*nh/1000,Numbers.Max);
        if (left.low*25290 <= 1000*S || right.high*25291 >= 1000*S)
            throw new Exception("Transfer window");
        int empty = 0, seven = 0, single = 0, all = 0, allPairs = 0;
        for (long h = 100; h <= 400; h++)
        {
            long a = 784*h, d = 31*h, l = Up(nl,a), u = nh/a;
            long q0 = 25*l*l, q1 = 26*u*u+a;
            var (zl,zh) = Density(q0,q1);
            zl -= Up(d*S,q0-a);
            zh += Up(a*S,q0-a);
            long v0 = Up128((Int128)zl*l,h*S), v1 = Down128((Int128)zh*u,h*S);
            int count = 0;
            for (long v = v0 | 1; v <= v1; v += 2) if (v%7 != 0) count++;
            if ((v0 | 1) > v1) empty++;
            else if (count == 0) seven++;
            else if (count == 1) single++;
            if (h is >= 154 and <= 166)
                Console.WriteLine($"window h={h} v={v0}..{v1} left={count}");
            int total = 0, pairs = 0;
            for (long v = v0 | 1; v <= v1; v += 2)
            {
                if (v%7 == 0) continue;
                for (long j = Up(l-7*v,62); 62*j+7*v <= u; j++)
                {
                    long c = 62*j+7*v, b = (784*c-v)/31;
                    long p = a*b+c, q = c*b+a;
                    total++;
                    if (!Prime(p) || !Prime(q)) continue;
                    pairs++;
                    if (h is 150 or 170 or 180 || h is >= 154 and <= 159)
                        Console.WriteLine($"transfer-pair h={h} n={a*c} p={p} q={q}");
                    var x = Point(p);
                    var y = Point(q);
                    long n = a*c, m = h*v*b+d;
                    if (x.Low <= n && n <= x.High && y.Low <= m && m <= y.High)
                        throw new Exception($"Verify h={h} n={n}");
                }
            }
            all += total;
            allPairs += pairs;
            if (h is 150 or 170 or 180 or 200 or 400 || h is >= 154 and <= 159)
                Console.WriteLine($"transfer h={h} z*10000={zl*10000/S}..{Up(zh*10000,S)} v={v0}..{v1} total={total} pairs={pairs}");
        }
        Console.WriteLine($"analytic empty={empty} seven={seven} single={single} total={all} pairs={allPairs}");
    }

    static void Forecast()
    {
        Transfer();
        foreach (var (a,d) in new[] { (907,33), (929,34), (953,35), (1009,37), (1033,38), (1063,39) })
        {
            var cs = new List<long>();
            Project(a,d,1_000_000,210_000_000,(_,_,_,_) => throw new Exception(),cs.Add);
            var ps = cs.Where(Prime).ToArray();
            Console.WriteLine($"forecast a={a} d={d} c={cs.First()}..{cs.Last()} count={cs.Count} primes={ps.Length} " +
                $"median prime={ps[ps.Length/2]} n={a*ps[ps.Length/2]}");
            pilot = true;
            lattice = rough = both = 0;
            Project(a,d,cs.First(),cs.Last(),(i,j,c,b) => Console.WriteLine($"verify n={i*c} b={b}"));
            pilot = false;
            Console.WriteLine($"integer b: lattice={lattice} rough={rough} both={both}");
        }
    }

    static void Examples()
    {
        examples = true;
        void Check(long a,long d,long c,long b)
        {
            long p = a*b+c, n = a*c;
            long rank = CountPrimes(p);
            Console.WriteLine($"hit a={a} d={d} c={c} b={b} p={p} q={c*b+a} n={n} delta={rank-n}");
            if (rank == n) throw new Exception("Check q");
        }
        for (int a = 210; a <= 219; a++)
        for (int d = 8; d <= 15; d++) Project(a,d,Pi.Value[Limit]/a+1,268_000_000,Check);
        for (int d = 19; d <= 32; d++)
        for (int a = Max(513,24*d); a <= 27*d; a++)
            Project(a,d,1_000_000,210_000_000,Check);
        Console.WriteLine($"boxes={boxes} rows={rows} columns={columns} lattice={lattice} rough={rough} both={both}");
    }
}
