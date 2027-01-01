using static System.Math;

// Two independent ways of obtaining S_z are benchmarked. Only the offline
// selectivity check uses the archived ranks to reconstruct S_z.
readonly record struct Gap(long A, long B, long Target)
{
    public static int Root(long n)
    {
        int r = (int)Sqrt(n);
        while ((long)r*r > n) r--;
        while ((long)(r+1)*(r+1) <= n) r++;
        return r;
    }

    public int Depth(int basisPoints) => Max(5,(int)((long)Root(B)*basisPoints/10000));

    // W=30. For fixed h mod 30 and (t-2h) mod 60, F is quadratic in
    // floor((t-2h)/60). Tabulate the value and two forward differences.
    static readonly (long Constant,long First,long Second)[] table = Build();

    static long Direct(int h,int span)
    {
        static bool Unit(int x) => x%2!=0 && x%3!=0 && x%5!=0;
        long count = 0;
        for (int i=0; 2*i<=span; i++)
            if (Unit(h+i))
                for (int j=i; j<=span-i; j++)
                    if (Unit(h+j)) count++;
        return count;
    }

    static (long,long,long)[] Build()
    {
        var result = new (long,long,long)[30*60];
        for (int h=0; h<30; h++)
        for (int d=0; d<60; d++)
        {
            long a=Direct(h,d), b=Direct(h,d+60), c=Direct(h,d+120);
            result[h*60+d]=(a,b-a,c-2*b+a);
        }
        return result;
    }

    static long F(long h,long t)
    {
        long span=t-2*h;
        if (span<0) return 0;
        var (a,b,c)=table[h%30*60+span%60];
        long x=span/60;
        return a+b*x+c*x*(x-1)/2;
    }

    public static void CheckTable()
    {
        for (int h=0; h<30; h++)
        for (int d=180; d<300; d++)
            if (F(h,d+2*h)!=Direct(h,d)) throw new InvalidDataException("F");
    }

    // -1 is the original untrimmed strip. Positive counts restrict r <= sqrt(B).
    public long Error(int z,int parts)
    {
        long h=z+1, end=Root(B)+1, l0=Root(4*A);
        if (parts==-1) return F(h,h+B/h)-F(h,l0);
        if (parts<=0 || z<5 || z>A) throw new ArgumentOutOfRangeException();
        if (end<=h) return 0;
        long total=0;
        for (int i=0; i<parts; i++)
        {
            long l=h+(end-h)*i/parts, u=h+(end-h)*(i+1)/parts-1;
            if (l>u) continue;
            long low=u*u<=A ? u+A/u : l0, high=l+B/l;
            total+=F(l,high)-F(u+1,high)-F(l,low)+F(u+1,low);
        }
        return total;
    }

    // Exact wheel count, equivalent to one strip for every r. No partition
    // of the same rows can reduce the upper bound further at fixed z,W.
    static readonly int[] units = Enumerable.Range(0,30)
        .Select(i=>Enumerable.Range(1,i).Count(j=>j%2!=0 && j%3!=0 && j%5!=0)).ToArray();

    public long Rows(int z)
    {
        static long Prefix(long n) => 8*(n/30)+units[n%30];
        long total=0,end=Root(B);
        for (long r=z+1; r<=end; r++)
            if (r%2!=0 && r%3!=0 && r%5!=0)
                total+=Prefix(B/r)-Prefix(Max(r-1,A/r));
        return total;
    }

    public bool Pass(long survivors,int z,int parts) =>
        Target<=survivors && survivors-Target<=Error(z,parts);

    // All recorded inputs have (z+1)^3 > B. Count surviving composites
    // by unordered prime pairs in the exact hyperbolic strip.
    public long Composites(int z,int[] primes)
    {
        static int Upper(int[] list,long x)
        {
            int i=Array.BinarySearch(list,(int)x);
            return i<0 ? ~i : i+1;
        }
        long h=z+1;
        if (B/h/h>=h) throw new ArgumentOutOfRangeException();
        long sum=0;
        int lo=Upper(primes,A/h), hi=Upper(primes,B/h);
        for (int i=Upper(primes,z); i<hi; i++)
        {
            long r=primes[i];
            while (hi>i && r*primes[hi-1]>B) hi--;
            while (lo>i && r*primes[lo-1]>A) lo--;
            sum+=hi-Max(lo,i);
        }
        return sum;
    }
}
