#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// dotnet run --file experiments/MirrorFrequency.cs
using System.Globalization;
using static System.Math;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int train = 100_000, full = 316_227, cap = 5_000_000;
const long limit = 100_000_000_000;
var rows = File.ReadLines("data/mirrors-100b.csv").Skip(1).Select(line => {
    var t = line.Split(',').Select(long.Parse).ToArray();
    return (b:t[0], p:t[1], q:t[2], n:t[3], m:t[4]);
}).ToArray();
var sample = rows.Where(t => t != (10L,37L,73L,12L,21L)).ToArray();
if (sample.Length != rows.Length-1 || rows.Distinct().Count()!=rows.Length ||
    rows.Any(t => t.q > limit || t.p <= t.b || t.p >= t.q))
    throw new InvalidDataException();
var two = sample.Where(t => t.q < t.b*t.b && t.n >= t.b).ToArray();
Console.WriteLine($"all={sample.Length}, two digits (primes and ranks)={two.Length}, other={sample.Length-two.Length}");

// For n=db+e, m=eb+d count exactly 1<=d<e<b, m<=R<b^2.
static long Opportunities(long b, long R)
{
    long s = R/b;
    return s==0 ? 0 : (s-1)*(s-2)/2 + Min(s-1,R%b);
}
for (int b=2; b<=30; b++)
{
    int total=0;
    for (int r=0; r<b*b; r++)
    {
        if (r%b>0 && r%b<r/b) total++;
        if (Opportunities(b,r)!=total) throw new InvalidDataException("rank pairs");
    }
}

// Smooth approximation for modelling only. At the q cutoffs use
// exact ranks checked with primecount.
static long Estimate(long x)
{
    double L=Log(x), a=1;
    for (int k=6; k>=1; k--) a=1+k*a/L;
    return (long)Round(x*a/L);
}
static double F(double b) => b/Pow(Log(b),2);
int Count(int lo, int hi, long q=limit) => two.Count(t => t.b>lo && t.b<=hi && t.q<=q);
int fit=Count(0,train);
double Prediction(int lo,int hi) => fit*(F(hi)-F(lo))/F(train);
// A ratio of rates for disjoint samples under an independent Poisson model.
static void Compare(string label, int observed, double expected, int baseline)
{
    double ratio=observed/expected, spread=1.96*Sqrt(1.0/observed+1.0/baseline);
    Console.WriteLine($"{label}: {observed} vs {expected:F2}, ratio={ratio:F3} (approx 95% {ratio*Exp(-spread):F3}..{ratio*Exp(spread):F3})");
}

// Alternative model from docs/base-patterns.md. The upper cap is a
// reporting cutoff only. No inference about coverage beyond it.
int[] primes = [2,3,5,7,11,13,17,19,23,29,31];
int[] ends = [10000,train,150000,200000,250000,300000,full,400000,500000,600000,1000000,cap];
var weights = new Dictionary<int, double> { [ends[0]]=0 };
(long q,long rank)[] cuts=[(61_000_000_000,2_564_319_542),
    (90_000_000_000,3_722_428_991),(99_000_000_000,4_078_566_781)];
double sum=0;
var old=new double[cuts.Length];
for (int i=1;i<ends.Length;i++)
{
    for (long b=ends[i-1]+1; b<=ends[i]; b++)
    {
        long x=b*b-1;
        double w=1.0/(b*b);
        foreach (int r in primes) if (x%r==0) w*=r/(r-1.0);
        long R=x<limit ? Estimate(x) : 4_118_054_813;
        sum+=w*Opportunities(b,R);
        for (int j=0;j<cuts.Length;j++)
            old[j]+=w*Opportunities(b,x<cuts[j].q ? R : cuts[j].rank);
    }
    weights[ends[i]]=sum;
}
int refCount=Count(ends[0],train);
double scale=refCount/weights[train];
Console.WriteLine($"fits: simple {fit}, weighted {refCount}");
Console.WriteLine("lo(excl) hi(incl) observed simple weighted");
for (int i=2;i<ends.Length;i++)
{
    int lo=ends[i-1], hi=ends[i];
    string simple=hi<=full ? Prediction(lo,hi).ToString("F2") : "-";
    Console.WriteLine($"{lo,8} {hi,8} {Count(lo,hi),8} {simple,8} {(weights[hi]-weights[lo])*scale,8:F2}");
}
Compare("simple full test",Count(train,full),Prediction(train,full),fit);
Compare("weighted full test",Count(train,full),(weights[full]-weights[train])*scale,refCount);
Compare("weighted truncated",Count(full,cap),(sum-weights[full])*scale,refCount);
for (int j=0;j<cuts.Length;j++)
{
    int before=Count(ends[0],cap,cuts[j].q);
    int observed=Count(ends[0],cap)-before;
    double expected=before*(sum-old[j])/old[j];
    if (observed>=10) Compare($"q > {cuts[j].q}",observed,expected,before);
    else Console.WriteLine($"q > {cuts[j].q}: {observed} vs {expected:F2}");
}

// Condition on the test count. A falling rate relative to F shifts
// observations towards smaller bases. Use exact discrete F increments.
double mu=0, second=0, mass=F(full)-F(train);
for (int b=train+1; b<=full; b++)
{
    double prob=(F(b)-F(b-1))/mass, x=Log((double)b/train);
    mu+=prob*x;
    second+=prob*x*x;
}
var test=two.Where(t=>t.b>train && t.b<=full).Select(t=>Log((double)t.b/train)).ToArray();
double z=(test.Average()-mu)*Sqrt(test.Length/(second-mu*mu));
Console.WriteLine($"conditional log-base trend: z={z:F3}");
