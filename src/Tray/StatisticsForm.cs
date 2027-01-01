using System.Diagnostics;
using System.Globalization;
using System.ServiceProcess;
using MirrorStats;

internal sealed partial class StatisticsForm : Form
{
    static readonly Color Ink = Color.FromArgb(21, 40, 62), Muted = Color.FromArgb(72, 94, 115),
        Accent = Color.FromArgb(0, 112, 99), Paper = Color.FromArgb(241, 245, 249);
    static readonly CultureInfo Czech = CultureInfo.GetCultureInfo("cs-CZ");
    readonly Label status = TextLabel("", 10, true), jobsTitle = TextLabel("", 11, true),
        hitsTitle = TextLabel("", 11, true), footer = TextLabel("", 9), detail = TextLabel("", 9);
    readonly Label[] values = Enumerable.Range(0, 4).Select(_ => TextLabel("…", 16, true)).ToArray();
    readonly Label[] hints = Enumerable.Range(0, 4).Select(_ => TextLabel("", 9)).ToArray();
    readonly CheckBox all = new() { Text = "Všechny úlohy", AutoSize = true, Anchor = AnchorStyles.Right };
    readonly Button older = new() { Text = "Další ›", AutoSize = true, FlatStyle = FlatStyle.System };
    readonly Button newer = new() { Text = "‹ Předchozí", AutoSize = true, FlatStyle = FlatStyle.System };
    readonly Grid jobs = new(), hits = new(), mirrors = new();
    readonly TabPage strictTab = new("Sheldonovi kandidáti"), mirrorTab = new("Zrcadla bez součinu");
    readonly Label mirrorProgress = TextLabel("", 9.5f);
    readonly CheckBox closest = new() { Text = "Nejmenší odchylka první", AutoSize = true, Anchor = AnchorStyles.Right };
    readonly CheckBox radix = new() { Text = "Číslice v základu b", AutoSize = true, Anchor = AnchorStyles.Right };
    readonly System.Windows.Forms.Timer timer = new() { Interval = 2000 };
    readonly RateWindow rates = new();
    readonly string database;
    Snapshot? snapshot;
    bool reading, running;
    int page;
    readonly Stopwatch clock = Stopwatch.StartNew();

