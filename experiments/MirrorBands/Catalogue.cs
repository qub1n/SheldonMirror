using System.Diagnostics;

// Independent checks of a frozen export. No access to the service or its sieve.
internal static class Catalogue
{
    static long Reverse(long x, long b)
    {
        long r = 0;
        for (; x > 0; x /= b) r = checked(r*b + x%b);
        return r;
    }

    static long Product(long x, long b)
    {
        long r = 1;
        for (; x > 0; x /= b) r = checked(r*(x%b));
        return r;
    }

    static bool Prime(long x)
    {
        for (long d = 2; d <= x/d; d++)
            if (x%d == 0) return false;
        return x >= 2;
    }

    static long Gcd(long x, long y)
    {
        while (y != 0) (x,y) = (y,x%y);
        return x;
    }

    static long Count(string exe, long x)
    {
        using var proc = Process.Start(new ProcessStartInfo(exe)
        {
            ArgumentList = { x.ToString(), "--threads=1" },
            UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true
        })!;
        string value = proc.StandardOutput.ReadToEnd();
        proc.WaitForExit();
        if (proc.ExitCode != 0 || !long.TryParse(value, out long rank))
            throw new InvalidDataException($"primecount failed for {x}");
        return rank;
    }

    internal static void Verify(string exe)
    {
        var lines = File.ReadAllLines("data/mirrors.csv");
        if (lines[0] != "b,p,q,n,m") throw new InvalidDataException("CSV header");
        var rows = lines.Skip(1).ToHashSet();
        foreach (var old in new[] {"mirror-reference-1e8", "mirrors-100m", "mirror-k2-400m", "mirrors-316", "mirror-gap"})
            if (!rows.IsSupersetOf(File.ReadLines($"data/{old}.csv").Skip(1)
                    .Select(line => string.Join(",", line.Split(',').Take(5)))))
                throw new InvalidDataException($"Lost a row from {old}");

        var pairs = new HashSet<(long,long)>();
        var bases = new HashSet<long>();
        int both = 0, products = 0, positive = 0, shared = 0, two = 0, normal = 0, cross = 0;
        long last = 0;
        foreach (var line in lines.Skip(1))
        {
            var f = line.Split(',').Select(long.Parse).ToArray();
            if (f.Length != 5) throw new InvalidDataException(line);
            long b = f[0], p = f[1], q = f[2], n = f[3], m = f[4];
            if (b < 2 || b >= p || p >= q || q < last || n >= m || !pairs.Add((p,q)) ||
                new[]{p,q,n,m}.Distinct().Count()!=4 || Reverse(p,b)!=q || Reverse(q,b)!=p ||
                Reverse(m,b)!=n || !Prime(p) || !Prime(q) || Count(exe,p)!=n || Count(exe,q)!=m)
                throw new InvalidDataException(line);
            last = q;
            bases.Add(b);
            if (Reverse(n,b)==m) both++;
            else Console.WriteLine($"One-way rank reversal: {line}");
            long product = Product(p,b);
            if (product==m || (product==n && Reverse(n,b)==m)) products++;
            if ((Int128)q*n > (Int128)p*m) positive++;
            if (Gcd(n,m)>1) shared++;
            if (q/b < b)
            {
                two++;
                long a=p/b, c=p%b, d=m%b, e=m/b;
                if (d<e && e<a && a<c) normal++;
                if (d<a && a<e && e<c) cross++;
            }
        }
        Console.WriteLine($"pairs={pairs.Count} bases={bases.Count} both={both} products={products} maxQ={last}");
        Console.WriteLine($"qn>pm={positive} shared={shared} two={two} d<e<a<c={normal} d<a<e<c={cross}");
    }
}
