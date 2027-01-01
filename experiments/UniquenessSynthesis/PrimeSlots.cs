// The archived ranks and errors are deliberately not used to filter rows.
static class PrimeSlots
{
    static readonly int[] Primes = [2,3,5,7,11,13,17,19,23,29,31,37];

    // Number of integers in [2,x] surviving trial division by the first count
    // primes. Retain the sieving primes themselves.
    static long Slots(long x, int count)
    {
        long Count(long z, int i) => z == 0 || i == 0 ? z :
            Count(z, i-1) - Count(z/Primes[i-1], i-1);
        return x < 2 ? 0 : Count(x,count)-1+Primes.Take(count).Count(l => l <= x);
    }

    static long Reverse(long x, long b)
    {
        long y=0;
        for (; x>0; x/=b) y=y*b+x%b;
        return y;
    }

    public static void Run(string csv)
    {
        foreach (int count in new[]{2,4,6,12})
        {
            long brute=0;
            for (int x=1; x<=500; x++)
            {
                if (x>=2 && Primes.Take(count).All(l => x==l || x%l!=0)) brute++;
                if (Slots(x,count)!=brute) throw new Exception("sieve mismatch");
            }
        }
        long[] totals=new long[10];
        foreach (string row in File.ReadLines(csv).Skip(1))
        {
            var f=row.Split(',');
            long b=long.Parse(f[0]), p=long.Parse(f[2]), q=long.Parse(f[3]);
            long n=1;
            for(long x=p; x>0; x/=b) n*=x%b;
            long m=Reverse(n,b);
            if (Reverse(p,b)!=q || n!=long.Parse(f[4]) || m!=long.Parse(f[5])
                || (p-q)%(b-1)!=0 || (n-m)%(b-1)!=0) throw new Exception(row);
            totals[0]++;
            if(Math.Sign(p-q)!=Math.Sign(n-m)) continue;
            totals[1]++;
            int i=2;
            foreach(int count in new[]{2,4,6,12})
            {
                long sp=Slots(p,count), sq=Slots(q,count);
                if(Math.Abs(m-n)>Math.Abs(sq-sp)) break;
                totals[i++]++;
                if(n>sp || m>sq) break;
                totals[i++]++;
            }
            if (p==73 && i!=totals.Length) throw new Exception("lost 73");
            if (i==totals.Length && totals[^1]<=4) Console.WriteLine($"b={b} p={p} q={q} n={n} m={m}");
        }
        Console.WriteLine(string.Join(" ",totals));
        long phi=1, wheel=1;
        foreach(int l in Primes) { phi*=l-1; wheel*=l; }
        if(20*phi>=3*wheel) throw new Exception("density");
        Console.WriteLine($"phi={phi} wheel={wheel}");
    }
}
