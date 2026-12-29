// Enumerate reversed ranks independently of the product-constrained plan.
// Larger rank m determines q, and reversing m gives n < m (even if m ends
// in zero). For primes p<q the reversal of p cannot lose a leading place.
public record SweepCursor(long Done, long Target, long Base = 2, long Rank = 1,
    long DoneRank = 0, long Low = 0, long Before = 0, long Width = 0, SweepLane[]? Lanes = null);

public readonly record struct SweepLane(long Base, long Rank);

public sealed partial class MirrorSweep
{
    const int Legacy = 1_000_000_000;
    public const long LimitQ = 100_000_000_000;
    readonly long limit;
    readonly bool[] composite = new bool[1 << 18];
    int[] primes = new int[16384];
    int available;
    int sieved = 1, count, previous;
    public bool ReferencesChecked { get; private set; }
    public SweepCursor Cursor { get; private set; }
    public bool Finished => Cursor.Done == limit;
    public MirrorSweep(long max, SweepCursor? cursor = null, bool referencesChecked = false)
    {
        limit = Math.Min(max, LimitQ);
        ReferencesChecked = referencesChecked || limit < 400_000_000;
        Cursor = cursor ?? new(0, Math.Min(limit, 100000));
        // Finished v1 checkpoints used Target == Done at the old cap.
        if (Cursor.Done == Legacy && limit > Legacy && Cursor.Width == 0)
            Cursor = new(Legacy, Math.Min(limit, 10L*Legacy), DoneRank: 50_847_534, Width: Legacy);
    }

    void Extend(int target)
    {
        int start = sieved + 1, end = Math.Min(target, sieved + composite.Length);
        Array.Clear(composite);
        for (int p = 2; p * p <= end; p++)
        {
            if (start == 2 ? composite[p - 2] : Pi.Value[p] == Pi.Value[p - 1]) continue;
            for (int j = Math.Max(p * p, (start + p - 1) / p * p); j <= end; j += p)
                composite[j - start] = true;
        }
        for (int j = start; j <= end; j++)
            if (!composite[j - start])
            {
                if (++count == primes.Length) Array.Resize(ref primes, primes.Length * 2);
                primes[count] = j;
                if (j <= Cursor.Done) previous = count;
            }
        sieved = end;
    }

    static long Rev(long x, long b)
    {
        long y = 0;
        while (x > 0) { y = y * b + x % b; x /= b; }
        return y;
    }

    public static bool Qualifies(Candidate c)
    {
        var (b, p, q, n, m) = c;
        if (p >= q || n >= m || p == m || p <= b || Reverse(p, b) != q ||
            Reverse(q, b) != p || Reverse(m, b) != n) return false;
        long product = Product(p, b);
        return product != n && product != m;
    }

    int RankAt(int x)
    {
        int i = Array.BinarySearch(primes, 1, count, x);
        return i >= 0 ? i : ~i - 1;
    }

    // Prior surveys contribute individual verified examples, never coverage.
    void References(List<Candidate> found)
    {
        foreach (var name in new[] { "k2.csv", "all.csv" })
        {
            using var reader = new StreamReader(typeof(MirrorSweep).Assembly.GetManifestResourceStream(name)!);
            reader.ReadLine();
            while (reader.ReadLine() is { } line)
            {
                var a = line.Split(',').Take(5).Select(int.Parse).ToArray();
                var c = new Candidate(a[0], a[1], a[2], a[3], a[4]);
                if (primes[a[3]] != c.P || primes[a[4]] != c.Q) throw new InvalidDataException(line);
                if (Qualifies(c)) found.Add(c);
            }
        }
        ReferencesChecked = true;
    }

    public List<Candidate> Advance(TimeSpan duration, CancellationToken token, int workers = 1)
    {
        List<Candidate> found = [];
        var timer = Stopwatch.StartNew();
        do
        {
            if (Finished || token.IsCancellationRequested) break;
            if (!ReferencesChecked)
            {
                if (sieved < 400_000_000) { Extend(400_000_000); continue; }
                References(found);
                break;
            }
            if (Cursor.Width > 0) { TileStep(found, workers, duration - timer.Elapsed, token); continue; }
            if (sieved < Cursor.Target) { Extend((int)Cursor.Target); continue; }
            if (available == 0) available = RankAt((int)Cursor.Target);
            long b = Cursor.Base;
            if (b > available / 2)
            {
                previous = available;
                if (Cursor.Target == Legacy && limit > Legacy)
                {
                    Cursor = new(Legacy, Math.Min(limit, 10L*Legacy), DoneRank: available, Width: Legacy);
                    primes = [];
                }
                else Cursor = new(Cursor.Target, Math.Min(Math.Min(limit, Legacy), Cursor.Target * 10));
                available = 0;
                continue;
            }
            Scan(found, available, workers, duration - timer.Elapsed, token);
        } while (timer.Elapsed < duration);
        return found;
    }

    SweepLane LegacyChunk(SweepLane lane, int stride, List<Candidate> found)
    {
        int b = (int)lane.Base, m = Math.Max((int)lane.Rank, Math.Max(previous + 1, b + 1));
        // Small chunks keep cancellation and checkpoint latency bounded.
        for (int i = 0; i < 32768 && m <= available; i++, m++)
        {
            int n;
            if (m < (long)b * b)
            {
                int e = m / b, d = m % b;
                if (d >= e) { m = (e + 1) * b - 1; continue; }
                n = d * b + e;
            }
            else
            {
                long reversed = Rev(m, b);
                if (reversed >= m) continue;
                n = (int)reversed;
            }
            int p = primes[n], q = primes[m];
            if (p <= b || (q - p) % (b - 1) != 0 || Rev(p, b) != q) continue;
            Candidate hit = new(b, p, q, n, m);
            if (Qualifies(hit)) found.Add(hit);
        }
        return m > available ? new(b+stride, 1) : new(b, m);
    }

    // One residue class per lane. Only the first inherits a partially scanned
    // base. Keep the stride on restart even if the configured CPU count changes.
    void Scan(List<Candidate> found, long top, int workers, TimeSpan duration, CancellationToken token)
    {
        var c = Cursor;
        if (workers == 1 && c.Lanes == null)
        {
            var start = new SweepLane(c.Base, c.Rank);
            var next = c.Width == 0 ? LegacyChunk(start, 1, found) : TileChunk(start, 1, found);
            Cursor = c with { Base = next.Base, Rank = next.Rank };
            return;
        }
        var lanes = c.Lanes ?? Enumerable.Range(0, 6)
            .Select(i => new SweepLane(c.Base + i, i == 0 ? c.Rank : 1)).ToArray();
        var nextLanes = new SweepLane[lanes.Length];
        var results = new List<Candidate>[lanes.Length];
        var slice = duration / Math.Ceiling((double)lanes.Length / workers);
        Parallel.For(0, lanes.Length, new ParallelOptions { MaxDegreeOfParallelism = workers }, i =>
        {
            var hits = results[i] = [];
            var lane = lanes[i];
            var timer = Stopwatch.StartNew();
            while (lane.Base <= top/2 && !token.IsCancellationRequested)
            {
                lane = c.Width == 0 ? LegacyChunk(lane, lanes.Length, hits)
                                    : TileChunk(lane, lanes.Length, hits);
                if (timer.Elapsed >= slice) break;
            }
            nextLanes[i] = lane;
        });
        foreach (var hits in results) found.AddRange(hits);
        var first = nextLanes.MinBy(l => l.Base);
        Cursor = c with { Base = first.Base, Rank = first.Rank, Lanes = nextLanes };
    }
}
