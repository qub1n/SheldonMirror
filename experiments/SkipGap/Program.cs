// Independent two-digit check. P is the endpoint carrying the digit product.
// The bound applies to P alone. In particular Q may be much larger.
using System.Numerics;

if (args is ["--gcd-22"])
{
    GcdStrip.Run();
    return;
}

if (args is ["--exact-strip"] or ["--strip-21"])
{
    ExactStrip.Run(args[0] == "--strip-21");
    return;
}

const int limit = 80_000_000;
var composite = new bool[limit + 1];
composite[0] = composite[1] = true;
for (int i = 2; i * i <= limit; ++i)
    if (!composite[i])
        for (int j = i * i; j <= limit; j += i) composite[j] = true;
var primes = new List<int>(5_000_000) { 0 }; // one-based
for (int i = 2; i <= limit; ++i)
    if (!composite[i]) primes.Add(i);

bool IsPrime(long q)
{
    if (q <= limit) return !composite[q];
    // q < b^2 and b < p <= limit
    for (int i = 1; i < primes.Count; ++i)
    {
        long r = primes[i];
        if (r * r > q) return true;
        if (q % r == 0) return false;
    }
    throw new InvalidOperationException("Insufficient trial primes");
}

bool WithinBounds(long q, long m, int k)
{
    if (q <= limit) return true;
    // Dusart (6.6), arXiv:1002.0442. Bound log(q) using
    // 0.693 < log(2) < 0.694. Outward rounding by cross multiplication.
    int l = BitOperations.Log2((ulong)q);
    return (Int128)m * (693 * l - 1100) <= (Int128)1000 * q
        && (Int128)(m + k) * (694 * (l + 1) - 1000) >= (Int128)1000 * q;
}

static bool Refine(long q, long m, int k)
{
    // Same bounds with log_2(q) bracketed to 1/128 by the bit length
    // of q^128 and 0.693147 < log(2) < 0.693148.
    long l = BigInteger.Pow(q, 128).GetBitLength() - 1;
    return (Int128)m * (693147 * l - 140800000) <= (Int128)128000000 * q
        && (Int128)(m + k) * (693148 * (l + 1) - 128000000) >= (Int128)128000000 * q;
}

static long CountPrimes(long x)
{
    // Sieve the prefix counts at t <= sqrt(x) and t = floor(x/i).
    // For each prime r subtract S(t/r) - S(r-1), in decreasing t order.
    int h = (int)Math.Sqrt(x);
    while ((long)h * h > x) --h;
    while ((long)(h+1) * (h+1) <= x) ++h;
    var low = new int[h + 1];
    var high = new long[h + 1];
    for (int i = 1; i <= h; ++i) { low[i] = i - 1; high[i] = x / i - 1; }
    for (int r = 2; r <= h; ++r)
    {
        int before = low[r-1];
        if (low[r] == before) continue;
        long square = (long)r * r;
        int stop = (int)Math.Min(h, x / square);
        for (int i = 1; i <= stop; ++i)
        {
            long j = (long)i * r;
            high[i] -= (j <= h ? high[j] : low[x / j]) - before;
        }
        for (int t = h; t >= square; --t) low[t] -= low[t/r] - before;
    }
    return high[1];
}

List<(int B, int P, long Q, int N, long M, long D)> Scan(int upper, int k)
{
    int last = primes.BinarySearch(upper);
    if (last < 0) last = ~last - 1;
    long rows = 0, pairs = 0, large = 0;
    var hits = new List<(int, int, long, int, long, long)>();
    for (int a = 2; a * a < upper; ++a)
    for (int c = 2; a * c <= last; ++c)
    {
        int n = a * c;
        if (a == c) continue;
        // n <= pi(p) <= n + k and p prime, hence P_n <= ab+c <= P_(n+k).
        int lo = Math.Max(Math.Max(a, c) + 1, (primes[n] - c + a - 1) / a);
        int hi = Math.Min(n, (primes[Math.Min(last, n + k)] - c) / a);
        for (int b = lo; b <= hi; ++b)
        {
            int p = a * b + c;
            if (composite[p]) continue;
            ++rows;
            int d = n / b;
            int e = n - d * b;
            if (e == 0 || (a < c ? d >= e : d <= e)) continue;
            long q = (long)c * b + a, m = (long)e * b + d;
            if (m == p || m == q || !WithinBounds(q, m, k) || !IsPrime(q)) continue;
            ++pairs;
            if (q > limit)
            {
                ++large;
                if (!Refine(q, m, k)) continue;
            }
            int r = primes.BinarySearch(p) - n;
            long s = (q <= limit ? primes.BinarySearch((int)q) : CountPrimes(q)) - m;
            if (q > limit) Console.WriteLine($"q={q} pi={s+m} m={m}");
            if (r < 0 || r > k) throw new InvalidOperationException("Invalid strip");
            if (s < 0 || s > k || (p < q ? r > s : s > r)) continue;
            hits.Add((b, p, q, n, m, Math.Max(r, s)));
        }
    }
    Console.WriteLine($"P <= {upper}, K={k}, pi(Pmax)={last}, rows={rows}, pairs={pairs}, large={large}");
    hits.Sort();
    return hits;
}

// Independent small oracle enumerating bases and primes directly.
var oracle = new List<(int, int, long, int, long, long)>();
for (int b = 2; b <= 2000; ++b)
foreach (int p in primes)
{
    if (p > 2000 || p >= b * b) break;
    if (p <= b) continue;
    int a = p / b, c = p % b, q = c * b + a, n = a * c;
    if (composite[q] || n < b) continue;
    int m = n % b * b + n / b;
    if (new[] { p,q,n,m }.Distinct().Count() != 4) continue;
    var (x,y,u,v) = p < q ? (p,q,n,m) : (q,p,m,n);
    int f = primes.BinarySearch(x) - u, g = primes.BinarySearch(y) - v;
    if (u < v && f >= 0 && f <= g && g <= 100) oracle.Add((b,p,q,n,m,g));
}
if (!Scan(2000, 100).SequenceEqual(oracle)) throw new Exception("Oracle mismatch");
Console.WriteLine($"Oracle matched {oracle.Count} tuples");
foreach (int t in new[] { 2, 4, 9, 100, 997, 10001, 999983, 80000000 })
{
    int j = primes.BinarySearch(t);
    if (CountPrimes(t) != (j < 0 ? ~j - 1 : j)) throw new Exception("Sieve mismatch");
}
var result = Scan(limit, 17);
foreach (var h in result) Console.WriteLine(h);
if (!result.SequenceEqual(new[] { (10,73,37L,21,12L,0L), (32,421,173L,65,34L,17L) }))
    throw new Exception("Unexpected result in the two-digit skip bound");
