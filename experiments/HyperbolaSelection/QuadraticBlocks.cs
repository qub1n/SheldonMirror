using static System.Math;

// Integer enclosures for the two rank digits. See docs/hyperbola-selection.md §11.
static partial class QuadraticBlocks
{
    const long Y = Numbers.Max, U = 24_739_954_320_000_000;
    const long Left = 750_000_000_000_000_000, Right = 1_350_000_000_000_000_000;
    const long M0 = 24_739_954_284_000_000;
    const long S = 1_000_000_000, Radius = 6_800_000;
    const int Origin = 140_000_000, Last = 178_000_000;
    const int H = 1<<17, Width = 2*H;
    const long Ln = 4_144_653_167_389_282, Unit = 100_000_000_000_000;
    static readonly long[] series = new long[40];

    static void Require(bool ok, string error)
    {
        if (!ok) throw new Exception(error);
    }

    static void Init(bool local=false)
    {
        var anchor = Bounds.Analytic(Y);
        Require(anchor.High+1-M0 <= 26_000_000 && anchor.Low-1+49_000_000-M0 >= 25_000_000,
            "anchor");
        // Positive exp series. For j>=181 the ratio is below 1/2.
        Z scale = Z.Pow(10,36);
        (Z lo,Z hi) Exp(long x)
        {
            Z u=scale, v=scale, lo=u, hi=v;
            for (long j=1; j<=180; j++)
            {
                u=u*x/(Unit*j); v=Ceil(v*x,Unit*j);
                lo+=u; hi+=v;
            }
            return (lo,hi+2*v);
        }
        Require(Exp(Ln-1).hi < scale*Y && Exp(Ln+1).lo > scale*Y, "log Y");
        Require(Exp(4115*Unit/100).hi < scale*Left && Exp(4175*Unit/100).lo > scale*Right, "logs");
        Require((Z)195*1_000_000_000*2*(83*83+4*83+40) > (Z)49_000_000*100*83*83*83,
            "E lower");
        Require((Z)195*1_000_000_000*(41*41+2*41+10) < (Z)51_000_000*100*41*41*41,
            "E upper");
        if (local)
        {
            LocalInit(Exp,scale,anchor);
            return;
        }
        Coefficients(series,scale);
        Require(Z.Pow(35,41)*Y < Z.Pow(80,41)*39*100, "series tail");
        Require(Exp(4010*Unit/100).hi < scale*294_000_000_000_000_000, "initial log");
        Require(Exp(4116*Unit/100).lo > scale*Left,"left log");
        long m=Smooth(Left);
        Require((Z)(m-200)*4015>100*(Z)Left && (Z)(m+200)*4006<100*(Z)Left,"density");
    }

    static void Coefficients(long[] series,Z scale)
    {
        // Coefficients of 1/(log Y + log(1-z)) are positive. Round outwards.
        Z[] low = new Z[series.Length], high = new Z[series.Length];
        for (int i=0; i<series.Length; i++)
        {
            Z u=i==0 ? scale : 0, v=u;
            for (int j=1; j<=i; j++)
            {
                u+=low[i-j]/j;
                v+=Ceil(high[i-j],j);
            }
            low[i]=u*Unit/(Ln+1); high[i]=Ceil(v*Unit,Ln-1);
            series[i]=(long)(low[i]*Y/(scale*(i+1)));
            Require(high[i]*Y <= (series[i]+100)*(scale*(i+1)), "coefficient enclosure");
        }
    }

    // M(x) = M0 + integral from Y to x of 1/log(v). Error below 200 in rank.
    static long Smooth(long x)
    {
        Require(x>=Left && x<=Right, "smooth domain");
        return M0-Integral(x,series);
    }

    static long Integral(long x,long[] series)
    {
        long z=(long)(((Int128)(Y-x)<<61)/Y);
        long value=0;
        for (int i=series.Length-1; i>=0; i--)
            value=(long)(((Int128)(series[i]+value)*z)>>61);
        return value;
    }

    static (long d,long e) Node(long a,long c)
    {
        Require(a>=Origin && a<=Last && c>=Origin && c<=Last,"node domain");
        long n=a*c, p=81*n/2;
        for (int i=0; i<8; i++) p+=41*(n-Smooth(p));
        Require(Abs(n-Smooth(p))<=1000, "inverse residual");
        long q=(long)((Int128)c*p/a);
        return ((long)((Int128)a*n*S/p),(long)((Int128)c*Smooth(q)*S/q));
    }

    // A row of three nodes with offsets -H,0,H. Values scaled by S.
    readonly record struct Row(long Mid,long Linear,long Square)
    {
        public static Row Fit(long l,long m,long h) => new(m,h-l,h+l-2*m);
        public long At(long u) => Mid+(long)((((Int128)Linear*H+(Int128)Square*u)*u)>>35);
        public long Slope(long u) => (Linear*H+2*Square*u)>>35;
    }

    readonly record struct Patch(Row L,Row M,Row R)
    {
        public Row At(long v) => Row.Fit(L.At(v),M.At(v),R.At(v));
    }

