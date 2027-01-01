using System.ServiceProcess;

class Program
{
    static int Main(string[] args)
    {
        try
        {
            string? Option(string name)
            {
                int i = Array.IndexOf(args, "--" + name);
                return i < 0 ? null : args[i + 1];
            }
            string mode = args.FirstOrDefault() ?? "help";
            string path = Option("db") ?? "search.db";
            long? max = Option("max") is { } raw ? long.Parse(raw) : null;
            int threads = int.Parse(Option("threads") ?? "1");
            if (mode == "service" && OperatingSystem.IsWindows())
            {
                ServiceBase.Run(new MirrorService(path, threads)); return 0;
            }
            if (threads < 1 || threads > Environment.ProcessorCount) throw new ArgumentException("threads");
            if (mode == "dmin-wide")
            {
                LowPriority();
                return SkipCommand.Wide(max ?? Max, Option("out") ?? SkipReport.DefaultFolder,
                    TimeSpan.Parse(Option("time-limit") ?? "00:00:15"), Option("db"));
            }
            if (mode == "dmin")
            {
                LowPriority();
                return SkipCommand.Run(checked((int)(max ?? 9_999_999)),
                    int.Parse(Option("max-skip") ?? "1000"), Option("out") ?? SkipReport.DefaultFolder,
                    Option("time-limit") is { } time ? TimeSpan.Parse(time) : null);
            }
            if (mode == "oracle")
            {
                foreach (var c in Verifier.Oracle((int)(max ?? 5000))) Console.WriteLine(c);
                return 0;
            }
            if (mode == "verify")
            {
                long b = long.Parse(Option("base")!), p = long.Parse(Option("p")!), q = long.Parse(Option("q")!);
                if (b < 2 || p < 2 || p > Max) throw new ArgumentException();
                var n = Product(p, b);
                var c = new Candidate(b, p, q, n, (long)Reverse(n, b));
                var result = new Verifier(default).Verify(c);
                Console.WriteLine($"{c} {result}");
                return result.State is "confirmed" or "control" ? 0 : 1;
            }
            if (mode is "status" or "export")
            {
                using var read = new Ledger(path, true);
                if (mode == "export") read.Export(Option("out") ?? "results");
                Console.WriteLine(read.Status()); return 0;
            }
            if (mode is not ("plan" or "search" or "resume" or "benchmark"))
            {
                Console.WriteLine("dmin [--max N] [--max-skip K] [--out DIR] [--time-limit hh:mm:ss]");
                Console.WriteLine("dmin-wide [--max N] [--db PATH] [--out DIR] [--time-limit hh:mm:ss]");
                Console.WriteLine("plan|search|resume|status|export|verify|oracle|benchmark [--db PATH] [--max N] [--threads N] [--time-limit hh:mm:ss] [--stop-on-first] [--mirrors-only]");
                return 2;
            }
            if (mode == "benchmark")
            {
                max ??= 1000000; path = Path.Combine(Directory.CreateTempSubdirectory().FullName, "benchmark.db");
                Console.WriteLine(path);
            }
            if (mode == "resume" && !File.Exists(path)) throw new FileNotFoundException(path);
            LowPriority();
            var timer = Stopwatch.StartNew();
            using var db = new Ledger(path);
            db.Plan(max);
            if (mode == "plan") { Console.WriteLine(db.Status()); return 0; }
            using var stop = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };
            if (Option("time-limit") is { } limit) stop.CancelAfter(TimeSpan.Parse(limit));
            if (args.Contains("--mirrors-only")) db.RunMirrors(threads,stop.Token);
            else db.Run(threads, stop, args.Contains("--stop-on-first"), args.Contains("--dmin"));
            Console.WriteLine($"elapsed={timer.Elapsed} peak={Process.GetCurrentProcess().PeakWorkingSet64}");
            return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }
    public static void LowPriority()
    {
        if (OperatingSystem.IsWindows()) Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Idle;
    }
}

[System.Runtime.Versioning.SupportedOSPlatform("windows")]
sealed class MirrorService : ServiceBase
{
    readonly string path;
    readonly int threads;
    CancellationTokenSource stop = new();
    Task? work;
    public MirrorService(string db, int workers)
    {
        ServiceName = "SheldonMirror"; AutoLog = false; CanShutdown = true;
        path = db; threads = workers;
    }
    protected override void OnStart(string[] args)
    {
        Program.LowPriority();
        work = Task.Factory.StartNew(() =>
        {
            try
            {
                using var ledger = new Ledger(path);
                ledger.Plan(null);
                ledger.RunAdjustable(threads, stop.Token, WorkerSetting.FileName);
            }
            catch (Exception e)
            {
                ExitCode = 1;
                File.AppendAllText(path + ".log", $"{DateTimeOffset.Now:O} {e}\n");
            }
        }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        _ = work.ContinueWith(_ => { if (!stop.IsCancellationRequested) Stop(); });
    }
    protected override void OnStop() { stop.Cancel(); work?.Wait(TimeSpan.FromSeconds(15)); }
    protected override void OnShutdown() => OnStop();
}
