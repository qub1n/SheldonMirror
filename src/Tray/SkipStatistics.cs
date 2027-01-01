internal sealed partial class StatisticsForm
{
    readonly TabPage skipTab = new("Minimum vynechání");
    readonly Label skipTitle = TextLabel("", 9.5f);
    readonly Grid skips = new();
    readonly Panel plot = new() { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(20,4,20,4) };
    readonly List<(long Low,long? D,bool Known)> points = [];
    static readonly Color boundColor = Color.FromArgb(153,89,13);
    readonly CheckBox keep73 = new() { Text = "Zachovat 73", AutoSize = true, Anchor = AnchorStyles.Right };
    readonly CheckBox omit73 = new() { Text = "Skrýt 73 ↔ 37", AutoSize = true, Anchor = AnchorStyles.Right };
    (DateTime Local, DateTime Wide, DateTime Service)? lastReport;
    List<SkipBand> wideBands = [];
    SkipReport? skipReport;

    void AddSkipTab(TabControl tabs, TableLayoutPanel layout, bool selected)
    {
        tabs.TabPages.Add(skipTab);
        plot.Resize += (_,_) => plot.Invalidate();
        plot.Paint += (_,e) => DrawSkips(e.Graphics);
        layout.Controls.Add(plot,0,2);
        var panel = MakeLayout(1, 36, -100, 26);
        var bar = MakeLayout(3, -100);
        bar.Padding = new Padding(7,0,6,0);
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.Controls.Add(skipTitle,0,0);
        bar.Controls.Add(keep73,1,0);
        bar.Controls.Add(omit73,2,0);
        panel.Controls.Add(bar,0,0);
        skips.Add("max(p, q)",127,false);
        skips.Add("D min",114);
        skips.Add("Stav",93,false);
        skips.Add("Po řezech",132);
        skips.Add("Celkem",128);
        skips.Add("Boxy",117);
        skips.Add("Aktivní K",105);
        skips.Add("Základ",135);
        foreach (string name in new[] { "p", "q", "π(p)", "n", "π(q)", "m" }) skips.Add(name,name == "p" ? 177 : 222);
        skips.Columns[1].ToolTipText = "Minimum vynechaných prvočísel. Pouze nula odpovídá skutečným pořadím.";
        skips.Add("Původní K",114);
        skips.Columns[10].ToolTipText = "Požadované pořadí p podle součinu číslic";
        skips.Columns[12].ToolTipText = "Požadované pořadí q po obrácení číslic n";
        skips.Columns[3].ToolTipText = "Pokrytí prostoru po prvních osmi úrovních řezů dvojciferných větví. Delší zápisy se započítávají celé.";
        skips.Columns[4].ToolTipText = "Pokrytí celého původního prostoru této dekády včetně úvodních řezů.";
        skips.Columns[5].ToolTipText = "Zpracované boxy D min. Při souběhu se ukazuje postup služby.";
        skips.Columns[6].ToolTipText = "Limit vynechání pro další hledání. Zohledňuje i variantu Zachovat 73.";
        skips.Columns[1].Frozen = true;
        panel.Controls.Add(skips,0,1);
        var note = TextLabel("Po řezech se měří pokrytí zúženého prostoru. Celkem zahrnuje i úvodní řezy. Procenta neodhadují dobu výpočtu.",9);
        note.Padding = new Padding(6,0,0,0);
        panel.Controls.Add(note,0,2);
        skipTab.Controls.Add(panel);
        keep73.CheckedChanged += (_,_) => RenderSkips();
        omit73.CheckedChanged += (_,_) => RenderSkips();
        void SelectTab()
        {
            bool active = tabs.SelectedTab == skipTab;
            layout.RowStyles[1].Height = active ? 0 : 110;
            layout.RowStyles[2].Height = active ? 120 : 0;
            layout.RowStyles[3].Height = active ? 0 : 40;
            layout.RowStyles[4].Height = active ? 0 : 60;
            layout.RowStyles[5].Height = active ? 0 : 30;
            layout.RowStyles[6].Height = active ? 75 : 40;
            if (active) RefreshSkips();
        }
        tabs.SelectedIndexChanged += (_,_) => SelectTab();
        if (selected) { tabs.SelectedTab = skipTab; SelectTab(); }
    }

    void RefreshSkips()
    {
        string file = Path.Combine(SkipReport.DefaultFolder,"dmin.json");
        string local = Path.Combine(SkipReport.DefaultFolder,WideReport.FileName);
        string service = Path.Combine(database+".dmin",WideReport.FileName);
        try
        {
            var stamp = (File.GetLastWriteTimeUtc(file),File.GetLastWriteTimeUtc(local),File.GetLastWriteTimeUtc(service));
            if (lastReport == stamp) return;
            if (lastReport?.Local != stamp.Item1)
                skipReport = File.Exists(file) ? SkipReport.Read(file) : null;
            wideBands = [];
            foreach (var path in new[] { service,local })
                if (File.Exists(path)) wideBands.AddRange(WideReport.Read(path).Bands);
            lastReport = stamp;
            RenderSkips();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
            System.Text.Json.JsonException or InvalidDataException)
        {
            lastReport = null;
            skipReport = null;
            wideBands = [];
            points.Clear();
            plot.Invalidate();
            skips.UpdateRows([]);
            skipTitle.Text = "Nelze načíst výsledky D min · " + ex.Message;
        }
    }

    internal static string SkipCoverage(bool complete,decimal? coverage)
    {
        if (complete) return "100 %";
        if (coverage is null or < 0 or >= 100) return "—";
        if (coverage == 0) return "0 %";
        if (coverage < 0.001m)
        {
            int exponent = 0;
            decimal mantissa = coverage.Value;
            while (mantissa < 1) { mantissa *= 10; exponent++; }
            string power = new(exponent.ToString().Select(c => "⁰¹²³⁴⁵⁶⁷⁸⁹"[c-'0']).ToArray());
            return (decimal.Floor(mantissa*100)/100).ToString("0.00",Czech)+"×10⁻"+power+" %";
        }
        // Truncate before formatting. Even a single pending point keeps a
        // nearly finished band below 100%.
        decimal scale = coverage < 0.01m ? 1_000_000 : 10_000;
        return (decimal.Floor(coverage.Value*scale)/scale).ToString("0.00####",Czech)+" %";
    }

    void RenderSkips()
    {
        points.Clear();
        var rows = new List<string[]>();
        int exact = 0;
        void Add(long lo,long hi,SkipHit? h,int k,bool complete,string count,SkipBand? band = null)
        {
            bool known = h != null && (h.D == 0 || complete && h.D <= k);
            if (known) exact++;
            string value = known ? N(h!.D) : h == null ? (complete ? "> "+N(k) : "—")
                : (complete ? $">{N(k)}, " : "") + "≤ "+N(h.D);
            points.Add((lo,h?.D,known));
            string state = known ? "Minimum" : complete ? "Mez" : "Průběžné";
            string[] digits = h == null ? ["—","—","—","—","—","—","—"]
                : [N(h.B),N(h.P),N(h.Q),N(h.PiP),N(h.N),N(h.PiQ),N(h.M)];
            rows.Add([Interval(lo,hi),value,state,SkipCoverage(complete,band?.AfterCuts),
                SkipCoverage(complete,band?.Coverage),count,N(band?.ActiveBudget ?? k),..digits,N(k)]);
        }
        if (skipReport is { Complete:true } report)
            foreach (var (lo,hi,h) in report.Bands(keep73.Checked,omit73.Checked))
                Add(lo,hi,h,report.Budget,true,"síto");
        foreach (var group in wideBands.GroupBy(b => (b.Low,b.High)).OrderBy(g => g.Key.Low))
        {
            var b = group.FirstOrDefault(b => b.Complete) ?? group.First();
            var best = group.Select(r => keep73.Checked ? r.Preserved : r.Best).OfType<SkipHit>().MinBy(h => h.D);
            Add(b.Low,b.High,best,b.Budget,b.Complete,N(b.Boxes),b);
        }
        skipTitle.Text = rows.Count == 0 ? "Výsledky zatím chybí."
            : $"Přesná minima {exact} z {rows.Count}";
        if (lastReport is { } updated && updated.Service.Year > 1601)
            skipTitle.Text += $"   ·   Poslední zápis služby {updated.Service.ToLocalTime():dd. MM. HH:mm:ss}";
        skips.UpdateRows(rows);
        plot.Invalidate();
        for (int i=0; i<rows.Count; i++)
        {
            var color = rows[i][2] == "Minimum" ? Accent : boundColor;
            skips[1,i].Style.ForeColor = skips[1,i].Style.SelectionForeColor = color;
            skips[6,i].ToolTipText = $"Původní limit {rows[i][14]} · aktuální limit {rows[i][6]}";
            skips[6,i].Style.ForeColor = skips[6,i].Style.SelectionForeColor =
                rows[i][6] != rows[i][14] ? Accent : Ink;
        }
    }

    void DrawSkips(Graphics g)
    {
        if (points.Count == 0) return;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        float s = Math.Min(DeviceDpi/96f,plot.Height/110f);
        if (s <= 0) return;
        g.ScaleTransform(s,s);
        using var font = new Font("Segoe UI",12,GraphicsUnit.Pixel);
        using var ink = new SolidBrush(Ink);
        using var exact = new SolidBrush(Accent);
        using var upper = new SolidBrush(boundColor);
        using var line = new Pen(Accent,1.7f);
        using var grid = new Pen(Color.FromArgb(221,230,237));
        float width = plot.Width/s;
        g.DrawString("D min + 1",font,ink,10,5);
        g.DrawString("●  Minimum",font,exact,10,33);
        g.DrawString("▼  Horní mez",font,upper,10,55);
        g.DrawString("X = 10ᵏ",font,ink,10,84);
        int top = Math.Max(2,(int)Math.Ceiling(Math.Log10(1d + points.Max(p => p.D ?? 0))));
        float Y(double log) => 78 - (float)(log/top)*65;
        for (int i=0;i<=top;i+=Math.Max(1,(top+2)/3))
        {
            float y = Y(i);
            g.DrawLine(grid,141,y,width-14,y);
            g.DrawString(i==0 ? "1" : $"10^{i}",font,ink,99,y-8);
        }
        PointF? prev = null;
        for (int i=0;i<points.Count;i++)
        {
            var p = points[i];
            float x = 151+(width-178)*i/Math.Max(1,points.Count-1);
            string label = (p.Low.ToString().Length-1).ToString();
            g.DrawString(label,font,ink,x-g.MeasureString(label,font).Width/2,87);
            if (p.D == null) { prev = null; continue; }
            float y = Y(Math.Log10(1d+p.D.Value));
            if (p.Known)
            {
                if (prev.HasValue) g.DrawLine(line,prev.Value,new PointF(x,y));
                g.FillEllipse(exact,x-4,y-4,8,8);
                prev = new PointF(x,y);
            }
            else
            {
                g.FillPolygon(upper,new PointF[] {new(x-5,y-4),new(x+5,y-4),new(x,y+5)});
                prev = null;
            }
        }
    }
}
