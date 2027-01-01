using static System.Math;

static partial class Selection
{
    // All r here denote primes, except for diagnostics before the prime filter.
    const int Split = 22;
    static readonly int[] FamilyFactors = [1039,1069,1091];

    // First divisor by trial division. Used on r and on the small sieve's base primes.
    static int Divisor(int x)
    {
        for (int j = 2; j <= x/j; j++) if (x%j == 0) return j;
        return x;
    }

    static void Families()
    {
        foreach (int t in FamilyFactors)
        {
            if (Divisor(t) != t) throw new Exception($"Composite t={t}");
            LargeFamily(t, t switch { 1039 => 37, 1069 => 38, _ => 39 });
        }
        SmallFamilies();
    }

    // Work on every d, with no restriction to the earlier tentative windows.
    static void LargeFamily(long t, long target)
    {
        int nReal = 0, nPrime = 0, nWide = 0, nSharp = 0, nPrimeSharp = 0;
        var points = new HashSet<(long d,long c,long b)>();
        var reference = new HashSet<(long d,long c,long b)>();
        long dl = (t-1)/30+1, dh = (t-1)/14;
        for (long d = dl; d <= dh; d++)
        {
            // Independent enumeration from the full interval: no density projection.
            Band(t,d,Split*t+1,268_000_000,(_,c,b) => reference.Add((d,c,b)));
            var cs = new List<long>();
            Project(t,d,Split*t+1,268_000_000,(_,_,_,_) => throw new Exception(),cs.Add);
            if (cs.Count == 0) continue;
            int primes = 0, wide = 0, sharp = 0, primeSharp = 0;
            foreach (long c in cs)
            {
                int f = Divisor((int)c);
                if (f == c) primes++;
                // m(b) is strictly decreasing on (t-1)c < db < tc.
                long n = t*c;
                long l = Max(c+1,(n-c)/d+1), h = Min((n-1)/d,(Numbers.Max-t)/c);
                long M(long b) => (n-d*b)*b+d;
                long lo = l, hi = h;
                while (lo < hi)
                {
                    long b = (lo+hi)/2;
                    if (M(b) > Bounds.Rank(c*b+t).High) lo = b+1;
                    else hi = b;
                }
                // The left search locates a safe lower bound, even for widened rank intervals.
                for (long b = lo; b <= h; b++)
                {
                    long p = t*b+c, q = c*b+t, m = M(b);
                    var y = Bounds.Rank(q);
                    if (m < y.Low) break;
                    if (m > y.High) continue;
                    var x = Bounds.Rank(p);
                    if (n < x.Low || n > x.High) continue;
                    wide++;
                    x = Point(p); y = Point(q);
                    if (n < x.Low || n > x.High || m < y.Low || m > y.High) continue;
                    sharp++;
                    points.Add((d,c,b));
                    Console.WriteLine($"point t={t} d={d} c={c} minFactor={f} b={b} p={p} q={q} n={n}");
                    if (f != c) continue;
                    primeSharp++;
                    if (!Prime(p) || !Prime(q))
                    {
                        long x0 = Prime(p) ? q : p;
                        Console.WriteLine($"reject {x0} divisor={Factor(x0)}");
                        continue;
                    }
                    long actual = CountPrimes(p);
                    Console.WriteLine($"rank p={p} pi={actual} n={n}");
                    if (actual == n) throw new Exception($"Verify q={q} m={m}");
                }
            }
            if (d == target || primeSharp > 0)
                Console.WriteLine($"slice t={t} d={d} c={cs[0]}..{cs[^1]} real={cs.Count} primes={primes} broad={wide} sharp={sharp} primeSharp={primeSharp}");
            nReal += cs.Count; nPrime += primes; nWide += wide;
            nSharp += sharp; nPrimeSharp += primeSharp;
        }
        if (!points.SetEquals(reference)) throw new Exception($"Band mismatch for t={t}");
        Console.WriteLine($"large t={t} d={dl}..{dh} real={nReal} primes={nPrime} broad={nWide} sharp={nSharp} primeSharp={nPrimeSharp} reference={reference.Count}");
    }

    // Exact P_n for selected small ranks. Only odd integers are stored in each block.
    static void SmallFamilies()
    {
        var requests = new List<(int n,int t,int r)>();
        foreach (int t in FamilyFactors)
            for (int r = 2; r <= Split*t; r++)
                if (Divisor(r) == r) requests.Add((t*r,t,r));
        requests.Sort();
        int cap = 42*requests[^1].n;
        var basePrimes = new List<int>();
        for (int i = 3; i <= cap/i; i += 2)
            if (Divisor(i) == i) basePrimes.Add(i);
        var marked = new bool[1<<18];
        int rank = 1, next = 0;
        var stats = FamilyFactors.ToDictionary(t=>t,_=>new int[5]);
        for (int start = 3; start <= cap && next < requests.Count; start += 2*marked.Length)
        {
            Array.Clear(marked);
            int stop = Min(cap+1,start+2*marked.Length);
            foreach (int s in basePrimes)
            {
                if (s*s >= stop) break;
                int first = Max(s*s,((start+s-1)/s)*s);
                if ((first&1) == 0) first += s;
                for (int i = (first-start)/2; i < marked.Length; i += s) marked[i] = true;
            }
            for (int p = start; p < stop && next < requests.Count; p += 2)
            {
                if (marked[(p-start)/2]) continue;
                rank++;
                while (next < requests.Count && requests[next].n == rank)
                {
                    var (n,t,r) = requests[next++];
                    if (!Prime(p) || p <= Limit && (Pi.Value[p] != n || Pi.Value[p-1] != n-1))
                        throw new Exception("Sieve mismatch");
                    if ((next%256 == 0 || next == requests.Count) && CountPrimes(p) != n)
                        throw new Exception("Independent rank mismatch");
                    int[] s = stats[t];
                    s[0]++;
                    foreach (var (a,c) in new[] { (t,r), (r,t) }.Distinct())
                    {
                        int b = (p-c)/a;
                        if (b > Max(a,c) && b <= n && a*b+c == p) Verify(b,2);
                        // p = b*b + a*b + c. The reversed prime has a different leading digit.
                        int lo = Max(a,c)+1, hi = p/lo;
                        if (lo > hi) continue;
                        while (lo < hi)
                        {
                            int mid = (lo+hi)/2;
                            if (((long)mid+a)*mid+c < p) lo = mid+1; else hi = mid;
                        }
                        if (lo <= n && ((long)lo+a)*lo+c == p) Verify(lo,3);
                    }
                    void Verify(int b,int k)
                    {
                        if (Product(p,b) != n) throw new Exception("Wrong product");
                        s[k-1]++;
                        long q = (long)Reverse(p,b), m = (long)Reverse(n,b);
                        if (q > Numbers.Max || new HashSet<long>{p,q,n,m}.Count != 4) return;
                        if (!Prime(q)) { Factor(q); return; }
                        s[3]++;
                        long actual = CountPrimes(q);
                        Console.WriteLine($"smallPair t={t} r={r} k={k} b={b} p={p} n={n} q={q} m={m} actual={actual}");
                        if (actual == m) throw new Exception($"Solution b={b} p={p} q={q} n={n} m={m}");
                        if (actual < m) s[4]++;
                    }
                }
            }
        }
        if (next != requests.Count) throw new Exception("Incomplete sieve");
        foreach (var (t,s) in stats)
            Console.WriteLine($"small t={t} ranks={s[0]} k2={s[1]} k3={s[2]} exactQ={s[3]} below={s[4]}");
    }
}
