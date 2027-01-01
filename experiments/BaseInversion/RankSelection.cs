using static System.Math;

// The two rank intervals are ordered by the product side, not by magnitude.
readonly record struct RankWindow(Range64 N, Range64 M, Range64 B, bool Increasing)
{
    // Exact real-base projection onto integer e for this d. Empty iff Width < 0.
    public Range64 Last(long d, Range64 initial)
    {
        long l = Max(B.L,2*d+1);
        if (l>B.H || M.H<=d || N.H<=(Int128)d*l) return new(1,0);
        long low = Max(initial.L,(long)Int128.Max(1,N.L-(Int128)d*B.H));
        long high = Min(initial.H,Min((B.H-1)/2,Min(N.H-d*l,(N.H-d)/(2*d+1))));
        if (Increasing) low=Max(low,d+1);
        else high=Min(high,d-1);
        if (low>high) return new(1,0);

        // d times the extreme possible m-d, without real division.
        var (n,_,b,_) = this;
        Int128 AtLow(long e) => (Int128)e*Max(d*Max(l,2*e+1),n.L-e);
        Int128 AtHigh(long e) => e*Int128.Min((Int128)d*b.H,n.H-e);
        Int128 lower = (Int128)d*(M.L-d), upper = (Int128)d*(M.H-d);
        if (AtHigh(high)<lower || AtLow(low)>upper) return new(1,0);
        long end=high;
        while (low<end)
        {
            long mid=low+(end-low)/2;
            if (AtHigh(mid)<lower) low=mid+1;
            else end=mid;
        }
        if (AtLow(low)>upper) return new(1,0);
        long start=low;
        while (start<high)
        {
            long mid=start+(high-start+1)/2;
            if (AtLow(mid)>upper) high=mid-1;
            else start=mid;
        }
        return new(low,high);
    }

    // Exact common integer bases after Last. Both ranks use the SAME b.
    public Range64 Bases(long d, long e) => B.Meet(
        Max(2*Max(d,e)+1,Max((long)Ceil(N.L-e,d),(long)Ceil(M.L-d,e))),
        Min((long)Floor(N.H-e,d),(long)Floor(M.H-d,e)));

    // Necessary rational slope interval for the entire D block. Count only,
    // without iterating either digit. Ignore the clipping to E in the count.
    public Z Wedge(Range64 ds, Range64 es)
    {
        Z x=Z.Max((Z)B.L*es.L,M.L-ds.H), y=N.H-es.L;
        Z u=M.H-ds.L, v=Z.Max((Z)B.L*ds.L,N.L-es.H);
        if (y<=0 || u<=0 || x*v>u*y) return 0;
        Z count=ds.Width+1;
        return count+Sum(count,v,u,u*ds.L)+Sum(count,y,-x,-x*ds.L);
    }

    public IEnumerable<(long d,Range64 e)> Bands(Range64 ds, Range64 es)
    {
        if (ds.Width<0 || es.Width<0) yield break;
        if (ds.Width==0)
        {
            var band=Last(ds.L,es);
            if (band.Width>=0) yield return (ds.L,band);
            yield break;
        }
        if (Wedge(ds,es)==0) yield break;
        long mid=ds.L+ds.Width/2;
        foreach (var row in Bands(new(ds.L,mid),es)) yield return row;
        foreach (var row in Bands(new(mid+1,ds.H),es)) yield return row;
    }
}

