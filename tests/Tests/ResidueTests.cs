using System.Diagnostics;
using static Numbers;

static class ResidueTests
{
    static IEnumerable<Box> Samples(string file = "residue-boxes.csv")
    {
        foreach (var line in File.ReadLines("tests/Tests/"+file))
        {
            long[] a = line.Split(',').Select(long.Parse).ToArray();
            yield return new(a[1], a[2], a.Skip(3).Chunk(2).Select(v => new Range64(v[0], v[1])).ToArray(), (int)a[0]);
        }
    }

    static (double Ms, long Boxes, List<Candidate> Hits, long Cuts) Run(IEnumerable<Box> boxes, bool use,
        bool scored = false, bool cuts = false, bool direct = false, bool local = false, bool tables = false,
        bool transfers = false)
    {
        var stack = boxes.Select(x => x with { Axes = x.Axes.ToArray() }).ToList();
        var hits = new List<Candidate>();
        var solver = new Search(hits.Add, residues: use, rankCuts: cuts, productBands: direct, localBands: local,
            tables: tables, transfers:transfers);
        var timer = Stopwatch.StartNew();
        if (scored)
        {
            foreach (var box in stack)
            {
                var work = new ScoredWork([box]);
                while (!work.Empty) work.Step(solver);
            }
            stack.Clear();
        }
        while (stack.Count != 0)
        {
            var box = stack[^1];
            stack.RemoveAt(stack.Count - 1);
            solver.Step(box, stack);
        }
        timer.Stop();
        return (timer.Elapsed.TotalMilliseconds, solver.Stats["boxes"], hits,
            tables ? solver.Stats.GetValueOrDefault("product table") :
            local ? solver.Stats.GetValueOrDefault("sparse cut") + solver.Stats.GetValueOrDefault("local pairs") :
            solver.Stats.GetValueOrDefault("rank cut") + solver.Stats.GetValueOrDefault("prefix cut") +
            solver.Stats.GetValueOrDefault("inverse cut"));
    }

    public static void BenchmarkLocal(int repeats, bool tables=false, bool transfers=false)
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        Console.WriteLine(transfers ? "set,k,round,transfers,ms,boxes,hits,tableCuts" :
            tables ? "set,k,round,tables,ms,boxes,hits,tableCuts" : "set,k,round,local,ms,boxes,hits,localCuts");
        foreach (var (name,set) in new[] {
            ("checkpoint",Samples("local-boxes.csv")), ("saved",Samples()),
            ("small",Search.Plan(1000000).Where(x=>x.K>=2 && x.K<=4)) })
        foreach (var group in set.GroupBy(x=>x.K).OrderBy(g=>g.Key))
        {
            List<Candidate>? reference = null;
            for (int i=0; i<=repeats; i++)
            foreach (bool local in new[]{i%2==1,i%2==0})
            {
                var result = Run(group,true,name=="small",true,group.Key==2,local || tables,
                    transfers || tables && local,transfers && local);
                var hits = result.Hits.OrderBy(c=>c.B).ThenBy(c=>c.P).ThenBy(c=>c.Q).ToList();
                reference ??= hits;
                if (!reference.SequenceEqual(hits)) throw new Exception("changed local candidates");
                Console.WriteLine($"{name},{group.Key},{i},{local},{result.Ms:F3},{result.Boxes},{hits.Count},{(local?result.Cuts:0)}");
            }
        }
    }

    public static void Check()
    {
        var random = new Random(7337);
        int valid = 0;
        for (int i = 0; i < 50000; i++)
        {
            long b = i < 25000 ? random.Next(3, 100) : random.NextInt64(100, 6480740699L);
            long a = random.NextInt64(2, Math.Min(b, 1000000001));
            long c = random.NextInt64(2, Math.Min(b, 1000000001));
            long n = a * c, offset = n / b * b;
            if (n > offset && n - offset < c)
            {
                if (Search.FirstDigit(offset, c) != a) throw new Exception("digit");
                valid++;
            }
            b = random.Next(2, 3476027);
            n = random.NextInt64(b, Max);
            if (i % 3 == 0) n -= n % b;
            long w = 1;
            while (w <= n / b) w *= b;
            var rev = Reverse(n, b);
            long j = random.NextInt64(1, Max), t = random.NextInt64(j, Max + 1);
            if (i % 2 == 0 && rev <= Max) j = t = (long)rev;
            if (Search.ReversedInRange(n, b, j / w, Math.Min(b - 1, t / w), j, t) != (j <= rev && rev <= t))
                throw new Exception("reversed last digit");
        }
        if (valid < 1000) throw new Exception("too few witnesses");
        var cases = File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1).Select(line =>
        {
            var f = line.Split(',').Skip(1).Select(long.Parse).ToArray();
            return new Box(17, Max, [new(f[0], f[0]), new(2, Math.Min(f[0] - 1, f[1] + 500)), new(f[2] - 1, f[2] + 1), new(f[3], f[3])], 2);
        }).ToList();
        var old = Run(cases, false);
        var fast = Run(cases, true);
        if (old.Hits.Count < 21 || old.Hits.Count != fast.Hits.Count || !old.Hits.ToHashSet().SetEquals(fast.Hits))
            throw new Exception("legacy candidates");
    }

    public static void Benchmark(int trials, bool cuts = false)
    {
        if (OperatingSystem.IsWindows()) Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Idle;
        foreach (int k in new[] { 2, 3, 4 })
        {
            var boxes = Samples().Where(box => box.K == k).ToList();
            var small = Search.Plan(k == 2 ? 100000000 : 100000).Where(box => box.K == k);
            var scheduled = Search.Plan(1000000).Where(b => b.K == k).ToList();
            var sets = new List<(string, List<Box>)>
                { ("saved", boxes), ("small", small.ToList()), ("scheduled", scheduled) };
            if (cuts && k == 2) sets.Add(("direct", scheduled));
            if (k == 4) sets.Add(("long", Search.Plan(100000).Where(b => b.K > 4).ToList()));
            foreach (var (label, set) in sets)
            {
                List<Candidate>? reference = null;
                for (int i = 0; i <= trials; i++)
                    foreach (bool use in new[] { i % 2 == 1, i % 2 == 0 })
                    {
                        var r = Run(set, cuts || use, set == scheduled, cuts && use, label == "direct");
                        reference ??= r.Hits;
                        if (r.Hits.Count != reference.Count || !r.Hits.ToHashSet().SetEquals(reference))
                            throw new Exception("changed candidates");
                        Console.WriteLine($"k{k} {label} {i} {use} {r.Ms:F2} {r.Boxes} {r.Hits.Count}" +
                            (cuts ? $" {r.Cuts}" : ""));
                    }
            }
        }
    }
}
