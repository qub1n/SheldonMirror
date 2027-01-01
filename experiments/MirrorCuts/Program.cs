using static System.Math;
using Hit = (long a, long c);

var pi = Sieve(100_000);
(long, long) Exact(long x) => (pi[x], pi[x]);
bool IsPrime(long x) => pi[x] != pi[x - 1];
long slices = 0, gaps = 0, candidates = 0, zeros = 0, solutions = 0;
var before = new HashSet<Hit>();
var after = new HashSet<Hit>();
var oracle = new HashSet<Hit>();
var solved = new HashSet<Hit>();

foreach (var (k, last) in new[] { (2, 256), (3, 22), (4, 9), (5, 5), (6, 4) })
{
    for (long b = 2; b <= last; b++)
    {
        long B = (long)Z.Pow(b, k - 1);
        for (long middle = 0; middle < B / b; middle++)
        {
            long U = middle * b, V = (long)Reverse(middle, b, k - 2) * b;
            long T = k == 2 ? 1 : Product(middle, b);
            if (k > 2 && (middle < B / b / b || T == 0)) continue;
            before.Clear(); after.Clear(); oracle.Clear(); solved.Clear();
            for (long a = 1; a < b; a++)
            for (long c = 1; c < b; c++)
            {
                long p = a * B + U + c;
                long q = (long)Reverse(p, b), n = Product(p, b);
                long m = (long)Reverse(n, b);
                Require(q == c * B + V + a && n == T * a * c);
                if (pi[p] != n || n < b) continue;
                if (IsPrime(p) && IsPrime(q) && pi[q] == m && Distinct(p, q, n, m))
                    oracle.Add((a, c));
                if (n % b >= T * c) continue;
                // Independent direct tests of the adjacent boundaries.
                // No inversion of the product or binary searches here.
                bool ok = true;
                foreach (long h in new[] { a - 1, a })
                {
                    if (h == 0 || h == b - 1) continue;
                    long col = 1;
                    while (col < b && T * h * col < n - n % b) col++;
                    if (col == b || col == 1) continue;
                    long w = 1;
                    while (w <= n / b) w *= b;
                    long diff = w * (pi[(h + 1) * B + U] - n) + m - pi[col * B + V];
                    if (a <= h ? diff < 1 : diff > -w) ok = false;
                }
                if (ok) before.Add((a, c));
            }

            for (long D = 1; D <= pi[b * B - 1] / b; D++)
            {
                var cut = new Cut(b, B, U, V, T, D);
                slices++;
                var (lo, hi) = cut.Rows(Exact);
                Require(lo >= hi);
                if (lo > hi) { gaps++; continue; }
                long a = lo;
                var (l, r) = cut.Columns(a, Exact);
                for (long c = l; c <= r; c++)
                {
                    long p = a * B + U + c, q = c * B + V + a;
                    long n = T * a * c, e = n - D * b;
                    if (n != pi[p]) continue;
                    Require(e >= 0 && e < b && e < T * c);
                    after.Add((a, c));
                    if (e == 0) zeros++;
                    long m = e * cut.W + cut.v;
                    if (!IsPrime(p) || !IsPrime(q) || !Distinct(p, q, n, m) || pi[q] != m) continue;
                    solved.Add((a, c));
                    Console.WriteLine($"b={b} k={k} p={p} q={q} n={n} m={m}");
                }
            }
            Require(before.SetEquals(after) && oracle.SetEquals(solved));
            candidates += after.Count;
            solutions += solved.Count;
        }
    }
}
Console.WriteLine($"slices={slices} gaps={gaps} precheck={candidates} e0={zeros} solutions={solutions}");
Require(candidates > 0 && solutions >= 1);

// The inversion receives the rank prefix and the product offset.
// Replay both orientations using their known signed product offsets.
string sample = args.Length == 0 ? "data/mirror-gap.csv" : args.Single();
// The service appends new rows to mirrors.csv. Freeze this comparison at 10^10.
IEnumerable<string> Snapshot() => File.ReadLines(sample).Skip(1)
    .Where(line => long.Parse(line.Split(',')[2]) <= 10_000_000_000);
