using System.Numerics;
using static System.Math;

// Sieve (a,b] through z. A survivor that is composite has a unique least
// prime p>z, and a cofactor s>=p with no prime divisor <=17.
// The cofactor bound does not require s to be prime.
static class PartialCount
{
    const int Wheel=510510;
    static readonly bool[] excluded=Exclusions();
    static bool[] Exclusions()
    {
        bool[] result=new bool[Wheel];
        foreach (int p in new[]{2,3,5,7,11,13,17})
            for (int j=0;j<Wheel;j+=p) result[j]=true;
        return result;
    }

    // Stream odd primes up to 10^9, using only small base primes.
    static IEnumerable<int> OddPrimes(int limit)
    {
        int root=(int)Root(limit,2);
        var small=new List<int>();
        for (int p=3;p<=root;p+=2)
            if (Pi.Value[p]>Pi.Value[p-1]) small.Add(p);
        var composite=new bool[Min(limit,1<<18)];
        for (int lo=3;lo<=limit;lo+=2*composite.Length)
        {
            Array.Clear(composite);
            int size=Min(composite.Length,1+(limit-lo)/2);
            foreach (int p in small)
            {
                if (p*p>lo+2*(size-1)) break;
                int first=Max(p*p,((lo+p-1)/p)*p);
                if (first%2==0) first+=p;
                for (int i=(first-lo)/2;i<size;i+=p) composite[i]=true;
            }
            for (int i=0;i<size;i++) if (!composite[i]) yield return lo+2*i;
        }
    }

    public static Range64 Delta(long a,long b,int z) => Blocks(a,b,z,(int)Max(1,b-a))[0];

    // Element i bounds pi(b)-pi(min(a+i*step,b)). Each block can use
    // its own nonnegativity constraint before summing the suffixes.
    public static Range64[] Blocks(long a,long b,int z,int step,int denseLimit=100_000,int block=1<<20)
    {
        if (z<17 || a<z || b<a || b>Numbers.Max || b-a>2_000_000_000 || step<=0 ||
            denseLimit<3 || block<1 || block>1<<20)
            throw new ArgumentOutOfRangeException();
        int blocks=(int)((b-a+step-1)/step);
        var possible=new long[blocks];
        long first=(a+1)|1;
        int length=(int)((b+2-first)/2);
        ulong[] removed=new ulong[(length+63)/64];
        int limit=(int)Root(b,2),small=Min(z,Min(limit,denseLimit));
        var primes=OddPrimes(small).ToArray();
        for (int start=0;start<length;start+=block)
        {
            int stop=Min(length,start+block);
            foreach (int p in primes)
            {
                long s=((first+2L*start+p-1)/p)|1;
                for (int i=(int)((s*p-first)/2);i<stop;i+=p)
                    removed[i>>6]|=1UL<<(i&63);
            }
        }
        foreach (int p in OddPrimes(limit))
        {
            if (p<=small) continue;
            long s=(a/p+1)|1;
            if (p<=z)
            {
                for (int i=(int)((s*p-first)/2);i<length;i+=p)
                    removed[i>>6]|=1UL<<(i&63);
            }
            else
            {
                long last=b/p;
                for (s=Max(s,p);s<=last;s+=2)
                    if (!excluded[s%Wheel]) possible[(s*p-a-1)/step]++;
            }
        }
        var result=new Range64[blocks+1];
        int stopIndex=length;
        for (int i=blocks-1;i>=0;i--)
        {
            long left=a+(long)i*step;
            int begin=(int)((left+2-first)/2);
            int count=stopIndex-begin;
            for (int pos=begin;pos<stopIndex;)
            {
                int bits=Min(64-pos%64,stopIndex-pos);
                ulong mask=ulong.MaxValue>>(64-bits);
                count-=BitOperations.PopCount((removed[pos>>6]>>(pos%64))&mask);
                pos+=bits;
            }
            stopIndex=begin;
            result[i]=new(result[i+1].L+Max(0,count-possible[i]),result[i+1].H+count);
        }
        return result;
    }
}
