using System.Diagnostics;
using static Numbers;
using static Lattice4;

static class LatticeTests
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    public static void Run()
    {
        var random = new Random(7743);
        var output = new Point[625];
        int total = 0;
        for (int test = 0; test < 4000; test++)
        {
            long Next() => random.Next(-30, 31);
            long Nonzero() => random.Next(1, 100) * (random.Next(2) == 0 ? 1 : -1);
            var x = Enumerable.Range(0, 4).Select(_ =>
            {
                long start = random.Next(2, 1000);
                return new Range64(start, start + random.Next(5));
            }).ToArray();
            Band f = new(Next(), Next(), Nonzero(), 0, -random.Next(50), random.Next(50));
            Band g = new(Next(), Next(), Next(), Nonzero(), -random.Next(50), random.Next(50));
            if (test % 3 == 0) f = f with { Low = 0, High = 0 };
            int n = Enumerate(x, f, g, output, 1000);
            var expected = new List<Point>();
            for (long b = x[0].L; b <= x[0].H; b++)
                for (long a = x[1].L; a <= x[1].H; a++)
                    for (long c = x[2].L; c <= x[2].H; c++)
                        for (long d = x[3].L; d <= x[3].H; d++)
                        {
                            bool Fits(Band row) => row.Contains(b - x[0].Mid, a - x[1].Mid, c - x[2].Mid, d - x[3].Mid);
                            if (Fits(f) && Fits(g)) expected.Add(new(b, a, c, d));
                        }
            Check(n == expected.Count && output.Take(n).SequenceEqual(expected), "integer lattice");
            // Scaling both inequalities by a positive integer must preserve
            // all points while forcing the checked Int128 implementation.
            static Band Scale(Band r) => new(r.B << 70, r.A << 70, r.C << 70, r.D << 70,
                r.Low << 70, r.High << 70);
            int wide = Enumerate(x, Scale(f), Scale(g), output, 1000);
            Check(wide == n && output.Take(wide).SequenceEqual(expected), "wide lattice");
            Check(Enumerate(x, f, g, output, 0) == -1 && Enumerate(x, f, g, [], 1000) == -1, "budget");
            total += n;
        }
        Console.WriteLine($"4000 lattice boxes, {total} points");
        // Compare both affine enclosures to endpoint rank intervals for all
        // sampled coordinates, including large and asymmetric bases.
        for (int i = 0; i < 2000; i++)
        {
            long b = random.NextInt64(5000, 1000000000), a = random.NextInt64(20, b - 10), c = random.NextInt64(20, b - 10);
            long d = a * c / b;
            Range64[] x = [new(b - 2, b + 2), new(a - 1, a + 1), new(c - 1, c + 1), new(d - 1, d + 1)];
            long p = a * b + c, q = c * b + a;
            var (f, g) = Build(x, p - 2 * a - b - 3, p + 2 * a + b + 3, q - 2 * c - b - 3, q + 2 * c + b + 3, 0, b + 2);
            long u = random.Next(-2, 3), v = random.Next(-1, 2), w = random.Next(-1, 2), y = random.Next(-1, 2);
            long n = (a + v) * (c + w), e = n - (b + u) * (d + y);
            var rp = Bounds.Rank((a + v) * (b + u) + c + w);
            var rq = Bounds.Rank((c + w) * (b + u) + a + v);
            Int128 z = f.B * u + f.A * v + f.C * w;
            Int128 t = g.B * u + g.A * v + g.C * w + g.D * y;
            const int s = 1 << 20;
            Check(z + ((Int128)rp.Low - n) * s >= f.Low && z + ((Int128)rp.High - n) * s <= f.High, "p strip");
            if (e >= 0 && e <= b + 2)
            {
                Int128 m = (Int128)e * (b + u) + d + y;
                Check(t + (rq.Low - m) * s >= g.Low && t + (rq.High - m) * s <= g.High, "q strip");
            }
        }
    }

    public static void Benchmark(long max)
    {
        var roots = Search.Plan(max).Where(x => x.K == 2).ToList();
        var reference = new List<Candidate>();
        foreach (bool use in new[] { false, true })
        {
            var hits = new List<Candidate>();
            var solver = new Search(hits.Add, use, rankDigits: false);
            var timer = Stopwatch.StartNew();
            var stack = roots.Select(x => x with { Axes = x.Axes.ToArray() }).ToList();
            while (stack.Count > 0)
            {
                var box = stack[^1]; stack.RemoveAt(stack.Count - 1); solver.Step(box, stack);
            }
            Console.WriteLine($"K2 {max} lattice={use} {timer.Elapsed.TotalMilliseconds:F0} ms {System.Text.Json.JsonSerializer.Serialize(solver.Stats)}");
            if (!use) reference = hits;
            else Check(hits.Count == reference.Count && hits.ToHashSet().SetEquals(reference), "different K2 hits");
        }
    }
}
