using System.Text.Json;

internal static class SkipCommand
{
    internal static int Wide(long max, string folder, TimeSpan time, string? db)
    {
        Directory.CreateDirectory(folder);
        using var owner = File.Open(Path.Combine(folder,"wide.lock"),FileMode.OpenOrCreate,FileAccess.Write,FileShare.None);
        var sweep = new SkipSweep(folder,max);
        if (db != null)
        {
            using var ledger = new Ledger(db,true);
            ledger.SeedSkips(sweep);
        }
        using var stop = new CancellationTokenSource(time);
        void Interrupt(object? sender, ConsoleCancelEventArgs e) { e.Cancel = true; stop.Cancel(); }
        Console.CancelKeyPress += Interrupt;
        try
        {
            sweep.Save();
            while (!stop.IsCancellationRequested && !sweep.Finished)
            {
                sweep.Advance(TimeSpan.FromMilliseconds(250),stop.Token);
                sweep.Save();
            }
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { sweep.Save(); }
        finally { Console.CancelKeyPress -= Interrupt; }
        foreach (var b in sweep.Report.Bands)
            Console.WriteLine($"{b.Low}..{b.High} {(b.Complete ? "done" : "pending")} K={b.ActiveBudget}/{b.Budget} afterCuts={b.AfterCuts}% coverage={b.Coverage}% boxes={b.Boxes} waiting={b.Waiting} best={b.Best}");
        return sweep.Finished ? 0 : 2;
    }

    internal static int Run(int max, int budget, string folder, TimeSpan? time)
    {
        Directory.CreateDirectory(folder);
        string file = Path.Combine(folder, "dmin.json");
        string checkpoint = Path.Combine(folder, $"pending-{max}-{budget}.json");
        using var owner = File.Open(Path.Combine(folder,"dmin.lock"), FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
        var state = File.Exists(checkpoint) ? SkipReport.Read(checkpoint)
            : new SkipReport(SkipReport.Format,max,budget,2,false,[]);
        if (state.Max != max || state.Budget != budget || state.Complete)
            throw new InvalidDataException("Nesouhlasí parametry checkpointu.");
        var clock = Stopwatch.StartNew();
        using var stop = new CancellationTokenSource();
        if (time.HasValue) stop.CancelAfter(time.Value);
        void Interrupt(object? sender, ConsoleCancelEventArgs e) { e.Cancel = true; stop.Cancel(); }
        Console.CancelKeyPress += Interrupt;
        var buffer = new List<SkipHit>();
        long saved = 0;
        int next = state.NextBase;
        void Write(string path, bool complete)
        {
            using (var stream = File.Create(path+".tmp"))
                JsonSerializer.Serialize(stream,state with { NextBase=next, Complete=complete });
            File.Move(path+".tmp",path,true);
        }
        try
        {
            var scan = new MinimumSkips(max,budget,stop.Token);
            scan.Scan(buffer.Add,next,b =>
            {
                if (buffer.Count != 0) { state.Hits.AddRange(buffer); buffer.Clear(); }
                next = b+1;
                if (clock.ElapsedMilliseconds - saved < 3000) return;
                Write(checkpoint,false);
                saved = clock.ElapsedMilliseconds;
            });
            Write(file,true);
            File.Delete(checkpoint);
            Console.WriteLine($"D_min: {state.Hits.Count} candidates, {clock.Elapsed}, {file}");
            foreach (var (lo,hi,best) in state.Bands(false,false))
                Console.WriteLine($"{lo}..{hi}: {best?.ToString() ?? $">{budget}"}");
            return 0;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            Write(checkpoint,false);
            Console.WriteLine($"pending b={next}, {checkpoint}");
            return 2;
        }
        finally { Console.CancelKeyPress -= Interrupt; }
    }
}
