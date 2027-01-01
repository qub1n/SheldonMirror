using System.Numerics;

// Sections 15-16. Rank recovery uses no primality data above x/2 except the endpoint.
// The independent reference ranks are consulted only after recovering the ranks.
static class FixedEnds
{
    const long S=StepBounds.Scale, U=1L<<46;
    static readonly long Log2Lo=StepBounds.LogRatio(2,1).lo>>2;
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Fixed endpoint certificate failed");
    }

    // Same rounding proof as JointErrors.LogLower, 15 terms, 300 units of width.
    static long LogLo(int p)
    {
        int k=BitOperations.Log2((uint)p);
        long b=1L<<k, t=(long)((Int128)U*(p-b)/(p+b)), t2=(long)(((Int128)t*t)>>46);
        long lo=k*Log2Lo;
        for (int j=1; j<=29; j+=2)
        {
            lo+=2*(t/j);
            t=(long)(((Int128)t*t2)>>46);
        }
        return lo;
    }

    // Intervals for H and R+pi-gamma. The latter uses no rank at the knot.
    record Knot(JointErrors.End Data,Z HMin,Z HMax,Z L,Z V)
    {
        public int X=>Data.X;
    }

    static Dictionary<int,Knot> Compute(int x,SortedSet<int> nodes,out int initial)
    {
        int half=x/2;
        Check(x>=230_000 && x<=2_100_000 && nodes.Min==half && nodes.Max==x);
        var rank=new int[half+1];
        var sieve=new bool[half+1];
        var powers=new List<(int n,long log)>();
        for (int p=2; p<=half; p++)
        {
            rank[p]=rank[p-1];
            if (sieve[p]) continue;
            rank[p]++;
            if (p<=half/p)
                for (int j=p*p; j<=half; j+=p) sieve[j]=true;
            for (long j=p; j<=half; j*=p) powers.Add(((int)j,LogLo(p)));
        }
        initial=rank[half];
        var result=new Dictionary<int,Knot>();
        int last=1;
        Int128 factorial=0;
        foreach (int n in nodes)
        {
            while (last<n) factorial+=LogLo(++last);
            Int128 correction=0;
            long terms=0;
            foreach (var (z,log) in powers)
            {
                int count=n/z-1;
                correction+=(Int128)count*log;
                terms+=count;
            }
            // H(n)=n-log(n!)+sum_{p^k<=n/2} (floor(n/p^k)-1)*log(p).
            Z h=(Z)((Int128)n*U-factorial+correction);
            Z hLo=(h-300L*(n-1))*(S/U), hHi=(h+300*terms)*(S/U);
            var e=JointErrors.Make(n,0,j=>rank[j]);
            Z low=Floor(hLo*S,hLo<0 ? e.T : e.TUpper);
            Z high=Ceil(hHi*S,hHi<0 ? e.TUpper : e.T);
            result.Add(n,new(e,hLo,hHi,e.L-high,e.U-low));
        }
        return result;
    }

    // Center D = R(right)-R(left)+pi(right)-pi(left).
    static (Z lo,Z hi,Z inner,Z outer) BoundsFor(Knot left,Knot right)
    {
        var (l,u)=JointErrors.Kernel(left.Data,right.Data);
        return (right.L-left.V,right.V-left.L,81*l/100,Ceil(81*u,100));
    }

    static (Knot end,int rank) Recover(int x,int target)
    {
        Check((x&1)==1);
        for (int j=2; j*j<=x; j++) Check(x%j!=0);
        int half=x/2;
        var nodes=new SortedSet<int>{half};
        while (nodes.Max<x-2)
        {
            int y=nodes.Max;
            long l=BitOperations.Log2((uint)y)*Log2Lo/U;
            nodes.Add((int)Math.Min(x-2,y+Root(y,2)*l*l/2));
        }
        nodes.Add(x);
        var values=Compute(x,nodes,out int start);
        var a=values[half]; var b=values[x];
        var (lo,hi,_,radius)=BoundsFor(a,b);
        if (target!=0)
        {
            Z gap=(Z)(target-start)*S;
            Check(lo-radius>gap || hi+radius<gap);
            Console.WriteLine($"x={x} H*1000=[{Floor(1000*b.HMin,S)},{Ceil(1000*b.HMax,S)}] center minus target *1000=[{Floor(1000*(lo-gap),S)},{Ceil(1000*(hi-gap),S)}] radius*1000 <= {Ceil(1000*radius,S)}");
        }
        int rank=start;
        foreach (int y in nodes.Where(y=>y!=half && y!=x))
        {
            var next=values[y];
            var (d,D,_,w)=BoundsFor(a,next);
            Z min=Ceil(d-w,S), max=Floor(D+w,S);
            Check(min==max && 2*w<S);
            rank+=(int)min;
            a=next;
        }
        // x-1 is even and x is prime.
        return (b,rank+1);
    }

    // Weighted log of the short factorial ratio, subtracting known factors.
    // The only rank supplied above floor(x/2) is the initial one at y.
    static int Increment(int y,int x,int order,Func<int,int> pi)
    {
        Check(y>=x/2 && x<=40_000_000 && x-y<=6000 && x>5);
        for (int j=2; j*j<=x; j++) Check(x%j!=0);
        static (long lo,long hi) Log(int n)
        {
            int k=BitOperations.Log2((uint)n);
            var (l,u)=StepBounds.LogRatio(n,1L<<k);
            var (a,b)=StepBounds.LogRatio(2,1);
            return (l+k*a,u+k*b);
        }
        var (t,T)=Log(x);
        var weights=new (Z l,Z u)[x-y];
        Z low=0, high=0;
        for (int n=y+1; n<=x; n++)
        {
            var (a,b)=StepBounds.LogRatio(x,n);
            Z l=S,u=S;
            for (int j=1; j<order; j++)
            {
                l=S+l*a/T;
                u=S+Ceil(u*b,t);
            }
            weights[n-y-1]=(l,u);
            var (v,V)=Log(n);
            low+=l*v; high+=u*V;
        }
        int prev=0;
        for (int p=2; p<=x/2; p++)
        {
            int next=pi(p);
            if (next==prev) continue;
            prev=next;
            if (x/p==y/p) continue;
            var (v,V)=Log(p);
            for (long z=p; z<=x; z*=p)
            for (long n=(y/z+1)*z; n<=x; n+=z)
            {
                var (l,u)=weights[(int)n-y-1];
                low-=u*V; high-=l*v;
            }
        }
        // Error <= (x-y) * (log(x/y)/log x)^order, or the odd-prime sum.
        Z error=order==1 ? Ceil((Z)(x-y)*(x-y)*S*S,4*(Z)y*t)
            : Ceil((Z)(x-y)*S*Z.Pow(StepBounds.LogRatio(x,y).hi,order),Z.Pow(t,order));
        Check(low>0 && 2*error<S);
        Z min=Ceil(low,(Z)T*S), max=Floor(high+error*t,(Z)t*S);
        Check(min==max);
        return (int)min;
    }

    static void DigitExamples(Func<int,int> pi)
    {
        foreach (var (b,a,c) in new[]{(10,7,3),(1831,1131,136),(5035,246,389),
                 (6511,394,843),(6511,409,828),(7006,707,555),(7006,5621,435),
                 (4159,553,820),(4159,3054,365)})
        {
            int p=a*b+c,q=c*b+a,n=a*c,m=n%b*b+n/b;
            int first=pi(a*b)+Increment(a*b,p,a>c ? 1 : 4,pi);
            int second=pi(c*b)+Increment(c*b,q,1,pi);
            Check(first==pi(p) && second==pi(q));
            Check((first==n && second==m)==(b==10));
            Console.WriteLine($"Moments b={b} a={a} c={c} ranks={first},{second} errors={first-n},{second-m}");
        }
    }

    static void CheckDistances(Func<int,int> pi)
    {
        int cases=0;
        for (int x=5; x<=511; x++)
        {
            if (pi(x)==pi(x-1)) continue;
            Z lower=0,upper=0;
            int count=0;
            for (int y=x-1; y>=x/2; y--)
            {
                if (pi(y+1)>pi(y))
                {
                    count++;
                    if (y+1!=x)
                    {
                        var (lo,hi)=StepBounds.LogRatio(x,y+1);
                        lower+=lo; upper+=hi;
                    }
                }
                Check(count==pi(x)-pi(y));
                Check(x*lower>=(Z)S*count*(count-1));
                Check(y*upper<=(Z)S*(count-1)*(x-y-count+1));
                cases++;
            }
        }
        Console.WriteLine($"Prime endpoint distance bounds: {cases} intervals");
    }

    public static void Run(Func<int,int> reference)
    {
        CheckDistances(reference);
        DigitExamples(reference);
        foreach (var (b,a,c) in new[]{(1831,1131,136),(5035,246,389)})
        {
            int n=a*c,m=n%b*b+n/b;
            foreach (var (x,i) in new[]{(a*b+c,n),(c*b+a,m)})
            {
                var (_,count)=Recover(x,i);
                Check(count==reference(x) && count!=i);
            }
        }
        var four=new[]{232381,376769,493729,791321}.Select(x=>Recover(x,0)).ToArray();
        foreach (var (x,n) in four) Check(n==reference(x.X));
        var anchor=Compute(232381,[116190,232381],out int initial)[116190];
        // Extra control: insert the true preceding prime, so each gap is fixed.
        var pairs=new List<(Knot end,int rank)>();
        foreach (var (end,n) in four)
        {
            int x=end.X, prev=x-2;
            while (!Prime(prev)) prev-=2;
            Check(reference(prev)==n-1);
            pairs.Add((Compute(x,[x/2,prev,x],out _)[prev],n-1));
            pairs.Add((end,n));
            Console.WriteLine($"Forced ranks at consecutive primes {prev}, {x}: {n-1}, {n}");
        }
        foreach (int shift in new[]{-1,0,1})
        {
            var points=pairs.Select(t=>(t.end,t.rank+shift)).Prepend((anchor,initial)).ToArray();
            for (int i=0; i<points.Length; i++)
            for (int j=i+1; j<points.Length; j++)
            {
                var (x,r)=points[i]; var (y,s)=points[j];
                var (lo,hi,w,_)=BoundsFor(x,y);
                Z gap=(Z)(s-r)*S;
                Check(lo-gap>=-w && hi-gap<=w);
            }
        }
        Console.WriteLine("Fixed H: eight ranks recovered. All 36 pairs pass for shifts -1,0,1 at b=2254.");
    }
}
