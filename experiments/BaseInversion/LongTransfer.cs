using static System.Math;
using System.Numerics;

// Absolute comparison, independent of the anchor. Büthe (1.8) and Table 2.
// Count prime powers separately. Only the square root can exceed the tiny sieve.
static class PowerRank
{
    static readonly Z S=Z.One<<128;
    static (Z,Z) LogRatio(Z x,Z y)
    {
        Z a=x-y,b=x+y,l=0,h=0,u=a*S/b,v=Ceil(a*S,b);
        for (int i=1;i<96;i+=2)
        {
            l+=u/i;
            h+=Ceil(v,i);
            u=u*a*a/(b*b);
            v=Ceil(v*a*a,b*b);
        }
        return (2*l,2*h+1);
    }
    static readonly (Z L,Z H) Ln2=LogRatio(2,1);

    public static Range64 At(long x)
    {
        if (x<2 || x>Numbers.Max) throw new ArgumentOutOfRangeException(nameof(x));
        int k=BitOperations.Log2((ulong)x);
        var (t,T)=LogRatio(x,1L<<k);
        t+=k*Ln2.L;
        T+=k*Ln2.H;
        // -1 < gamma + log(log x) < 5 on this domain.
        Z low=-S,high=5*S,u=t,v=T;
        for (int j=1;j<=160;j++)
        {
            low+=u;
            high+=v;
            Z d=S*(j+1)*(j+1);
            u=u*j*t/d;
            v=Ceil(v*j*T,d);
        }
        high+=2*v;
        long root=Root(x,2);
        for (int j=2;j<=k;j++)
        {
            var rank=Bounds.Rank(j==2 ? root : Root(x,j));
            low-=Ceil(S*rank.High,j);
            high-=S*rank.Low/j;
        }
        Z error=Ceil((root+1)*S*S,t);
        low-=x>=640_000_000_000_000_000 ? Ceil(88*error,100) : error;
        high+=error;
        var old=Bounds.Analytic(x);
        return new Range64((long)Ceil(low,S),(long)Floor(high,S)).Meet(old.Low,old.High);
    }
}

// Bounds on pi(B)-pi(A) supplied once for a group of short windows.
// Either side of the intermediate point A is allowed.
sealed class LongTransfer(RankPin pin,long a,Range64 delta)
{
    public RankProfile? For(Range64 m)
    {
        if (m.L<2 || m.Width<0 || m.H>pin.X || a<1 || a>pin.X ||
            delta.L<0 || delta.Width<0 || delta.H>pin.X-a)
            throw new ArgumentOutOfRangeException();
        long sites=JumpSites.Count(a);
        long loss=Max(0,sites-JumpSites.Count(m.L));
        long gain=Max(0,JumpSites.Count(m.H)-sites);
        Range64 n=new(pin.Rank-delta.H-loss,pin.Rank-delta.L+gain);
        n=n.Meet(PowerRank.At(m.L).L,PowerRank.At(m.H).H);
        n=n.Meet(Max(1,pin.Rank-JumpSites.Count(pin.X)+JumpSites.Count(m.L)),pin.Rank);
        if (n.Width<0) throw new InvalidOperationException("Incompatible rank bounds");
        return new(n,new(n.L,m.H),new(n.H,m.L),m.Width,false);
    }
}
