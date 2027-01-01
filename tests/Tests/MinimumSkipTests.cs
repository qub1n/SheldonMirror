using static Numbers;

static class MinimumSkipTests
{
    static List<SkipHit> Oracle(int max, int budget)
    {
        int[] ranks = new int[max+1];
        for (int i=2; i<=max; i++)
        {
            bool prime = true;
            for (int j=2; j*j<=i; j++)
                if (i%j==0) { prime=false; break; }
            ranks[i]=ranks[i-1]+(prime?1:0);
        }
        var result = new List<SkipHit>();
        for (int p=2; p<=max; p++)
        {
            if (ranks[p]==ranks[p-1]) continue;
            for (int b=2; b<p; b++)
            {
                int n=(int)Product(p,b), q=(int)Reverse(p,b), m=(int)Reverse(n,b);
                if (q<2 || q>max || ranks[q]==ranks[q-1] || new[]{p,q,n,m}.Distinct().Count()!=4) continue;
                int i=ranks[p], j=ranks[q];
                int skipP=i-n, skipQ=j-m, cost=Math.Max(skipP,skipQ);
                if (cost>budget || Math.Min(skipP,skipQ)<0) continue;
                int gap=Math.Abs(i-j), wanted=Math.Abs(n-m);
                if (wanted>gap || (p<q)!=(n<m)) continue;
                // Delete at the latest possible positions strictly before each endpoint.
                int first=Math.Min(skipP,skipQ), second=gap-wanted;
                bool keep=(first==0 || Math.Min(i,j)-first>21) && (second==0 || Math.Max(i,j)-second>21);
                result.Add(new(b,p,q,n,m,i,j,cost,keep));
            }
        }
        return result;
    }

