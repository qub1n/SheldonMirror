using System.Text.Json;

public sealed record SkipHit(long B, long P, long Q, long N, long M, long PiP, long PiQ, long D, bool Keeps73)
{
    // Both endpoints are primes with verified ranks. Neither may be deleted.
    public static SkipHit? FromRanks(long b,long p,long q,long n,long m,long i,long j)
    {
        if (p == q || n < 1 || m < 1 || n == m || n == q || m == p || (p < q) != (n < m)) return null;
        long f = p < q ? i-n : j-m, g = p < q ? j-m : i-n;
        if (f < 0 || f > g) return null;
        long small = Math.Min(i,j), large = Math.Max(i,j);
        bool keep = f <= Math.Max(0,small-22) && g-f <= Math.Max(0,large-Math.Max(21,small)-1);
        return new(b,p,q,n,m,i,j,g,keep);
    }
}

public sealed record SkipReport(int Version, int Max, int Budget, int NextBase, bool Complete, List<SkipHit> Hits)
{
    public const int Format = 1;
    public static string DefaultFolder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SheldonMirror", "dmin");

    public static SkipReport Read(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        var result = JsonSerializer.Deserialize<SkipReport>(stream);
        if (result is not { Version: Format, Max: >= 2 and <= 1_000_000_000, Budget: >= 0,
            NextBase: >= 2, Hits: not null }) throw new InvalidDataException("Neplatný report D_min.");
        return result;
    }

    public IEnumerable<(int Low,int High,SkipHit? Best)> Bands(bool preserve, bool omitControl)
    {
        for (long start = 10; start <= Max; start *= 10)
        {
            int low = (int)start, high = (int)Math.Min(Max, 10*start-1);
            var best = Hits.Where(h => (!preserve || h.Keeps73) &&
                (!omitControl || h is not { B: 10, P: 73, Q: 37 }) &&
                Math.Max(h.P,h.Q) >= low && Math.Max(h.P,h.Q) <= high)
                .MinBy(h => h.D);
            yield return (low, high, best);
        }
    }
}

public sealed record SkipBand(long Low, long High, int Budget, long Boxes, bool Complete,
                              int Waiting, SkipHit? Best, SkipHit? Preserved, decimal? Coverage = null,
                              decimal? AfterCuts = null, int? ActiveBudget = null);
public sealed record WideReport(List<SkipBand> Bands)
{
    public const string FileName = "decades.json";
    public static WideReport Read(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        return JsonSerializer.Deserialize<WideReport>(stream) ?? throw new InvalidDataException("Neplatný report dekád.");
    }
}
