global using Z = System.Numerics.BigInteger;
global using static Numbers;
global using System.Diagnostics;

public static class Numbers
{
    public const long Max = 1_000_000_000_000_000_000;
    public static Z Floor(Z x, Z m) => Z.DivRem(x, m, out var r) - (r < 0 ? 1 : 0);
    public static Z Ceil(Z x, Z m) => -Floor(-x, m);
    public static Z Sum(Z n, Z m, Z a, Z v)
    {
        Z s = 0;
        while (true)
        {
            Z u = Floor(a, m), w = Floor(v, m);
            s += u * n * (n - 1) / 2 + w * n;
            a -= u * m; v -= w * m;
            if (a * n + v < m) return s;
            (n, v, m, a) = ((a * n + v) / m, (a * n + v) % m, a, m);
        }
    }
    public static long Root(Z x, int k)
    {
        long l = 0, h = Max + 1;
        while (h - l > 1)
        {
            long m = (h + l) / 2;
            if (Z.Pow(m, k) <= x) l = m; else h = m;
        }
        return l;
    }
    public static Z Reverse(Z x, long b, int pad = 0)
    {
        Z y = 0;
        while (x > 0 || pad > 0) { y = y * b + x % b; x /= b; pad--; }
        return y;
    }
    public static IEnumerable<long> Digits(long x, long b)
    {
        do { yield return x % b; x /= b; } while (x != 0);
    }
    public static long Product(long x, long b) => Digits(x, b).Aggregate(1L, (v, d) => v * d);
    public static bool Prime(long x)
    {
        if (x < 2) return false;
        foreach (int p in (ReadOnlySpan<int>)[2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37])
        {
            if (x % p == 0) return x == p;
        }
        long d = x - 1; int s = 0;
        while (d % 2 == 0) { s++; d /= 2; }
        long Mul(long a, long b) => (long)((UInt128)a * (ulong)b % (ulong)x);
        foreach (long w in (ReadOnlySpan<long>)[2, 325, 9375, 28178, 450775, 9780504, 1795265022])
        {
            long a = w % x, y = 1;
            if (a == 0) continue;
            for (long t = d; t > 0; t /= 2) { if (t % 2 == 1) y = Mul(y, a); a = Mul(a, a); }
            if (y == 1 || y == x - 1) continue;
            for (int j = 1; j < s && y != x - 1; j++) y = Mul(y, y);
            if (y != x - 1) return false;
        }
        return true;
    }
    public const int Limit = 10_000_000;
    public static readonly Lazy<int[]> Pi = new(() =>
    {
        var pi = new int[Limit + 1];
        for (int i = 2; i <= Limit; i++)
        {
            bool prime = pi[i] == 0;
            if (prime && i <= Limit / i) for (int j = i * i; j <= Limit; j += i) pi[j] = -1;
            pi[i] = pi[i - 1] + (prime ? 1 : 0);
        }
        return pi;
    });
}

public record struct Strip(Z Slope, Z Low, Z High, Z Den)
{
    public Z Count(long l, long h)
    {
        Z n = h - l + 1;
        return Sum(n, Den, Slope, Slope * l + High) + Sum(n, Den, -Slope, -Slope * l - Low) + n;
    }
    public IEnumerable<(long, Z)> Points(long l, long h)
    {
        if (Count(l, h) == 0) yield break;
        if (l == h)
        {
            for (Z c = Ceil(Slope * l + Low, Den); c * Den <= Slope * l + High; c++) yield return (l, c);
        }
        else
        {
            long mid = (l + h) / 2;
            foreach (var p in Points(l, mid)) yield return p;
            foreach (var p in Points(mid + 1, h)) yield return p;
        }
    }
}