    public static void Run()
    {
        foreach (var (max,k) in new[]{(5,0),(72,9),(73,0),(127,12),(128,17),(421,17),(743,48),(1100,100),(5000,50)})
        {
            var found = new List<SkipHit>();
            var search = new MinimumSkips(max,k);
            search.Scan(found.Add);
            var expected=Oracle(max,k);
            if (found.Count!=expected.Count || !found.ToHashSet().SetEquals(expected))
                throw new Exception($"D_min oracle {max}/{k}");
            if (max >= 17)
            {
                var wide = new List<SkipHit>();
                SkipSweep.ScanBand(SkipSweep.Plan(17,max,k),wide.Add);
                var reference = expected.Where(h => h.P >= 17).ToList();
                if (wide.Count != reference.Count || !wide.ToHashSet().SetEquals(reference))
                    throw new Exception($"Wide D_min {max}/{k}: {wide.Count}/{reference.Count} missing {reference.Except(wide).FirstOrDefault()}");
            }
            var tail = new List<SkipHit>();
            search.Scan(tail.Add,11);
            if (!tail.SequenceEqual(found.Where(h=>h.B>=11))) throw new Exception("D_min resume");
        }
        var rows = new List<SkipHit>();
        new MinimumSkips(1000,50).Scan(rows.Add);
        var report=new SkipReport(SkipReport.Format,1000,50,100,true,rows);
        if (report.Bands(false,false).First().Best?.D!=0 || report.Bands(false,true).First().Best?.D!=9 ||
            report.Bands(true,true).First().Best!=null || report.Bands(true,false).Skip(1).First().Best?.D!=17)
            throw new Exception("D_min controls");

        var larger = new List<SkipHit>();
        new MinimumSkips(100_000,1000).Scan(larger.Add);
        foreach (var (lo,hi) in new[] { (17,99),(100,999),(1000,9999),(10000,99999) })
        {
            var band = SkipSweep.Plan(lo,hi,1000);
            var all = larger.Where(h => h.P >= 17 && Math.Max(h.P,h.Q)>=lo && Math.Max(h.P,h.Q)<=hi).ToList();
            var kept = all.Where(h => h.Keeps73).ToList();
            if (lo == 100)
            {
                band.Offer(all.MinBy(h=>h.D)!);
                if (band.ActiveBudget != 1000) throw new Exception("Premature narrowing of preserved search");
            }
            int previous = band.ActiveBudget;
            while (!band.Complete)
            {
                band = SkipSweep.ProcessBand(band,TimeSpan.FromMilliseconds(20),default);
                if (band.ActiveBudget > previous) throw new Exception("D_min widened during bounded pass");
                previous = band.ActiveBudget;
            }
            if (band.Best?.D != all.MinBy(h=>h.D)?.D || band.Preserved?.D != kept.MinBy(h=>h.D)?.D ||
                band.ActiveBudget != (band.Preserved?.D ?? 1000))
                throw new Exception($"Dynamic D_min lost optimum in {lo}..{hi}");
        }
        foreach (var (lo,hi) in new[] { (5001,19000),(19001,100000) })
        {
            var wide = new List<SkipHit>();
            SkipSweep.ScanBand(SkipSweep.Plan(lo,hi,1000),wide.Add);
            if (!wide.ToHashSet().SetEquals(larger.Where(h => Math.Max(h.P,h.Q)>=lo && Math.Max(h.P,h.Q)<=hi)))
                throw new Exception("D_min wide interval");
        }
        string folder = Directory.CreateTempSubdirectory().FullName;
        var test = new SkipSweep(folder,Max);
        var witness = SkipHit.FromRanks(2737418672,205415934389,299840386707242683,
            8215049175,7646045600464851,8215126218,7646045603179699);
        if (witness is not { D: 2714848, Keeps73: true }) throw new Exception("D_min high rank");
        test.Offer(witness);
        if (test.Report.Bands.Any(b => b.Coverage != 0 || b.AfterCuts != 0 || b.ActiveBudget != b.Budget))
            throw new Exception("D_min initial volume");
        for (int i=0;i<9;i++) test.Advance(TimeSpan.Zero,default);
        test.Save();
        var resumed = new SkipSweep(folder,Max);
        if (!resumed.Report.Bands.SequenceEqual(test.Report.Bands) || resumed.Report.Bands.Count!=9 ||
            resumed.Report.Bands[^1].Best!=witness || resumed.Report.Bands.Any(b => b.Boxes!=1 || b.Complete))
            throw new Exception("D_min checkpoint");
        var old = resumed.Report.Bands[0];
        resumed.Offer(SkipHit.FromRanks(72783,3191465261,254347651,153208406,13903658,153211009,13904021)!);
        var narrowed = resumed.Report.Bands[0];
        if (narrowed.ActiveBudget != 2603 || narrowed.Budget != 10000 ||
            narrowed.Coverage != old.Coverage || narrowed.AfterCuts != old.AfterCuts)
            throw new Exception("D_min moving baseline");
        resumed.Advance(TimeSpan.Zero,default);
        resumed.Save();
        var saved = new SkipSweep(folder,Max).Report.Bands[0];
        if (saved.ActiveBudget!=2603 || saved.AfterCuts < narrowed.AfterCuts || saved.AfterCuts >= 100 ||
            saved.Coverage < narrowed.Coverage) throw new Exception("D_min bound after resume");
        File.AppendAllText(Path.Combine(folder,"frontier.bin"),"x");
        try { _ = new SkipSweep(folder,Max); throw new Exception("D_min corrupt checkpoint accepted"); }
        catch (InvalidDataException) { }
        ParallelBands();
    }

    static void ParallelBands()
    {
        string folder = Directory.CreateTempSubdirectory().FullName;
        const long high = 99_999_999_999;
        var sweep = new SkipSweep(folder,high);
        using var claimed = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var first = Task.Run(() => sweep.Advance(TimeSpan.Zero,default,low =>
        {
            if (low != SkipSweep.Start) throw new Exception("D_min first claim");
            claimed.Set();
            if (!release.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException();
        }));
        try
        {
            if (!claimed.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException();
            for (int i=0;i<3;i++)
                if (!sweep.Advance(TimeSpan.Zero,default,low =>
                    { if (low != 10_000_000_000) throw new Exception("D_min concurrent overlap"); }))
                    throw new Exception("D_min stalled");
            sweep.Save();
            var checkpoint = new SkipSweep(folder,high).Report;
            if (checkpoint.Bands[0].Boxes != 0 || checkpoint.Bands[0].Coverage != 0 ||
                checkpoint.Bands[1].Boxes != 3 || checkpoint.Bands[1].Coverage is not (> 0 and < 100))
                throw new Exception("D_min in-flight checkpoint");
        }
        finally { release.Set(); first.GetAwaiter().GetResult(); }
        var before = sweep.Report;
        if (before.Bands[0].Boxes != 1 || before.Bands[1].Boxes != 3) throw new Exception("D_min parallel counts");
        sweep.Save();
        if (!new SkipSweep(folder,high).Report.Bands.SequenceEqual(before.Bands))
            throw new Exception("D_min parallel resume");
    }
}
