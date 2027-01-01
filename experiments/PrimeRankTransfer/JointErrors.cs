using System.Numerics;

// Sections 13-14. All inequalities use scaled integers, including the local psi bound.
static class JointErrors
{
    const long S = StepBounds.Scale;
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Joint error certificate failed");
    }

    // L and U bound li(x)-gamma-W(x)-target. Keep gamma common to all ends.
    internal record End(int X, long T, long TUpper, Z RootLo, Z RootHi, Z HLo, Z HHi, Z L, Z U)
    {
        // Sufficient to take R=0 with an integer shift of the target and 0<gamma<1.
        public bool Fits(int shift) =>
            100*(L-(Z)shift*S)>-81*HLo && 100*(U+(Z)(2-shift)*S)<81*HLo;
    }

    internal static End Make(int x,int target,Func<int,int> pi)
    {
        int k=BitOperations.Log2((uint)x);
        var (l,u)=StepBounds.LogRatio(x,1L<<k);
        var (a,b)=StepBounds.LogRatio(2,1);
        long t=l+k*a, T=u+k*b;
        Check(11*S<t && T<18*S && x<40_000_000);
        int j0=t<16*S ? 3 : 4;
        Check(T<=(S<<(j0+1)));
        Z lo=StepBounds.LogRatio(t,S<<j0).lo+j0*a-(Z)target*S;
        Z hi=StepBounds.LogRatio(T,S<<j0).hi+j0*b-(Z)target*S+1;
        Z power=t, upper=T;
        for (int j=1; j<=96; j++)
        {
            lo+=power; hi+=upper;
            Z div=(Z)S*(j+1)*(j+1);
            power=power*t*j/div;
            upper=Ceil(upper*T*j,div);
        }
        for (int j=2; j<=k; j++)
        {
            Z count=(Z)pi((int)Root(x,j))*S;
            lo-=Ceil(count,j); hi-=count/j;
        }
        Z root=(Z)Root((Z)x<<80,2)<<8;
        return new(x,t,T,root,root+256,root*S/T,Ceil((root+256)*S,t),lo,hi);
    }

    // Enclose K by the extreme values of 1/log^2 times the exact mass of dt/sqrt(t).
    internal static (Z low,Z high) Kernel(End x,End y)
    {
        Check(x.X<y.X);
        return (2*(y.RootLo-x.RootHi)*S*S/((Z)y.TUpper*y.TUpper),
                Ceil(2*(y.RootHi-x.RootLo)*S*S,(Z)x.T*x.T));
    }

    static void Example(Func<int,int> pi,int b,int a,int c,int A,int C,int shiftP,int shiftQ)
    {
        int M(int n) => n%b*b+n/b;
        End p=Make(a*b+c,a*c,pi), P=Make(A*b+C,A*C,pi);
        End q=Make(C*b+A,M(A*C),pi), Q=Make(c*b+a,M(a*c),pi);
        foreach (var x in new[]{p,P,q,Q}) Check(pi(x.X)-pi(x.X-1)==1);
        Z zpLo=P.L-p.U,zpHi=P.U-p.L,zqLo=Q.L-q.U,zqHi=Q.U-q.L;
        Console.WriteLine($"b={b} 1000*zP in [{Floor(1000*zpLo,S)},{Ceil(1000*zpHi,S)}] 1000*zQ in [{Floor(1000*zqLo,S)},{Ceil(1000*zqHi,S)}]");
        Z qMass=q.HHi+Q.HHi+Kernel(q,Q).high;
        int local=b==7006 ? 94 : 68;
        Check(q.X>=1_400_000 && Q.X<=13_000_000);
        Check(100*(-zqHi+S)>local*qMass);
        Console.WriteLine($"  Q rejected for C={local}/100, upper radius in thousandths {Ceil(10*local*qMass,S)-1000}");
        if (b==7006) return;
        Check(p.Fits(shiftP) && P.Fits(shiftP) && q.Fits(shiftQ) && Q.Fits(shiftQ));
        if (b!=4159) return;

        // Control with modified increments, explicitly NOT a digit-product example.
        var left=Kernel(q,p); var middle=Kernel(p,Q); var right=Kernel(Q,P);
        Z z1=zpHi+68*S, z2=-zqLo+18*S;
        Check(zpLo>0 && zqHi<0);
        Check(100*(z1+S)<81*(p.HLo+P.HLo+middle.low+right.low));
        Check(100*(z2+S)<81*(q.HLo+Q.HLo+left.low+middle.low));
        Z joint=81*(p.HHi+P.HHi+q.HHi+Q.HHi+left.high+right.high);
        Check(100*(zpLo-zqHi+88*S)>joint);
        Check(100*(zpHi-zqLo+2*S)<81*(p.HLo+P.HLo+q.HLo+Q.HLo+left.low+right.low));
        Console.WriteLine($"  joint upper in thousandths {Ceil(10*joint,S)-2000}, gain in thousandths [{Floor(1620*middle.low,S)},{Ceil(1620*middle.high,S)}]");
    }

    public static void Run(Func<int,int> pi)
    {
        LocalPsi(pi);
        Example(pi,6511,394,843,409,828,-144500,-147275);
        Example(pi,7006,707,555,5621,435,0,0);
        Example(pi,4159,553,820,3054,365,-283850,-292285);
        foreach (int x in new[]{232381,493729,791321,376769})
        {
            var e=Make(x,pi(x),pi);
            Check(e.Fits(-1) && e.Fits(0) && e.Fits(1));
            if (x==493729 || x==376769)
            {
                int target=x==493729 ? 38328 : 29328;
                Check(pi(x)-target==2720 && e.L+2720*S>e.HHi);
            }
        }
        var composite=Make(1534540,116661,pi);
        Check(composite.U+S < -composite.HHi);
        FixedEnds.Run(pi);
    }

    const long Unit=1L<<32;
    static readonly long Log2Floor=StepBounds.LogRatio(2,1).lo>>16;
    // 0 <= Unit*log(p)-LogLower(p) <= 130, 2 <= p <= 13 million.
    static long LogLower(int p)
    {
        int k=BitOperations.Log2((uint)p);
        long b=1L<<k, t=Unit*(p-b)/(p+b), t2=t*t>>32;
        long lo=k*Log2Floor;
        for (int j=1; j<=19; j+=2)
        {
            lo+=2*(t/j);
            t=t*t2>>32;
        }
        return lo;
    }

    static void LocalPsi(Func<int,int> pi)
    {
        const int last=13_000_000;
        // Only higher powers need storage. At a prime the jump is log(x).
        var powers=new SortedDictionary<int,int>();
        for (int p=2; p*p<=last; p++)
            if (pi(p)>pi(p-1))
                for (long x=p*p; x<=last; x*=p) powers.Add((int)x,p);
        using var next=powers.GetEnumerator();
        bool more=next.MoveNext();
        long lower=0, upper=0;
        int previous=0, root=1;
        for (int x=2; x<=last; x++)
        {
            int rank=pi(x), prime=rank>previous ? x : 0;
            previous=rank;
            if (more && x==next.Current.Key)
            {
                Check(prime==0);
                prime=next.Current.Value;
                more=next.MoveNext();
            }
            if (prime!=0)
            {
                long d=LogLower(prime);
                lower+=d; upper+=d+130;
            }
            if ((root+1)*(root+1)<=x) root++;
            if (x<1_400_000) continue;
            // Entire real slab [x,x+1), including both sides of each interior jump.
            Check(100*Math.Max(upper-x*Unit,(x+1)*Unit-lower)<=68*root*Unit);
        }
        Check(!more);
        Console.WriteLine($"psi certified C=68/100 on [1400000,{last}], primes={previous}, higher powers={powers.Count}");
    }
}
