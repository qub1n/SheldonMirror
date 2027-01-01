#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// dotnet run --file experiments/RankTrend.cs -- --verify
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;

var all=Load("rank-minima-points").ToArray();
var sample=Load("rank-minima-snapshot").Distinct().ToArray();
if (all.Length!=5386 || all.Distinct().Count()!=all.Length ||
    all.Count(t=>t.Control)!=1 || all.Any(t=>t.X>=1_000_000_000 || t.E>600))
    throw new InvalidDataException("Unexpected bounded scan");
foreach (var t in all.Concat(sample))
{
    long q=0,n=1,m=0;
    for (long x=t.P;x>0;x/=t.B) {q=q*t.B+x%t.B; n*=x%t.B;}
    for (long x=n;x>0;x/=t.B) m=m*t.B+x%t.B;
    if ((q,n,m)!=(t.Q,t.N,t.M) || new[]{t.P,q,n,m}.Distinct().Count()!=4 ||
        (t.E==0)!=t.Control) throw new InvalidDataException(t.ToString());
}
var points=all.Where(t=>!t.Control).ToArray();
var complete=new List<long>();
var two=new List<long>();
var values=new List<long>();
var reported=new List<string>{"low,high,status,E,base,p,q,n,m,pi_p,pi_q,error_p,error_q"};
for (long low=10;low<1_000_000_000_000_000_000;low*=10)
{
    bool exact=low<1_000_000_000;
    var band=(exact ? points : sample).Where(t=>t.X>=low && t.X<10*low)
        .OrderBy(t=>t.E).ThenBy(t=>t.X).ToArray();
    var w=band.First();
    values.Add(w.E);
    reported.Add($"{low},{10*low-1},{(exact?"exact":"upper")},{w.E},{w.B},{w.P},{w.Q},{w.N},{w.M},{w.I},{w.J},{w.I-w.N},{w.J-w.M}");
    if (!exact) continue;
    var v=band.First(t=>t.X<t.B*t.B);
    if (band.Where(t=>(t.P<t.Q)==(t.N<t.M)).Min(t=>t.E)!=w.E)
        throw new InvalidDataException("Order constraint changed the result");
    complete.Add(w.E);
    two.Add(v.E);
    Console.WriteLine($"{low}: all={w.E} two={v.E} count(E<=100)={band.Count(t=>t.E<=100)} count(E<=600)={band.Length}");
    if (args.Contains("--verify"))
        foreach (var t in new[]{w,v}.Distinct())
        {
            CheckRank(t.P,t.I);
            CheckRank(t.Q,t.J);
        }
}
File.WriteAllLines("data/rank-minima-decades.csv",reported);
Chart(values);
Describe("decades",complete);
Describe("excluding last",complete.SkipLast(1).ToList());
Describe("two digits",two);

// Keep censored bins. Only comparisons between two unknown minima are unresolved.
var dyadic=new List<long?>();
for (long lo=32; 2*lo<=1_000_000_000; lo*=2)
    dyadic.Add(points.Where(t=>t.X>=lo && t.X<2*lo).Min(t=>(long?)t.E));
Console.WriteLine("doublings: "+string.Join(",",dyadic.Select(x=>x?.ToString()??">600")));
int rise=0,fall=0,tie=0,unknown=0;
for (int a=0;a<dyadic.Count;a++)
for (int b=a+1;b<dyadic.Count;b++)
{
    if (dyadic[a]==null && dyadic[b]==null) {unknown++; continue;}
    long l=dyadic[a]??601, r=dyadic[b]??601;
    if (l<r) rise++;
    else if (l>r) fall++;
    else tie++;
}
Console.WriteLine($"doublings: {rise} rising, {fall} falling, {tie} ties, {unknown} unknown");

