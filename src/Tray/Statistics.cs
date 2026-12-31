using Microsoft.Data.Sqlite;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MirrorStats;

internal record Axis(long L, long H);
internal record Region(long From, long To, int K, Axis[] Axes)
{
    public BigInteger Volume => Axes.Aggregate(BigInteger.One, (size, a) => size * (a.H - a.L + 1));
}

internal record Job(string Id, string State, long Boxes, Region Root, Region? Next,
    BigInteger Remaining, double? Speed = null, double? Seconds = null)
{
    // Round down so a tiny nonempty frontier never appears finished.
    public int BasisPoints => (int)((Root.Volume - Remaining) * 10000 / Root.Volume);
}
internal record Hit(string State, long B, long P, long Q, long N, long M,
    long? PiP, long? PiQ, string Evidence)
{
    public double? ErrorP => PiP > 0 ? Math.Abs(PiP.Value - N) / (double)PiP.Value : null;
    public double? ErrorQ => PiQ > 0 ? Math.Abs(PiQ.Value - M) / (double)PiQ.Value : null;
    public double? Score => ErrorP * ErrorQ;

    // Compare the unrounded fractions by cross-multiplication.
    public static int CompareRejected(Hit a, Hit b)
    {
        if (a.Score == null || b.Score == null)
            return a.Score.HasValue == b.Score.HasValue ? 0 : a.Score.HasValue ? -1 : 1;
        static BigInteger Numerator(Hit h) =>
            BigInteger.Abs((BigInteger)(h.PiP!.Value - h.N) * (h.PiQ!.Value - h.M));
        static BigInteger Denominator(Hit h) => (BigInteger)h.PiP!.Value * h.PiQ!.Value;
        return (Numerator(a) * Denominator(b)).CompareTo(Numerator(b) * Denominator(a));
    }
}
internal record Snapshot(List<Job> Jobs, long Boxes, long Analytic, Dictionary<string, long> Counts,
    List<Hit> Hits, int Page, double? Speed = null)
{
    public List<Hit> Mirrors { get; init; } = [];
    public long SweepDone { get; init; }
    public long SweepTarget { get; init; }
    public long SweepBase { get; init; }
    public const int PageSize = 100;
    public long HitCount => Counts.Values.Sum();
    static readonly JsonSerializerOptions Options = new() { NumberHandling = JsonNumberHandling.AllowReadingFromString };

    public static Snapshot Read(string path, int page, bool stopped)
    {
        try { return Load(path, page); }
        catch (SqliteException e) when (stopped && e.SqliteErrorCode is 8 or 14 &&
            File.Exists(path) && !File.Exists(path + "-wal"))
        {
            // A cleanly stopped WAL database can lack its sidecars. A tray user
            // has no write permission for creating them in ProgramData.
            return Load(new Uri(Path.GetFullPath(path)).AbsoluteUri + "?immutable=1", page);
        }
    }

    static Snapshot Load(string source, int page)
    {
        using var db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = source,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false,
            DefaultTimeout = 2
        }.ToString());
        db.Open();
        using var tx = db.BeginTransaction(deferred: true);
        using var cmd = db.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = """
            SELECT id,state,root,stack,coalesce(json_extract(stats,'$.boxes'),0),
                coalesce(json_extract(stats,'$.analytic'),0)
            FROM roots ORDER BY rowid
            """;
        List<Job> jobs = [];
        long boxes = 0, analytic = 0;
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                var root = JsonSerializer.Deserialize<Region>(r.GetString(2), Options)!;
                var stack = JsonSerializer.Deserialize<Region[]>(r.GetString(3), Options)!;
                BigInteger remaining = stack.Aggregate(BigInteger.Zero, (s, x) => s + x.Volume);
                long count = r.GetInt64(4);
                jobs.Add(new(r.GetString(0), r.GetString(1), count, root, stack.LastOrDefault(), remaining));
                boxes += count;
                analytic += r.GetInt64(5);
            }
        }
        Dictionary<string, long> counts = [];
        cmd.CommandText = "SELECT state,count(*) FROM hits GROUP BY state";
        using (var r = cmd.ExecuteReader())
            while (r.Read()) counts.Add(r.GetString(0), r.GetInt64(1));

        page = (int)Math.Clamp(page, 0L, Math.Max(0, counts.Values.Sum() - 1) / PageSize);
        cmd.CommandText = """
            SELECT state,b,p,q,n,m,piP,piQ,backend FROM hits
            ORDER BY CASE state WHEN 'confirmed' THEN 0 WHEN 'unresolved' THEN 1
              WHEN 'control' THEN 2 ELSE 3 END, rowid DESC
            """;
        List<Hit> hits = [];
        using (var r = cmd.ExecuteReader())
            while (r.Read())
                hits.Add(new(r.GetString(0), r.GetInt64(1), r.GetInt64(2), r.GetInt64(3), r.GetInt64(4),
                    r.GetInt64(5), r.IsDBNull(6) ? null : r.GetInt64(6), r.IsDBNull(7) ? null : r.GetInt64(7), r.GetString(8)));
        // Preserve priority and recency for other states. Sort before paging.
        hits = hits.Where(h => h.State != "rejected")
            .Concat(hits.Where(h => h.State == "rejected").OrderBy(h => h, Comparer<Hit>.Create(Hit.CompareRejected)))
            .Skip(page * PageSize).Take(PageSize).ToList();
        var snapshot = new Snapshot(jobs, boxes, analytic, counts, hits, page);
        cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE name='mirrors'";
        if ((long)cmd.ExecuteScalar()! > 0)
        {
            cmd.CommandText = "SELECT b,p,q,n,m,source FROM mirrors ORDER BY rowid DESC";
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    snapshot.Mirrors.Add(new("mirror", r.GetInt64(0), r.GetInt64(1), r.GetInt64(2),
                        r.GetInt64(3), r.GetInt64(4), null, null, r.GetString(5)));
            cmd.CommandText = """
                SELECT CAST(json_extract(position,'$.Done') AS INTEGER),
                       CAST(json_extract(position,'$.Target') AS INTEGER),
                       CAST(json_extract(position,'$.Base') AS INTEGER)
                FROM mirror_progress WHERE id=1
                """;
            using var progress = cmd.ExecuteReader();
            if (progress.Read()) snapshot = snapshot with
            {
                SweepDone = progress.GetInt64(0), SweepTarget = progress.GetInt64(1), SweepBase = progress.GetInt64(2)
            };
        }
        tx.Commit();
        return snapshot;
    }
}

