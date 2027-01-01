using static System.Math;

// Each node is a band of ranks n = a*c, L <= c <= H. Keep both orientations.
static partial class Selection
{
    const int Cofactor = 42;
    const int Small = 42 * Cofactor * Cofactor;
    static long nodes, singles;
    static long Up(long x, long y) => x / y + (x % y == 0 ? 0 : 1);
    static long Q(long c, long b, long a) =>
        b > (Numbers.Max - a) / c ? Numbers.Max : c * b + a;

    static (long Low,long High) Point(long x) =>
        x <= Limit ? Bounds.Rank(x) : Bounds.Analytic(x);

    // a,d fixed. Intersect d*b = a*c-e with both rank bounds, then bisect c.
    // The full family test uses a <= 42, c <= 10^9.
    static void Band(long a, long d, long l, long h, Action<long,long,long> emit, bool onlyQ = false)
    {
        nodes++;
        long lo = Max(Max(a,l) + 1, ((a-1)*l)/d + 1);
        long hi = Min((a*h-1)/d, (Numbers.Max-a)/l);
        for (int step = 0; lo <= hi && step < 12; step++)
        {
            if (!onlyQ && (Bounds.Rank(a*lo+l).Low > a*h || Bounds.Rank(a*hi+h).High < a*l)) return;
            long ml = Bounds.Rank(Q(l,lo,a)).Low, mh = Bounds.Rank(Q(h,hi,a)).High;
            if (mh <= d) return;
            long el = Up(Max(1,ml-d), hi), eh = Min(h-1,(mh-d)/lo);
            if (el > eh) return;
            long nextLo = Max(lo,Up(Max(1,a*l-eh),d));
            long nextHi = Min(hi,(a*h-el)/d);
            if (lo == nextLo && hi == nextHi) break;
            (lo,hi) = (nextLo,nextHi);
        }
        if (lo > hi) return;
        if (l < h)
        {
            long mid = (l+h)/2;
            Band(a,d,l,mid,emit,onlyQ);
            Band(a,d,mid+1,h,emit,onlyQ);
            return;
        }
        singles++;
        for (long b = lo; b <= hi; b++)
        {
            long n = a*l, e = n-d*b;
            if (e <= 0 || e >= l) continue;
            var x = Point(a*b+l);
            if (!onlyQ && (n < x.Low || n > x.High)) continue;
            var y = Point(l*b+a);
            Z m = (Z)e*b+d;
            if (y.Low <= m && m <= y.High) emit(a,l,b);
        }
    }

    // Prime() only selects the member to try. Each compositeness rejection has a divisor.
    static long Factor(long x)
    {
        if (x % 2 == 0 && x > 2) return 2;
        for (long j = 3; j*j <= x; j += 2)
            if (x % j == 0) return j;
        throw new Exception($"No composite witness for {x}");
    }

    // Sieve the counts on {1..sqrt(x)} and {floor(x/i)} in decreasing order.
    static long CountPrimes(long x)
    {
        int r = (int)Root(x,2);
        var low = new long[r+1];
        var high = new long[r+1];
        for (int i = 1; i <= r; i++) { low[i] = i-1; high[i] = x/i-1; }
        for (int p = 2; p <= r; p++)
        {
            long before = low[p-1];
            if (low[p] == before) continue;
            long square = (long)p*p;
            int end = (int)Min(r,x/square);
            for (int i = 1; i <= end; i++)
            {
                long j = (long)i*p;
                high[i] -= (j <= r ? high[j] : low[x/j]) - before;
            }
            for (int i = r; i >= square; i--) low[i] -= low[i/p] - before;
        }
        return high[1];
    }

    static void Large()
    {
        nodes = singles = 0;
        int pairs = 0, counted = 0;
        long largest = 0;
        for (int a = 2; a <= Cofactor; a++)
        {
            var list = new List<(long c,long b)>();
            for (int d = 1; d < a; d++)
                Band(a,d,Small/a+1,1_000_000_000,(_,c,b) => list.Add((c,b)));
            if (list.Count == 0) continue;
            Console.WriteLine($"a={a} points={list.Count} c={list.Min(v => v.c)}..{list.Max(v => v.c)} " +
                $"prime c={list.Count(v => Prime(v.c))}");
            foreach (var (c,b) in list)
            {
                pairs++;
                long p = a*b+c, q = c*b+a;
                if (Prime(p) && Prime(q))
                {
                    long exact = CountPrimes(p);
                    counted++;
                    Console.WriteLine($"rank test a={a} c={c} p={p} n={a*c} pi={exact}");
                    if (exact == a*c) throw new Exception($"Verify survivor b={b} p={p} q={q}");
                    continue;
                }
                long x = Prime(p) ? q : p, factor = Factor(x);
                largest = Max(largest, factor);
                if (a == 21 && Prime(c))
                    Console.WriteLine($"sample n={a*c} r={c} b={b} p={p} q={q} {x}={factor}*{x/factor}");
            }
        }
        Console.WriteLine($"large nodes={nodes} singles={singles} points={pairs} max divisor={largest} counted={counted}");
    }