    sealed class Grid : DataGridView
    {
        public Grid()
        {
            DoubleBuffered = true;
            AllowUserToAddRows = AllowUserToDeleteRows = AllowUserToResizeRows = RowHeadersVisible = false;
            ReadOnly = true; MultiSelect = false; SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dock = DockStyle.Fill; Margin = Padding.Empty; BorderStyle = BorderStyle.None;
            BackgroundColor = Color.White; CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            GridColor = Paper; EnableHeadersVisualStyles = false;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = 30; RowTemplate.Height = 27;
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(222, 232, 240),
                ForeColor = Ink,
                SelectionBackColor = Color.FromArgb(222, 232, 240),
                SelectionForeColor = Ink,
                Padding = new Padding(6, 0, 6, 0),
                WrapMode = DataGridViewTriState.False
            };
            DefaultCellStyle = new DataGridViewCellStyle
            {
                ForeColor = Ink,
                SelectionForeColor = Ink,
                SelectionBackColor = Color.FromArgb(214, 243, 237),
                Padding = new Padding(6, 0, 6, 0)
            };
            AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 253);
            ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
        }
        public void Add(string name, int size, bool numeric = true)
        {
            var align = numeric ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
            var col = new DataGridViewTextBoxColumn
            {
                HeaderText = name,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                FillWeight = size,
                MinimumWidth = size,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            col.DefaultCellStyle.Alignment = col.HeaderCell.Style.Alignment = align;
            Columns.Add(col);
        }
        public void UpdateRows(List<string[]> data)
        {
            if (RowCount != data.Count) RowCount = data.Count;
            for (int r = 0; r < data.Count; r++)
                for (int c = 0; c < data[r].Length; c++)
                    if ((string?)this[c, r].Value != data[r][c]) this[c, r].Value = data[r][c];
        }
    }

    static Label TextLabel(string text, float size, bool bold = false) => new()
    {
        Text = text,
        AutoEllipsis = true,
        Dock = DockStyle.Fill,
        Margin = Padding.Empty,
        ForeColor = bold ? Ink : Muted,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular)
    };

    static TableLayoutPanel MakeLayout(int cols, params float[] heights)
    {
        var panel = new TableLayoutPanel
        {
            ColumnCount = cols,
            RowCount = heights.Length,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty
        };
        foreach (float height in heights)
            panel.RowStyles.Add(height < 0 ? new RowStyle(SizeType.Percent, -height) : new RowStyle(SizeType.Absolute, height));
        return panel;
    }

    public StatisticsForm(string path, bool showSkips = false)
    {
        database = path;
        Text = "SheldonMirror · Statistiky hledání";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Paper; ForeColor = Ink;
        ClientSize = new Size(showSkips ? 1430 : 1110, 822); MinimumSize = new Size(820, 610);
        var layout = MakeLayout(1, 56, 110, 0, 40, -60, 30, -40, 32);
        Controls.Add(layout);
        var head = MakeLayout(2, -100);
        head.BackColor = Ink; head.Padding = new Padding(20, 0, 20, 0);
        head.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        head.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var title = TextLabel("SheldonMirror   /   Statistiky hledání", 14, true);
        title.ForeColor = Color.White;
        status.ForeColor = Color.FromArgb(130, 234, 208);
        status.TextAlign = ContentAlignment.MiddleRight;
        head.Controls.Add(title, 0, 0); head.Controls.Add(status, 1, 0);
        layout.Controls.Add(head, 0, 0);

        var metrics = MakeLayout(4, -100);
        metrics.Padding = new Padding(15, 14, 15, 2);
        string[] labels = ["Dokončené úlohy", "Prohledané boxy", "Rychlost hledání", "Zbývá aktivním úlohám"];
        for (int i = 0; i < 4; i++)
        {
            metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var card = MakeLayout(1, 24, -100, 24);
            card.Padding = new Padding(13, 5, 8, 5); card.Margin = new Padding(5, 0, 5, 0);
            card.BackColor = Color.White;
            card.Controls.Add(TextLabel(labels[i], 9.5f), 0, 0);
            card.Controls.Add(values[i], 0, 1); card.Controls.Add(hints[i], 0, 2);
            metrics.Controls.Add(card, i, 0);
        }
        values[2].ForeColor = Accent;
        layout.Controls.Add(metrics, 0, 1);
        var top = MakeLayout(2, -100);
        top.Padding = new Padding(20, 0, 16, 0);
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.Controls.Add(jobsTitle, 0, 0); top.Controls.Add(all, 1, 0);
        layout.Controls.Add(top, 0, 3);
        jobs.Add("Stav", 93, false); jobs.Add("Rozsah max(p, q)", 150, false); jobs.Add("Číslic", 62);
        jobs.Add("Základ b", 160); jobs.Add("Boxy", 110); jobs.Add("Boxů/s", 85);
        jobs.Add("Pokrytí", 92); jobs.Add("Zbývá asi", 101);
        jobs.Margin = hits.Margin = new Padding(20, 0, 20, 0);
        layout.Controls.Add(jobs, 0, 4);
        detail.Margin = footer.Margin = new Padding(20, 0, 20, 0);
        layout.Controls.Add(detail, 0, 5);
        var bottom = MakeLayout(3, -100);
        bottom.Padding = new Padding(20, 0, 17, 0);
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bottom.Controls.Add(hitsTitle, 0, 0); bottom.Controls.Add(newer, 1, 0); bottom.Controls.Add(older, 2, 0);
        var tabs = new TabControl { Dock = DockStyle.Fill, Margin = new Padding(20, 0, 20, 0) };
        tabs.TabPages.AddRange([strictTab, mirrorTab]);
        layout.Controls.Add(tabs, 0, 6);
        AddSkipTab(tabs, layout, showSkips);
        var strictPanel = MakeLayout(1, 34, -100);
        strictTab.Controls.Add(strictPanel);
        strictPanel.Controls.Add(bottom, 0, 0);
        bottom.Padding = new Padding(7, 0, 4, 0);
        hits.Margin = Padding.Empty;
        hits.Add("Výsledek", 132, false);
        hits.Add("b", 102);
        hits.Add("Součin chyb ↑", 140);
        hits.Add("Chyba p", 135);
        hits.Add("Chyba q", 135);
        hits.Columns[2].ToolTipText = "Vyřazení kandidáti vzestupně podle součinu relativních chyb. Není to pravděpodobnost.";
        hits.Columns[3].ToolTipText = "|π(p) − n| / π(p)";
        hits.Columns[4].ToolTipText = "|π(q) − m| / π(q)";
        foreach (string h in new[] { "p", "q", "n", "m", "π(p)", "π(q)" }) hits.Add(h, 168);
        hits.Columns[1].Frozen = true;
        strictPanel.Controls.Add(hits, 0, 1);
        var mirrorPanel = MakeLayout(1, 34, -100);
        mirrorTab.Controls.Add(mirrorPanel);
        var bar = MakeLayout(3, -100);
        bar.Padding = new Padding(7, 0, 4, 0);
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.Controls.Add(mirrorProgress, 0, 0);
        bar.Controls.Add(closest, 1, 0);
        bar.Controls.Add(radix, 2, 0);
        mirrorPanel.Controls.Add(bar, 0, 0);
        mirrors.Add("b", 76);
        foreach (var name in new[] { "p", "q", "π(p)", "π(q)" }) mirrors.Add(name, 116);
        mirrors.Add("Součin", 98);
        mirrors.Add("Rozdíl", 100);
        mirrors.Add("Odchylka", 97);
        mirrors.Columns[6].ToolTipText = "Součin minus pořadí s menší relativní odchylkou";
        mirrors.Columns[7].ToolTipText = "Nejmenší absolutní rozdíl dělený příslušným pořadím v procentech";
        closest.CheckedChanged += (_, _) => { if (snapshot != null) RenderMirrors(snapshot); };
        mirrorPanel.Controls.Add(mirrors, 0, 1);
        radix.CheckedChanged += (_, _) => { if (snapshot != null) RenderMirrors(snapshot); };
        layout.Controls.Add(footer, 0, 7);
        all.CheckedChanged += (_, _) => { if (snapshot != null) Render(snapshot, running); };
        older.Click += async (_, _) => { if (!reading) { page++; await RefreshAsync(); } };
        newer.Click += async (_, _) => { if (!reading && page > 0) { page--; await RefreshAsync(); } };
        timer.Tick += async (_, _) => await RefreshAsync();
        Shown += async (_, _) => { timer.Start(); await RefreshAsync(); };
        FormClosed += (_, _) => timer.Dispose();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        var area = Screen.FromControl(this).WorkingArea;
        if (Width > area.Width || Height > area.Height) WindowState = FormWindowState.Maximized;
        foreach (var grid in new[] { jobs, hits, skips })
        {
            grid.RowTemplate.Height = grid.Font.Height + 3;
            grid.ColumnHeadersHeight = grid.Font.Height + 10;
        }
    }

    async Task RefreshAsync()
    {
        if (reading || WindowState == FormWindowState.Minimized) return;
        if (skipTab.Visible) RefreshSkips();
        reading = true;
        try
        {
            int requested = page;
            var result = await Task.Run(() =>
            {
                using var service = new ServiceController("SheldonMirror");
                bool live = service.Status == ServiceControllerStatus.Running;
                return (live, workers: WorkerSetting.Read(1), data: Snapshot.Read(database, requested, !live));
            });
            if (IsDisposed) return;
            var data = rates.Measure(result.data, clock.Elapsed.TotalSeconds, result.live ? result.workers : 0);
            Render(data, result.live);
        }
        catch (Exception e)
        {
            if (IsDisposed) return;
            status.Text = "Data nejsou aktuální · načítám znovu";
            footer.Text = e.Message;
        }
        finally { reading = false; }
    }

    static string N(long x) => x.ToString("N0", Czech);
    static string Speed(double? x) => x.HasValue ? x.Value.ToString("N0", Czech) : "Měřím…";
    static string Range(long lo, long hi) => lo == hi ? N(lo) : $"{N(lo)}–{N(hi)}";
    static string Interval(MirrorStats.Region root) => root.K == 0 ? "p < 17" : Interval(root.From, root.To);
    static string Interval(long from, long to)
    {
        string a = from.ToString(), b = to.ToString();
        if (a == "1" + new string('0', a.Length - 1) && b == new string('9', a.Length))
        {
            string Exponent(int n) => new string(n.ToString().Select(c => "⁰¹²³⁴⁵⁶⁷⁸⁹"[c - '0']).ToArray());
            return $"10{Exponent(a.Length - 1)} až < 10{Exponent(a.Length)}";
        }
        if (from == Max && to == Max) return "10¹⁸";
        return Range(from, to);
    }
    const long Max = 1_000_000_000_000_000_000;
    static string Eta(double? seconds)
    {
        if (seconds is not double s) return "Měřím…";
        if (s < 60) return "< 1 min";
        if (s < 3600) return $"{Math.Ceiling(s / 60):0} min";
        if (s < 86400) return (s / 3600).ToString("0.#", Czech) + " h";
        if (s < 31557600) return (s / 86400).ToString("0.#", Czech) + " d";
        if (s < 31557600 * 10000d) return (s / 31557600).ToString("0.#", Czech) + " r.";
        return "> 10 tis. let";
    }
    static string State(string s) => s switch
    {
        "running" => "Probíhá",
        "pending" => "Čeká",
        "completed" => "Hotovo",
        "error" => "Chyba",
        "unresolved" => "K ověření",
        "confirmed" => "Potvrzeno",
        "control" => "Kontrolní",
        "rejected" => "Vyřazeno",
        _ => s
    };

    void RenderMirrors(Snapshot data)
    {
        mirrorTab.Text = $"Zrcadla bez součinu  ({N(data.Mirrors.Count)})";
        mirrorProgress.Text = data.SweepTarget == 0 ? "Čekám na první průchod" :
            data.SweepDone == data.SweepTarget ? $"Dokončeno do {N(data.SweepDone)}" :
            $"Hotovo do {N(data.SweepDone)}   ·   Další mez {N(data.SweepTarget)}   ·   Základ {N(data.SweepBase)}";
        var rows = new List<string[]>();
        var pairs = data.Mirrors.Select(h =>
        {
            long product = 1;
            for (long x = h.P; x > 0; x /= h.B) product *= x % h.B;
            double a = Math.Abs(product - h.N) / (double)h.N, b = Math.Abs(product - h.M) / (double)h.M;
            return (h, product, rank: a <= b ? h.N : h.M, error: Math.Min(a, b));
        });
        if (closest.Checked) pairs = pairs.OrderBy(x => x.error);
        var ordered = pairs.ToList();
        foreach (var (h, product, near, error) in ordered)
        {
            string Format(long x)
            {
                if (!radix.Checked) return N(x);
                Stack<long> digits = new();
                while (x > 0) { digits.Push(x % h.B); x /= h.B; }
                return "[" + string.Join(", ", digits) + "]";
            }
            rows.Add([N(h.B), Format(h.P), Format(h.Q), Format(h.N), Format(h.M), N(product), N(product - near),
                error < 0.00005 ? "< 0,01 %" : error.ToString("P2", Czech)]);
        }
        mirrors.UpdateRows(rows);
        for (int i = 0; i < rows.Count; i++)
        {
            var (h, _, rank, _) = ordered[i];
            mirrors[0, i].ToolTipText = h.Evidence;
            mirrors[4, i].ToolTipText = h.M % h.B == 0 ? "Pořadí se obrací jen od q k p kvůli koncové nule." : "Obousměrné zrcadlení pořadí";
            mirrors[6, i].ToolTipText = $"Součin minus {(rank == h.N ? "π(p)" : "π(q)")} = součin − {N(rank)}. Vždy desítkově.";
            mirrors[6, i].Style.ForeColor = Accent;
        }
    }

    internal void Render(Snapshot data, bool live)
    {
        RenderMirrors(data);
        strictTab.Text = $"Kandidáti se součinem  ({N(data.HitCount)})";
        snapshot = data; running = live; page = data.Page;
        var active = data.Jobs.Where(j => j.State == "running" && live).ToList();
        var done = data.Jobs.Count(j => j.State == "completed");
        int total = data.Jobs.Count;
        bool complete = done == total && total > 0;
        int workers = WorkerSetting.Read(1);
        status.Text = $"{(complete && data.SweepDone == data.SweepTarget ? "Dokončeno" : live ? "●  Běží" : "Pozastaveno")}    ·    Vlákna {workers}    ·    {DateTime.Now:HH:mm:ss}";
        values[0].Text = $"{done} / {total}";
        hints[0].Text = $"Běží {active.Count}   ·   Čeká {data.Jobs.Count(j => j.State == "pending")}   ·   Chyby {data.Jobs.Count(j => j.State == "error")}";
        values[1].Text = N(data.Boxes);
        hints[1].Text = $"Po analytických filtrech  {N(data.Analytic)}";
        values[2].Text = data.Speed.HasValue ? Speed(data.Speed) + " / s" : "Měřím…";
        hints[2].Text = "Boxy za sekundu · až 60 s";
        bool estimates = active.Count > 0 && active.All(j => j.Seconds.HasValue);
        values[3].Text = complete ? "Hotovo" : !live ? "Pauza" : estimates ? Eta(active.Max(j => j.Seconds)) : "Měřím…";
        hints[3].Text = complete ? "Všechny úlohy uzavřeny" : "Hrubý odhad bez fronty";
        bool showAll = all.Checked || active.Count == 0;
        jobsTitle.Text = showAll ? "Plán hledání" : "Právě prohledávané oblasti";
        var rows = showAll ? data.Jobs : active;
        var jobRows = new List<string[]>();
        foreach (var j in rows)
        {
            bool busy = live && j.State == "running";
            var target = busy ? j.Next : j.Root;
            var axis = target?.Axes.FirstOrDefault();
            string progress = (j.BasisPoints / 100d).ToString("0.00", Czech) + " %";
            jobRows.Add([!live&&j.State=="running"?"Přerušeno":State(j.State),Interval(j.Root),
                j.Root.K==0?"—":j.Root.K.ToString(),axis==null?"—":Range(axis.L,axis.H),
                N(j.Boxes),busy?Speed(j.Speed):"—",progress,busy?Eta(j.Seconds):"—"]);
        }
        jobs.UpdateRows(jobRows);
        for (int i = 0; i < rows.Count; i++)
        {
            var j = rows[i];
            jobs[0, i].Style.ForeColor = j.State == "running" ? Accent : j.State == "error" ? Color.Firebrick : Muted;
            jobs[1, i].ToolTipText = Range(j.Root.From, j.Root.To);
            jobs[3, i].ToolTipText = j.Next == null ? "" : string.Join("   ", j.Next.Axes.Select((a, k) =>
                (k == 0 ? "b" : j.Next.K == 2 && k == 3 ? "d" : "x" + k) + " = " + Range(a.L, a.H)));
        }
        detail.Text = "Pokrytí zahrnuje i vyřazené kombinace. Odhad předpokládá stejnou náročnost zbývající části a může výrazně kolísat.";
        long Count(string state) => data.Counts.GetValueOrDefault(state);
        hitsTitle.Text = $"Kandidáti  ·  {N(data.HitCount)}     /     Potvrzeno {Count("confirmed")}     K ověření {Count("unresolved")}     Vyřazeno {Count("rejected")}     Kontrolní {Count("control")}";
        newer.Visible = older.Visible = data.HitCount > Snapshot.PageSize;
        newer.Enabled = page > 0; older.Enabled = (page + 1L) * Snapshot.PageSize < data.HitCount;
        static string Percent(double? v) => v == null ? "—" : v == 0 ? "0 %" :
            (v.Value * 100).ToString(v < 1e-10 ? "0.###E+0" : "0.########", Czech) + " %";
        hits.UpdateRows(data.Hits.Select(h => new[]{State(h.State),N(h.B),
            h.Score == 0 ? "0" : h.Score?.ToString("0.#####E+0", Czech) ?? "—", Percent(h.ErrorP), Percent(h.ErrorQ),
            N(h.P),N(h.Q),N(h.N),N(h.M),
            h.PiP.HasValue?N(h.PiP.Value):"—",h.PiQ.HasValue?N(h.PiQ.Value):"—"}).ToList());
        for (int i = 0; i < data.Hits.Count; i++)
        {
            var h = data.Hits[i];
            hits[0, i].ToolTipText = h.Evidence;
            hits[3, i].ToolTipText = h.PiP is long a ? $"π(p) − n = {N(a - h.N)}" : "Pořadí není ověřeno";
            hits[4, i].ToolTipText = h.PiQ is long d ? $"π(q) − m = {N(d - h.M)}" : "Pořadí není ověřeno";
            hits[0, i].Style.ForeColor = h.State == "confirmed" ? Accent : h.State == "unresolved" ? Color.DarkOrange : Muted;
        }
        footer.Text = complete ? "Hlavní plán se součinem byl dokončen." : $"Celý plán do 10¹⁸ zatím nemá spolehlivý časový odhad.    •    Obnova každé 2 s    •    Řádek zkopírujete pomocí Ctrl+C";
    }
}