static void Chart(List<long> values)
{
    using var svg=new StreamWriter("docs/rank-minima.svg");
    svg.WriteLine("""
        <svg xmlns="http://www.w3.org/2000/svg" width="1060" height="460" viewBox="0 0 1060 460" role="img" aria-labelledby="title description">
        <title id="title">Nejmenší absolutní chyba pořadí podle velikosti</title>
        <desc id="description">Přesná minima od desítek po stovky milionů jsou 7, 8, 2, 26, 31, 24, 53 a 492. Od miliardy známe pouze horní meze.</desc>
        <rect width="1060" height="460" fill="#ffffff"/>
        <rect x="535" y="58" width="508" height="332" rx="8" fill="#fff6e8"/>
        <g font-family="Segoe UI,Arial,sans-serif" fill="#172e43">
        <text x="24" y="34" font-size="22" font-weight="bold">Nejmenší chyba pořadí po dekádách</text>
        <text x="1036" y="33" text-anchor="end" font-size="15">Bez 73 → 37 · logaritmická stupnice</text>
        <g text-anchor="middle" font-weight="bold" font-size="16">
        <text x="310" y="82" fill="#00685e">Přesná minima</text>
        <text x="789" y="82" fill="#99430c">Pouze horní meze</text>
        </g>
        """);
    static int X(int i)=>115+56*i;
    static double Y(long e)=>380-41*Math.Log10(e);
    static string Label(long e)=>e.ToString("N0").Replace(',',' ');
    for (long e=1;e<=1_000_000;e*=10)
    {
        double y=Y(e);
        svg.WriteLine($"<path d='M85 {y}H1038' stroke='#d9e1e6'/><text x='76' y='{y+5}' text-anchor='end' font-size='14'>{Label(e)}</text>");
    }
    var line=string.Join(" ",values.Take(8).Select((e,i)=>$"{X(i)},{Y(e):F2}"));
    svg.WriteLine($"<polyline points='{line}' fill='none' stroke='#007b70' stroke-width='2.5'/>");
    for (int i=0;i<values.Count;i++)
    {
        int x=X(i);
        double y=Y(values[i]);
        string color=i<8 ? "#00685e" : "#99430c";
        svg.WriteLine(i<8 ? $"<circle cx='{x}' cy='{y:F2}' r='5' fill='{color}'/>"
            : $"<path d='M{x-6} {y-4:F2}h12l-6 10z' fill='{color}'/>");
        svg.WriteLine($"<text x='{x}' y='{y-11:F2}' font-size='13' text-anchor='middle' font-weight='bold' fill='{color}'>{Label(values[i])}</text>");
        svg.WriteLine($"<text x='{x}' y='408' text-anchor='middle' font-size='15'>{i+1}</text>");
    }
    svg.WriteLine("<text x='560' y='441' text-anchor='middle' font-size='16'>Exponent j pro interval 10ʲ ≤ max(p, q) &lt; 10ʲ⁺¹</text></g></svg>");
}

static void Describe(string name,List<long> errors)
{
    var sorted=errors.Order().ToList();
    if (errors.Distinct().Count()!=errors.Count) throw new InvalidDataException("Tied ranks");
    int n=errors.Count, sum=0, larger=0;
    for (int i=0;i<n;i++)
    {
        int delta=sorted.IndexOf(errors[i])-i;
        sum+=delta*delta;
        for (int j=i+1;j<n;j++) if (errors[i]<errors[j]) larger++;
    }
    Console.WriteLine($"{name}: rho={1-6.0*sum/(n*(n*n-1)):F4} rising={larger}/{n*(n-1)/2}");
}

static IEnumerable<Entry> Load(string file)
{
    foreach (string line in File.ReadLines("data/"+file+".csv").Skip(1))
    {
        var a=line.Split(',').TakeLast(7).Select(long.Parse).ToArray();
        yield return new(a[0],a[1],a[2],a[3],a[4],a[5],a[6]);
    }
}

static void CheckRank(long p,long rank)
{
    foreach (var (value,method,want) in new[]{(p,"-d",rank),(p-1,"-g",rank-1)})
    {
        var info=new ProcessStartInfo(Path.GetFullPath("build/pc/primecount.exe"),$"{value} {method} -t1")
            {UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true};
        using var child=Process.Start(info) ?? throw new IOException("primecount");
        var result=child.StandardOutput.ReadToEnd();
        child.WaitForExit();
        if (child.ExitCode!=0 || long.Parse(result)!=want) throw new InvalidDataException($"Rank at {value}");
    }
}

readonly record struct Entry(long B,long P,long Q,long N,long M,long I,long J)
{
    public long X=>Math.Max(P,Q);
    public long E=>Math.Max(Math.Abs(I-N),Math.Abs(J-M));
    public bool Control=>B==10 && P==73 && Q==37;
}
