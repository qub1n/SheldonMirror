using System.Globalization;
using static System.Math;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

if (args is ["--baker"]) { BakerGrowth.Run(); return; }
if (args is ["--stable"]) { StableFractions.Run(); return; }
if (args is ["--pell-strip"]) { PellStrip.Run(); return; }
if (args is ["--determinants"]) { CharacterCheck.Determinants(); return; }
if (args is ["--character-check"]) { CharacterCheck.Run(); return; }
if (args is ["--characters",var gapJ,var firstD,var stopD]) { CharacterScan.Run(int.Parse(gapJ),long.Parse(firstD),long.Parse(stopD)); return; }
if (args is ["--joint-check",var csvPath]) { JointCheck.Run(csvPath); return; }
if (args is ["--joint-example"]) { JointCheck.Example(); return; }
if (args is ["--joint-sample"]) { JointScan.Run(50,true); return; }
if (args is ["--joint-scan",var jGap]) { JointScan.Run(int.Parse(jGap)); return; }
if (args is ["--weil-extension",var gap]) { WeilExtension.Run(int.Parse(gap)); return; }
if (args is ["--weil-scan"]) { WeilScan.Run(); return; }

if (args.Length != 0) throw new ArgumentException("Unknown experiment or missing arguments.");

// Descriptive only. No floating-point value is used to reject a search candidate.
var gamma = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "zeros.txt"))
    .Select(double.Parse).ToArray();
if (gamma.Length != 128 || !gamma.SequenceEqual(gamma.Order()) || gamma[0] < 14)
    throw new InvalidDataException("Ordinate list");
double weight = gamma.Sum(t => 1 / (0.25 + t*t));
var cache = new Dictionary<long, (long Rank, double Error, double Wave)>();
(double Error, double Wave) Calculate(long x, long rank)
{
    if (!cache.TryGetValue(x, out var item))
    {
        if (!Prime(x) || x <= Limit && Pi.Value[x] != rank)
            throw new InvalidDataException($"Bad prime or rank at {x}");
        double u = Log(x), li = 0.57721566490153286 + Log(u), term = 1;
        for (int j = 1; j <= 128; j++) { term *= u/j; li += term/j; }
        double wave = -1 - 2*gamma.Sum(t =>
            (0.5*Cos(t*u) + t*Sin(t*u))/(0.25 + t*t));
        item = (rank, (rank-li)*u/Sqrt(x), wave);
        cache.Add(x,item);
    }
    if (item.Rank != rank) throw new InvalidDataException($"Inconsistent rank {x}");
    return (item.Error, item.Wave);
}

Pair Measure(long b, long p, long q, long np, long mq)
{
    var x = Calculate(p,np);
    var y = Calculate(q,mq);
    double t = Log((double)q/p);
    double kernel = gamma.Sum(z => Cos(z*t)/(0.25 + z*z))/weight;
    double r = (double)(mq-np)/(b-1);
    double integralError = (x.Error*Sqrt(p)/Log(p)-y.Error*Sqrt(q)/Log(q))/(b-1);
    return new(b,t,x.Error,y.Error,x.Wave,y.Wave,kernel,
        ((q-p)/(b-1))/Log(q) - r,integralError);
}

List<Pair> ReadPairs(string name)
{
    var list = new List<Pair>();
    var seen = new HashSet<(long,long,long)>();
    foreach (string row in File.ReadLines(Path.Combine("data",name+".csv")).Skip(1))
    {
        long[] v = row.Split(',').Select(long.Parse).ToArray();
        long b=v[0], p=v[1], q=v[2], n=v[3], m=v[4], np=v[^2], mq=v[^1];
        if (p/b>=b || p<b) continue;
        if (Reverse(p,b)!=q || Reverse(q,b)!=p ||
            (v.Length==7 ? Product(p,b)!=n || Reverse(n,b)!=m : Reverse(m,b)!=n))
            throw new InvalidDataException(row);
        if (p>q) { (p,q)=(q,p); (np,mq)=(mq,np); }
        if (!seen.Add((b,p,q))) continue;
        list.Add(Measure(b,p,q,np,mq));
    }
    return list;
}

static double Corr(double[] a, double[] b)
{
    double x=a.Average(), y=b.Average();
    return a.Zip(b, (u,v)=>(u-x)*(v-y)).Sum() /
        Sqrt(a.Sum(u=>(u-x)*(u-x))*b.Sum(v=>(v-y)*(v-y)));
}
static void Report(string label, List<Pair> rows)
{
    if (rows.Count < 2) return;
    double[] x=rows.Select(z=>z.X).ToArray(), y=rows.Select(z=>z.Y).ToArray();
    double[] u=rows.Select(z=>z.U).ToArray(), v=rows.Select(z=>z.V).ToArray();
    Console.WriteLine($"{label,-17} {rows.Count,6} {Corr(x,y),8:F4} {Corr(u,v),8:F4} " +
        $"{rows.Average(z=>z.Kernel),8:F4} {Corr(x,u),8:F4} {Corr(y,v),8:F4} " +
        $"{Corr(x.Zip(u,(i,j)=>i-j).ToArray(),y.Zip(v,(i,j)=>i-j).ToArray()),8:F4}");
}

if (Abs(Calculate(73,21).Error + 1.5388483968839724) > 1e-12)
    throw new InvalidDataException("Check logarithmic integral");
Console.WriteLine("sample                 N    corrE    wave    meanK   fitLow  fitHigh  residual");
foreach (string name in new[]{"rank-windows","rank-errors-15","mirrors"})
{
    var rows = ReadPairs(name);
    Report(name, rows);
    if (name=="mirrors")
    {
        Console.WriteLine($"Ordinary mirrors within 0.5 of the rank difference in units of b-1: log {rows.Count(z=>Abs(z.Rounding)<0.5)}, integral {rows.Count(z=>Abs(z.IntegralError)<0.5)}");
        continue;
    }
    if (name!="rank-windows") continue;
    double lower=0;
    foreach (double upper in new[]{.01,.03,.05,.1,.2,.5,1,double.PositiveInfinity})
    {
        Report($"[{lower},{upper})", rows.Where(z=>z.T>=lower && z.T<upper).ToList());
        lower=upper;
    }
    Report("one per base", rows.DistinctBy(z=>z.Base).ToList());
}

// Independent small sample. No rank or product filter, ranks from a sieve.
var control = new List<Pair>();
int[] sieve = Pi.Value;
for (int b=1600; b<=3100; b+=5)
for (int a=b/3; a<=3*b/4; a+=3)
for (int h=1; h<=a/5; h+=3)
{
    int p=a*b+a+h, q=(a+h)*b+a;
    if (sieve[p]==sieve[p-1] || sieve[q]==sieve[q-1]) continue;
    control.Add(Measure(b,p,q,sieve[p],sieve[q]));
}
Report("sieve <0.01",control.Where(z=>z.T<.01).ToList());
Report("sieve >=0.1",control.Where(z=>z.T>=.1).ToList());

record Pair(long Base, double T, double X, double Y, double U, double V,
    double Kernel, double Rounding, double IntegralError);
