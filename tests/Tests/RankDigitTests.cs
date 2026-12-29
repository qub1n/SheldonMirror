using static Numbers;
using System.Diagnostics;
using Z = System.Numerics.BigInteger;

static class RankDigitTests
{
    static void Check(bool ok, string s) { if (!ok) throw new Exception(s); }
    public static void Benchmark(long max, int k = 2, bool? only = null)
    {
        if (OperatingSystem.IsWindows()) Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Idle;
        var roots = Search.Plan(max).Where(x => x.K == k).ToList();
        var reference = new List<Candidate>();
        foreach (bool use in new[] { false, true })
        {
            if (only.HasValue && only.Value != use) continue;
            var hits = new List<Candidate>();
            var solver = new Search(hits.Add, rankDigits: use);
            var stack = roots.Select(x => x with { Axes = x.Axes.ToArray() }).ToList();
            var timer = Stopwatch.StartNew();
            while (stack.Count > 0)
            {
                var job = stack[^1]; stack.RemoveAt(stack.Count - 1); solver.Step(job, stack);
            }
            Console.WriteLine($"K{k} {max} density={use} {timer.Elapsed.TotalMilliseconds:F0} ms {System.Text.Json.JsonSerializer.Serialize(solver.Stats)}");
            if (!use) reference = hits;
            else if (!only.HasValue) Check(hits.Count == reference.Count && hits.ToHashSet().SetEquals(reference), "K2 results");
        }
    }

    public static void Run()
    {
        var random = new Random(9401193);
        // Rational enclosure: ln(c/a)=2 atanh((c-a)/(c+a)).
        // Round each term down and cover the tail by a geometric series.
        Z scale = Z.Pow(10, 30), num = 23035 - 1561, den = 23035 + 1561, sum = 0;
        for (int i = 1; i < 65; i += 2) sum += 2 * scale * Z.Pow(num, i) / (i * Z.Pow(den, i));
        Z upper = sum + 32 + Ceil(2 * scale * Z.Pow(num, 65), 65 * Z.Pow(den, 63) * (den * den - num * num));
        Check(2 * 23035 * 94 * scale > 2387 * (1561 * scale + 94 * upper) &&
              2 * 23035 * 94 * scale < 2389 * (1561 * scale + 94 * sum), "rigorous rounding counterexample");
        static void Contains(Range64 rho, long x, long value)
        {
            Check((Int128)rho.L * x <= (Int128)value * RankDigits.Unit &&
                  (Int128)rho.H * x >= (Int128)value * RankDigits.Unit, "density");
        }
        foreach (var (v, n) in new (long, long)[]{(47443093,2856725),(699758791,36241048),
            (1000000000,50847534),(1000000000000,37607912018),(Max,24739954287740860)})
        {
            Contains(RankDigits.Density(v, v), v, n);
            Contains(RankDigits.Density(v / 2, v), v, n);
            Contains(RankDigits.Density(Limit - 1, v), v, n);
        }
        for (int i = 0; i < 10000; i++)
        {
            int v = random.Next(2, Limit + 1);
            Contains(RankDigits.Density(random.Next(2, v + 1), random.Next(v, Limit + 1)), v, Pi.Value[v]);
        }
        foreach (var line in File.ReadLines("data/mirror-k2-400m.csv").Skip(1).Append(
          "30378,47443093,699758791,2856725,36241048"))
        {
            var row = line.Split(',').Select(long.Parse).ToArray();
            foreach (bool reversed in new[] { false, true })
            {
                long b = row[0], p = row[reversed ? 2 : 1], q = row[reversed ? 1 : 2], n = row[reversed ? 4 : 3], m = row[reversed ? 3 : 4];
                Check(Reverse(n, b) == m && Reverse(p, b) == q && Prime(p) && Prime(q), "mirror");
                var a = new Range64(2, b - 1); var d = new Range64(1, b - 2);
                var rp = RankDigits.Density(p, p); var rq = RankDigits.Density(q, q);
                Check(RankDigits.Pair(ref a, ref d, rp, rq) && a.Has(p / b) && d.Has(n / b), "rank digit");
                if (b == 30378 && reversed)
                {
                    a = new(p / b, p / b); d = new(1, b - 2);
                    Check(RankDigits.Pair(ref a, ref d, rp, rq) && d.L == 1193 && d.H == 1193, "recovered correct digit");
                }
                if (b == 30378 && !reversed)
                    Check(Math.Round((p % b) / (p / b / (double)(n / b) + Math.Log((p % b) / (double)(p / b)))) == 1194 && n % b == 1193, "counterexample");
            }
        }
        // Compare with exact synthetic products for every feasible length.
        // Axes around the witness may contain invalid digits for smaller bases.
        foreach (var root in Search.Plan(Max).Where(r => r.K >= 3))
            for (int trial = 0; trial < 100; trial++)
            {
                long b = random.NextInt64(root.Axes[0].L, root.Axes[0].H + 1);
                long[] digits = new long[root.K + 1]; digits[0] = b;
                Z value = 0, product = 1;
                for (int i = 1; i < digits.Length; i++)
                {
                    digits[i] = random.NextInt64(1, b);
                    product *= digits[i]; value = value * b + digits[i];
                }
                var x = digits.Select((v, i) => new Range64(Math.Max(i == 0 ? 2 : 1, v - random.Next(4)),
                    Math.Min(i == 0 ? root.Axes[0].H : root.Axes[0].H - 1, v + random.Next(4)))).ToArray();
                Range64 rho = new((long)Floor(product * RankDigits.Unit, value), (long)Ceil(product * RankDigits.Unit, value));
                Check(RankDigits.Digits(x, rho) && digits.Select((v, i) => x[i].Has(v)).All(z => z), "lost long product");
            }
        // Generate synthetic exact products, including very large bases.
        // Set the two densities to the exact ratios n/p, reverse(n)/q.
        for (int i = 0; i < 50000; i++)
        {
            long b = random.NextInt64(10, 6480740699L);
            long top = Math.Min(b - 1, (Max - 1) / b - 1);
            long a = random.NextInt64(2, top + 1), c = random.NextInt64(2, top + 1);
            long n = a * c, d = n / b, e = n % b;
            if (d == 0 || e == 0 || e >= c) continue;
            long p = a * b + c, q = c * b + a;
            Z m = (Z)e * b + d;
            Range64 Bound(Z num, long den) => new((long)Floor(num * RankDigits.Unit, den), (long)Ceil(num * RankDigits.Unit, den));
            Range64 Around(long x) => new(Math.Max(2, x - random.Next(100)), Math.Min(1000000000, x + random.Next(100)));
            Range64[] axes = [new(b - 2, b + 2), Around(a), Around(c), new(1, top)];
            Range64 er = new(1, top);
            Check(RankDigits.Contract(axes, ref er, Bound(n, p), Bound(m, q)) && axes[0].Has(b) &&
                axes[1].Has(a) && axes[2].Has(c) && axes[3].Has(d) && er.Has(e), "lost synthetic tuple");
        }
    }
}
