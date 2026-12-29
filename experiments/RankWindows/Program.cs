using System.Diagnostics;
using static System.Math;
using static Numbers;

if (OperatingSystem.IsWindows()) Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Idle;
if (args[0] == "--count") { new RankCount().Run(args[1], args[2]); return; }
int samples = int.Parse(args[0]), width = int.Parse(args[1]);
if (width < 1 || width > 512 || samples < 1 || samples > 14000) throw new ArgumentOutOfRangeException();
using var output = new StreamWriter(args[2]);
output.WriteLine("base,p,q,n,m");
var timer = Stopwatch.StartNew();
// Numerical screening only. Interpolate li and the analytic half-width on
// a fine grid, with padding. Python reapplies the target windows via Ei.
const int bits = 13;
const int start = 23 << bits;
var grid = new (double Li, double E)[(38 << bits) - start + 1];
for (int i = 0; i < grid.Length; i++)
{
    int exponent = (i + start) >> bits;
    double z = (1L << exponent) * (1 + (i % (1 << bits)) / (double)(1 << bits));
    double t = Log(z), term = t, li = 0.5772156649015329 + Log(t);
    for (int k = 1; k < 100; k++) { li += term / k; term *= t / (k + 1); }
    grid[i] = (li, width * 1.95 * Sqrt(z) * (1 + 2 / t + 10 / (t*t)) / t);
}
(double Li, double E) Band(long x)
{
    int shift = System.Numerics.BitOperations.Log2((ulong)x) - bits;
    int index = ((shift + bits - 1) << bits) + (int)(x >> shift) - start;
    var a = grid[index]; var b = grid[index + 1];
    double f = (double)(x & ((1L << shift) - 1)) / (1L << shift);
    return (a.Li + f * (b.Li - a.Li), b.E + 64);
}

foreach (var (lo, hi) in new[] { (16000, 30000), (50000, 90000), (170000, 300000) })
{
    int[] pool = Enumerable.Range(lo, hi-lo).ToArray();
    new Random(20261229 + lo).Shuffle(pool);
    int hits = 0;
    foreach (long b in pool.Take(samples))
    {
        int min = (int)(Limit / b);
        var bounds = new (long L, long H)[b];
        for (int i = min; i < b; i++)
        {
            var (li, _) = Band(i*b);
            var (top, e) = Band((i+1)*b);
            bounds[i] = ((long)(li-e), (long)(top+e+1));
        }
        // p in [ab,ab+b), q in [cb,cb+b); only consider both > sieve limit.
        for (long a = min; a < b; a++)
        {
            if ((b & 1) == 0 && (a & 1) == 0) continue;
            var (left, right) = bounds[a];
            long c0 = Max(min, (left + a - 1) / a), c1 = Min(b - 1, right / a);
            if (((a*b+c0) & 1) == 0) c0++;
            long d = a*c0/b, m = (a*c0 % b)*b + d;
            long delta = 2*a*b, wrap = b*b-1;
            for (long c = c0; c <= c1; c += 2)
            {
                var range = bounds[c];
                if (m >= range.L && m <= range.H && a != c)
                {
                    long p = a*b+c, q = c*b+a, n = a*c;
                    if (p > Limit && q > Limit && n >= b && n != m && n != q && m != p &&
                        Prime(p) && Prime(q))
                    {
                        output.WriteLine($"{b},{p},{q},{n},{m}");
                        hits++;
                    }
                }
                m += delta;
                // Track m = b*n - (b^2-1)*floor(n/b); handle both wraps.
                if (m >= b*b) m -= wrap;
                if (m >= b*b) m -= wrap;
            }
        }
    }
    output.Flush();
    Console.WriteLine($"{lo} {hits} {timer.Elapsed}");
}
