using static Numbers;
using static RankDigits;
using Z = System.Numerics.BigInteger;

static class RankCutTests
{
    static Range64 DensityOf(long n, long p) =>
        new((long)Floor((Z)n * Unit, p), (long)Ceil((Z)n * Unit, p));

    public static void Run()
    {
        var rng = new Random(217337);
        int left = 0, right = 0, inverse = 0, sparse = 0;
        for (int i = 0; i < 12000; i++)
        {
            long b = rng.Next(8, 100), a = rng.Next(2, (int)b), c = rng.Next(2, (int)b);
            long n = a * c, d = n / b, e = n % b, m = e * b + d;
            if (a == c || d == 0 || e == 0 || e >= c || e == d) continue;
            var rp = DensityOf(n, a * b + c);
            var rq = DensityOf(m, c * b + a);
            Range64 Around(long v, long min) => new(Math.Max(min, v - rng.Next(1, 5)), v + rng.Next(1, 5));
            Range64[] x = [Around(b, 3), Around(a, 2), Around(c, 2), Around(d, 1)];
            var tail = Around(e, 1);
            var product = Around(n, 1);
            var reverse = Around(m, 1);
            if (i % 2 == 0) { product = new(1, 10000); reverse = new(1, 10000); }
            Compare(false);
            if (i%3==0)
            {
                var saved = x;
                x = [new(Math.Max(3,b-12), b+12), x[1], new(Math.Max(2,c-6),c+6), new(Math.Max(1,d-2),d+2)];
                Compare(false,true);
                x = saved;
            }
            x[0] = new(b, b);
            if (RankCut.SingleTail(x, tail, rp, rq)) Compare(true);

            void Compare(bool invert, bool indexed=false)
            {
                // Direct integer oracle: no division of a band endpoint,
                // modular inverse, prime tests or shared Pair implementation.
                var want = new HashSet<(long, long, long, long)>();
                for (long z = x[0].L; z <= x[0].H; z++)
                    for (long u = x[1].L; u <= x[1].H && u < z; u++)
                        for (long v = x[2].L; v <= x[2].H && v < z; v++)
                        {
                            long r = u * v / z, s = u * v % z;
                            if (u == v || r == s || s >= v || !x[3].Has(r) || !tail.Has(s) ||
                                !product.Has(u * v) || !reverse.Has(s * z + r)) continue;
                            if (invert && Z.GreatestCommonDivisor(v, z) != 1) continue;
                            bool Fits(long digit, long rank, Range64 p, Range64 q) =>
                                rank * Unit >= digit * p.L + Math.Min(0, p.L - q.H) &&
                                rank * Unit <= digit * p.H + Math.Max(0, p.H - q.L);
                            if (!Fits(v, s, rq, rp) || !invert && !Fits(u, r, rp, rq)) continue;
                            want.Add((z, u, v, u * v));
                        }
                var got = new List<(long, long, long, long)>();
                void Emit(long z, long u, long v, long w) => got.Add((z, u, v, w));
                if (indexed)
                {
                    if (!RankCut.Sparse(x,tail,rp,rq,product.L,product.H,reverse.L,reverse.H,Emit)) return;
                    sparse += got.Count;
                }
                else if (invert) RankCut.Invert(x, tail, rp, rq, product.L, product.H, reverse.L, reverse.H, Emit);
                else RankCut.Visit(x, tail, rp, rq, product.L, product.H, reverse.L, reverse.H, Emit);
                if (got.Count != want.Count || !want.SetEquals(got)) throw new Exception("rank cut oracle");
                if (indexed) return;
                if (invert) inverse += got.Count;
                else if (a < c) left += got.Count;
                else right += got.Count;
            }
        }
        if (Math.Min(left, Math.Min(right, inverse)) < 300) throw new Exception("rank cut witnesses");
        Console.WriteLine($"Rank cuts: {left + right} strip points, {inverse} modular points");
        if (sparse < 100) throw new Exception("sparse witnesses");
        Console.WriteLine($"Sparse cuts: {sparse} points");
        LocalWitnesses();
        TableWitnesses();
        CompareDomains();
        CompareTransfers();

        foreach (var line in File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1))
        {
            var f = line.Split(',').Skip(1).Select(long.Parse).ToArray();
            long b = f[0], a = f[1], c = f[2], d = f[3], e = f[4];
            Range64[] x = [new(b - 2, b + 2), new(a - 1, a + 1), new(c - 2, c + 2), new(d, d)];
            var rp = Density(f[5], f[5]);
            var rq = Density(f[6], f[6]);
            var tail = new Range64(e, e);
            int seen = 0;
            void Check(long z, long u, long v, long w)
            {
                if ((z, u, v, w) == (b, a, c, f[7])) seen++;
            }
            RankCut.Visit(x, tail, rp, rq, 1, Max, 1, Max, Check);
            x[0] = new(b, b);
            RankCut.Invert(x, tail, rp, rq, 1, Max, 1, Max, Check);
            if (seen != 2) throw new Exception("missing legacy cut " + b);
        }

