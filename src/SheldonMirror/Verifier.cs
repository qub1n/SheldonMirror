public record Evidence(string State, long? PiP, long? PiQ, string Backend);
public sealed class Verifier(CancellationToken cancel)
{
    readonly Dictionary<long, long> cache = new();
    public long Calls;
    static readonly string Exe = Path.Combine(AppContext.BaseDirectory, OperatingSystem.IsWindows() ? "primecount.exe" : "primecount");
    public long Count(long x, bool second = false)
    {
        if (!second && x <= Limit) return Pi.Value[x];
        if (!second && cache.TryGetValue(x, out long saved)) return saved;
        cancel.ThrowIfCancellationRequested();
        Calls++;
        using var child = Process.Start(new ProcessStartInfo(Exe, $"{x} {(second ? "-d" : "-g")} -t1")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true
        })!;
        try
        {
            if (OperatingSystem.IsWindows() && !child.HasExited)
            {
                try { child.PriorityClass = ProcessPriorityClass.Idle; } catch (InvalidOperationException) { }
            }
            var output = child.StandardOutput.ReadToEndAsync();
            while (!child.WaitForExit(200)) cancel.ThrowIfCancellationRequested();
            if (child.ExitCode != 0 || !long.TryParse(output.Result, out long rank) || rank <= 0 || rank > x)
                throw new IOException("primecount failed");
            if (!second)
            {
                if (cache.Count > 4096) cache.Clear();
                cache[x] = rank;
            }
            return rank;
        }
        finally { if (!child.HasExited) child.Kill(true); }
    }

    public Evidence Verify(Candidate c)
    {
        var (b, p, q, n, m) = c;
        long? a = null, d = null;
        string backend = Math.Max(p, q) <= Limit ? "sieve" : "sieve/Gourdon";
        try
        {
            if (b < 2 || p < 2 || q < 2 || p > Max || q > Max || !Prime(p) || !Prime(q) ||
                Reverse(p, b) != q || Product(p, b) != n || Reverse(n, b) != m ||
                new[] { p, q, n, m }.Distinct().Count() != 4) return new("rejected", null, null, "digits/primes");
            a = Count(p);
            if (a != n)
            {
                // A failed product does not imply a failed mirror. Only pay
                // for a second prime count if the reversed rank could fit.
                var (lo, hi) = Bounds.Rank(q);
                var other = Reverse(a.Value, b);
                if (p < q) while (other < lo) other *= b;
                if (other >= lo && other <= hi)
                    d = Count(q);
                return new("rejected", a, d, backend);
            }
            d = Count(q);
            if (d != m) return new("rejected", a, d, backend);
            if (c == new Candidate(10, 73, 37, 21, 12)) return new("control", a, d, backend);
            // Independent digit reconstruction from most significant to least.
            var digits = Digits(p, b).Reverse().ToArray();
            Z rev = 0, w = 1, product = 1;
            foreach (long digit in digits) { rev += w * digit; product *= digit; w *= b; }
            if (rev != q || product != n || Digits(n, b).Aggregate(Z.Zero, (s, v) => s * b + v) != m)
                throw new IOException("digit disagreement");
            if (Count(p, true) != n || Count(q, true) != m) throw new IOException("rank disagreement");
            return new("confirmed", a, d, backend + " + Deleglise-Rivat");
        }
        catch (Exception e) when (e is IOException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            return new("unresolved", a, d, backend + " " + e.Message);
        }
    }

    public static IEnumerable<Candidate> Oracle(int max)
    {
        var ranks = new int[max + 1];
        for (int p = 2; p <= max; p++)
        {
            bool prime = true;
            for (int i = 2; i <= p / i; i++) if (p % i == 0) { prime = false; break; }
            ranks[p] = ranks[p - 1] + (prime ? 1 : 0);
        }
        for (int p = 2; p <= max; p++) if (ranks[p] != ranks[p - 1])
            for (int b = 2; b < p; b++)
            {
                int q = 0, n = 1, m = 0;
                for (int v = p; v > 0; v /= b) { q = q * b + v % b; n *= v % b; }
                if (q < 2 || q > max || n != ranks[p] || ranks[q] == ranks[q - 1]) continue;
                for (int v = n; v > 0; v /= b) m = m * b + v % b;
                if (m == ranks[q] && new[] { p, q, n, m }.Distinct().Count() == 4) yield return new(b, p, q, n, m);
            }
    }
}
