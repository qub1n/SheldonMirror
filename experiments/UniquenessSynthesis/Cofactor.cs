using System.Numerics;

// For a=26..34, X>10^18 and d=1. All approximations have outward bounds.
static class Cofactor
{
    static readonly Z S=Z.One<<112;
    static readonly Z QMax=Z.Pow(10,26);
    static readonly (Z lo,Z hi) Ln2=LogRatio(2,1);

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Cofactor check failed");
    }

    static (Z,Z) LogRatio(Z x,Z y)
    {
        Check(y<=x && x<=2*y);
        Z a=x-y,b=x+y,l=0,h=0,u=S*a/b,v=Ceil(S*a,b);
        for(int j=1;j<=79;j+=2)
        {
            l+=u/j; h+=Ceil(v,j);
            u=u*a*a/(b*b); v=Ceil(v*a*a,b*b);
        }
        return (2*l,2*h+1);
    }

    static (Z lo,Z hi) Log(Z x)
    {
        int k=(int)x.GetBitLength()-1;
        var (l,h)=LogRatio(x,Z.One<<k);
        return (l+k*Ln2.lo,h+k*Ln2.hi);
    }

    // li(x)/x, scaled by S. Here 0 < gamma + log(log x) < 6.
    static (Z lo,Z hi) Density(Z x)
    {
        var (t,T)=Log(x);
        Check(t>25*S && T<60*S);
        Z lo=0,hi=6*S,u=t,v=T;
        for(int j=1;j<=160;j++)
        {
            lo+=u; hi+=v;
            Z den=S*(j+1)*(j+1);
            u=u*t*j/den; v=Ceil(v*T*j,den);
        }
        return (lo/x,Ceil(hi+2*v,x));
    }

    // z=e/c=(pi(q)-1)/(q-a), q=(a-z)c^2+a.
    static (Z lo,Z hi) ZBounds(int a,long l,long h)
    {
        Z lo=0,hi=S;
        for(int i=0;i<4;i++)
        {
            Z ql=(a*S-hi)*l*l/S+a,qh=Ceil((a*S-lo)*h*h,S)+a;
            Check(ql>=2657 && qh<=QMax);
            Z err=Ceil(12*S,5*Root(ql,2))+Ceil(a*S,ql-a);
            lo=Z.Max(lo,Density(qh).lo-err);
            hi=Z.Min(hi,Density(ql).hi+err);
            if (lo>hi) break;
        }
        return (lo,hi);
    }

    record struct Window(long C0,long C1,long P0,long P1);
    static Window Corridor(int a)
    {
        const long first=160_000_000,last=1_700_000_000_000;
        Check(Log((Z)(a*(a-1)+1)*last).lo*100>(a*100+114)*S);
        Check((Z)a*last*last+a<QMax && (Z)a*first*first+a<Numbers.Max);
        var band=new Window(long.MaxValue,0,long.MaxValue,0);
        void Split(long l,long h)
        {
            var (zl,zh)=ZBounds(a,l,h);
            if (zl>zh) return;
            Z k=(a*a+1)*S,u=k-a*zh,v=k-a*zl;
            long p0=(long)(u*l/S),p1=(long)Ceil(v*h,S);
            Check(p0>60_184 && p1<=Numbers.Max);
            // pi(p)/p = a/(a^2+1-az). Büthe's one-sided error for pi(p).
            Z err=Ceil(22*S*S,10*Root(p0,2)*Log(p0).lo);
            if ((Density(p1).lo-err)*u>a*S*S || Density(p0).hi*v<a*S*S) return;
            if (h-l<=Root(l,2)/20)
            {
                band=new(Math.Min(l,band.C0),Math.Max(h,band.C1),
                         Math.Min(p0,band.P0),Math.Max(p1,band.P1));
                return;
            }
            long mid=(l+h)/2;
            Split(l,mid); Split(mid+1,h);
        }
        Split(first,last);
        return band;
    }

    static long Count(string file,long x)
    {
        var info=new ProcessStartInfo(Path.GetFullPath(file)) {
            UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,
            ArgumentList={x.ToString(),"--threads=1"}
        };
        using var proc=Process.Start(info) ?? throw new Exception("primecount unavailable");
        long n=long.Parse(proc.StandardOutput.ReadToEnd().Trim());
        proc.WaitForExit();
        Check(proc.ExitCode==0 && n>0 && n<x);
        return n;
    }

    // Enumerate exactly the primes of rank a*c in the supplied interval.
    static long Sieve(long lo,long hi,long before,int a,Action<long,long> hit,int size=1<<21)
    {
        Check(lo>=3 && lo<=hi && size>0 && size%64==0);
        int root=(int)Root(hi,2);
        var flags=new bool[root+1];
        var primes=new List<int>();
        for(int j=3;j<=root;j+=2)
        {
            if (flags[j]) continue;
            primes.Add(j);
            if (j<=root/j) for(int i=j*j;i<=root;i+=2*j) flags[i]=true;
        }
        long first=lo|1;
        int[] steps=primes.ToArray(),next=new int[steps.Length];
        for(int j=0;j<steps.Length;j++)
        {
            int r=steps[j];
            long start=Math.Max((long)r*r,((first+r-1)/r|1)*r);
            next[j]=(int)((start-first)/2);
        }
        var bits=new ulong[size/64];
        long n=before,target=(n/a+1)*a;
        for(long p=first;p<=hi;p+=2*size)
        {
            Array.Clear(bits);
            int len=(int)Math.Min(size,(hi-p)/2+1);
            for(int j=0;j<steps.Length;j++)
            {
                int r=steps[j],i=next[j];
                for(;i<len;i+=r) bits[i>>6]|=1UL<<(i&63);
                next[j]=i-len;
            }
            for(int j=0;j<len;j+=64)
            {
                ulong word=~bits[j>>6];
                if (len-j<64) word&=(1UL<<(len-j))-1;
                long end=n+BitOperations.PopCount(word);
                while (target<=end)
                {
                    for(long k=n+1;k<target;k++) word&=word-1;
                    Check(word!=0);
                    hit(p+2*(j+BitOperations.TrailingZeroCount(word)),target/a);
                    word&=word-1;
                    n=target;
                    target+=a;
                }
                n=end;
            }
        }
        return n;
    }

    static void Oracle()
    {
        Check(9*S<4*81*Z.Pow(3,81));
        Check(Log(4_000_000_000_000_000).hi<36*S && Log(35).hi*100<356*S);
        var expected=new List<(long,long)>();
        var actual=new List<(long,long)>();
        int n=1;
        for(int x=3;x<=50_000;x+=2)
        {
            int d=2;
            while (d*d<=x && x%d!=0) d++;
            if (d*d>x && ++n%3==0) expected.Add((x,n/3));
        }
        long answer=Sieve(3,50_000,1,3,(p,c)=>actual.Add((p,c)));
        Check(n==answer && actual.SequenceEqual(expected));
        actual.Clear();
        answer=Sieve(4,50_000,2,3,(p,c)=>actual.Add((p,c)),128);
        Check(n==answer && actual.SequenceEqual(expected));
        Console.WriteLine($"oracle tuples={actual.Count}");
    }

    public static void Run(string file,int first,int last)
    {
        Check(26<=first && first<=last && last<=34);
        Oracle();
        for (int a=first;a<=last;a++)
        {
            var clock=Stopwatch.StartNew();
            var w=Corridor(a);
            Console.WriteLine($"a={a} {w} width={w.P1-w.P0+1}");
            if (w.P1==0) continue;
            long n0=Count(file,w.P0-1),total=0,integral=0,close=0,unresolved=0;
            var (l,h)=ZBounds(a,w.C0,w.C1);
            long n1=Sieve(w.P0,w.P1,n0,a,(p,c)=>{
                if (c<w.C0 || c>w.C1) return;
                total++;
                if ((p-c)%a!=0) return;
                long b=(p-c)/a,e=a*c-b;
                if (e<1 || e>=c || b<=c || b<=a || Gcd(b,a)!=1 || Gcd(a,c)!=1) return;
                integral++;
                if (S*e<l*c || S*e>h*c) return;
                close++;
                var (u,v)=ZBounds(a,c,c);
                if (S*e<u*c || S*e>v*c) return;
                Z q=(Z)b*c+a;
                if (q<=Numbers.Max) return;
                for (int j=2;j<=10000;j++) if (q%j==0) {
                    Console.WriteLine($"a={a} p={p} c={c} e={e} q={q} factor={j}");
                    return;
                }
                Z residue=Z.ModPow(2,q-1,q);
                Console.WriteLine($"a={a} p={p} c={c} e={e} q={q} Fermat={residue}");
                if (residue==1) unresolved++;
            });
            Check(Count(file,w.P1)==n1);
            Console.WriteLine($"a={a} ranks={n0}..{n1} total={total} integral={integral} close={close} unresolved={unresolved} time={clock.ElapsedMilliseconds}ms");
            Check(unresolved==0);
        }
    }
    static long Gcd(long x,long y) => (long)Z.GreatestCommonDivisor(x,y);
}