internal class RateWindow
{
    readonly Queue<(double Time, long Boxes, Dictionary<string, Job> Active)> samples = new();
    int previousWorkers;
    double last;

    public Snapshot Measure(Snapshot current, double now, int workers)
    {
        if (workers != previousWorkers || now - last > 12 || now < last) samples.Clear();
        previousWorkers = workers;
        last = now;
        if (workers == 0) return current with { Speed = 0 };
        while (samples.Count > 0 && now - samples.Peek().Time > 60) samples.Dequeue();
        var active = current.Jobs.Where(j => j.State == "running").ToDictionary(j => j.Id);
        if (samples.Count > 0 && samples.Peek().Boxes > current.Boxes) samples.Clear();
        samples.Enqueue((now, current.Boxes, active));
        var start = samples.Peek();
        double elapsed = now - start.Time;
        if (elapsed < 3.5) return current;

        Job Estimate(Job job)
        {
            if (job.State != "running") return job;
            var first = samples.First(s => s.Active.ContainsKey(job.Id));
            var previous = first.Active[job.Id];
            double seconds = now - first.Time;
            if (seconds < 3.5 || previous.Boxes > job.Boxes) return job;
            double speed = (job.Boxes - previous.Boxes) / seconds;
            // Count recent progress only. The first contraction can remove
            // most of a root instantly, before expensive enumeration starts.
            var covered = previous.Remaining - job.Remaining;
            double? eta = seconds >= 8 && covered > 0 && job.Remaining > 0 && speed > 0
                ? seconds * ((double)job.Remaining / (double)covered) : null;
            return job with { Speed = speed, Seconds = eta };
        }
        return current with { Speed = (current.Boxes - start.Boxes) / elapsed, Jobs = current.Jobs.Select(Estimate).ToList() };
    }
}