    static (Patch d,Patch e) MakePatch(int centerA,int centerC)
    {
        (Row d,Row e) Column(int a)
        {
            var l=Node(a,centerC-H);
            var m=Node(a,centerC);
            var r=Node(a,centerC+H);
            return (Row.Fit(l.d,m.d,r.d),Row.Fit(l.e,m.e,r.e));
        }
        var x=Column(centerA-H); var y=Column(centerA); var z=Column(centerA+H);
        return (new(x.d,y.d,z.d),new(x.e,y.e,z.e));
    }

    static long Down(long x,long y) => x/y-(x%y<0 ? 1 : 0);
    static long Up(long x,long y) => -Down(-x,y);
    static long WidthError(Row p,long w)
        => 3+w+(long)(((Int128)Abs(p.Square)*w*w)>>35);

    [ThreadStatic] static long patches, rows, es, ds, hits, primeHits, congruent;
    [ThreadStatic] static long maxE, maxD;
    static bool[] composite = [];
    static HashSet<(int a,int c,long d,long e)>? audit;

    // Invert the e strip first. Its very small slope gives long empty intervals of a.
    static void Scan(int ac,int c,long lo,long hi,Row d,Row e,
                     long rd=Radius,long re=Radius,int origin=Origin)
    {
        long rowEs=0, rowDs=0, rowHits=0, rowPrimes=0, rowMax=0;
        var sieve=composite;
        var check=audit;
        long eslope = -e.Slope(0);
        Require(eslope>0,"e derivative");
        long center=e.Mid+(deep ? e.Square/4 : 0);
        long er=re+(deep ? H+3+Abs(e.Square)/4 : WidthError(e,H));
        maxE=Max(maxE,er);
        long el=Up(center-eslope*hi-er,S)|1, eh=Down(center-eslope*lo+er,S);
        for (long j=el; j<=eh; j+=2)
        {
            rowEs++;
            long diff=center-j*S;
            long l=Max(lo,Up(diff-er,eslope)), h=Min(hi,Down(diff+er,eslope));
            if (l>h) continue;
            long m=l+(h-l)/2;
            long slope=d.Slope(m), dr=rd+WidthError(d,h-m);
            rowMax=Max(rowMax,dr);
            Require(slope>2*dr,"d strip too wide");
            l|=1; // ac is even, so use only odd offsets.
            if (l>h) continue;
            long start=d.At(m)+slope*(l-m);
            long dl=Up(start-dr,S), dh=Down(start+slope*((h-l)&~1L)+dr,S);
            if (dl>dh) continue;
            rowDs+=dh-dl+1;
            // Advance quotient and remainder by one digit without dividing at every d.
            long den=2*slope, step=S/den+1, inc=S-step*den;
            long v=dl*S-start+dr, k=v/den, rem=v-k*den;
            for (long i=dl; i<=dh; i++)
            {
                long offset=k;
                bool ok=rem<=2*dr;
                rem+=inc;
                long sign=rem>>63;
                k+=step+sign;
                rem+=den&sign;
                if (!ok) continue;
                int a=(int)(ac+l+2*offset);
                if (a==c) continue;
                rowHits++;
                if (check!=null)
                {
                    Require(check.Add((a,c,i,j)), "duplicate point");
                    continue;
                }
                if (sieve.Length!=0 && sieve[a-origin]) continue;
                rowPrimes++;
                long n=(long)a*c;
                if ((n-j)%(2*i)!=0) continue;
                Verify(a,c,i,j,collectPending:origin==Base);
            }
        }
        rows++;
        es+=rowEs; ds+=rowDs; hits+=rowHits; primeHits+=rowPrimes;
        maxD=Max(maxD,rowMax);
    }

    static void Verify(long a,long c,long d,long e,bool collectPending)
    {
        congruent++;
        long n=a*c, b=(n-e)/d;
        long p=a*b+c,q=c*b+a;
        if (b<=Max(a,c) || e>=b || p>Y || q>Y || n/b!=d || n%b!=e)
        {
            Console.WriteLine($"outside a={a} c={c} d={d} e={e} b={b} p={p} q={q}");
            return;
        }
        Console.WriteLine($"integer a={a} c={c} d={d} e={e} b={b} p={p} q={q}");
        if (composite.Length==0 && (!Prime(a) || !Prime(c))) return;
        Require(Prime(a) && Prime(c),"sieve");
        if (!Prime(p) || !Prime(q))
        {
            for (long f=3; f<=1_000_000; f+=2)
            {
                if (p%f==0) { Console.WriteLine($"factor {p}={f}*{p/f}"); return; }
                if (q%f==0) { Console.WriteLine($"factor {q}={f}*{q/f}"); return; }
            }
            Console.WriteLine($"composite {(!Prime(p)?p:q)} by Miller-Rabin");
            return;
        }
        var x=Bounds.Analytic(p); var y=Bounds.Analytic(q);
        long rank=e*b+d;
        Console.WriteLine($"prime pair: pi(p) in {x}, n={n}, pi(q) in {y}, m={rank}");
        if (x.Low<=n && n<=x.High && y.Low<=rank && rank<=y.High)
        {
            if (!collectPending)
                throw new Exception($"Verify survivor p={p} q={q}");
            // Keep the entire local enumeration, including every unresolved pair.
            Console.WriteLine($"pending a={a} c={c} p={p} q={q} n={n} m={rank}");
            pending++;
        }
    }

