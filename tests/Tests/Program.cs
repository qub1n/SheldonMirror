using static Numbers;
using Z = System.Numerics.BigInteger;
using System.Text.Json;

void Assert(bool ok, string s = "failed") { if (!ok) throw new Exception(s); }
if (args.Contains("--dmin"))
{
    MinimumSkipTests.Run();
    Console.WriteLine("D_min OK");
    return;
}
if (args.Contains("--transfers"))
{
    ResidueTests.BenchmarkLocal(int.Parse(args[Array.IndexOf(args,"--transfers")+1]),true,true);
    return;
}
if (args.Contains("--crossings"))
{
    MirrorTests.Profile(int.Parse(args[Array.IndexOf(args,"--crossings")+1]),true);
    return;
}
if (args.Contains("--tables"))
{
    ResidueTests.BenchmarkLocal(int.Parse(args[Array.IndexOf(args, "--tables")+1]),true);
    return;
}
if (args.Contains("--profile-pass"))
{
    MirrorTests.Profile(int.Parse(args[Array.IndexOf(args, "--profile-pass")+1]));
    return;
}
if (args.Contains("--tile-pass"))
{
    MirrorTests.BenchmarkPass(int.Parse(args[Array.IndexOf(args, "--tile-pass")+1]));
    return;
}
if (args.Contains("--local-bands"))
{
    ResidueTests.BenchmarkLocal(int.Parse(args[Array.IndexOf(args, "--local-bands")+1]));
    return;
}
if (args.Contains("--tile-sieve"))
{
    MirrorTests.BenchmarkSieve(int.Parse(args[Array.IndexOf(args, "--tile-sieve")+1]));
    return;
}
if (args.Contains("--mirror-windows"))
{
    MirrorTests.BenchmarkWindows(int.Parse(args[Array.IndexOf(args, "--mirror-windows")+1]));
    return;
}
if (args.Contains("--cuts"))
{
    System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
    ResidueTests.Benchmark(int.Parse(args[Array.IndexOf(args, "--cuts") + 1]), cuts: true);
    return;
}
if (args.Contains("--residues"))
{
    ResidueTests.Benchmark(int.Parse(args[Array.IndexOf(args, "--residues") + 1]));
    return;
}
if (args.Contains("--rank-original"))
{
    RankDigitTests.Benchmark(100000000, 2, false);
    return;
}
if (args.Contains("--rank-cold"))
{
    RankDigitTests.Benchmark(100000000, 2, true);
    RankDigitTests.Benchmark(1000000000, 2, true);
    return;
}
if (args.Contains("--rank-general"))
{
    for (int k = 3; k <= 10; k++) RankDigitTests.Benchmark(1000000, k);
    return;
}
if (args.Contains("--rank-benchmark"))
{
    RankDigitTests.Benchmark(1000000);
    RankDigitTests.Benchmark(10000000);
    RankDigitTests.Benchmark(100000000);
    return;
}
if (args.Contains("--scores"))
{
    var t = System.Diagnostics.Stopwatch.StartNew();
    foreach (var b in Search.Plan(Max).Where(b => b.K == 2).Reverse())
        Console.WriteLine($"{b.Axes[0]} {BasePriority.Best(b.Axes[0])} {t.Elapsed}");
    return;
}
MinimumSkipTests.Run();
ResidueTests.Check();
RankCutTests.Run();
MirrorTests.Run();
ScoreTests.Run();
RankDigitTests.Run();
var rnd = new Random(7037);
for (int test = 0; test < 10000; test++)
{
    int n = rnd.Next(50), m = rnd.Next(1, 100), a = rnd.Next(-200, 200), v = rnd.Next(-200, 200);
    Assert(Sum(n, m, a, v) == Enumerable.Range(0, n).Sum(i => (long)Math.Floor((a * i + v) / (double)m)), "sum");
    if (test >= 1000) continue;
    int high = v + rnd.Next(30);
    Strip s = new(a, v, high, m);
    long l = Max - 100;
    var want = new List<(long, Z)>();
    for (long b = l; b <= l + n; b++)
        for (Z c = Ceil((Z)a * b + v, m); c * m <= (Z)a * b + high; c++) want.Add((b, c));
    Assert(s.Count(l, l + n) == want.Count && s.Points(l, l + n).SequenceEqual(want), "strip");
}
Assert(new Strip(0, 1, 1, 2).Count(1, Max) == 0);
for (int i = 0; i < 5000; i++)
{
    int b = rnd.Next(2, 12), r = rnd.Next(1, 5), length = rnd.Next(r + 1);
    int power = (int)Z.Pow(b, r), mod = (int)Z.Pow(b, length), suffix = rnd.Next(mod);
    int l = rnd.Next(power), h = rnd.Next(l, power), j = rnd.Next(power), k = rnd.Next(j, power);
    int count = 0;
    for (int x = Math.Max(l, power / b); x <= h; x++)
    {
        var y = Reverse(x, b);
        if (y >= j && y <= k && x % mod == suffix) count++;
    }
    Assert(Ranks.Count(b, r, l, h, j, k, suffix, length) == count, "dp");
    int u = rnd.Next(1, 100);
    var prog = Ranks.Progression(u, suffix, mod, l);
    for (int t = l; t <= Math.Min(l + 30, h); t++)
        Assert((u * t % mod == suffix) == (prog is { } seq && t >= seq.First && (t - seq.First) % seq.Step == 0), "progression");
}
Assert(Ranks.Count(10, 3, 120, 120, 21, 21) == 1);
Assert(Ranks.Count(1000000000, 2, 0, Max, 0, Max) == Max - 1000000000);
Assert(Ranks.Factors(12, [new(1, 6), new(1, 6)]).Count() == 4);
Assert(!Prime(341550071728321) && !Prime(3825123056546413051) && Prime(2305843009213693951));
foreach (var (x, pi) in new (long, long)[] { (2, 1), (17, 7), (1000000000, 50847534), (1000000000000, 37607912018), (Max, 24739954287740860) })
{
    var r = Bounds.Analytic(x); Assert(r.Low <= pi && pi <= r.High, "bounds " + x);
}
for (int i = 0; i < 2000; i++)
{
    int p = rnd.Next(2, Limit);
    var r = Bounds.Analytic(p); Assert(r.Low <= Pi.Value[p] && Pi.Value[p] <= r.High);
    var box = Enumerable.Range(0, 4).Select(_ => new Range64(rnd.Next(1, 5), rnd.Next(5, 9))).ToArray();
    Z[] v = Enumerable.Range(0, 4).Select(_ => (Z)rnd.Next(-10, 11)).ToArray();
    var trimmed = box.ToArray(); bool ok = Polytope.Row(trimmed, v, -3, 8);
    for (long a = box[0].L; a <= box[0].H; a++)
        for (long b = box[1].L; b <= box[1].H; b++)
            for (long c = box[2].L; c <= box[2].H; c++)
                for (long d = box[3].L; d <= box[3].H; d++)
                {
                    Z z = v[0] * a + v[1] * b + v[2] * c + v[3] * d;
                    if (z >= -3 && z <= 8) Assert(ok && trimmed[0].Has(a) && trimmed[1].Has(b) && trimmed[2].Has(c) && trimmed[3].Has(d));
                }
}
foreach (int n in new[] { 5, 50, 72, 73, 100, 1000, 5000 })
{
    var list = new List<Candidate>();
    var solve = new Search(list.Add);
    var stack = Search.Plan(n).ToList();
    while (stack.Count > 0)
    {
        var box = stack[^1]; stack.RemoveAt(stack.Count - 1); solve.Step(box, stack);
    }
    Assert(list.SequenceEqual(Verifier.Oracle(n)) && list.Count == (n >= 73 ? 1 : 0), "oracle " + n);
}
foreach (int max in new[] { 72,73,1000,5000 })
{
    List<Candidate> hits=[];
    var solve=new Search(hits.Add,residues:false,productBands:true);
    var remaining=Search.Plan(max).ToList();
    while (remaining.Count>0)
    {
        var box=remaining[^1]; remaining.RemoveAt(remaining.Count-1);
        solve.Step(box,remaining);
    }
    Assert(hits.SequenceEqual(Verifier.Oracle(max)) && solve.Stats.ContainsKey("product band"),
        "product band "+max);
}
{
    List<Candidate> hits = [];
    var solve = new Search(hits.Add);
    var box = new Box(17,99,[new(10,10),new(2,9),new(2,9),new(1,9)],2);
    var rho = RankDigits.Density(22,99);
    Assert(solve.ProductBand(box,10,25,2,25,1,8,rho,rho)
        && hits.SequenceEqual(new[]{new Candidate(10,73,37,21,12)}), "product band exact rank");
}
int rows = 0;
foreach (var line in File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1))
{
    var f = line.Split(',').Skip(1).Select(long.Parse).ToArray();
    long b = f[0], a = f[1], c = f[2], d = f[3];
    var list = new List<Candidate>();
    var solver = new Search(list.Add);
    var stack = new List<Box> { new(17, Max, [new(b - 2, b + 2), new(a - 1, a + 1), new(c - 2, c + 2), new(d, d)], 2) };
    while (stack.Count != 0)
    {
        var box = stack[^1]; stack.RemoveAt(stack.Count - 1); solver.Step(box, stack);
    }
    Assert(list.Contains(new(b, f[5], f[6], f[7], f[8])) && f[9] != f[7], "legacy " + b);
    var direct=new List<Candidate>();
    var productSolver=new Search(direct.Add,residues:false,productBands:true);
    var leaf=new Box(17,Max,[new(b,b),new(a,a),new(c,c),new(d,d)],2);
    productSolver.Step(leaf,stack);
    while (stack.Count>0)
    {
        var part=stack[^1]; stack.RemoveAt(stack.Count-1); productSolver.Step(part,stack);
    }
    Assert(productSolver.Stats.ContainsKey("product band") &&
        direct.SequenceEqual(new[]{new Candidate(b,f[5],f[6],f[7],f[8])}),"product control "+b);
    if (args.Contains("--primecount"))
    {
        var result = new Verifier(default).Verify(new(b, f[5], f[6], f[7], f[8]));
        Assert(result.State == "rejected" && result.PiP == f[9] && result.PiQ > 0, "legacy rank " + b);
    }
    rows++;
}
Assert(rows == 21);
foreach (var box in Search.Plan(Max))
{
    var pending = new List<Box> { box };
    var search = new Search(_ => { });
    for (int i = 0; i < 10 && pending.Count > 0; i++)
    {
        int index = rnd.Next(pending.Count);
        var current = pending[index];
        pending.RemoveAt(index);
        search.Step(current, pending);
    }
}
for (int i = 0; i < 1000; i++)
{
    long x = rnd.NextInt64(Limit + 1, Max);
    var outer = Bounds.Rank(x);
    var inner = Bounds.Analytic(x);
    Assert(outer.Low <= inner.Low && outer.High >= inner.High, "cached interval " + x);
}
var tmp = Directory.CreateTempSubdirectory().FullName;
string file = Path.Combine(tmp, "state.db");
using (var ledger = new Ledger(file))
{
    ledger.Plan(100000); ledger.Run(1, new CancellationTokenSource(60));
    Assert(ledger.Status().Contains("pending"));
}
using (var ledger = new Ledger(file))
{
    ledger.Plan(null); ledger.Run(2, new()); ledger.Export(tmp);
    Assert(!ledger.Status().Contains("pending") && ledger.Status().Contains("control=1"));
    Assert(File.ReadAllLines(Path.Combine(tmp, "solutions.csv")).Length == 2);
}
if (args.Contains("--primecount"))
{
    var verifier = new Verifier(default);
    foreach (bool second in new[] { false, true })
        foreach (var (prime, rank) in new[] { (47443093, 2856725), (699758791, 36241048) })
            Assert(verifier.Count(prime, second) == rank && verifier.Count(prime - 1, second) == rank - 1);
    Assert(verifier.Count(1000000000, true) == 50847534 && verifier.Count(1000000000000) == 37607912018);
}
LatticeTests.Run();
if (args.Contains("--snapshot"))
{
    string source = args[Array.IndexOf(args, "--snapshot") + 1];
    string copy = Path.Combine(tmp, "copy.db");
    using (var original = new Microsoft.Data.Sqlite.SqliteConnection(
        new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = source, Mode = Microsoft.Data.Sqlite.SqliteOpenMode.ReadOnly }.ToString()))
    using (var backup = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=" + copy))
    {
        original.Open(); backup.Open();
        original.BackupDatabase(backup);
        using var select = backup.CreateCommand();
        select.CommandText = "SELECT b,p,q,n,m FROM hits";
        using var reader = select.ExecuteReader();
        int replayed = 0;
        while (reader.Read())
        {
            long b = reader.GetInt64(0), p = reader.GetInt64(1);
            if (p < 17) continue;
            var candidate = new Candidate(b, p, reader.GetInt64(2), reader.GetInt64(3), reader.GetInt64(4));
            var digits = Digits(p, b).Reverse().ToArray();
            // Keep the replay local even for very large bases or long digit vectors.
            Range64 Near(long v, int width, int min = 1) =>
                new(Math.Max(min, v-width), Math.Min(b-1, v+width));
            Range64[] axes = digits.Length == 2
                ? [new(b,b), Near(digits[0],300,2), Near(digits[1],100,2), new(1,b-2)]
                : [new(b,b), .. digits.SkipLast(1).Select((v,i) => Near(v, i<digits.Length-4 ? 0 : 3)),
                    Near(digits[^1],16)];
            int seen = 0;
            var search = new Search(hit => { if (hit == candidate) seen++; });
            List<Box> pending = [new(17,Max,axes,digits.Length)];
            while (pending.Count > 0)
            {
                var part = pending[^1];
                pending.RemoveAt(pending.Count-1);
                search.Step(part,pending);
            }
            Assert(seen == 1, "snapshot candidate " + candidate);
            replayed++;
        }
        Console.WriteLine($"Replayed {replayed} checkpoint candidates");
    }
    using var replica = new Ledger(copy);
    Console.WriteLine("Snapshot " + replica.Status());
    replica.Plan(null);
    replica.Run(2, new CancellationTokenSource(TimeSpan.FromSeconds(10)));
    Assert(!replica.Status().Contains("running") && !replica.Status().Contains("error"), "snapshot resume");
}
string config = Path.Combine(tmp, "threads.txt");
File.WriteAllText(config, "1");
for (int n = Environment.ProcessorCount; n > 0; n--)
{
    WorkerSetting.Write(n, config);
    Assert(WorkerSetting.Read(0, config) == n);
}
if (Environment.ProcessorCount > 1)
{
    using var adjustable = new Ledger(Path.Combine(tmp, "workers.db"));
    adjustable.Plan(Max);
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
    bool Started(int workers)
    {
        // Poll without blocking the next worker log append on Windows.
        using var stream = File.Open(Path.Combine(tmp, "search.log"), FileMode.Open,
            FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Split('\n').LastOrDefault(line => line.Contains("start threads="))
            ?.Contains($"threads={workers} engine=") == true;
    }
    var task = Task.Run(() => adjustable.RunAdjustable(1, timeout.Token, config));
    try
    {
        foreach (int workers in new[] { 1, 2, 1 })
        {
            WorkerSetting.Write(workers, config);
            while (!Started(workers))
                await Task.Delay(100, timeout.Token);
            await Task.Delay(250, timeout.Token);
        }
    }
    finally { timeout.Cancel(); await task; }
    Assert(!adjustable.Status().Contains("running") && !adjustable.Status().Contains("error"));
}
if (args.Contains("--benchmark"))
{
    LatticeTests.Benchmark(1000000);
    LatticeTests.Benchmark(10000000);
    LatticeTests.Benchmark(100000000);
}
Console.WriteLine("OK");
