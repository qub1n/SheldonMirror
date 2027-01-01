using MirrorStats;
using System.Numerics;

class CheckTray
{
    static void Check(bool ok)
    {
        if (!ok) throw new Exception("Statistics assertion failed");
    }

    [STAThread]
    static void Main(string[] args)
    {
        var best = new Hit("rejected", 1452836, 375594483631, 82421097641,
            14666381775, 3421438875, 14666385752, 3421438724, "test");
        var last = new Hit("rejected", 1381414, 70533439, 112343493601,
            4147575, 4604252865, 4147656, 4604246108, "test");
        Check(best.Score is > 1.1967e-14 and < 1.1968e-14);
        Check(Hit.CompareRejected(best, last) < 0);
        Check(Hit.CompareRejected(last, best with { PiQ = null }) < 0);
        Check(Hit.CompareRejected(best, best with { M = best.PiQ!.Value }) > 0);
        var rates = new RateWindow();
        var root = new MirrorStats.Region(100, 999, 2, [new Axis(1, 100), new Axis(1, 10)]);
        var first = new Job("id", "running", 100, root, root, 1000);
        Snapshot Sample(long count, BigInteger remaining) =>
            new([first with { Boxes = count, Remaining = remaining }], count, 0, [], [], 0);
        Check(rates.Measure(Sample(100, 1000), 0, 1).Speed == null);
        var s = rates.Measure(Sample(500, 800), 10, 1);
        Check(s.Speed == 40 && s.Jobs[0].Seconds == 40 && s.Jobs[0].BasisPoints == 2000);
        Check(rates.Measure(Sample(500, 800), 11, 2).Speed == null);
        Check(rates.Measure(Sample(500, 800), 20, 2).Jobs[0].Seconds == null);
        Check(rates.Measure(Sample(500, 800), 21, 0).Speed == 0);
        Check(rates.Measure(Sample(500, 800), 22, 1).Speed == null);
        Check(StatisticsForm.SkipCoverage(true,null) == "100 %");
        Check(StatisticsForm.SkipCoverage(false,99.999999999999m) == "99,9999 %");
        Check(StatisticsForm.SkipCoverage(false,0.000000000004123m) == "4,12×10⁻¹² %");
        if (args is ["--dmin", var png, ..])
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            using var stats = new StatisticsForm(args.Length > 2 ? args[2] : "", showSkips: true);
            stats.Opacity = 0;
            stats.ShowInTaskbar = false;
            stats.Show();
            var pages = stats.Controls[0].Controls.OfType<TabControl>().Single();
            Check(pages.SelectedIndex == 2);
            var panel = pages.SelectedTab!.Controls[0];
            var grid = panel.Controls.OfType<DataGridView>().Single();
            var report = SkipReport.Read(Path.Combine(SkipReport.DefaultFolder, "dmin.json"));
            int small = report.Bands(false,false).Count();
            string wide = Path.Combine(SkipReport.DefaultFolder,WideReport.FileName);
            var bands = File.Exists(wide) ? WideReport.Read(wide).Bands : [];
            Check(report.Complete && grid.RowCount == small+bands.Count);
            for (int i=0;i<bands.Count;i++)
                if (!bands[i].Complete && bands[i].Best is { D: > 0 })
                    Check(grid[1,small+i].Value!.ToString()!.StartsWith("≤"));
            Check(grid[1,0].Value?.ToString() == "0");
            Check(grid[3,0].Value?.ToString() == "100 %");
            if (args.Length > 2)
            {
                var service = WideReport.Read(Path.Combine(args[2]+".dmin",WideReport.FileName));
                for (int i=0;i<service.Bands.Count;i++)
                {
                    Check(grid[3,small+i].Value!.ToString()!.EndsWith('%'));
                    Check(grid[4,small+i].Value!.ToString()!.EndsWith('%'));
                    var b = service.Bands[i];
                    Check(b.ActiveBudget <= b.Budget && b.AfterCuts is >= 0 and <= 100);
                    Check(grid[6,small+i].Value!.ToString()==b.ActiveBudget?.ToString("N0",System.Globalization.CultureInfo.GetCultureInfo("cs-CZ")));
                }
            }
            var options = panel.Controls[0].Controls.OfType<CheckBox>().ToList();
            Check(options.Count == 2);
            foreach (var box in options) box.Checked = true;
            Check(grid[1,0].Value!.ToString()!.StartsWith(">"));
            foreach (var box in options) box.Checked = false;
            stats.PerformLayout();
            using var screenshot = new Bitmap(stats.Width, stats.Height);
            stats.DrawToBitmap(screenshot, new System.Drawing.Rectangle(System.Drawing.Point.Empty,stats.Size));
            screenshot.Save(png, System.Drawing.Imaging.ImageFormat.Png);
            Console.WriteLine("D_min tray OK");
            return;
        }
        if (args.Length == 0) { Console.WriteLine("OK"); return; }
        Application.SetHighDpiMode(HighDpiMode.SystemAware); Application.EnableVisualStyles();
        rates = new RateWindow();
        var data = Snapshot.Read(args[0], 0, false);
        Check(data.Jobs.All(j => j.BasisPoints is >= 0 and <= 10000));
        Check(data.Hits.Count == Math.Min(data.HitCount, Snapshot.PageSize));
        rates.Measure(data, 0, 1);
        Thread.Sleep(8100);
        s = rates.Measure(Snapshot.Read(args[0], 0, false), 8.1, 1);
        Console.WriteLine($"Read {s.Jobs.Count} jobs, {s.HitCount} candidates, {s.Jobs.Count(j => j.Seconds.HasValue)} estimates");
        using var form = new StatisticsForm(args[0]);
        form.Opacity = 0; form.ShowInTaskbar = false; form.Show();
        _ = form.Handle;
        form.Render(s, true);
        if (args.Contains("--scores"))
        {
            var rejected = s.Hits.Where(h => h.State == "rejected").ToArray();
            Check(rejected.Length > 0 && rejected.All(h => h.Score.HasValue));
            Check(rejected.SequenceEqual(rejected.OrderBy(h => h.Score)));
            var tabs = form.Controls[0].Controls.OfType<TabControl>().Single();
            var grid = tabs.TabPages[0].Controls[0].Controls.OfType<DataGridView>().Single();
            Check(grid.ColumnCount == 11 && grid[2, s.Hits.IndexOf(rejected[0])].Value!.ToString()!.Contains('E'));
        }
        if (args.Contains("--mirrors"))
        {
            Check(s.Mirrors.Count > 0 && s.Mirrors.All(h => h.P < h.Q && h.N < h.M));
            var tabs = form.Controls[0].Controls.OfType<TabControl>().Single();
            tabs.SelectedIndex = 1;
            Check(tabs.SelectedTab!.Text.Contains("bez součinu"));
            foreach (var box in tabs.SelectedTab.Controls[0].Controls[0].Controls.OfType<CheckBox>()) box.Checked = true;
            var grid = tabs.SelectedTab.Controls[0].Controls.OfType<DataGridView>().Single();
            Check(grid.RowCount == s.Mirrors.Count && grid[1, 0].Value!.ToString()!.StartsWith("["));
        }
        form.PerformLayout();
        using var image = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(image, form.ClientRectangle with { Size = form.Size });
        image.Save(args[1], System.Drawing.Imaging.ImageFormat.Png);
        form.Render(s, false);
        Console.WriteLine("OK");
    }
}
