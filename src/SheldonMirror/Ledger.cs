using Microsoft.Data.Sqlite;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Security.Cryptography;
using System.Text;

public sealed class Ledger : IDisposable
{
    const string Version = "box-1";
    const string Engine = "mirror-general-1";
    readonly SqliteConnection db;
    readonly string folder;
    readonly string skipFolder;
    readonly Lock gate = new();
    readonly FileStream? owner;
    static readonly JsonSerializerOptions Options = new()
    {
        NumberHandling = JsonNumberHandling.WriteAsString | JsonNumberHandling.AllowReadingFromString
    };
    static string Json<T>(T value) => JsonSerializer.Serialize(value, Options);
    static T Parse<T>(string text) => JsonSerializer.Deserialize<T>(text, Options)!;
    static string Hash(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));

    public Ledger(string path, bool readOnly = false)
    {
        folder = Path.GetDirectoryName(Path.GetFullPath(path))!;
        skipFolder = Path.GetFullPath(path) + ".dmin";
        if (!readOnly)
        {
            Directory.CreateDirectory(folder);
            owner = new FileStream(path + ".lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
        }
        db = new(new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Pooling = false,
            Mode = readOnly ? SqliteOpenMode.ReadOnly : SqliteOpenMode.ReadWriteCreate
        }.ToString());
        db.Open();
        if (readOnly) return;
        Exec("""
            PRAGMA journal_mode=WAL;
            PRAGMA synchronous=FULL;
            CREATE TABLE IF NOT EXISTS config(version TEXT,lim INTEGER,created TEXT);
            CREATE TABLE IF NOT EXISTS upgrades(engine TEXT PRIMARY KEY,utc TEXT,oldCoverage TEXT);
            CREATE TABLE IF NOT EXISTS roots(id TEXT PRIMARY KEY,root TEXT,stack TEXT,state TEXT,stats TEXT,checksum TEXT);
            CREATE TABLE IF NOT EXISTS mirrors(b INTEGER,p INTEGER,q INTEGER,n INTEGER,m INTEGER,source TEXT,PRIMARY KEY(b,p,q));
            CREATE TABLE IF NOT EXISTS mirror_progress(id INTEGER PRIMARY KEY, position TEXT, checksum TEXT, refs INTEGER);
            CREATE TABLE IF NOT EXISTS hits(root TEXT,b INTEGER,p INTEGER,q INTEGER,n INTEGER,m INTEGER,
                state TEXT,piP INTEGER,piQ INTEGER,backend TEXT,PRIMARY KEY(b,p,q,n,m));
            """);
    }
    public void Dispose() { db.Dispose(); owner?.Dispose(); }
    SqliteCommand Command(string sql, params object?[] values)
    {
        var c = db.CreateCommand(); c.CommandText = sql;
        for (int i = 0; i < values.Length; i++) c.Parameters.AddWithValue("@" + i, values[i] ?? DBNull.Value);
        return c;
    }
    void Exec(string sql, params object?[] values) { using var c = Command(sql, values); c.ExecuteNonQuery(); }
    List<string[]> Rows(string sql, params object?[] values)
    {
        using var c = Command(sql, values); using var r = c.ExecuteReader();
        var rows = new List<string[]>();
        while (r.Read()) rows.Add(Enumerable.Range(0, r.FieldCount).Select(i => r[i].ToString()!).ToArray());
        return rows;
    }
    public void Plan(long? limit)
    {
        var config = Rows("SELECT * FROM config").SingleOrDefault();
        if (config != null)
        {
            if (config[0] != Version || limit != null && limit != long.Parse(config[1])) throw new InvalidOperationException("Different plan or algorithm. Use another DB.");
            ValidatePlan(long.Parse(config[1]));
            Exec("UPDATE roots SET state='pending' WHERE state='running'");
            return;
        }
        long max = limit ?? Max;
        using var tx = db.BeginTransaction();
        Exec("INSERT INTO config VALUES(@0,@1,@2)", Version, max, DateTime.UtcNow.ToString("O"));
        foreach (var root in Search.Plan(max))
        {
            string data = Json(root), stack = Json(new[] { root });
            Exec("INSERT INTO roots VALUES(@0,@1,@2,'pending','{}',@3)", Hash($"{Version}/{max}/both/{data}"), data, stack, Hash(stack));
        }
        tx.Commit();
        ValidatePlan(max);
    }

    // The engine changes, the partition and serialized stack do not. Keep
    // the previous completion frontier for audit before accepting old work.
    void ValidatePlan(long max)
    {
        using var tx = db.BeginTransaction();
        var saved = Rows("SELECT id,root,stack,state,stats,checksum FROM roots ORDER BY rowid");
        var expected = Search.Plan(max).Select(Json).ToArray();
        if (saved.Count != expected.Length) throw new InvalidDataException("Incomplete root manifest");
        for (int i = 0; i < saved.Count; i++)
        {
            var r = saved[i];
            if (r[1] != expected[i] || r[0] != Hash($"{Version}/{max}/both/{r[1]}") ||
                Hash(r[2]) != r[5] || (r[2] == "[]") != (r[3] is "completed" or "unresolved") ||
                r[3] is not ("completed" or "unresolved" or "running" or "pending" or "error"))
                throw new InvalidDataException("Incompatible checkpoint " + r[0]);
        }
        Exec("INSERT OR IGNORE INTO upgrades VALUES(@0,@1,@2)", Engine, DateTime.UtcNow.ToString("O"), Json(saved));
        tx.Commit();
    }

    public void RunAdjustable(int initial, CancellationToken stopping, string settings)
    {
        int workers = WorkerSetting.Read(initial, settings);
        while (!stopping.IsCancellationRequested)
        {
            using var batch = CancellationTokenSource.CreateLinkedTokenSource(stopping);
            var work = Task.Run(() => RunMirrors(workers, batch.Token));
            int next = workers;
            while (!work.IsCompleted && !stopping.IsCancellationRequested)
            {
                if (work.Wait(750)) break;
                next = WorkerSetting.Read(workers, settings);
                if (next != workers) { batch.Cancel(); break; }
            }
            work.GetAwaiter().GetResult();
            if (next == workers || stopping.IsCancellationRequested) return;
            workers = WorkerSetting.Read(next, settings);
        }
    }
    // The Windows service runs only the general sweep. Its completion
    // must not reactivate the product queue or the minimum-skip search.
    public void RunMirrors(int threads, CancellationToken token)
    {
        if (threads < 1) throw new ArgumentOutOfRangeException(nameof(threads));
        Log($"start threads={threads} engine={Engine} mode=mirrors-only {Status()}");
        Publish();
        BeginSweep();
        Log($"schedule small=0 product=0 score=0 mirrors={threads} dmin=0 restoredLanes={sweep!.Cursor.Lanes?.Length ?? 0}");
        var clock = Stopwatch.StartNew();
        try
        {
            while (!token.IsCancellationRequested && !sweep.Finished)
            {
                var previous = sweep.Cursor;
                SweepSlice(token, threads);
                var current = sweep.Cursor;
                if (current.Done != previous.Done || clock.Elapsed.TotalMinutes >= 1)
                {
                    Log($"mirror progress done={current.Done} target={current.Target} low={current.Low} base={current.Base} lanes={current.Lanes?.Length ?? 0}");
                    clock.Restart();
                }
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        finally { Log($"stop mirrors-only finished={sweep.Finished}"); }
    }
    public string Status()
    {
        lock (gate)
        {
            var rows = Rows("SELECT state,count(*) FROM roots GROUP BY state");
            var hits = Rows("SELECT state,count(*) FROM hits GROUP BY state");
            return "max=" + Rows("SELECT lim FROM config").Single()[0] + " roots " + string.Join(" ", rows.Concat(hits).Select(r => r[0] + "=" + r[1])) +
                " boxes=" + Rows("SELECT coalesce(sum(json_extract(stats,'$.boxes')),0) FROM roots")[0][0];
        }
    }
    public void Log(string message)
    {
        lock (gate)
        {
            var path = Path.Combine(folder, "search.log");
            if (File.Exists(path) && new FileInfo(path).Length > 8_000_000) File.Move(path, path + ".1", true);
            string line = $"{DateTimeOffset.Now:O} {message}";
            Console.WriteLine(line); File.AppendAllText(path, line + Environment.NewLine);
        }
    }
    void Publish()
    {
        foreach (var row in Rows("SELECT b,p,q,n,m,state FROM hits WHERE state IN ('confirmed','control')"))
        {
            string path = Path.Combine(folder, $"found-{row[0]}-{row[1]}.txt");
            if (File.Exists(path)) continue;
            string line = $"{row[5]} b={row[0]} p={row[1]} q={row[2]} n={row[3]} m={row[4]}";
            Log(line); File.WriteAllText(path + ".tmp", line); File.Move(path + ".tmp", path);
        }
    }

    void Mirror(Candidate c, string source)
    {
        using var insert = Command("INSERT OR IGNORE INTO mirrors VALUES(@0,@1,@2,@3,@4,@5)", c.B, c.P, c.Q, c.N, c.M, source);
        if (insert.ExecuteNonQuery() == 1) Log($"mirror-only {c} source={source}");
    }

    MirrorSweep? sweep;
    internal void SeedSkips(SkipSweep target)
    {
        lock (gate)
        {
            foreach (var r in Rows("SELECT b,p,q,n,m,piP,piQ FROM hits WHERE state<>'unresolved' AND piP>=n AND piQ>=m"))
                if (SkipHit.FromRanks(long.Parse(r[0]),long.Parse(r[1]),long.Parse(r[2]),long.Parse(r[3]),
                        long.Parse(r[4]),long.Parse(r[5]),long.Parse(r[6])) is { } hit) target.Offer(hit);
        }
    }
    void BeginSweep()
    {
        var row = Rows("SELECT position,checksum,refs FROM mirror_progress WHERE id=1").SingleOrDefault();
        if (row != null && Hash(row[0]) != row[1]) throw new InvalidDataException("Mirror cursor checksum mismatch");
        sweep = new(long.Parse(Rows("SELECT lim FROM config").Single()[0]),
            row == null ? null : Parse<SweepCursor>(row[0]), row?[2] == "1");
        Log($"mirror sweep done={sweep.Cursor.Done} rank={sweep.Cursor.DoneRank} target={sweep.Cursor.Target} width={sweep.Cursor.Width}");
    }

    void SweepSlice(CancellationToken token, int parallelism = 1)
    {
        bool importing = !sweep!.ReferencesChecked;
        var found = sweep.Advance(TimeSpan.FromMilliseconds(300), token, parallelism);
        // Verify outside the write transaction. On cancellation the saved
        // cursor still precedes this slice and BeginSweep will reload it.
        List<(Candidate Hit, Evidence Check)> products = [];
        for (int i=found.Count-1; i>=0; i--)
        {
            if (MirrorSweep.ProductMatch(found[i]) is not { } oriented) continue;
            found.RemoveAt(i);
            var check = new Verifier(token).Verify(oriented);
            if (check.State == "rejected")
                check = check with { State="unresolved", Backend="sweep disagreement: " + check.Backend };
            products.Add((oriented,check));
        }
        string data = Json(sweep.Cursor);
        lock (gate)
        {
            using var tx = db.BeginTransaction();
            foreach (var hit in found)
                Mirror(hit, importing && hit.Q <= 400000000 ? "survey + sieve" : "sieve");
            foreach (var (c, e) in products)
            {
                Exec("""
                    INSERT INTO hits VALUES('mirror-sweep',@0,@1,@2,@3,@4,@5,@6,@7,@8)
                    ON CONFLICT(b,p,q,n,m) DO UPDATE SET state=excluded.state,
                        piP=excluded.piP,piQ=excluded.piQ,backend=excluded.backend
                    WHERE hits.state NOT IN ('confirmed','control')
                    """,c.B,c.P,c.Q,c.N,c.M,e.State,e.PiP,e.PiQ,e.Backend);
                Log($"mirror product {c} {e}");
            }
            Exec("INSERT OR REPLACE INTO mirror_progress VALUES(1,@0,@1,@2)", data, Hash(data), sweep.ReferencesChecked ? 1 : 0);
            tx.Commit();
            if (products.Count != 0) Publish();
        }
    }

    void Save(string id, Candidate c, Evidence e)
    {
        if (e.PiP is long a && e.PiQ is long d)
        {
            Candidate actual = c.P < c.Q ? c with { N = a, M = d } : new(c.B, c.Q, c.P, d, a);
            if (MirrorSweep.Qualifies(actual) && MirrorSweep.ProductMatch(actual)==null) Mirror(actual, e.Backend);
        }
        Exec("INSERT OR REPLACE INTO hits VALUES(@0,@1,@2,@3,@4,@5,@6,@7,@8,@9)",
             id, c.B, c.P, c.Q, c.N, c.M, e.State, e.PiP, e.PiQ, e.Backend);
    }
    void Finish(string id, string state)
    {
        Exec("""
            UPDATE roots SET state=CASE WHEN @1='completed' AND EXISTS(
              SELECT 1 FROM hits WHERE root=@0 AND state='unresolved') THEN 'unresolved' ELSE @1 END WHERE id=@0
            """, id, state);
    }
    public void Run(int threads, CancellationTokenSource stop, bool first = false, bool includeSkips = false)
    {
        var token = stop.Token;
        var clock = Stopwatch.StartNew();
        Log($"start threads={threads} engine={Engine} {Status()}");
        try
        {
            Publish();
            var verify = new Verifier(token);
            // Complete older short-circuited checks without touching search coverage.
            foreach (var row in Rows("SELECT rowid,b,p,q,n,m FROM hits WHERE state='rejected' AND piP IS NOT NULL AND piQ IS NULL"))
            {
                token.ThrowIfCancellationRequested();
                var c = new Candidate(long.Parse(row[1]), long.Parse(row[2]), long.Parse(row[3]),
                    long.Parse(row[4]), long.Parse(row[5]));
                var e = verify.Verify(c);
                if (e.State != "rejected" || e.PiQ == null || e.PiP == null)
                {
                    Log($"Incomplete rank check for {c}: {e.Backend}");
                    continue;
                }
                using var tx = db.BeginTransaction();
                Exec("UPDATE hits SET piQ=@0 WHERE rowid=@1 AND piP=@2", e.PiQ, long.Parse(row[0]), e.PiP);
                var actual = c.P < c.Q ? c with { N = e.PiP.Value, M = e.PiQ.Value }
                    : new(c.B, c.Q, c.P, e.PiQ.Value, e.PiP.Value);
                if (MirrorSweep.Qualifies(actual) && MirrorSweep.ProductMatch(actual)==null) Mirror(actual, e.Backend);
                tx.Commit();
            }
            foreach (var r in Rows("SELECT root,b,p,q,n,m FROM hits WHERE state='unresolved'"))
            {
                token.ThrowIfCancellationRequested();
                Candidate c = new(long.Parse(r[1]), long.Parse(r[2]), long.Parse(r[3]), long.Parse(r[4]), long.Parse(r[5]));
                var e = verify.Verify(c);
                Save(r[0], c, e);
                if (e.State == "confirmed" && first) { stop.Cancel(); break; }
            }
            Publish();
            foreach (var r in Rows("SELECT id FROM roots WHERE state='unresolved'")) Finish(r[0], "completed");
            var queue = new SearchSchedule();
            long maximum = long.Parse(Rows("SELECT lim FROM config").Single()[0]);
            SkipSweep? wide = null;
            if (includeSkips && maximum >= SkipSweep.Start)
            {
                try
                {
                    var cursor = new SkipSweep(skipFolder,maximum);
                    SeedSkips(cursor);
                    cursor.Save();
                    if (!cursor.Finished) wide = cursor;
                }
                catch (Exception ex) { Log($"D_min pending until restart: {ex}"); }
            }
            int skipThreads = wide == null ? 0 : Math.Min(2,threads-1);
            int primary = threads-skipThreads;
            var split = SearchSchedule.Roles(primary);
            Log($"schedule small={split.Small} product={split.Direct} score={split.Score} mirrors={split.Mirrors} dmin={skipThreads} limit={SearchSchedule.PriorityLimit}");
            int active = 0;
            void Register(SearchSchedule.Root root, List<Box> boxes)
            {
                int slot = root.Serial++;
                root.Saved.Add(slot, Json(boxes));
                queue.Add(new(root, slot, new ScoredWork(boxes, 256 / root.Capacity)));
            }

            var pending = Rows("SELECT id,stack,checksum,stats FROM roots WHERE state IN ('pending','error') ORDER BY rowid");
            foreach (var row in pending)
            {
                token.ThrowIfCancellationRequested();
                if (Hash(row[1]) != row[2]) throw new IOException("Checkpoint checksum mismatch");
                var boxes = Parse<List<Box>>(row[1]);
                long upper = boxes[0].To;
                int capacity = upper <= SearchSchedule.PriorityLimit || pending.Count < primary
                    ? Math.Max(1, SearchSchedule.Split(primary).Small + split.Mirrors) : 1;
                if (boxes[0].K == 2) capacity = Math.Max(capacity,split.Direct);
                var root = new SearchSchedule.Root(row[0], upper, capacity, Parse<Dictionary<string, long>>(row[3]), boxes[0].K);
                foreach (var part in WorkPartition.Divide(boxes, capacity)) Register(root, part);
            }
            if (sweep == null) BeginSweep();
            // Keep at least one thread for the ordinary search. At a limit
            // of one it alternates all three searches on the same thread.
            using var swept = new ManualResetEventSlim();
            int skipFailed = 0;
            var saveGate = new Lock();
            var sinceSave = Stopwatch.StartNew();
            var sinceSeed = Stopwatch.StartNew();
            void SaveSkips(bool force)
            {
                lock (saveGate)
                {
                    if (!force && sinceSave.ElapsedMilliseconds < 2000) return;
                    if (sinceSeed.Elapsed.TotalMinutes >= 1)
                    {
                        SeedSkips(wide!);
                        sinceSeed.Restart();
                    }
                    wide!.Save();
                    sinceSave.Restart();
                }
            }
            void Worker(int worker)
            {
                bool firstSkip = true;
                bool SkipSlice()
                {
                    if (wide == null || Volatile.Read(ref skipFailed) != 0) return false;
                    try
                    {
                        if (!wide.Advance(TimeSpan.FromMilliseconds(250),token,firstSkip
                            ? low => Log($"worker={worker} policy=dmin from={low}") : null)) return false;
                        firstSkip = false;
                        bool finished = wide.Finished;
                        SaveSkips(finished);
                        return !finished;
                    }
                    catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
                    catch (Exception ex)
                    {
                        if (Interlocked.Exchange(ref skipFailed,1) == 0) Log($"D_min pending until restart: {ex}");
                        return false;
                    }
                }
                if (worker >= primary)
                {
                    while (!token.IsCancellationRequested && SkipSlice()) { }
                    // If the queue is exhausted or only one band remains,
                    // the spare thread can help with ordinary search jobs.
                }
                bool dedicated = worker < primary && worker >= primary - split.Mirrors;
                if (dedicated)
                {
                    // The coordinator participates in Parallel.For. Reserve its other
                    // CPU slots until the sweep finishes, then reuse all of them.
                    if (worker == primary - 1)
                    {
                        while (!token.IsCancellationRequested && !sweep!.Finished)
                            SweepSlice(token, split.Mirrors);
                        swept.Set();
                    }
                    else swept.Wait(token);
                }
                bool direct = worker >= split.Small && worker < split.Small+split.Direct;
                bool smallest = worker < split.Small+split.Direct || dedicated;
                bool firstClaim = true;
                while (!token.IsCancellationRequested)
                {
                    bool skipping = threads == 1 && SkipSlice();
                    bool scanning = worker == 0 && primary == 1 && !sweep!.Finished;
                    if (scanning) SweepSlice(token);
                    SearchSchedule.Job? job;
                    lock (gate)
                    {
                        job = queue.Claim(smallest, direct, split.Direct>0);
                        if (job != null)
                        {
                            active++;
                            if (job.Root.Active++ == 0)
                                Exec("UPDATE roots SET state='running' WHERE id=@0", job.Root.Id);
                        }
                        else if (active == 0 && !scanning && !skipping) return;
                    }
                    if (job == null)
                    {
                        if (!scanning) token.WaitHandle.WaitOne(50);
                        continue;
                    }
                    var (root, slot, work) = job;
                    string id = root.Id;
                    bool product = direct && root.TwoDigits;
                    string policy = product ? "product" : smallest ? "small" : "score";
                    try
                    {
                        if (firstClaim)
                        {
                            Log($"worker={worker} policy={policy} root={id[..10]} part={slot} to={root.To} base={work.Next.Base}");
                            firstClaim = false;
                        }
                        string slices = policy+"_slices";
                        var stats = new Dictionary<string, long> { [slices] = 1 };
                        var hits = new List<(Candidate, Evidence)>();
                        var verifier = new Verifier(token);
                        var solver = new Search(c => hits.Add((c, verifier.Verify(c))), productBands: product) { Stats = stats };
                        var timer = Stopwatch.StartNew();
                        while (!work.Empty)
                        {
                            work.Step(solver);
                            if (!work.Empty && timer.ElapsedMilliseconds < 2000 && hits.Count == 0 && !token.IsCancellationRequested) continue;
                            work.Refresh();
                            var remaining = work.Snapshot().ToList();
                            string snapshot = Json(remaining);
                            lock (gate)
                            {
                                // Siblings may be changing their own arrays. Only use
                                // their last committed snapshots, including in-flight parts.
                                string data = root.Combined(slot, snapshot);
                                var totals = new Dictionary<string, long>(root.Stats);
                                stats["prime_calls"] = verifier.Calls;
                                foreach (var (key, value) in stats)
                                    totals[key] = totals.GetValueOrDefault(key) + value;
                                totals["peak_workers"] = Math.Max(totals.GetValueOrDefault("peak_workers"), root.Active);
                                using var tx = db.BeginTransaction();
                                foreach (var (candidate, e) in hits) Save(id, candidate, e);
                                Exec("UPDATE roots SET stack=@1,stats=@2,checksum=@3 WHERE id=@0", id, data, Json(totals), Hash(data));
                                Finish(id, root.Failed ? "error" : data == "[]" ? "completed" :
                                    root.Active > 1 ? "running" : "pending");
                                tx.Commit();
                                root.Active--;
                                active--;
                                foreach (var (key, value) in totals) root.Stats[key] = value;
                                root.Saved.Remove(slot);
                                if (!work.Empty)
                                {
                                    if (root.Saved.Count + 1 < root.Capacity && timer.ElapsedMilliseconds >= 2000 &&
                                        !token.IsCancellationRequested)
                                    {
                                        // Replenish the queue only at a committed boundary.
                                        foreach (var part in WorkPartition.Divide(remaining, 2)) Register(root, part);
                                    }
                                    else
                                    {
                                        root.Saved.Add(slot, snapshot);
                                        queue.Add(job);
                                    }
                                }
                                if (hits.Count > 0)
                                {
                                    Publish();
                                    foreach (var (c, e) in hits) if (e.State == "unresolved") Log($"{c} {e}");
                                    if (first && hits.Any(h => h.Item2.State == "confirmed")) stop.Cancel();
                                    hits.Clear();
                                }
                                if (clock.Elapsed.TotalMinutes >= 1) { Log(Status()); clock.Restart(); }
                            }
                            // Every commit releases ownership, including a hit.
                            break;
                        }
                    }
                    catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
                    catch (Exception e)
                    {
                        lock (gate) { root.Failed = true; Finish(id, "error"); Log(e.ToString()); }
                        throw;
                    }
                }
            }

            // Give each role a thread even when the thread pool is busy. Drain all
            // workers before releasing the database or changing the CPU setting.
            var workers = Enumerable.Range(0, threads).Select(index => Task.Factory.StartNew(() =>
            {
                try { Worker(index); }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { }
                catch { stop.Cancel(); throw; }
            }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default)).ToArray();
            try { Task.WhenAll(workers).GetAwaiter().GetResult(); }
            finally
            {
                if (wide != null && skipFailed == 0)
                {
                    try { SaveSkips(true); }
                    catch (Exception ex) { Log($"D_min checkpoint pending: {ex}"); }
                }
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        finally
        {
            Exec("UPDATE roots SET state='pending' WHERE state='running'");
            Log("stop " + Status());
        }
    }
    public void Export(string dest)
    {
        Directory.CreateDirectory(dest);
        using var tx = db.BeginTransaction(deferred: true);
        void Write(string file, string data) => File.WriteAllText(Path.Combine(dest, file), data);
        var config = Rows("SELECT * FROM config").Single();
        Write("run-metadata.json", Json(new
        {
            version = config[0],
            engine = Engine,
            limit = config[1],
            started = config[2],
            utc = DateTime.UtcNow,
            runtime = Environment.Version.ToString(),
            os = Environment.OSVersion.ToString(),
            cpu = Environment.ProcessorCount,
            orientation = "both",
            bounds = "sieve + Buthe 128",
            assembly = typeof(Search).Assembly.GetName().Version?.ToString()
        }));
        Write("coverage.json", Json(Rows("SELECT * FROM roots ORDER BY rowid").Select(r => new
        {
            id = r[0],
            root = Parse<Box>(r[1]),
            remaining = Parse<Box[]>(r[2]),
            state = r[3],
            stats = Parse<Dictionary<string, long>>(r[4]),
            checksum = r[5]
        })));
        if (Rows("SELECT name FROM sqlite_master WHERE name='mirrors'").Count > 0)
            Write("mirrors.csv", "b,p,q,n,m,source" + Environment.NewLine +
                string.Join(Environment.NewLine, Rows("SELECT * FROM mirrors ORDER BY b,p").Select(r => string.Join(",", r))));
        foreach (string name in new[] { "solutions", "unresolved", "analytic-candidates" })
        {
            var lines = new List<string> { "b,p,q,n,m,k,orientation,state,pi_p,pi_q,backend,root" };
            foreach (var r in Rows("SELECT b,p,q,n,m,state,piP,piQ,backend,root FROM hits ORDER BY b,p"))
            {
                if (name == "solutions" && r[5] is not ("confirmed" or "control") || name == "unresolved" && r[5] != "unresolved") continue;
                long p = long.Parse(r[1]);
                lines.Add(string.Join(",", r.Take(5)) + $",{Digits(p, long.Parse(r[0])).Count()},{(p < long.Parse(r[2]) ? "p<q" : "p>q")}," +
                    string.Join(",", r.Skip(5).Select(v => "\"" + v.Replace("\"", "\"\"") + "\"")));
            }
            Write(name + ".csv", string.Join(Environment.NewLine, lines));
        }
        tx.Commit();
    }
}
