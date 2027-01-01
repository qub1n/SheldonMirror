using System.Numerics;

// Exact first rank p = P_(ac), with no size cut on the reversed endpoint.
static class ExactStrip
{
    const int Start = 80_000_000;
    const int End = 1_600_000_000;
    const long ExtendedEnd = 4_100_000_000;
    internal readonly record struct Point(int B, long P, long Q, int N, long M);

    // Enumerate all (a,c) with ac in the current prime-index block.
    // The rank of 2 is 1, outside the two-digit domain ac >= 4.
    static IEnumerable<Point> Enumerate(int lower, long upper)
    {
        const int block = 1 << 19;
        var crossed = new bool[block];
        var primes = new uint[block];
        var divisors = new List<int>();
        for (int j = 3; j <= upper / j; j += 2)
            if (!divisors.Any(t => j % t == 0)) divisors.Add(j);
        int rank = 1;
        for (long lo = 3; lo <= upper; lo += 2 * block)
        {
            long hi = Math.Min(upper, lo + 2 * block - 2);
            Array.Clear(crossed);
            foreach (long z in divisors)
            {
                if (z * z > hi) break;
                long first = Math.Max(z * z, (lo + z - 1) / z * z);
                if ((first & 1) == 0) first += z;
                for (int j = (int)((first-lo)/2); j <= (hi-lo)/2; j += (int)z) crossed[j] = true;
            }
            int previous = rank;
            for (int j = 0; j <= (hi-lo)/2; ++j)
                if (!crossed[j]) primes[rank++ - previous] = (uint)(lo + 2*j);
            if (hi <= lower) continue;
            for (int a = 2; (long)a * a < hi; ++a)
            for (int c = Math.Max(2, previous / a + 1), n = a*c; n <= rank; ++c, n += a)
            {
                uint p = primes[n - previous - 1];
                if (p <= lower || (p - (uint)c) % (uint)a != 0) continue;
                uint quotient = (p - (uint)c) / (uint)a;
                if (quotient <= a || quotient <= c || quotient > n || a == c) continue;
                int b = (int)quotient;
                int d = n / b, e = n % b;
                if (e == 0 || (a < c ? d >= e : d <= e)) continue;
                long q = (long)c * b + a, m = (long)e * b + d;
                if (m >= q || m == p) continue;
                yield return new(b,p,q,n,m);
            }
        }
        Console.WriteLine($"pi({upper})={rank}");
    }

    // Necessary even before primality of q is tested. Dusart (6.6).
    internal static bool InBand(long q, long m, int h)
    {
        if (q <= 60184) return true;
        long j = h == 1 ? BitOperations.Log2((ulong)q) : BigInteger.Pow(q,h).GetBitLength()-1;
        Int128 target = (Int128)q * h * 1000000;
        return (Int128)m * (693147*j - 1100000L*h) <= target
            && (Int128)m * (693148*(j+1) - 1000000L*h) >= target;
    }

    internal static bool IsPrime(long q)
    {
        if (q % 2 == 0) return q == 2;
        for (long i = 3; i * i <= q; i += 2)
            if (q % i == 0) return false;
        return q >= 2;
    }

    // Dusart (6.7). For log(q)=u/v, multiply m <= or >=
    // q*(1/log(q) + 1/log(q)^2 + (k/1000)/log(q)^3) by 1000*u^3.
    // This function of log(q) is decreasing, so take the opposite endpoint.
    internal static bool FinalBand(long q, long m)
    {
        if (q <= 2_953_652_287) return true;
        const int h = 4096;
        BigInteger j = BigInteger.Pow(q,h).GetBitLength()-1;
        BigInteger v = 1_000_000L*h;
        BigInteger Difference(BigInteger u, int k) =>
            1000*m*u*u*u - q*v*(1000*u*u + 1000*u*v + k*v*v);
        return Difference(693147*j, 2334) <= 0
            && Difference(693148*(j+1), 2000) >= 0;
    }

    public static void Run(bool extend)
    {
        // Check the whole enumeration before applying either analytic bound.
        const int small = 5000;
        var expected = new HashSet<Point>();
        int n = 0;
        for (int p = 2; p <= small; ++p)
        {
            bool prime = true;
            for (int t = 2; t*t <= p; ++t) if (p%t == 0) { prime=false; break; }
            if (!prime) continue;
            ++n;
            for (int b = 2; b <= n; ++b)
            {
                int a = p/b, c = p%b;
                if (a >= b || a*c != n || n%b == 0) continue;
                long q = c*b+a, m = n%b*b+n/b;
                if (m < q && m != p && p != q && n != m && (n<m)==(p<q))
                    expected.Add(new(b,p,q,n,m));
            }
        }
        var actual = Enumerate(0, small).ToList();
        if (!expected.SetEquals(actual) || actual.Count != expected.Count)
            throw new Exception("Direct oracle mismatch");
        Console.WriteLine($"Direct oracle matched {actual.Count} tuples");
        int total = 0, coarse = 0, tight = 0, primeCount = 0;
        int lower = extend ? End : Start;
        long upper = extend ? ExtendedEnd : End;
        int pending = 0;
        foreach (var t in Enumerate(lower, upper))
        {
            ++total;
            if (!InBand(t.Q, t.M, 1)) continue;
            ++coarse;
            if (!InBand(t.Q, t.M, 128)) continue;
            ++tight;
            if (!IsPrime(t.Q)) continue;
            ++primeCount;
            Console.WriteLine(t);
            if (FinalBand(t.Q, t.M))
            {
                Console.WriteLine($"Pending exact rank: {t}");
                ++pending;
            }
        }
        Console.WriteLine($"total={total}, coarse={coarse}, tight={tight}, prime={primeCount}");
        if (pending != 0) throw new InvalidOperationException($"Unresolved: {pending}");
        Console.WriteLine($"No exact pair in {lower} < p <= {upper}");
    }
}