        int exact = 0;
        for (int b = 4; b <= 60; b++)
            for (int a = 1; a < b; a++)
                for (int x = 1; x < b; x++)
                {
                    int p0 = (a * b + x) * b;
                    var range = Search.PrefixRange(p0, a * x, new(1, b - 1), default, b, Max);
                    for (int c = 1; c < b; c++)
                        if (a * x * c >= b && a * x * c == Pi.Value[p0 + c])
                        {
                            if (!range.Has(c)) throw new Exception("lost exact prefix");
                            exact++;
                        }
                }
        if (exact < 100) throw new Exception("prefix witnesses");
        for (int i = 0; i < 5000; i++)
        {
            long b = rng.Next(4000, 1000000), a = rng.NextInt64(1, b), x = rng.NextInt64(1, b);
            long p0 = (a * b + x) * b, c = rng.NextInt64(1, b);
            var rho = DensityOf(a * x * c, p0 + c);
            if (!Search.PrefixRange(p0, a * x, new(1, b - 1), rho, 1, Max).Has(c))
                throw new Exception("lost wide prefix");
        }
    }

    static void CompareTransfers()
    {
        var rng=new Random(9337);
        int kept=0;
        for (int i=0; i<20000; i++)
        {
            long b=rng.NextInt64(10,6_480_000_000);
            long a=rng.NextInt64(2,Math.Min(1_000_000_000,b));
            long c=rng.NextInt64(2,Math.Min(1_000_000_000,b));
            long d=Math.Max(1,a*c/b);
            Range64 Around(long v)=>new(Math.Max(1,v-rng.Next(1000)),v+rng.Next(1000));
            Range64[] x=[Around(b),Around(a),Around(c),Around(d)];
            var y=x.ToArray();
            var n=Around(a*c);
            var e=Around(i%2==0 ? a*c%b : rng.NextInt64(b));
            bool original=Polytope.Contract(x,n.L,n.H,e.L,e.H);
            if (Polytope.Fixed(y,n.L,n.H,e.L,e.H)!=original || !x.SequenceEqual(y))
                throw new Exception("polytope comparison");
            if (original) kept++;
        }
        Console.WriteLine($"Polytope: 20000 comparisons, {kept} retained");
    }

    static void CompareDomains()
    {
        int cases = 0;
        var lengths = new HashSet<int>();
        foreach (var root in Search.Plan(Max).Where(r=>r.K>=2))
        {
            var bases = root.Axes[0];
            foreach (long b in new[]{bases.L,bases.Mid,bases.H}.Distinct())
            {
                var axes = root.Axes.ToArray();
                axes[0] = new(b,b);
                Compare(root with {Axes=axes});
            }
            if (root.K==2) Compare(root);
        }
        void Compare(Box box)
        {
            // Disable both table solvers so the only difference is the
            // domain arithmetic. Compare the entire resulting subdivision.
            var input = new List<Box>{box};
            for (int step=0; step<8 && input.Count>0; step++)
            {
                var source = input[^1];
                input.RemoveAt(input.Count-1);
                var expected = new List<Box>();
                var actual = new List<Box>();
                var oldHits = new List<Candidate>();
                var newHits = new List<Candidate>();
                var reference = new Search(oldHits.Add,localBands:false,tables:false,transfers:false);
                var narrow = new Search(newHits.Add,localBands:false,tables:true);
                var baseline = source with {Axes=source.Axes.ToArray()};
                reference.Step(baseline,expected);
                narrow.Step(source,actual);
                if (!baseline.Axes.SequenceEqual(source.Axes) || !reference.Stats.SequenceEqual(narrow.Stats) ||
                    !oldHits.SequenceEqual(newHits) || expected.Count!=actual.Count ||
                    expected.Where((v,i)=>!v.Axes.SequenceEqual(actual[i].Axes)).Any())
                    throw new Exception("changed domain at k="+source.K+" "+System.Text.Json.JsonSerializer.Serialize(
                        new{baseline,source,reference.Stats,current=narrow.Stats,expected,actual}));
                input.AddRange(actual);
                cases++;
                lengths.Add(source.K);
            }
        }
        Console.WriteLine($"Checked arithmetic: {cases} subdivisions, k={lengths.Min()}..{lengths.Max()}");
    }

    static void TableWitnesses()
    {
        int points=0, exact=0;
        for (int b=70; b<=140; b+=5)
        {
            long l=b*b, h=l*b-1;
            Range64[] axes = [new(b,b),new(32,63),new(2,42),new(2,42)];
            var actual = new List<long>();
            if (!ProductTable.TryVisit(new(17,h,axes,3),l,h,1,h,default,
                digits=>actual.Add(digits.Aggregate(0L,(v,z)=>v*b+z))))
                throw new Exception("table gate");
            var expected = new HashSet<long>();
            for (int a=32; a<=63; a++)
            for (int x=2; x<=42; x++)
            for (int c=2; c<=42; c++)
            {
                int n=a*x*c, p=(a*b+x)*b+c;
                if (n<l || n>h || n<Pi.Value[(a*b+2)*b+2] || n>Pi.Value[(a*b+42)*b+42]) continue;
                expected.Add(p);
                if (n==Pi.Value[p]) exact++;
            }
            if (actual.Count!=expected.Count || !expected.SetEquals(actual)) throw new Exception("factor pairs");
            points+=actual.Count;
        }
        if (points<100 || exact==0) throw new Exception("table witnesses");
        Console.WriteLine($"Product tables: {points} ordered points, {exact} exact ranks");
        var rng = new Random(217339);
        for (int i=0; i<2000; i++)
        {
            long p=rng.NextInt64(Limit+1,Max-1000000000), upper=p+rng.NextInt64(1000000000);
            long lo=Bounds.Rank(p).Low, hi=Bounds.Rank(upper).High;
            var band=Bounds.CachedBand(p,upper,new(1,Max));
            if (band.L>lo || band.H<hi) throw new Exception("affine prefix band");
        }
    }

    static void LocalWitnesses()
    {
        int exact = 0, synthetic = 0;
        foreach (var line in File.ReadLines("data/exact-product.csv").Skip(1))
        {
            long[] f = line.Split(',').Select(long.Parse).ToArray();
            if (f[1]<3 || f[4]<f[0]) continue;
            Check(f[0],Digits(f[2],f[0]).Reverse().ToArray(),true);
            exact++;
        }
        var rng = new Random(139851);
        for (int i=0; i<1000; i++)
        {
            int k = rng.Next(3,7);
            long b = rng.NextInt64(500,Root(Max,k));
            long[] digits = Enumerable.Range(0,k).Select(_=>rng.NextInt64(b/4,b)).ToArray();
            Check(b,digits,false);
            synthetic++;
        }
        if (exact<10) throw new Exception("missing local archive");
        Console.WriteLine($"Local pairs: {exact} archived products, {synthetic} synthetic blocks");

        static void Check(long b, long[] digits, bool archive)
        {
            int k = digits.Length;
            long p = digits.Aggregate(0L,(v,d)=>v*b+d);
            long n = digits.Aggregate(1L,(v,d)=>v*d);
            long m = (long)Reverse(n,b);
            Range64[] axes = [new(b,b),..digits.Select((d,i)=>i<k-3
                ? new Range64(d,d) : new Range64(Math.Max(d-1,1),Math.Min(d+1,b-1)))];
            long volume = axes.Skip(1).SkipLast(1).Aggregate(1L,(v,r)=>v*(r.Width+1));
            var actual = new List<long>();
            if (!Search.LocalPairs(new(2,Max,axes,k),n,n,m,m,DensityOf(n,p),volume,
                v=>actual.Add(v.Aggregate(0L,(u,d)=>u*b+d)))) throw new Exception("local gate");
            if (!actual.Contains(p) || actual.Count!=actual.Distinct().Count()) throw new Exception("lost product "+p);
            if (archive) return;
            var expected = new List<long>();
            void Brute(int i, long value, long product)
            {
                if (i>k)
                {
                    if (product==n) expected.Add(value);
                    return;
                }
                for (long d=axes[i].L; d<=axes[i].H; d++) Brute(i+1,value*b+d,product*d);
            }
            Brute(1,0,1);
            // Use an enclosure covering all p in this second comparison.
            actual.Clear();
            if (!Search.LocalPairs(new(2,Max,axes,k),n,n,m,m,new(0,Unit),volume,
                    v=>actual.Add(v.Aggregate(0L,(u,d)=>u*b+d))) || !expected.SequenceEqual(actual))
                throw new Exception("local brute force");
        }
    }
}