// Positive fixed-point arithmetic. All discarded remainders rounded outwards.
public static class Bounds
{
    static readonly Z Scale = Z.One << 128;
    static readonly (Z, Z) Ln2 = Series(2, 1);
    static (Z, Z) Series(Z x, Z y)
    {
        // 2 atanh((x-y)/(x+y)), 1 <= x/y <= 2. Tail < 1 ulp after 48 terms.
        Z a = x - y, b = x + y, lo = 0, hi = 0, u = a * Scale / b, v = Ceil(a * Scale, b);
        for (int j = 1; j < 96; j += 2)
        {
            lo += u / j; hi += Ceil(v, j);
            u = u * a * a / (b * b); v = Ceil(v * a * a, b * b);
        }
        return (2 * lo, 2 * hi + 1);
    }
    static (Z, Z) Log(Z x, Z y)
    {
        int k = (int)(x / y).GetBitLength() - 1;
        var (l, h) = Series(x, y << k);
        return (l + k * Ln2.Item1, h + k * Ln2.Item2);
    }
    // Integrate the decreasing derivative 1/log(x) from a cached left endpoint.
    // The error bound uses the largest sqrt and smallest log on the entire bin.
    record struct Segment(long Low, long High, long Slow, long Fast);
    [ThreadStatic] static Dictionary<long, Segment>? cache;
    // Both endpoints are inside a previously computed segment. Reuse
    // its monotone affine bounds without evaluating any new logarithms.
    internal static Range64 CachedBand(long lo, long hi, Range64 fallback)
    {
        if (lo<=Limit || cache==null) return fallback;
        long size = 1L << (System.Numerics.BitOperations.Log2((ulong)lo)-10);
        long start = lo & -size;
        if (hi>=start+size || !cache.TryGetValue(start,out var r)) return fallback;
        long lower = r.Low + (long)((Int128)r.Slow*(lo-start)>>60);
        long upper = r.High + (long)(((Int128)r.Fast*(hi-start)+(1L<<60)-1)>>60);
        return new(Math.Max(fallback.L,lower),Math.Min(fallback.H,upper));
    }
    // On one cached segment both affine bounds have slope >= this value.
    // The returned integer is in units of 1/2^20.
    public static long LowerSlope(long lo, long hi)
    {
        if (lo <= Limit) return 0;
        long size = 1L << (System.Numerics.BitOperations.Log2((ulong)lo) - 10);
        long start = lo / size * size;
        if (hi >= start + size) return 0;
        _ = Rank(lo);
        return cache![start].Slow >> 40;
    }
    public static (long Low, long High) Rank(long x)
    {
        if (x <= Limit) return (Pi.Value[x], Pi.Value[x]);
        cache ??= new();
        const long scale = 1L << 60;
        long size = 1L << (System.Numerics.BitOperations.Log2((ulong)x) - 10);
        long start = x / size * size, delta = x - start;
        if (!cache.TryGetValue(start, out var r))
        {
            long end = Math.Min(Max, start + size - 1);
            var (low, high) = Enclose(start, end);
            long slow = (long)(Scale * scale / Log(end, 1).Item2);
            long fast = (long)Ceil(Scale * scale, Log(start, 1).Item1);
            cache[start] = r = new(low, high, slow, fast);
        }
        return (r.Low + (long)((Int128)r.Slow * delta >> 60),
            r.High + (long)(((Int128)r.Fast * delta + scale - 1) >> 60));
    }
    public static (long Low, long High) Analytic(long x) => Enclose(x, x);
    static (long Low, long High) Enclose(long x, long end)
    {
        var (t, T) = Log(x, 1);
        // 0 < Euler gamma < 1. For x=2 log(log x) is negative.
        Z lo = x == 2 ? -Scale : Log(t, Scale).Item1, hi = Scale + (x == 2 ? 0 : Log(T, Scale).Item2);
        Z u = t, v = T;
        for (int j = 1; ; j++)
        {
            lo += u; hi += v;
            Z den = Scale * (j + 1) * (j + 1);
            u = u * t * j / den; v = Ceil(v * T * j, den);
            if (T * 2 < Scale * (j + 2) && v < Scale / 1000000) { hi += 2 * v; break; }
        }
        Z s = Scale;
        Z err = Ceil((Root(end, 2) + 1) * 195 * s * s * (t * t + 2 * t * s + 10 * s * s), 100 * t * t * t);
        return (Math.Max(0, (long)Ceil(lo - err, s)), (long)(hi / s));
    }
}
