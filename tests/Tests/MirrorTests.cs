public static class MirrorTests
{
    public static void Profile(int repeats, bool crossings=false)
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        var buffer = new TileSieve();
        PrimeTile Build(long start,long rank)
        {
            var tile = new PrimeTile(start,start+1_000_000_000,rank);
            while (!tile.Ready) tile.Extend(buffer,5);
            return tile;
        }
        Console.WriteLine("lowP,from,round,fast,ms,hits");
        var large = Build(25_000_000_000,1091987405);
        if (large.Last!=1133717820L) throw new Exception("rank boundary");
        var small = Build(5_000_000_000,234954223);
        var known = new Candidate[] {
            new(318965,5989922891,25248012319,279097831,1102343915),
            new(190866,5081179507,25904551007,238588419,1129737104)
        };
        long first = crossings ? 33001 : 2;
        foreach (long end in crossings ? new long[]{161246,1_000_000} : new long[]{128,1024,4096,33000,161246,1_000_000,10_000_000,large.Last/2})
        {
            var reference = known.Where(c=>c.B>=first && c.B<=end).OrderBy(c=>c.B).ToList();
            for (int round=0; round<=repeats; round++)
            foreach (bool fast in new[]{round%2==1,round%2==0})
            {
                var hits = new List<Candidate>[5];
                var timer = System.Diagnostics.Stopwatch.StartNew();
                Parallel.For(0,5,i=>
                {
                    var lane = new SweepLane(first+i,1);
                    var found = hits[i] = [];
                    while (lane.Base<=end)
                        lane = MirrorSweep.ScanWithJumps(large,small,lane,5,found,rows:fast || crossings,crossings:fast && crossings);
                });
                timer.Stop();
                var sorted = hits.SelectMany(x=>x).OrderBy(c=>c.B).ThenBy(c=>c.M).ToList();
                if (!reference.SequenceEqual(sorted)) throw new Exception("changed pass");
                Console.WriteLine($"{small.High-1_000_000_000},{first},{round},{fast},{timer.Elapsed.TotalMilliseconds:F3},{sorted.Count}");
            }
            first = end+1;
        }
    }

    static void SameTable(PrimeTile expected, PrimeTile actual)
    {
        if (expected.First != actual.First || expected.Last != actual.Last)
            throw new Exception("sieve size");
        for (long r=expected.First; r<=expected.Last; r++)
            if (expected.At(r)!=actual.At(r)) throw new Exception("sieve order at "+r);
    }

    static void CheckSieve()
    {
        var buffer = new TileSieve();
        var random = new Random(19832);
        foreach (long low in new long[]{0,1,2,12,13,16,17,28,287,289,1_000_000_001,99_990_000_000,999_990_000_000})
        foreach (int length in new[]{1,2,31,64,127,TileSieve.Length+1, 6*TileSieve.Length+103})
        {
            long high = low+length;
            var actual = new PrimeTile(low,high,4000000000);
            while (!actual.Ready) actual.Extend(buffer,random.Next(1,7));
            SameTable(Tile(low,high,4000000000),actual);
        }
    }

    public static void BenchmarkSieve(int repeats)
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        var sieve = new TileSieve();
        var plain = new bool[1 << 18];
        Console.WriteLine("low,length,round,workers,ms,primes");
        foreach (long low in new[]{1_000_000_000L,23_000_000_000L})
        {
            const int length = 100_000_000;
            for (int i=0; i<=repeats; i++)
            {
                PrimeTile? reference = null;
                foreach (int workers in i%2==0 ? new[]{0,1,5} : new[]{5,1,0})
                {
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    var tile = new PrimeTile(low, low+length, 0);
                    while (!tile.Ready)
                        if (workers==0) tile.Extend(plain);
                        else tile.Extend(sieve, workers);
                    watch.Stop();
                    if (reference!=null) SameTable(reference,tile);
                    reference ??= tile;
                    Console.WriteLine($"{low},{length},{i},{workers},{watch.Elapsed.TotalMilliseconds:F3},{tile.Last}");
                }
            }
        }
    }

    public static void BenchmarkPass(int repeats)
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        const int workers = 5;
        var buffer = new TileSieve();
        long before = Tile(9_000_000_000,9_200_000_000,411_523_195).Last;
        var witness = new Candidate(110171,1030843991,9267043021,52335066,423167286);
        Console.WriteLine("round,parallelSieve,ms,hits");
        for (int i=0; i<=repeats; i++)
        foreach (bool fast in new[]{i%2==1,i%2==0})
        {
            PrimeTile Build(long start,long rank)
            {
                if (!fast) return Tile(start,start+100_000_000,rank);
                var tile = new PrimeTile(start,start+100_000_000,rank);
                while (!tile.Ready) tile.Extend(buffer,workers);
                return tile;
            }
            var timer = System.Diagnostics.Stopwatch.StartNew();
            var small = Build(1_000_000_000,50_847_534);
            var large = Build(9_200_000_000,before);
            var lists = new List<Candidate>[workers];
            Parallel.For(0,workers,k=>
            {
                var lane = new SweepLane(k+2,1);
                var found = lists[k] = [];
                while (lane.Base<=large.Last/2)
                    lane = MirrorSweep.ScanWithJumps(large,small,lane,workers,found);
            });
            timer.Stop();
            var hits = lists.SelectMany(x=>x).ToList();
            if (hits.Count!=1 || hits[0]!=witness) throw new Exception("tile pass mismatch");
            Console.WriteLine($"{i},{fast},{timer.Elapsed.TotalMilliseconds:F3},{hits.Count}");
        }
    }

    public static void BenchmarkWindows(int repeats)
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        var known = File.ReadLines("data/mirrors.csv").Skip(1).Select(line =>
        {
            long[] x = line.Split(',').Select(long.Parse).ToArray();
            return new Candidate(x[0],x[1],x[2],x[3],x[4]);
        }).ToArray();
        Console.WriteLine("sample,bases,round,windows,ms,hits");
        void Compare(string name, PrimeTile large, PrimeTile small, int first, int last, int step)
        {
            var expected = known.Where(c => c.B>=first && c.B<=last && c.N>=small.First &&
                c.N<=small.Last && c.M>=large.First && c.M<=large.Last).ToHashSet();
            long[] bases = Enumerable.Range(0,(last-first)/step+1).Select(i => (long)first+i*step)
                .Concat(expected.Select(c=>c.B)).Distinct().Order().ToArray();
            List<Candidate>? reference = null;
            for (int i=0; i<=repeats; i++)
            foreach (bool windows in new[] {i%2==1,i%2==0})
            {
                var hits = new List<Candidate>();
                var watch = System.Diagnostics.Stopwatch.StartNew();
                foreach (long b in bases)
                {
                    var lane = new SweepLane(b,1);
                    do
                    {
                        lane = MirrorSweep.ScanTile(large,small,lane,1,hits,windows:windows);
                    } while (lane.Base==b);
                }
                watch.Stop();
                var sorted = hits.OrderBy(c=>c.B).ThenBy(c=>c.M).ToList();
                reference ??= sorted;
                if (!expected.SetEquals(hits) || !reference.SequenceEqual(sorted) ||
                    hits.Count!=expected.Count) throw new Exception("window mismatch: "+name);
                Console.WriteLine($"{name},{bases.Length},{i},{windows},{watch.Elapsed.TotalMilliseconds:F3},{hits.Count}");
            }
        }
        var p = Tile(1_000_000_000,1_100_000_000,50_847_534);
        var shortQ = Tile(9_000_000_000,9_030_000_000,411_523_195);
        Compare("suffix",shortQ,p,2,128,3);
        Compare("middle",shortQ,p,129,20500,13);
        var q = Tile(9_000_000_000,9_300_000_000,411_523_195);
        Compare("mixed",q,p,20501,96436,67);
        Compare("two",q,p,96437,1000000,73);
        Compare("wide",q,p,1000001,50000000,97);
        var same = Tile(1_000_000_000,1_300_000_000,50_847_534);
        Compare("same",same,same,10000,300000,173);
        var fullP = Tile(1_000_000_000,2_000_000_000,50_847_534);
        var fullQ = Tile(9_000_000_000,10_000_000_000,411_523_195);
        Compare("billion",fullQ,fullP,1500,5_000_000,307);
    }

    static PrimeTile Tile(long low, long high, long before)
    {
        var tile = new PrimeTile(low, high, before);
        var buffer = new bool[Math.Min(1 << 18,high-low)];
        while (!tile.Ready) tile.Extend(buffer);
        return tile;
    }

    static void CheckRankBlocks()
    {
        // Check local indexing after a non-aligned rank offset, including a
        // short final block and values on both sides of each half-open cut.
        var tile = Tile(1_000_000, 1_100_007, 78498);
        for (long n = tile.First; n <= tile.Last; n++)
        {
            long last = Math.Min(tile.Last,n+170);
            var window = tile.Window(n,last);
            if (window.Low > tile.At(n) || window.High < tile.At(last))
                throw new Exception("prime window boundary");
            long first = n - (n-tile.First)%1024;
            var (low, high) = tile.RankBlock(n);
            if (low != tile.At(first) ||
                high != (first+1024 <= tile.Last ? tile.At(first+1024)-1 : tile.At(tile.Last)) ||
                !tile.InRankBlock(n,tile.At(n)) || tile.InRankBlock(n,low-1) ||
                tile.InRankBlock(n,high+1)) throw new Exception("rank block boundary");
        }

        // Exact hit in a shifted p tile. Resume an old cursor in the middle
        // of a two-digit prefix and compare a fragmented pass to the old code.
        var small = Tile(1_000_000, 3_000_000, 78498);
        var large = Tile(48_000_000, 50_000_000, 2_888_144);
        Candidate hit = new(9319,2828951,49335089,205336,2963464);
        var reference = new List<Candidate>();
        var actual = new List<Candidate>();
        var lane = new SweepLane(hit.B,hit.M-7);
        MirrorSweep.ScanTile(large,small,lane,6,reference,rankBlocks:false);
        int resumes = 0;
        while (lane.Base==hit.B)
        {
            var next = MirrorSweep.ScanTile(large,small,lane,6,actual,3);
            if (next.Base==hit.B && next.Rank<=lane.Rank) throw new Exception("rank block cursor");
            lane=next;
            resumes++;
        }
        if (resumes<2 || !reference.Contains(hit) || !reference.SequenceEqual(actual))
            throw new Exception("rank block resume");
    }

    static void CheckSuffixes()
    {
        var rng = new Random(13635);
        long points = 0, zeros = 0;
        for (int i=0; i<5000; i++)
        {
            int b = rng.Next(2,80), s = b;
            while (s<=4096/b && rng.Next(4)!=0) s*=b;
            long h = rng.NextInt64(1,4_118_054_813L/s);
            long start = h*s, m = start+rng.Next(s), end = rng.NextInt64(m,start+s);
            long lo = rng.NextInt64(1,end+1), hi = rng.NextInt64(lo,end+1);
            if (i%3==0) { lo=1; hi=end; }
            long w = b, v = 0;
            while (w<=h) w*=b;
            for (long x=h; x>0; x/=b) v=v*b+x%b;
            var map = MirrorSweep.SuffixMap(b,s);
            var (first,last) = MirrorSweep.SuffixRange(lo,hi,end,v,w);
            var expected = new HashSet<(long,long)>();
            // Independent enumeration in increasing m, including trailing zeros.
            for (long r=m; r<=end; r++)
            {
                long n = 0;
                for (long x=r; x>0; x/=b) n=n*b+x%b;
                if (n>=lo && n<=hi && n<r) expected.Add((r,n));
            }
            for (long u=first; u<=last; u++)
            {
                long r=start+map[u], n=u*w+v;
                if (r<m || r>end || n>=r) continue;
                if (!expected.Remove((r,n))) throw new Exception("unexpected suffix pair");
                points++;
                if (r%b==0) zeros++;
            }
            if (expected.Count!=0) throw new Exception("missing suffix pair");
        }
        if (points<10000 || zeros<1000) throw new Exception("insufficient suffix witnesses");
        Console.WriteLine($"Mirror suffixes: {points} pairs, {zeros} with trailing zeros");
    }

    static void CheckCatalogue()
    {
        // Anchor a short prime table at each archived rank. Include primes
        // on both sides so that an old cursor may start inside a group.
        static PrimeTile Around(long p, long rank)
        {
            long low = Math.Max(0,p-130), before = rank;
            for (long x=low+1; x<=p; x++) if (Numbers.Prime(x)) before--;
            return Tile(low,p+130,before);
        }
        int replayed = 0;
        var archive = File.ReadLines("data/mirrors.csv").Skip(1);
        var recent = File.ReadLines("experiments/UniquenessSynthesis/mirrors-snapshot.csv").Skip(1);
        foreach (var line in archive.Union(recent))
        {
            var f = line.Split(',').Select(long.Parse).ToArray();
            var hit = new Candidate(f[0],f[1],f[2],f[3],f[4]);
            var small = Around(hit.P,hit.N);
            var large = Around(hit.Q,hit.M);
            List<Candidate> hits = [];
            var lane = new SweepLane(hit.B,Math.Max(large.First,hit.M-7));
            while (lane.Base==hit.B)
            {
                var next = MirrorSweep.ScanTile(large,small,lane,5,hits,1);
                if (next.Base==lane.Base && next.Rank<=lane.Rank) throw new Exception("window stalled");
                lane = next;
            }
            if (lane!=new SweepLane(hit.B+5,1) || hits.Count(x=>x==hit)!=1)
                throw new Exception("mirror window replay " + hit);
            replayed++;
        }
        Console.WriteLine($"Replayed {replayed} mirror records including the separate product control");
    }

    static void CheckLastBase()
    {
        foreach (var large in new[] {Tile(0, 1_000_000, 0), Tile(1_000_000, 1_100_000, 78498)})
        foreach (var small in new[] {Tile(0, 10_000, 0), Tile(10_000, 20_000, 1229), large})
        {
            bool skipped = false;
            List<Candidate> hits = [];
            for (long b = 2; b <= large.Last / 2;)
            {
                long next = MirrorSweep.BaseFloor(large, small, b);
                if (next == b)
                {
                    b++;
                    continue;
                }
                skipped = true;
                if (next < b) throw new Exception("base cursor");
                for (; b < next && b <= large.Last/2; b++)
                {
                    // Independently enumerate feasible ranks, including m ending
                    // in zero. No assumptions about the primality of a reversal.
                    for (long e = 2; e*b <= large.Last; e++)
                    for (long d = Math.Max(0, large.First-e*b); d < e && e*b+d <= large.Last; d++)
                    {
                        long n = d*b+e;
                        if (n >= small.First && n <= small.Last && small.At(n) > b)
                            throw new Exception("admissible rank skipped");
                    }
                    SweepLane lane = new(b, 1);
                    while (lane.Base == b)
                        lane = MirrorSweep.ScanTile(large, small, lane, 1, hits, rankBlocks:false);
                }
            }
            if ((!skipped && small != large) || hits.Count != 0) throw new Exception("last base exclusion");
        }
    }

    static void CheckCrossings()
    {
        int real=0, forced=0;
        void Check(Candidate hit)
        {
            PrimeTile Around(long p,long rank)
            {
                long low=p-250;
                return Tile(low,p+250,rank-Tile(low,p,0).Last);
            }
            var large=Around(hit.Q,hit.M);
            var small=Around(hit.P,hit.N);
            var expected=new List<Candidate>();
            var actual=new List<Candidate>();
            foreach (bool fast in new[]{false,true})
            {
                var lane=new SweepLane(hit.B,large.First);
                while (lane.Base==hit.B)
                {
                    var next=MirrorSweep.ScanTile(large,small,lane,5,fast ? actual : expected,1,crossings:fast);
                    if (next.Base==hit.B && next.Rank<=lane.Rank) throw new Exception("crossing cursor");
                    lane=next;
                }
            }
            if (!actual.SequenceEqual(expected) || actual.Count(c=>c==hit)!=1)
                throw new Exception("crossing mismatch "+hit);
        }
        foreach (var line in File.ReadLines("data/mirrors.csv").Skip(1))
        {
            var a=line.Split(',').Select(long.Parse).ToArray();
            long b=a[0];
            if (b<128 || a[4]>=b*b || a[2]<b*b || a[2]/b/b>=b) continue;
            Check(new(b,a[1],a[2],a[3],a[4]));
            real++;
        }
        // Force rank reversals on real three-digit prime pairs in the
        // measured range. Only the ranks here are synthetic.
        for (long b=33001; b<=161246; b+=2000)
        {
            for (long v=1; v<5000; v+=2)
            {
                long p=2*b*b+v*b+4, q=4*b*b+v*b+2;
                if (q>MirrorSweep.LimitQ || !Numbers.Prime(p) || !Numbers.Prime(q)) continue;
                long d=forced%2==0 ? 0 : 120, e=10001;
                Check(new(b,p,q,d*b+e,e*b+d));
                forced++;
                break;
            }
        }
        if (real<3 || forced<40) throw new Exception("crossing examples");
        Console.WriteLine($"Crossings: {real} archive pairs, {forced} forced ranks");
    }

    static void CheckResidual()
    {
        // Sieve real values, assign synthetic absolute ranks to force the
        // coincidence of prime and rank reversals at a large, known base.
        const long b = 2_000_003, d = 127, e = 560;
        long n = d*b+e, m = e*b+d;
        PrimeTile AtRank(long p, long rank)
        {
            long first = p-250_000;
            long before = rank-Tile(first,p,0).Last;
            return Tile(first,p+250_000,before);
        }
        for (long a=2400; a<2500; a++)
        for (long c=12000; c<12100; c++)
        {
            long p = a*b+c, q = c*b+a;
            if (!Numbers.Prime(p) || !Numbers.Prime(q)) continue;
            var small = AtRank(p,n);
            var large = AtRank(q,m);
            int jumps = 0;
            for (long start=b-5000; start<=b; start++)
            {
                long next = large.ResidualFloor(start,small,large.Last/2+1);
                next = small.ResidualFloor(next,large,large.Last/2+1);
                if (next>b) throw new Exception("residual skipped witness");
                if (next>start) jumps++;
            }
            List<Candidate> hits = [];
            var lane = new SweepLane(b-100,1);
            while (lane.Base<=b) lane = MirrorSweep.ScanWithJumps(large,small,lane,1,hits);
            if (jumps==0 || !hits.Contains(new(b,p,q,n,m))) throw new Exception("residual witness");
            return;
        }
        throw new Exception("no prime reversal");
    }

    static void CheckLongRows()
    {
        // Real prime values with synthetic ranks, including zeros and
        // a partly processed row. Test three to five digits of m.
        int seen=0, zeros=0;
        foreach (long b in new long[]{67,89,101,211,541,1091,2357,3929})
        {
            long p=0, q=0;
            for (long value=b*b+1; value<b*b+100000; value++)
            {
                if (value%b==0 || !Numbers.Prime(value)) continue;
                long reversed=(long)Numbers.Reverse(value,b);
                if (reversed>value && Numbers.Prime(reversed)) { p=value; q=reversed; break; }
            }
            if (p==0) throw new Exception("synthetic prime pair");
            for (long place=b*b; place<=4_118_054_813/4; place*=b)
            foreach (int tail in new[]{0,1,2})
            {
                long m=3*place+b*(b-2)+tail, n=(long)Numbers.Reverse(m,b);
                var large = Tile(q-1,q,m-1);
                var small = Tile(p-1,p,n-1);
                var hit = new Candidate(b,p,q,n,m);
                if (!MirrorSweep.Qualifies(hit)) continue;
                List<Candidate> hits = [];
                MirrorSweep.ScanTile(large,small,new(b,m),1,hits,1);
                if (!hits.SequenceEqual(new[]{hit})) throw new Exception("long row "+hit);
                seen++;
                if (tail==0) zeros++;
            }
        }
        if (seen<20 || zeros<8) throw new Exception("long row witnesses");
        Console.WriteLine($"Long rows: {seen} forced pairs, {zeros} with trailing zeros");
    }

    static void CheckBands()
    {
        // Compare visited results with independent rank enumeration. Force
        // checkpoint boundaries both inside windows and after jumps.
        var tile = Tile(0, 1_000_000, 0);
        var expected = new HashSet<Candidate>();
        var actual = new List<Candidate>();
        int resumes = 0;
        for (long b = 2; b <= 1500; b++)
        {
            for (long m = 2*b; m <= tile.Last; m++)
            {
                long n = 0;
                for (long x = m; x > 0; x /= b) n = n*b+x%b;
                if (n >= m) continue;
                Candidate hit = new(b, tile.At(n), tile.At(m), n, m);
                if (MirrorSweep.Qualifies(hit)) expected.Add(hit);
            }
            SweepLane lane = new(b, 1);
            while (lane.Base == b)
            {
                var next = MirrorSweep.ScanTile(tile, tile, lane, 6, actual, 31);
                if (next.Base == b)
                {
                    if (next.Rank <= lane.Rank) throw new Exception("stalled window");
                    resumes++;
                }
                else if (next != new SweepLane(b+6,1)) throw new Exception("window stride");
                lane = next;
            }
        }
        if (resumes == 0 || expected.Count == 0 || expected.Count != actual.Count ||
            !expected.SetEquals(actual)) throw new Exception("window enumeration");

        // The larger rank ends in zero in base 635. A tile may start at the match.
        var small = Tile(1811758, 2011758, 135895);
        var large = Tile(42134158, 42234158, 2555239);
        actual.Clear();
        MirrorSweep.ScanTile(large, small, new(635, 2555240), 1, actual);
        if (!actual.Contains(new(635,1811759,42134159,135896,2555240)))
            throw new Exception("window trailing zero");
    }

    static IEnumerable<Candidate> Oracle(int max)
    {
        var ranks = new int[max + 1];
        for (int p = 2; p <= max; p++)
            ranks[p] = ranks[p - 1] + (Numbers.Prime(p) ? 1 : 0);
        for (int p = 2; p <= max; p++)
        {
            if (ranks[p] == ranks[p - 1]) continue;
            for (int b = 2; b < p; b++)
            {
                int q = 0;
                for (int x = p; x > 0; x /= b) q = q * b + x % b;
                if (q <= p || q > max || ranks[q] == ranks[q - 1]) continue;
                int n = ranks[p], m = ranks[q];
                if (m == p) continue;
                int rev = 0;
                for (int x = m; x > 0; x /= b) rev = rev * b + x % b;
                if (rev == n) yield return new(b, p, q, n, m);
            }
        }
    }

    static void CheckTrillion()
    {
        const long old=100_000_000_000, limit=1_000_000_000_000;
        var saved=new SweepCursor(old,old,DoneRank:4_118_054_813,Width:1_000_000_000);
        var resumed=new MirrorSweep(Numbers.Max,saved,true);
        if (resumed.Finished || resumed.Cursor != (saved with { Target=limit }) ||
            !new MirrorSweep(old,saved,true).Finished ||
            new MirrorSweep(old+1234,saved,true).Cursor.Target!=old+1234)
            throw new Exception("100 billion checkpoint");
        var partial=saved with { Done=old-1_000_000_000, Base=27, Rank=10 };
        if (new MirrorSweep(Numbers.Max,partial,true).Cursor!=partial)
            throw new Exception("changed partial checkpoint");

        // Actual reversed primes, synthetic reversed ranks above UInt32.
        // b² exceeds even UInt64. Both the jumping and plain scans must find it.
        const long b=8_000_000_009, p=264_000_000_419, q=976_000_001_131;
        const long n=b+4, m=4*b+1;
        var large=Tile(q-1,q,m-1);
        var small=Tile(p-1,p,n-1);
        var hit=new Candidate(b,p,q,n,m);
        foreach (int mode in new[]{0,1,2})
        {
            List<Candidate> found=[];
            var lane=new SweepLane(b,1);
            var next=mode==0 ? MirrorSweep.ScanWithJumps(large,small,lane,5,found)
                : MirrorSweep.ScanTile(large,small,lane,5,found,windows:false,rankBlocks:mode==1);
            if (next.Base!=b+5 || !found.SequenceEqual(new[]{hit}))
                throw new Exception("wide base scan "+mode);
        }
    }

    static void CheckGeneral()
    {
        var known = new Candidate(10,37,73,12,21);
        // The small-to-large case uses artificial ranks. Test routing,
        // then check that the verifier rejects them as actual prime ranks.
        var forward = new Candidate(7,19,37,10,22);
        var shortened = new Candidate(7,19,37,10,154);
        if (!MirrorSweep.Qualifies(known) || !MirrorSweep.Qualifies(forward) ||
            !MirrorSweep.Qualifies(shortened) ||
            MirrorSweep.ProductMatch(known)!=new Candidate(10,73,37,21,12) ||
            MirrorSweep.ProductMatch(forward)!=forward ||
            new Verifier(default).Verify(forward).State!="rejected" ||
            MirrorSweep.ProductMatch(shortened)!=null)
            throw new Exception("orientation or trailing zero");
        var dir = Directory.CreateTempSubdirectory().FullName;
        using var ledger = new Ledger(Path.Combine(dir,"general.db"));
        ledger.Plan(1000);
        ledger.RunMirrors(12,default);
        ledger.RunMirrors(12,default);
        ledger.Export(dir);
        if (!ledger.Status().Contains("control=1") || !ledger.Status().Contains("boxes=0") ||
            !File.Exists(Path.Combine(dir,"found-10-73.txt")) ||
            File.ReadAllLines(Path.Combine(dir,"solutions.csv")).Length!=2 ||
            File.ReadAllLines(Path.Combine(dir,"mirrors.csv")).Any(s=>s.StartsWith("10,37,73,")) ||
            !File.ReadAllLines(Path.Combine(dir,"mirrors.csv")).Any(s=>s.StartsWith("2,67,97,")))
            throw new Exception("general sweep persistence");
    }

    public static void Run()
    {
        CheckGeneral();
        CheckTrillion();
        CheckCrossings();
        CheckLongRows();
        CheckResidual();
        CheckSieve();
        CheckSuffixes();
        CheckCatalogue();
        CheckRankBlocks();
        CheckLastBase();
        CheckBands();
        const int max = 10000;
        var expected = Oracle(max).ToHashSet();
        var sweep = new MirrorSweep(max, new(0, 1000));
        List<Candidate> hits = [];
        for (int i = 0; !sweep.Finished; i++)
        {
            hits.AddRange(sweep.Advance(TimeSpan.Zero, default));
            if (i % 19 == 3) sweep = new(max, sweep.Cursor);
        }
        if (hits.Count != expected.Count || !expected.SetEquals(hits) ||
            !hits.Contains(new(2, 67, 97, 19, 25)) || !hits.Contains(new(10,37,73,12,21)))
            throw new Exception("independent mirrors");
        var tiled = new MirrorSweep(max, new(0, 1000, Width: 1500));
        var chunked = new List<Candidate>();
        bool resumed = false;
        while (!tiled.Finished)
        {
            chunked.AddRange(tiled.Advance(TimeSpan.Zero, default));
            if (!resumed && tiled.Cursor.Low > 0 && tiled.Cursor.Base > 4)
            {
                tiled = new(max, tiled.Cursor);
                resumed = true;
            }
        }
        if (!resumed || chunked.Count != expected.Count || !expected.SetEquals(chunked))
            throw new Exception("tiled mirrors");

        foreach (long width in new long[] { 0, 1500 })
        foreach (int workers in new[]{2,12})
        {
            var parallel = new MirrorSweep(max, new(0, 1000, Width: width));
            List<Candidate> all = [];
            bool changed = false, resized = false;
            while (!parallel.Finished)
            {
                // Before restart, yield after a single step so even a fast run exposes the lanes.
                all.AddRange(parallel.Advance(TimeSpan.Zero, default, changed ? workers : 5));
                if (parallel.Cursor.Lanes?.Length==workers) resized=true;
                if (!changed && parallel.Cursor.Lanes != null)
                {
                    if (parallel.Cursor.Lanes.Length!=5) throw new Exception("mirror worker split");
                    parallel = new(max, parallel.Cursor);
                    changed = true;
                }
            }
            if (!changed || !resized || all.Count != expected.Count || !expected.SetEquals(all))
                throw new Exception("parallel mirror coverage");
        }

        var upgraded = new MirrorSweep(Numbers.Max, new(1000000000, 1000000000), true);
        if (upgraded.Finished || upgraded.Cursor != new SweepCursor(1000000000, 10000000000,
            DoneRank: 50847534, Width: 1000000000)) throw new Exception("old mirror limit");
        // Exercise the final sieve segment and the transition at each milestone.
        foreach (var (end, before, rank) in new[] {
            (10000000000L, 455052470L, 455052511L), (100000000000L, 4118054767L, 4118054813L),
            (1000000000000L, 37607911980L, 37607912018L) })
        {
            var tail = new MirrorSweep(Numbers.Max, new(end-1000, end, rank/2+1,
                DoneRank: before, Low: end-1000, Before: before, Width: 1000000000), true);
            while (tail.Cursor.Done < end) tail.Advance(TimeSpan.Zero, default);
            if (tail.Cursor.DoneRank != rank || tail.Cursor.Target != Math.Min(end*10,MirrorSweep.LimitQ) ||
                tail.Finished != (end == 1000000000000L)) throw new Exception("mirror milestone");
        }
        var large = new MirrorSweep(1000000);
        var actual = new HashSet<Candidate>();
        while (!large.Finished)
        {
            actual.UnionWith(large.Advance(TimeSpan.FromMilliseconds(20), default));
            if (large.Cursor.Base > 2 && large.Cursor.Base < 400) large = new(1000000, large.Cursor);
        }
        var reference = File.ReadLines("data/mirrors-100m.csv").Skip(1)
            .Select(s => s.Split(',').Take(5).Select(long.Parse).ToArray())
            .Where(a => a[2] <= 1000000)
            .Select(a => new Candidate(a[0], a[1], a[2], a[3], a[4]));
        if (!actual.SetEquals(reference)) throw new Exception("mirror regression");
        var blocks = new MirrorSweep(1000000, new(0, 1000000, Width: 600000));
        var more = new List<Candidate>();
        bool inside = false;
        while (!blocks.Finished)
        {
            more.AddRange(blocks.Advance(inside ? TimeSpan.FromMilliseconds(5) : TimeSpan.Zero,
                default, inside ? 6 : 1));
            if (!inside && blocks.Cursor.Rank > 1)
            {
                blocks = new(1000000, blocks.Cursor);
                inside = true;
            }
        }
        if (!inside || more.Count != actual.Count || !actual.SetEquals(more))
            throw new Exception("mirror resume inside base");
    }
}