    static void Sweep(int first,bool primes)
    {
        patches=rows=es=ds=hits=primeHits=congruent=maxE=maxD=0;
        composite=[];
        int endC=Min((int)(U/first),158_114_000);
        if (primes)
        {
            composite=new bool[Last-Origin+1];
            for (int i=2; i<=Last/i; i++)
            {
                if (!Prime(i)) continue;
                for (int j=(Origin+i-1)/i*i; j<=Last; j+=i) composite[j-Origin]=true;
            }
        }
        int CountPrimesInRange(int x,int y)
        {
            int n=0;
            for (int i=x|1; i<=y; i+=2) if (!composite[i-Origin]) n++;
            return n;
        }
        int start=Origin+(first-Origin)/Width*Width;
        for (int cc=start+H; cc-H<=endC; cc+=Width)
        {
            int l=Max(first,cc-H), h=Min(endC,cc+H-1);
            for (int ac=start+H; ac-H<=U/l; ac+=Width)
            {
                patches++;
                var (d,e)=MakePatch(ac,cc);
                int la=Max(first,ac-H), cMax=Min(h,(int)(U/la));
                for (int c=l|1; c<=cMax; c+=2)
                {
                    if (primes && composite[c-Origin]) continue;
                    int ha=Min(ac+H-1,(int)(U/c));
                    Scan(ac,c,la-ac,ha-ac,d.At(c-cc),e.At(c-cc));
                }
            }
        }
        Console.WriteLine($"first={first} primes={primes} patches={patches} rows={rows} e={es} d={ds} hits={hits} primeHits={primeHits} congruent={congruent} maxE={maxE} maxD={maxD}");
        if (primes) Console.WriteLine($"primes in interval={CountPrimesInRange(first,157_289_396)}");
    }

    // Enumerate all odd offsets independently of both inversions and the sieve.
    static void Oracle(bool local=false)
    {
        audit=new();
        var direct=new HashSet<(int,int,long,long)>();
        int inner=0;
        var sample=deep ? new[] {(Base+H,Base+H),(Base+H+1079*Width,Base+H),
                                  (Base+H,Base+H+343*Width),(Base+H+173*Width,Base+H),
                                  (Base+H+210*Width,Base+H+190*Width)}
                   : local ? new[] {(Base+H,Base+H),(Base+H+560*Width,Base+H),
                                  (Base+H,Base+H+225*Width),(Base+H+152*Width,Base+H)}
                         : new[] {(Origin+H,Origin+H),(Origin+H+135*H*2,Origin+H),
                                  (Origin+H+65*Width,Origin+H+65*Width)};
        foreach (var (ac,cc) in sample)
        {
            Patch pd,pe;
            long rd=Radius,re=Radius;
            if (local) (pd,pe,rd,re)=LocalPatch(ac,cc);
            else (pd,pe)=MakePatch(ac,cc);
            foreach (int v in new[]{-H+1,-9999,1,34567,H-1})
            {
                int c=cc+v;
                var d=pd.At(v); var e=pe.At(v);
                int lo=-H+1234, hi=H-345;
                Scan(ac,c,lo,hi,d,e,rd,re);
                long center=e.Mid+(deep ? e.Square/4 : 0);
                long er=re+(deep ? H+3+Abs(e.Square)/4 : WidthError(e,H));
                for (int u=lo|1; u<=hi; u+=2)
                {
                    if (ac+u==c) continue;
                    long ev=center+e.Slope(0)*u;
                    long j=(ev/S)|1;
                    if (Abs(ev-j*S)>er) continue;
                    // Find the connected component by walking to both edges.
                    long l=u,h=u;
                    while (l>lo && Abs(center+e.Slope(0)*(l-1)-j*S)<=er) l--;
                    while (h<hi && Abs(center+e.Slope(0)*(h+1)-j*S)<=er) h++;
                    long m=l+(h-l)/2;
                    long dv=d.At(m)+d.Slope(m)*(u-m);
                    long i=(dv+S/2)/S;
                    if (Abs(dv-i*S)<=rd+WidthError(d,h-m)) direct.Add((ac+u,c,i,j));
                    if (Abs(d.At(u)-i*S)<=rd && Abs(e.At(u)-j*S)<=re)
                    {
                        inner++;
                        Require(audit.Contains((ac+u,c,i,j)),"polynomial point lost");
                    }
                }
            }
        }
        Require(inner>0 && direct.SetEquals(audit),"strip oracle");
        Console.WriteLine($"oracle tuples={direct.Count}, inside polynomial bands={inner}");
        audit=null;
    }

    public static void Run(int first)
    {
        Require(first>=Origin && first<=157_289_396,"first");
        Init();
        Oracle();
        if (first==157_200_000) Sweep(first,false);
        var timer=Stopwatch.StartNew();
        Sweep(first,true);
        Console.WriteLine($"time={timer.ElapsedMilliseconds}ms");
    }
}
