// Exact Lehmer prime counting for the experiment (x <= 10^11).
internal sealed class RankCount
{
    const int N = 65536;
    readonly int[] pi = Numbers.Pi.Value;
    readonly int[] primes;
    readonly int[][] phi = new int[96][];

    internal RankCount()
    {
        primes = Enumerable.Range(2, 400000).Where(i => pi[i] != pi[i-1]).ToArray();
        phi[0] = Enumerable.Range(0, N).ToArray();
        for (int i = 1; i < phi.Length; i++)
        {
            var prev = phi[i-1];
            phi[i] = new int[N];
            for (int j = 0; j < N; j++) phi[i][j] = prev[j] - prev[j / primes[i-1]];
        }
    }

    long Phi(long x, int a)
    {
        if (a == 0) return x;
        if (x < N && a < phi.Length) return phi[a][x];
        if (x < pi.Length && (long)primes[a] * primes[a] > x)
            return Math.Max(1, pi[x] - a + 1);
        return Phi(x, a - 1) - Phi(x / primes[a-1], a - 1);
    }

    internal long Count(long x)
    {
        if (x < pi.Length) return pi[x];
        if (x > 100_000_000_000) throw new ArgumentOutOfRangeException(nameof(x));
        long cube = (long)Math.Cbrt(x);
        while (cube*cube*cube > x) cube--;
        while ((cube+1)*(cube+1)*(cube+1) <= x) cube++;
        int b = pi[(int)Math.Sqrt(x)], a = pi[(int)Math.Sqrt((int)Math.Sqrt(x))], c = pi[cube];
        long result = Phi(x, a) + (long)(b + a - 2) * (b - a + 1) / 2;
        for (int i = a; i < b; i++)
        {
            long w = x / primes[i];
            result -= Count(w);
            if (i >= c) continue;
            int end = pi[(int)Math.Sqrt(w)];
            for (int j = i; j < end; j++) result -= pi[w / primes[j]] - j;
        }
        return result;
    }

    internal void Run(string source, string destination)
    {
        if (Count(100_000_000) != 5761455 || Count(1_000_000_000) != 50847534 ||
            Count(10_000_000_000) != 455052511 || Count(100_000_000_000) != 4118054813)
            throw new Exception("Lehmer check failed");
        using var output = new StreamWriter(destination);
        output.WriteLine("base,p,q,n,m,pi_p,pi_q");
        int k = 0;
        foreach (var row in File.ReadLines(source).Skip(1))
        {
            long[] z = row.Split(',').Select(long.Parse).ToArray();
            var (b,p,q,n,m) = (z[0],z[1],z[2],z[3],z[4]);
            if (Numbers.Reverse(p,b) != q || Numbers.Product(p,b) != n || Numbers.Reverse(n,b) != m ||
                new[] {p,q,n,m}.Distinct().Count()!=4 || !Numbers.Prime(p) || !Numbers.Prime(q))
                throw new Exception(row);
            output.WriteLine($"{row},{Count(p)},{Count(q)}");
            if (++k % 5000 == 0) { output.Flush(); Console.WriteLine(k); }
        }
        Console.WriteLine($"Total {k}");
    }
}
