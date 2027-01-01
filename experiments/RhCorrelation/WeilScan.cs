using System.Numerics;
using static System.Math;

// Two digits, 34 <= J <= 64 even, R=1. See docs/weil-intervals.md.
internal static class WeilScan
{
    const long FloorX=220_000_000_000_000;
    const long Cap=4_000_000_000_000_000_000;
    const long Unit=1L<<36;
    static long left=-1,right=-1,leftValue,rightValue,nodes;
    static readonly long[] candidates=new long[66], passedP=new long[66], passedQ=new long[66];
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidDataException("Weil scan check failed");
    }

    static long Node(long x)
    {
        Check(x>=40_000_000_000_000 && x<8_000_000_000_000_000_000);
        nodes++;
        return (long)((Int128)x*Unit/Bounds.Analytic(x).High);
    }

    static long Estimate(long a,long d)
    {
        long x=(long)((Int128)a*a*a/d);
        if (x<left || x>=right)
        {
            long width=1L<<(BitOperations.Log2((ulong)x)-12);
            long start=x & -width;
            leftValue=start==right ? rightValue : Node(start);
            left=start;
            right=start+width;
            rightValue=Node(right);
        }
        long ratio=leftValue+(long)((Int128)(rightValue-leftValue)*(x-left)/(right-left));
        return (long)(((Int128)ratio*d+Unit/2)/Unit);
    }

    // Only signed J with sign r are allowed. For d > 64 there is at most one.
    static (int Positive,int Negative) Gaps(int a,int d)
    {
        int x=a%d,y=d,u=1,v=0;
        while (y!=0)
        {
            int k=x/y;
            (x,y)=(y,x-k*y);
            (u,v)=(v,u-k*v);
        }
        if (x!=1) return (0,0);
        return ((a+u)%d,(2*d+u-a%d)%d);
    }
    static void Oracle()
    {
        long count=0;
        for(int d=66;d<=600;d+=2)
        for(int a=31*d+1;a<32*d;a+=2)
        {
            var (plus,minus)=Gaps(a,d);
            for (int j=34;j<=64;j+=2)
            {
                Check((plus==j)==((a*(a-j)+1)%d==0));
                Check((minus==j)==((a*(a+j)-1)%d==0));
                if (plus==j || minus==j) count++;
            }
        }
        Check(count>0);
        Console.WriteLine($"oracle matches {count}");
    }

    static void Test(long a,long d,int j,int sign)
    {
        if (j<34 || j>64 || j%2!=0) return;
        long c=a-sign*j, n=a*c, b=(n+sign)/d-1, e=d-sign;
        Check(b>Max(a,c) && e>0 && e<b && n==d*b+e);
        if ((b&1)!=0) return;
        long p=a*b+c,q=c*b+a,m=e*b+d;
        if (Max(p,q)<=FloorX || Max(p,q)>Cap) return;
        candidates[j]++;
        var v=Bounds.Analytic(p);
        if (n<v.Low || n>v.High) return;
        passedP[j]++;
        v=Bounds.Analytic(q);
        if (m<v.Low || m>v.High) return;
        passedQ[j]++;
        for(long f=3;f<=100000;f+=2)
        {
            if(p%f==0 || q%f==0)
            {
                Console.WriteLine($"witness b={b} p={p} q={q} factor={f}");
                return;
            }
        }
        throw new InvalidDataException($"Unresolved {b} {p} {q} {n} {m}");
    }
    internal static void Run()
    {
        Oracle();
        long dCount=0,steps=0;
        int previous=31*40000;
        for(int d=40000;d<=9000000;d+=2)
        {
            dCount++;
            int a0=Clamp(previous+80,30*d,45*d);
            for (int iteration=0;;iteration++)
            {
                Check(iteration<20);
                steps++;
                int next=(int)Estimate(a0,d);
                if (Abs(next-a0)<=3) break;
                a0=Clamp(next,30*d,45*d);
            }
            previous=a0;
            for (int a=(a0-16)|1;a<=a0+16;a+=2)
            {
                var (plus,minus)=Gaps(a,d);
                Test(a,d,plus,1);
                Test(a,d,minus,-1);
            }
        }
        Console.WriteLine($"d={dCount} nodes={nodes} steps={steps}");
        for(int j=34;j<=64;j+=2)
            Console.WriteLine($"{j} {candidates[j]} {passedP[j]} {passedQ[j]}");
        Console.WriteLine($"overall {candidates.Sum()} {passedP.Sum()} {passedQ.Sum()}");
    }
}
