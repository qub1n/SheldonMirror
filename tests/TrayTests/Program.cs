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
