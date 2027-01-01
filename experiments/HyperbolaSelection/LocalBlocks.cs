using static System.Math;

// Local error from Büthe's table for pi*, see docs/hyperbola-selection.md §12.
// Both endpoints refer to min(a,c), with an exclusive upper endpoint.
static partial class QuadraticBlocks
{
    // Choose the profile once before the worker threads start. Preserve §12 for replays.
    const int Lower=70_000_000;
    static bool deep;
    static int Base => deep ? Lower : 100_000_000;
    static int Top => deep ? 354_000_000 : 248_000_000;
    static int EndC => deep ? 161_000_000 : 159_320_000;
    static long L0 => deep ? 180_000_000_000_000_000 : 390_000_000_000_000_000;
    const long L1=1_100_000_000_000_000_000;
    const long LiY=24_739_954_309_690_415, ERadius=4_450_000;
    static long[] localSeries=[];

    static void LocalInit(Func<long,(Z lo,Z hi)> exp,Z scale,(long Low,long High) anchor)
    {
        Require(exp(3900*Unit/100).hi < scale*(Y/10) &&
                exp(3950*Unit/100).hi < scale*(Y/20*3) &&
                exp(4040*Unit/100).hi < scale*(Y/100*38) &&
                exp((deep?3973:4050)*Unit/100).hi < scale*L0 &&
                exp((deep?3974:4051)*Unit/100).lo > scale*L0 &&
                exp(4155*Unit/100).lo > scale*L1, "local logs");
        const long t=41447;
        Z k=t;
        Require((Z)195*1_000_000_000*1000*(k*k+2000*k+10_000_000) >
                49_592_000*100L*k*k*k, "local E lower");
        Require(anchor.High+1<=LiY+1000 && anchor.Low-1+49_592_000>=LiY-1000,"local anchor");
        Require(Pi.Value[1_000_000]==78498 && Pi.Value[31623]<=3500 && Pi.Value[3982]<=560,
                "prime powers");
        localSeries=new long[deep?280:100];
        Coefficients(localSeries,scale);
        long m=LocalSmooth(L0,0);
        if (deep)
        {
            Require(exp(3800*Unit/100).hi < scale*(Y/20) &&
                    exp(3880*Unit/100).hi < scale*(Y/1000*73) &&
                    exp(4031*Unit/100).lo > scale*(Y/100*32),"deep logs");
            Require(Z.Pow(82,281)*Y < Z.Pow(95,281)*38,"deep tail");
            Require((Z)(m-500-40_000_000)*3871>100*(Z)L0 && (Z)(m+500)*3870<100*(Z)L0,
                    "deep density");
            return;
        }
        Require(Z.Pow(61,101)*Y < Z.Pow(90,101)*39,"local tail");
        Require((Z)(m-200-40_000_000)*3950>100*(Z)L0 && (Z)(m+200)*3941<100*(Z)L0,
                "local density");
    }

    // M_K(x) = LiY - K + integral from Y to x. Keep K constant across the patch.
    static long LocalSmooth(long x,long shift)
    {
        Require(x>=L0 && x<=L1,"local domain");
        return LiY-shift-Integral(x,localSeries);
    }

    static long DRadius(int ac,int cc,long coefficient,long pad)
    {
        // Integer ceiling, with the floating-point proposal checked by cross multiplication.
        long v=(long)Ceiling(coefficient*Sqrt((double)(ac+H)/(cc-H)));
        Require(v>0 && (Int128)v*v*(cc-H)>=(Int128)coefficient*coefficient*(ac+H),"d radius");
        return v+pad;
    }

    // K multiplier in thousandths and error in hundredths of sqrt(x)/log(x).
    static (long mult,long error) Zone(long min,long max)
    {
        if (!deep) return (153,0);
        if ((Int128)405*max < (Int128)32*Y/10) return (182,92);
        if ((Int128)386*min < (Int128)32*Y/10) return (177,98);
        if ((Int128)405*max < (Int128)64*Y/10) return (159,86);
        return (153,100);
    }