    // Reconstruct P_n from the sieve. Longer words have b*b <= p.
    static HashSet<(int p,int b)> SmallProducts(int last)
    {
        var result = new HashSet<(int,int)>();
        int p = 1;
        for (int n = 1; n <= last; n++)
        {
            do { p++; } while (Pi.Value[p] != n);
            for (int i = 2; i*i <= p; i++)
            {
                if (i <= n && Product(p,i) == n) result.Add((p,i));
                if (n % i != 0) continue;
                int c = n/i, b = (p-c)/i;
                if (b <= n && b > Max(c,i) && i*b+c == p) result.Add((p,b));
            }
        }
        return result;
    }

    static void SmallRanks()
    {
        var hits = SmallProducts(Small);
        int solutions = 0, reversedPrimes = 0, exact = 0;
        foreach (var (p,b) in hits)
        {
            long q = (long)Reverse(p,b), n = Pi.Value[p], m = (long)Reverse(n,b);
            if (p == q || n == m || n == q || m == p) continue;
            if (!Prime(q)) { Factor(q); continue; }
            reversedPrimes++;
            var y = Point(q);
            if (y.Low == y.High) exact++;
            if (m < y.Low || m > y.High) continue;
            Console.WriteLine($"small b={b} p={p} q={q} n={n} m={m}");
            if ((b,p,q,n,m) != (10,73,37,21,12)) throw new Exception("Check small survivor");
            solutions++;
        }
        if (solutions != 1) throw new Exception("Missing reference");
        Console.WriteLine($"small n<={Small} products={hits.Count} reversed primes={reversedPrimes} exact={exact}");
    }

    static void Oracle()
    {
        // Trial division, all bases, no digit restrictions for the product comparison.
        const int cap = 5000;
        var ranks = new int[cap+1];
        var products = new HashSet<(int,int)>();
        for (int p = 2; p <= cap; p++)
        {
            bool prime = true;
            for (int j = 2; j*j <= p; j++) if (p % j == 0) { prime = false; break; }
            ranks[p] = ranks[p-1] + (prime ? 1 : 0);
            if (!prime) continue;
            for (int b = 2; b < p; b++)
            {
                int product = 1;
                for (int x = p; x > 0; x /= b) product *= x % b;
                if (product == ranks[p] && b <= ranks[p]) products.Add((p,b));
            }
        }
        if (!products.SetEquals(SmallProducts(ranks[cap]))) throw new Exception("Product mismatch");
        for (int i = 2; i <= cap; i++)
            if (CountPrimes(i) != ranks[i]) throw new Exception("Prime count mismatch");
        Console.WriteLine($"oracle products={products.Count}");

        // Compare the entire q equation even for composite inputs.
        for (int test = 0; test < 2; test++)
        {
            bool onlyQ = test == 0;
            var expected = new HashSet<(long a,long c,long b)>();
            var actual = new HashSet<(long a,long c,long b)>();
            for (int a = 2; a <= 50; a++)
            {
                for (int c = 2; c <= 50; c++)
                for (int b = Max(a,c)+1; b <= a*c; b++)
                {
                    int n = a*c, e = n%b, p = a*b+c, q = c*b+a;
                    if (Max(p,q) <= cap && e > 0 && e < c && ranks[q] == e*b+n/b &&
                        (onlyQ || ranks[p] == n)) expected.Add((a,c,b));
                }
                for (int d = 1; d < a; d++)
                    Band(a,d,2,50,(i,c,b) => {
                        if (Max(i*b+c,c*b+i) <= cap) actual.Add((i,c,b));
                    },onlyQ);
            }
            if (!expected.SetEquals(actual)) throw new Exception("Band mismatch");
            Console.WriteLine($"oracle onlyQ={onlyQ} count={actual.Count} a<c={actual.Count(v=>v.a<v.c)} a>c={actual.Count(v=>v.a>v.c)}");
        }
    }

    static void Legacy()
    {
        int count = 0;
        foreach (string line in File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1))
        {
            var row = line.Split(',').Skip(1).Select(long.Parse).ToArray();
            long b = row[0], a = row[1], c = row[2], d = row[3];
            bool found = false;
            Band(a,d,c,c,(i,j,k) => found |= (i,j,k) == (a,c,b));
            if (!found) throw new Exception($"Missing legacy candidate {b}");
            count++;
        }
        Console.WriteLine($"legacy restored={count}");
    }

    static void Main(string[] args)
    {
        if (args is ["--projection"]) { Projection(); return; }
        if (args is ["--examples"]) { Examples(); return; }
        if (args is ["--forecast"]) { Forecast(); return; }
        if (args is ["--families"]) { Families(); return; }
        if (args is ["--blocks"]) { SemiprimeBlocks.Run(); return; }
        if (args is ["--quadratic"] or ["--quadratic",_])
        {
            QuadraticBlocks.Run(args.Length == 1 ? 157_200_000 : int.Parse(args[1]));
            return;
        }
        if (args is ["--local",_,_,_])
        {
            QuadraticBlocks.LocalRun(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3]));
            return;
        }
        if (args is ["--audit-local",_,_,_,_,_])
        {
            LocalAudit.Check(args[1],int.Parse(args[2]),int.Parse(args[3]),int.Parse(args[4]),args[5]);
            return;
        }
        if (args.Length != 0) throw new ArgumentException("Expected --projection, --examples, --forecast, --families, --blocks, --quadratic [T], --local T end threads, --audit-local csv T end count primecount or no arguments");
        Oracle();
        Legacy();
        SmallRanks();
        Large();
    }
}
