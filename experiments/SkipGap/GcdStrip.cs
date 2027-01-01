// Product at p, two prime endpoints, and the divisors b-1 and b+1.
// Includes the extra branch at odd b even when the digit reversal fails.
static class GcdStrip
{
    const long Limit = 11_500_000_000;
    const int Block = 1 << 20;
    internal readonly record struct Row(long P, int N, int B, long Q, long V, bool Half);

    static IEnumerable<Row> Candidates(long limit, int left, int right)
    {
        var crossed = new bool[Block];
        var primes = new long[Block];
        var divisors = new List<int>();
        for (int j = 3; j <= limit/j; j+=2)
            if (!divisors.Any(t => j%t == 0)) divisors.Add(j);
        int rank = 1;
        for (long lo = 3; lo <= limit; lo += 2*Block)
        {
            long hi = Math.Min(limit,lo+2*Block-2);
            int last = (int)((hi-lo)/2);
            Array.Clear(crossed);
            foreach (long z in divisors)
            {
                if (z*z > hi) break;
                long first = Math.Max(z*z, (lo+z-1)/z*z);
                if ((first&1)==0) first += z;
                for (int j=(int)((first-lo)/2); j<=last; j+=(int)z) crossed[j]=true;
            }
            int previous = rank;
            for (int j=0; j<=last; ++j)
                if (!crossed[j]) primes[rank++ - previous] = lo+2*j;
            // s=2d for equality, s=2d+1 when V=m-(b^2-1)/2.
            for (int s=2; ; ++s)
            {
                int d=s/2;
                bool half=(s&1)!=0;
                long amin=(long)left*d+1, amax=(long)right*d;
                if (amin*amin >= hi) break;
                if (lo >= 80_000_000 && left >= 21)
                {
                    // |2a-s*p/n| < 1/4. Use only outward integer endpoints.
                    amin=Math.Max(amin,(4L*s*lo-rank+8L*rank-1)/(8L*rank));
                    amax=Math.Min(amax,(4L*s*hi+previous+1)/(8L*(previous+1)));
                }
                for (int a=(int)amin; a<=amax && (long)a*a<hi; ++a)
                for (int c=Math.Max(2,previous/a+1), n=a*c; n<=rank; ++c,n+=a)
                {
                    long p=primes[n-previous-1];
                    if ((p-c)%a!=0 || a==c) continue;
                    long basis=(p-c)/a;
                    if (basis<=a || basis<=c || basis>n) continue;
                    int b=(int)basis;
                    if (n/b!=d || n%b==0 || (half && b%2==0)) continue;
                    long q=(long)c*b+a;
                    long v=(long)(n%b)*b+d-(half?((long)b*b-1)/2:0);
                    if (v<=0 || v>(q+1)/2 || (n<v)!=(p<q) || n==v) continue;
                    yield return new(p,n,b,q,v,half);
                }
            }
        }
        Console.WriteLine($"pi({limit})={rank}");
        if (limit==Limit && rank!=519_991_125) throw new Exception("Rank mismatch");
    }

    static void Check()
    {
        // Independent, direct divisibility checks, without the half-step formula.
        const int max=10000;
        int n=0;
        var expected=new HashSet<Row>();
        for (int p=2;p<=max;++p)
        {
            if (!ExactStrip.IsPrime(p)) continue;
            ++n;
            for (int b=2;b<=n;++b)
            {
                int a=p/b,c=p%b,d=n/b,e=n%b;
                if (a>=b || a<=d || a>22*d || a*c!=n || a==c || e==0) continue;
                long q=c*b+a;
                // Enumerate the first congruence, check the second independently.
                for (long v=n%(b-1); v<=(q+1)/2; v+=b-1)
                    if (v>0 && v!=n && (v<n)==(q<p) && (v+n)%(b+1)==0)
                        expected.Add(new(p,n,b,q,v,v!=e*b+d));
            }
        }
        var got=Candidates(max,1,22).ToList();
        if (!got.Any(t=>t.Half) || got.Count!=expected.Count || !expected.SetEquals(got))
            throw new Exception("Direct divisibility mismatch");
        Console.WriteLine($"Small oracle matched {got.Count} tuples, {got.Count(r=>r.Half)} half");
    }

    static long Count(long q, string algorithm)
    {
        var args = new System.Diagnostics.ProcessStartInfo(
            Path.GetFullPath("build/pc/primecount.exe"))
        {
            ArgumentList = { q.ToString(System.Globalization.CultureInfo.InvariantCulture), algorithm, "-t1" },
            UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true
        };
        using var proc = System.Diagnostics.Process.Start(args) ?? throw new Exception("primecount unavailable");
        string text = proc.StandardOutput.ReadToEnd();
        proc.WaitForExit();
        if (proc.ExitCode != 0 || !long.TryParse(text, out long count) || count<=0 || count>=q)
            throw new Exception($"Unresolved primecount({q})");
        return count;
    }

    static long Gcd(long x, long y)
    {
        while (y!=0) (x,y)=(y,x%y);
        return Math.Abs(x);
    }

    public static void Run()
    {
        Check();
        int[] rows=new int[2], tight=new int[2], prime=new int[2];
        int unresolved=0;
        foreach (var t in Candidates(Limit,21,22))
        {
            int i=t.Half?1:0;
            ++rows[i];
            if (!ExactStrip.InBand(t.Q,t.V,1) || !ExactStrip.InBand(t.Q,t.V,128)) continue;
            ++tight[i];
            if (!ExactStrip.IsPrime(t.Q)) continue;
            ++prime[i];
            Console.WriteLine(t);
            if (ExactStrip.FinalBand(t.Q,t.V))
            {
                long rank=Count(t.Q,"-g");
                if (rank!=Count(t.Q,"-d") || Count(t.P,"-d")!=t.N)
                    throw new Exception($"Rank mismatch: {t}");
                long minus=Gcd(t.P-t.Q,t.N-rank), plus=Gcd(t.P+t.Q,t.N+rank);
                Console.WriteLine($"pi(q)={rank}, G-={minus}, G+={plus}");
                if (rank==t.V || (minus%(t.B-1)==0 && plus%(t.B+1)==0))
                {
                    Console.WriteLine($"Check witness: {t}");
                    ++unresolved;
                }
            }
        }
        for (int i=0;i<2;++i)
            Console.WriteLine($"half={i} rows={rows[i]} tight={tight[i]} prime={prime[i]}");
        if (unresolved!=0) throw new Exception($"Unresolved: {unresolved}");
        Console.WriteLine("No divisor pair for 21d < a <= 22d in the scanned interval");
    }
}