readonly record struct Selection(Range64 P, Range64 Q, RankWindow W,
    Range64 A, Range64 C, Range64 D, Range64 E)
{
    static long Up(long x,long y) => (long)Ceil(x,y);
    static long SqrtUp(Z x) => x<=0 ? 0 : Root(x-1,2)+1;

    // Outer cover of a whole max(p,q) interval. Both directions keep p
    // on the product side. q > b^2/42 and both p,q >= 2b+2.
    public static Selection? FromMaximum(Range64 maximum,bool increasing)
    {
        if (maximum.L<2 || maximum.H>Numbers.Max || maximum.Width<0)
            throw new ArgumentOutOfRangeException();
        long b0=Max(5,Root(maximum.L,2)+1);
        long low=increasing ? 2*b0+3 : Max(2*b0+2,(long)((Z)b0*b0/42)+1);
        if (low>=maximum.H) return null;
        Range64 small=new(low,maximum.H-1);
        Selection? result=increasing ? Create(small,maximum,true) : Create(maximum,small,false);
        if (result is not Selection box) return null;
        var a=box.A;
        var c=box.C;
        var u=RankDigits.Density(box.P.L,box.P.H);
        var v=RankDigits.Density(box.Q.L,box.Q.H);
        Z scale=RankDigits.Unit;
        // Keep p and pi(p) correlated even when the lower prime is unknown.
        Z lo=(Z)Max(0,box.Q.L-a.H)*(scale*a.L-u.H);
        Z hi=(Z)(box.Q.H-a.L)*(scale*a.H-u.L);
        if (hi<=0) return null;
        var b=box.W.B.Meet(Max(b0,SqrtUp(Ceil(lo,(Z)u.H*a.L))),
            Min(Root(42*(Z)box.Q.H-1,2),Root(hi/((Z)u.L*a.H),2)));
        if (b.Width<0) return null;
        a=a.Meet(box.P.L/b.H,box.P.H/b.L);
        c=c.Meet(box.Q.L/b.H,box.Q.H/b.L);
        if (a.Width<0 || c.Width<0 || !RankDigits.Product(ref b,a,ref c,u)) return null;
        var d=box.D.Meet(box.W.N.L/b.H,box.W.N.H/b.L);
        var e=box.E.Meet(Max(b.L/1764,box.W.M.L/b.H),box.W.M.H/b.L);
        if (!RankDigits.Pair(ref a,ref d,u,v) || !RankDigits.Pair(ref c,ref e,v,u)) return null;
        if (increasing) { d=d.Meet(1,e.H-1); e=e.Meet(d.L+1,e.H); }
        else { e=e.Meet(1,d.H-1); d=d.Meet(e.L+1,d.H); }
        if (d.Width<0 || e.Width<0) return null;
        return box with { W=box.W with { B=b }, A=a, C=c, D=d, E=e };
    }

    // Enclose a box using only the two argument intervals, no prescribed digits.
    public static Selection? Create(Range64 p, Range64 q, bool increasing)
    {
        if (p.L<2 || q.L<2 || p.H>Numbers.Max || q.H>Numbers.Max ||
            p.Width<0 || q.Width<0) throw new ArgumentOutOfRangeException();
        if (increasing ? p.L>=q.H : q.L>=p.H) return null;
        Range64 n=new(Bounds.Rank(p.L).Low,Bounds.Rank(p.H).High);
        Range64 m=new(Bounds.Rank(q.L).Low,Bounds.Rank(q.H).High);
        Range64 a=new(2,Root(p.H,2)), c=new(2,Root(q.H,2));
        Range64 b=new(Max(5,Root(Max(p.L,q.L),2)+1),
            Min((Min(p.H,q.H)-2)/2, Min(n.H,m.H)-1));
        Range64 d=new(1,a.H/2), e=new(1,c.H/2);
        while (b.Width>=0 && a.Width>=0 && c.Width>=0 && d.Width>=0 && e.Width>=0)
        {
            var old=(a,b,c,d,e);
            a=a.Meet(Max(p.L/b.H,Max(2*d.L,Up(n.L,c.H))),Min(b.H-1,Min(p.H/b.L,n.H/c.L)));
            if (a.Width<0) return null;
            c=c.Meet(Max(q.L/b.H,Max(2*e.L,Up(n.L,a.H))),Min(b.H-1,Min(q.H/b.L,n.H/a.L)));
            if (increasing) { a=a.Meet(2,c.H-1); c=c.Meet(a.L+1,c.H); }
            else { c=c.Meet(2,a.H-1); a=a.Meet(c.L+1,a.H); }
            if (a.Width<0 || c.Width<0) return null;

            // b^2=(q-a)(p/n-1/a). Every factor is positive at a solution.
            Z lo = (Z)Max(0,q.L-a.H)*Z.Max(0,(Z)p.L*a.L-n.H);
            Z hi = (Z)(q.H-a.L)*((Z)p.H*a.H-n.L);
            if (hi<=0) return null;
            b=b.Meet(Max(Max(a.L,c.L)+1,SqrtUp(Ceil(lo,(Z)n.H*a.L))),
                Min(Root(hi/((Z)n.L*a.H),2),Min((p.H-c.L)/a.L,(q.H-a.L)/c.L)));
            if (b.Width<0) return null;
            d=d.Meet(Max(n.L/b.H,Up(n.L-e.H,b.H)),Min(Min(a.H/2,c.H-1),(n.H-e.L)/b.L));
            e=e.Meet(Max(m.L/b.H,Up(m.L-d.H,b.H)),Min(c.H/2,(m.H-d.L)/b.L));
            if (increasing) { d=d.Meet(1,e.H-1); e=e.Meet(d.L+1,e.H); }
            else { e=e.Meet(1,d.H-1); d=d.Meet(e.L+1,d.H); }
            if (old==(a,b,c,d,e)) return new(p,q,new(n,m,b,increasing),a,c,d,e);
        }
        return null;
    }

    public IEnumerable<(long d,Range64 e)> Bands() => W.Bands(D,E);

    // Small oracle comparison only. Return whole base intervals, never loop
    // through e. The reverse rank falls strictly as the base increases.
    public IEnumerable<(long a,long c,long d,Range64 b)> Runs()
    {
        foreach (var (d,band) in Bands())
        for (long a=Max(A.L,2*d);a<=A.H;a++)
        {
            long first=Max(C.L,Max(2*band.L,Up(W.N.L,a)));
            long last=Min(C.H,W.N.H/a);
            if (W.Increasing) first=Max(first,a+1);
            else last=Min(last,a-1);
            for (long c=first;c<=last;c++)
            {
                long n=a*c;
                var e=band.Meet(1,c/2);
                if (e.Width<0) continue;
                long l=Max(W.B.L,Max(Max(a,c)+1,Max(Up(n-e.H,d),Max(Up(P.L-c,a),Up(Q.L-a,c)))));
                long h=Min(W.B.H,Min((n-e.L)/d,Min((P.H-c)/a,(Q.H-a)/c)));
                Int128 M(long x) => (Int128)(n-d*x)*x+d;
                if (l>h || M(l)<W.M.L || M(h)>W.M.H) continue;
                long r=h;
                while (l<r)
                {
                    long x=l+(r-l)/2;
                    if (M(x)>W.M.H) l=x+1;
                    else r=x;
                }
                if (M(l)<W.M.L) continue;
                long s=l;
                while (s<h)
                {
                    long x=s+(h-s+1)/2;
                    if (M(x)<W.M.L) h=x-1;
                    else s=x;
                }
                yield return (a,c,d,new(l,h));
            }
        }
    }
}
