// Enumerate reversed ranks independently of the product-constrained plan.
// Larger rank m determines q, and reversing m gives n < m (even if m ends
// in zero). For primes p<q the reversal of p cannot lose a leading place.
public record SweepCursor(int Done, int Target, int Base = 2, int Rank = 1);

public sealed class MirrorSweep
{
    public const int LimitQ = 1_000_000_000;
    readonly int limit;
    readonly bool[] composite = new bool[1 << 18];
    int[] primes = new int[16384];
    int available;
    int sieved = 1, count, previous;
    public bool ReferencesChecked { get; private set; }
    public SweepCursor Cursor { get; private set; }
    public bool Finished => Cursor.Done == limit;
    public MirrorSweep(long max, SweepCursor? cursor = null, bool referencesChecked = false)
    {
        limit = (int)Math.Min(max, LimitQ);
        ReferencesChecked = referencesChecked || limit < 400_000_000;
        Cursor = cursor ?? new(0, Math.Min(limit, 100000));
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

    static long Rev(int x, int b)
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

    public List<Candidate> Advance(TimeSpan duration, CancellationToken token)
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
            if (sieved < Cursor.Target) { Extend(Cursor.Target); continue; }
            if (available == 0) available = RankAt(Cursor.Target);
            int b = Cursor.Base, m = Math.Max(Cursor.Rank, Math.Max(previous + 1, b + 1));
            if (b > available / 2)
            {
                previous = available;
                Cursor = new(Cursor.Target, (int)Math.Min(limit, (long)Cursor.Target * 10));
                available = 0;
                continue;
            }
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
            Cursor = m > available ? new(Cursor.Done, Cursor.Target, b + 1) : Cursor with { Rank = m };
        } while (timer.Elapsed < duration);
        return found;
    }
}