    static (Patch d,Patch e,long rd,long re) LocalPatch(int ac,int cc)
    {
        long prod=(long)ac*cc;
        long root=(long)Sqrt(prod);
        Require(root*root<=prod && (root+1)*(root+1)>prod,"center root");
        var (mp,ep)=Zone((long)(ac-H)*(cc-H),(long)(ac+H)*(cc+H));
        var (mq,eq)=Zone((long)(cc-H)*(cc-H),(long)(cc+H)*(cc+H));
        long kp=mp*root/1000, kq=mq*cc/1000;
        long rd=deep ? DRadius(ac,cc,43_700*ep,570_000) : DRadius(ac,cc,4_060_000,370_000);
        long re=deep ? 40_600*eq+650_000 : ERadius;
        Require(kp<=40_000_000 && kq<=40_000_000,"shift");
        (long d,long e) At(long a,long c)
        {
            Require(a>=Base && a<=Top && c>=Base && c<=(deep?162_000_000:160_000_000),"local node");
            long n=a*c, p=40*n;
            for (int i=0; i<10; i++) p+=41*(n-LocalSmooth(p,kp));
            Require(Abs(n-LocalSmooth(p,kp))<=1000,"local residual");
            long q=(long)((Int128)c*p/a);
            return ((long)((Int128)a*n*S/p),(long)((Int128)c*LocalSmooth(q,kq)*S/q));
        }
        (Row d,Row e) Column(int a)
        {
            var l=At(a,cc-H); var m=At(a,cc); var r=At(a,cc+H);
            return (Row.Fit(l.d,m.d,r.d),Row.Fit(l.e,m.e,r.e));
        }
        var x=Column(ac-H); var y=Column(ac); var z=Column(ac+H);
        return (new(x.d,y.d,z.d),new(x.e,y.e,z.e),rd,re);
    }

    [ThreadStatic] static long pending;
    record Totals(long Patches,long Rows,long Es,long Ds,long Hits,long PrimeHits,
                  long Congruent,long MaxE,long MaxD,long Pending);

    static Totals LocalStrip(int first,int end,int cc)
    {
        pending=patches=rows=es=ds=hits=primeHits=congruent=maxE=maxD=0;
        int l=Max(first,cc-H), h=Min(EndC,cc+H-1);
        int start=Base+(first-Base)/Width*Width;
        for (int ac=start+H; ac-H<=U/l; ac+=Width)
        {
            int la=Max(first,ac-H);
            if (l>=end && la>=end) break;
            int cMax=Min(h,(int)(U/la));
            if (la>=end) cMax=Min(cMax,end-1);
            if (l>cMax) continue;
            patches++;
            var (d,e,rd,re)=LocalPatch(ac,cc);
            for (int c=l|1; c<=cMax; c+=2)
            {
                if (composite[c-Base]) continue;
                int ha=Min(ac+H-1,(int)(U/c));
                if (c>=end) ha=Min(ha,end-1);
                Scan(ac,c,la-ac,ha-ac,d.At(c-cc),e.At(c-cc),rd,re,Base);
            }
        }
        return new(patches,rows,es,ds,hits,primeHits,congruent,maxE,maxD,pending);
    }

    public static void LocalRun(int first,int end,int threads)
    {
        deep=first<100_000_000;
        Require(Base<=first && first<end && end<=157_289_397 && threads>0,"local parameters");
        Init(true);
        Oracle(true);
        var timer=Stopwatch.StartNew();
        composite=new bool[Top-Base+1];
        for (int i=2; i<=Top/i; i++)
        {
            if (Pi.Value[i]==Pi.Value[i-1]) continue;
            for (int j=(Base+i-1)/i*i; j<=Top; j+=i) composite[j-Base]=true;
        }
        int count=0;
        for (int i=first|1; i<end; i+=2) if (!composite[i-Base]) count++;
        int start=Base+(first-Base)/Width*Width;
        var results=new Totals[1+(EndC-start)/Width];
        // The first strips cover the full a range. Hand them out one at a time.
        int next=-1;
        Parallel.For(0,Min(threads,results.Length),new ParallelOptions {MaxDegreeOfParallelism=threads},
            _=>{
                int i;
                while ((i=Interlocked.Increment(ref next))<results.Length)
                    results[i]=LocalStrip(first,end,start+H+i*Width);
            });
        Console.WriteLine($"local [{first},{end}) threads={threads} primes={count} strips={results.Length}");
        Console.WriteLine($"patches={results.Sum(x=>x.Patches)} rows={results.Sum(x=>x.Rows)} e={results.Sum(x=>x.Es)} d={results.Sum(x=>x.Ds)} hits={results.Sum(x=>x.Hits)} primeHits={results.Sum(x=>x.PrimeHits)} congruent={results.Sum(x=>x.Congruent)} maxE={results.Max(x=>x.MaxE)} maxD={results.Max(x=>x.MaxD)}");
        Console.WriteLine($"time={timer.ElapsedMilliseconds}ms");
        long open=results.Sum(x=>x.Pending);
        Console.WriteLine($"pending exact ranks={open}");
        if (open>0) Environment.ExitCode=2;
    }
}