int count = 0, uniqueA = 0, uniquePair = 0, zeroShift = 0, uniqueRanks = 0, uniquePrimes = 0;
long widest = 0, pairsTotal = 0, ranksTotal = 0, primesTotal = 0;
foreach (string line in Snapshot())
{
    long[] row = line.Split(',').Select(long.Parse).ToArray();
    long b = row[0];
    if (row[2] >= b * b) continue;
    foreach (int i in new[] { 1, 2 })
    {
        long p = row[i], q = row[3 - i], n = row[i + 2], m = row[5 - i];
        long a = p / b, c = p % b, s = n - a * c;
        Require(n >= b && q == b * c + a && m == Reverse(n, b) && n % b < c);
        var cut = new Cut(b, b, 0, 0, 1, n / b, s);
        var (lo, hi) = cut.Rows(Bounds.Analytic);
        Require(lo <= a && a <= hi);
        long pairs = 0, ranks = 0, primes = 0;
        bool recovered = false;
        for (long x = lo; x <= hi; x++)
        {
            var (l, r) = cut.Columns(x, Bounds.Analytic);
            if (x == a) Require(l <= c && c <= r);
            pairs += Max(0, r - l + 1);
            for (long y = l; y <= r; y++)
            {
                long P = x * b + y, Q = y * b + x, N = x * y + s, M = (N % b) * b + N / b;
                var (lp, hp) = Bounds.Analytic(P);
                var (lq, hq) = Bounds.Analytic(Q);
                if (!Distinct(P, Q, N, M) || N < lp || N > hp || M < lq || M > hq) continue;
                ranks++;
                if (!Prime(P) || !Prime(Q)) continue;
                primes++;
                if (P == p && Q == q) recovered = true;
            }
        }
        Require(recovered);
        pairsTotal += pairs; ranksTotal += ranks; primesTotal += primes;
        count++;
        if (lo == hi) uniqueA++;
        if (pairs == 1) uniquePair++;
        if (ranks == 1) uniqueRanks++;
        if (primes == 1) uniquePrimes++;
        if (s == 0) zeroShift++;
        widest = Max(widest, hi - lo + 1);
    }
}
Console.WriteLine($"shifted={count} uniqueA={uniqueA} widest={widest} uniquePair={uniquePair} zeroShift={zeroShift}");
Console.WriteLine($"pairs={pairsTotal} ranks={ranksTotal} primes={primesTotal} uniqueRanks={uniqueRanks} uniquePrimes={uniquePrimes}");

int blocks = 0, endpoints = 0, factorizations = 0, matches = 0, skipped = 0;
foreach (string line in Snapshot())
{
    long[] row = line.Split(',').Select(long.Parse).ToArray();
    long b = row[0];
    int k = Digits(row[2], b).Count();
    if (k < 4) continue;
    long B = (long)Z.Pow(b, k - 1);
    foreach (int i in new[] { 1, 2 })
    {
        long p = row[i], q = row[3 - i], n = row[i + 2], m = row[5 - i];
        long T = Digits(p, b).Skip(1).Take(k - 2).Aggregate(1L, (u,d) => u*d);
        if (T == 0) { skipped++; continue; }
        long s = n - Product(p, b);
        // Using zero offsets in the cuts works for *any* ordering of the block.
        var cut = new Cut(b, B, 0, 0, T, n / b, s);
        Require(m == Reverse(n,b) && n % b < T * (p % b) && cut.W * (Z)(p / B) * T >= B);
        blocks++;
        var (lo, hi) = cut.Rows(Bounds.Analytic);
        bool recovered = false;
        for (long a = lo; a <= hi; a++)
        {
            if (cut.W * (Z)a * T < B) continue; // Replay class explicitly restricted above.
            var (l,r) = cut.BlockColumns(a, Bounds.Analytic);
            for (long c = l; c <= r; c++)
            {
                endpoints++;
                long N = a * T * c + s, M = (long)Reverse(N, b);
                foreach (long u in Blocks(T, b, k - 2))
                {
                    factorizations++;
                    long P = a * B + u * b + c, Q = (long)Reverse(P, b);
                    if (!Distinct(P,Q,N,M) || !Prime(P) || !Prime(Q)) continue;
                    var (lp,hp) = Bounds.Analytic(P);
                    var (lq,hq) = Bounds.Analytic(Q);
                    if (N < lp || N > hp || M < lq || M > hq) continue;
                    matches++;
                    if (P == p && Q == q) recovered = true;
                }
            }
        }
        Require(recovered);
    }
}
Console.WriteLine($"blocks={blocks} skippedZeroProduct={skipped} endpoints={endpoints} factorizations={factorizations} matches={matches}");

int kept = 0, legacy = 0;
foreach (string line in File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1))
{
    long[] x = line.Split(',').Skip(1).Select(long.Parse).ToArray();
    long b = x[0], a = x[1], c = x[2];
    var cut = new Cut(b, b, 0, 0, 1, x[3]);
    var (lo, hi) = cut.Rows(Bounds.Analytic);
    var (l, r) = cut.Columns(a, Bounds.Analytic);
    if (lo <= a && a <= hi && l <= c && c <= r) kept++;
    Require(x[9] != x[7]);
    legacy++;
}
Console.WriteLine($"legacy inside={kept}/{legacy} exact product matches=0");

static IEnumerable<long> Blocks(long t, long b, int length)
{
    if (length == 1)
    {
        if (t < b) yield return t;
        yield break;
    }
    for (long digit = 1; digit < b && digit <= t; digit++)
        if (t % digit == 0)
            foreach (long u in Blocks(t / digit, b, length - 1))
                yield return u * b + digit;
}

static bool Distinct(long p,long q,long n,long m) =>
    p != q && p != n && p != m && q != n && q != m && n != m;

static void Require(bool ok, [System.Runtime.CompilerServices.CallerLineNumber] int line = 0)
{
    if (!ok) throw new Exception($"Mismatch at line {line}");
}

static int[] Sieve(int limit)
{
    var composite = new bool[limit + 1];
    for (int p = 2; p * p <= limit; p++)
        if (!composite[p])
            for (int j = p * p; j <= limit; j += p) composite[j] = true;
    var ranks = new int[limit + 1];
    for (int x = 2; x <= limit; x++) ranks[x] = ranks[x - 1] + (composite[x] ? 0 : 1);
    return ranks;
}
