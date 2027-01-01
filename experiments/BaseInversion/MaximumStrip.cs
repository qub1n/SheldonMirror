using static System.Math;

// M=h*b+l > Y=l*b+h. The first digits of their ranks are H>r.
// Increasing means p=Y (the product belongs to the smaller value).
readonly record struct MaximumStrip(Range64 M, Range64 N, Range64 Y,
    bool Increasing, Range64 Leading, Z Slow, Z Fast, Z Low, Z High)
{
    static readonly Z S=Z.One<<80;
    static long Up(long x,long y) => (long)Ceil(x,y);
    static long Ratio(long h,long x,long y) => (long)((Int128)h*x/y);

    public static IEnumerable<MaximumStrip> Cover(Range64 m,bool increasing,
        int subdivisions=16,long? rankAtRight=null,Func<Range64,RankProfile?>? transfer=null)
    {
        if (m.L<2 || m.H>Numbers.Max || m.Width<0 || subdivisions<1)
            throw new ArgumentOutOfRangeException();
        long b0=Max(5,Root(m.L,2)+1);
        long first=increasing ? 2*b0+3 : Max(2*b0+2,(long)((Z)b0*b0/42)+1);
        if (first>=m.H) yield break;
        // A supplied anchor is pi(M.H). At most ceil(width/2) odd numbers
        // in (M.L,M.H]. Otherwise use existing rank enclosures.
        Range64 n;
        Z slow,fast;
        if (transfer is not null)
        {
            if (rankAtRight.HasValue) throw new ArgumentException("Select one rank source.");
            if (transfer(m) is not RankProfile profile) yield break;
            n=profile.N;
            slow=profile.Low.Num*S/profile.Low.Den;
            fast=Ceil(profile.High.Num*S,profile.High.Den);
            if (m.L>Limit)
            {
                // Intersect with the unanchored analytic estimate even when
                // the supplied rank is too far away to improve the window.
                n=n.Meet(Bounds.Rank(m.L).Low,Bounds.Rank(m.H).High);
                if (n.Width<0) yield break;
                slow=Z.Max(slow,n.L*S/m.H);
                fast=Z.Min(fast,Ceil(n.H*S,m.L));
            }
        }
        else
        {
            n=rankAtRight is long exact ?
                new(Max(1,exact-(m.Width+1)/2),exact) :
                new(Bounds.Rank(m.L).Low,Bounds.Rank(m.H).High);
            slow=n.L*S/m.H;
            fast=Ceil(n.H*S,m.L);
        }
        if (m.L>Limit)
        {
            // The analytic density envelopes decrease above the sieve.
            slow=Z.Max(slow,(Bounds.Analytic(m.H).Low-1)*S/m.H);
            fast=Z.Min(fast,Ceil((Bounds.Analytic(m.L).High+1)*S,m.L));
        }
        if (slow>fast)
        {
            if (transfer is not null) yield break;
            throw new InvalidOperationException("Incompatible rank bounds");
        }
        for (long y0=first;y0<m.H;)
        {
            long y1=Min(m.H-1,y0+y0/subdivisions);
            Range64 y=new(y0,y1);
            y0=y1+1;
            var rho=RankDigits.Density(y.L,y.H);
            Z u=(Z)rho.L<<48,v=(Z)rho.H<<48;
            long left=Max(4,Up(2*m.L,y.H)),right=Min(Root(m.H,2),(m.H-2)/b0);
            if (left>right) continue;
            // l=floor(h*Y/M). For fixed M, p/(h*l) falls with both h and l.
            // If M=q, p/(h*l)=(M-l)/h^2+1/l. If M=p, h*l=N.
            bool TooSmall(long h)
            {
                long l=y.H>=m.L ? h-1 : Ratio(h,y.H,m.L);
                if (!increasing) return h*l<n.L;
                Z sq=(Z)h*h;
                return u*(Max(0,m.L-l)*(Z)l+sq)>S*sq*l;
            }
            bool TooLarge(long h)
            {
                long l=Max(2,Ratio(h,y.L,m.H));
                if (!increasing) return h*l>n.H;
                Z sq=(Z)h*h;
                return v*((m.H-l)*(Z)l+sq)<S*sq*l;
            }
            long end=right+1;
            while (left<end)
            {
                long mid=left+(end-left)/2;
                if (TooSmall(mid)) left=mid+1; else end=mid;
            }
            if (left>right || TooLarge(left)) continue;
            long start=left;
            while (start<right)
            {
                long mid=start+(right-start+1)/2;
                if (TooLarge(mid)) right=mid-1; else start=mid;
            }
            long bl=Max(Max(b0,left+1),m.L/right),bh=m.H/left;
            if (bl>bh || (Z)bh*bh<=y.L) continue;
            // H = h*rho_M + Y/(b^2-1)*(rho_M-rho_Y).
            Z wlo=y.L*S/((Z)bh*bh-1), whi=Z.Min(S,Ceil(y.H*S,(Z)bl*bl-1));
            Z low=Floor((slow-v)*(slow<v ? whi : wlo),S);
            Z high=Ceil((fast-u)*(fast>u ? whi : wlo),S);
            yield return new(m,n,y,increasing,new(left,right),slow,fast,low,high);
        }
    }

    public Z Count(long l,long h)
    {
        Z size=h-l+1;
        return size+Sum(size,S,Fast,Fast*l+High)+Sum(size,S,-Slow,-Slow*l-Low);
    }

    public IEnumerable<(long h,long H)> Points(long l,long h)
    {
        if (Count(l,h)==0) yield break;
        if (l==h)
        {
            long hi=(long)Floor(Fast*h+High,S);
            for (long i=(long)Ceil(Slow*h+Low,S);i<=hi;i++) yield return (h,i);
            yield break;
        }
        long mid=l+(h-l)/2;
        foreach (var t in Points(l,mid)) yield return t;
        foreach (var t in Points(mid+1,h)) yield return t;
    }

    public Range64 Bases(long h,long H)
    {
        if (H<2 || 2*H>h) return new(1,0);
        return new(Max(h+1,Max(M.L/h,N.L/H)), Min((M.H-2)/h,(N.H-1)/H));
    }

    static long Invert(long a,long m)
    {
        long r=m,s=a,x=0,y=1;
        while (s>0)
        {
            long k=r/s;
            (r,s)=(s,r-k*s);
            (x,y)=(y,x-k*y);
        }
        return r==1 ? (x<0 ? x+m : x) : 0;
    }

    // The only possible l, or no point. The small oracle includes nonprimes
    // but requires gcd(h,b)=1, as any actual solution must.
    public Hit? Restore(long h,long H,long b)
    {
        long inv=Invert(h,b);
        if (inv==0) return null;
        long l=Increasing ? (long)((Int128)H*inv%b) : (long)((Int128)H*b/h)+1;
        if (l<2 || l>=h || !M.Has(h*b+l) || !Y.Has(l*b+h)) return null;
        long n=h*l,d=n/b,e=n%b;
        if (d<1 || e<1 || (Increasing ? e!=H || d>=e : d!=H || e>=d)) return null;
        long r=Increasing ? d : e;
        if (2*r>l || !N.Has(H*b+r)) return null;
        return Increasing ? new(b,l,h) : new(b,h,l);
    }
}
