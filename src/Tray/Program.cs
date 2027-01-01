using System.Diagnostics;
using System.ServiceProcess;

static class Program
{
    const string Name = "SheldonMirror";
    static readonly string Data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), Name);
    static readonly string Local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Name);

    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args is ["--dmin"])
        {
            Application.Run(new StatisticsForm(Path.Combine(Data, "search.db"), showSkips: true));
            return;
        }
        if (args.Length == 1 && args[0] is "on" or "off")
        {
            try
            {
                bool run = args[0] == "on";
                using var sc = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "sc.exe"),
                    $"config {Name} start= {(run ? "auto" : "demand")}")
                { UseShellExecute = false, CreateNoWindow = true })!;
                sc.WaitForExit();
                if (sc.ExitCode != 0) throw new IOException("Nelze změnit automatické spouštění služby.");
                using var service = new ServiceController(Name);
                if (run && service.Status == ServiceControllerStatus.Stopped) service.Start();
                if (!run && service.Status == ServiceControllerStatus.Running) service.Stop();
                service.WaitForStatus(run ? ServiceControllerStatus.Running : ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(25));
            }
            catch (Exception e) { MessageBox.Show(e.Message, Name); }
            return;
        }
        using var mutex = new Mutex(true, @"Local\SheldonMirrorTray", out bool created);
        if (!created) return;
        Directory.CreateDirectory(Local);
        using var menu = new ContextMenuStrip();
        using var icon = new NotifyIcon { Icon = SystemIcons.Information, Text = Name, ContextMenuStrip = menu, Visible = true };
        void Toggle(string mode)
        {
            try { Process.Start(new ProcessStartInfo(Application.ExecutablePath, mode) { UseShellExecute = true, Verb = "runas" }); }
            catch (System.ComponentModel.Win32Exception e) when (e.NativeErrorCode == 1223) { }
        }
        var state = menu.Items.Add(Name);
        state.Enabled = false;
        StatisticsForm? statistics = null;
        void ShowStatistics()
        {
            if (statistics == null || statistics.IsDisposed)
                statistics = new StatisticsForm(Path.Combine(Data, "search.db"));
            statistics.Show();
            if (statistics.WindowState == FormWindowState.Minimized)
                statistics.WindowState = FormWindowState.Normal;
            statistics.Activate();
        }
        icon.MouseDoubleClick += (_, e) => { if (e.Button == MouseButtons.Left) ShowStatistics(); };
        menu.Items.Add("Statistiky hledání…", null, (_, _) => ShowStatistics());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Zapnout i po restartu", null, (_, _) => Toggle("on"));
        menu.Items.Add("Vypnout do dalšího zapnutí", null, (_, _) => Toggle("off"));
        var processors = new ToolStripMenuItem();
        menu.Items.Add(processors);
        int selected = WorkerSetting.Read(1);
        void UpdateSelection()
        {
            selected = WorkerSetting.Read(selected);
            processors.Text = $"Počet procesorů ({selected} z {Environment.ProcessorCount})";
            foreach (ToolStripMenuItem option in processors.DropDownItems)
                option.Checked = (int)option.Tag! == selected;
        }
        for (int i = 1; i <= Environment.ProcessorCount; i++)
        {
            int n = i;
            var item = new ToolStripMenuItem(n.ToString()) { Tag = n };
            item.Click += (_, _) =>
            {
                try { WorkerSetting.Write(n); selected = n; UpdateSelection(); }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    MessageBox.Show("Volbu nelze uložit. " + e.Message, Name);
                }
            };
            processors.DropDownItems.Add(item);
        }
        UpdateSelection();
        menu.Opening += (_, _) => UpdateSelection();
        menu.Items.Add("Otevřít log", null, (_, _) =>
        {
            string log = Path.Combine(Data, "search.log");
            Process.Start(new ProcessStartInfo(File.Exists(log) ? log : Data) { UseShellExecute = true });
        });
        menu.Items.Add("Ukončit pouze ikonu", null, (_, _) => Application.Exit());
        void Refresh()
        {
            try
            {
                using var service = new ServiceController(Name);
                state.Text = icon.Text = Name + " · " + (service.Status switch
                {
                    ServiceControllerStatus.Running => "počítá",
                    ServiceControllerStatus.Stopped => "zastaveno",
                    _ => service.Status.ToString()
                });
                foreach (string file in Directory.EnumerateFiles(Data, "found-*.txt"))
                {
                    string marker = Path.Combine(Local, Path.GetFileName(file));
                    if (File.Exists(marker)) continue;
                    string body = File.ReadAllText(file);
                    bool control = body.StartsWith("control ");
                    icon.ShowBalloonTip(10000, control ? "Sheldonovo zrcadlo · kontrolní řešení" : "Nové Sheldonovo zrcadlo!", body[(body.IndexOf(' ') + 1)..], ToolTipIcon.Info);
                    File.WriteAllText(marker, body);
                    break;
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                state.Text = icon.Text = Name + " · nedostupné";
            }
        }
        using var timer = new System.Windows.Forms.Timer { Interval = 10000 };
        timer.Tick += (_, _) => Refresh();
        timer.Start();
        Refresh();
        if (args.Contains("--statistics")) ShowStatistics();
        Application.Run();
        icon.Visible = false;
    }
}
