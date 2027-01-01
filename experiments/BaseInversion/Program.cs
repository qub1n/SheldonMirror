using static Inverse;
using static System.Math;

void Require(bool ok)
{
    if (!ok) throw new Exception("Independent comparison failed.");
}

const int N = 5000;
const int QMax = 100000;
bool IsPrime(int x)
{
    if (x < 2) return false;
    for (int i=2; i<=x/i; i++) if (x%i == 0) return false;
    return true;
}
var ranks = new int[QMax+1];
for (int x=2; x<=QMax; x++) ranks[x] = ranks[x-1] + (IsPrime(x) ? 1 : 0);
if (args is ["--select"])
{
    SelectionTests.Run(ranks);
    return;
}
if (args is ["--maximum"])
{
    MaximumTests.Run(ranks);
    return;
}
if (args is ["--increments"])
{
    IncrementTests.Run(ranks);
    return;
}
if (args is ["--long-transfer"] or ["--long-transfer","--sample"])
{
    LongTests.Run(ranks,args.Length==2);
    return;
}
if (args is ["--quotients"] or ["--quotients","--verify"])
{
    QuotientTests.Run(ranks,args.Length==2);
    return;
}
if (args is ["--shared"] or ["--shared","--verify"])
{
    SharedTests.Run(ranks,args.Length==2);
    return;
}

var known = new HashSet<(long b,long p)>();
var full = new HashSet<(long b,long p)>();
var partial = new HashSet<Hit>();
for (int p=2; p<=N; p++)
{
    int n = ranks[p];
    for (int b=2; b<p; b++)
    {
        int prod = 1, q = 0, m = 0;
        for (int v=p; v>0; v/=b) { prod *= v%b; q = q*b + v%b; }
        if (n != prod || n < b) continue;
        for (int v=n; v>0; v/=b) m = m*b + v%b;
        if (IsPrime(p)) known.Add((b,p));
        if (q>N) continue;
        if (p<b*b && p/b>1 && p%b>1 && n%b>0 && n%b<p%b && ranks[q]==m)
            partial.Add(new(b,p/b,p%b));
        if (IsPrime(p) && IsPrime(q) && ranks[q]==m && new HashSet<int>{p,q,n,m}.Count==4)
            full.Add((b,p));
    }
}
var restored = new HashSet<(long b,long p)>();
var solutions = new HashSet<(long b,long p)>();
for (int p=2; p<=N; p++)
{
    if (!IsPrime(p)) continue;
    int n = ranks[p];
    foreach (var b in Known(n,p))
    {
        Require(restored.Add((b,p)));
        long q = (long)Reverse(p,b), m = (long)Reverse(n,b);
        if (q<=N && IsPrime((int)q) && ranks[q]==m && new HashSet<long>{p,q,n,m}.Count==4)
            solutions.Add((b,p));
    }
}
Require(restored.SetEquals(known) && solutions.SetEquals(full) && full.SetEquals([(10,73)]));
Console.WriteLine($"Known N={N}: {known.Count}, long={known.Count(t=>t.p>=t.b*t.b)}, full={full.Count}");
Console.WriteLine($"n=21: {string.Join(',',Known(21,73))}, n=12: {string.Join(',',Known(12,37))}");

var viaBoxes = new HashSet<Hit>();
long proposed = 0;
foreach (int d in Enumerable.Range(1,(int)Root(N,2)))
{
    if (Contract(d,new(1,Root(N,2)),N) is not Box box) continue;
    foreach (var h in Points(d,box,N))
    {
        proposed++;
        if (ranks[h.Q]==h.M && ranks[h.P]==h.N) Require(viaBoxes.Add(h));
    }
}
Require(partial.SetEquals(viaBoxes));
Console.WriteLine($"Boxes N={N}: proposed={proposed}, both ranks before primality={partial.Count}");
foreach (var h in partial.OrderBy(t=>t.B).ThenBy(t=>t.P).Take(8)) Console.WriteLine(h);

int checkedPairs=0;
var tests = new HashSet<(long p,long q,long n)>();
for (int b=3; b<=64; b++)
for (int a=2; a<b; a++)
for (int c=2; c<b; c++)
{
    if (a*c<b) continue;
    Hit h = new(b,a,c);
    Require(tests.Add((h.P,h.Q,h.N)));
    Require(Pair(h.P,h.Q,h.N)==h);
    checkedPairs++;
}
Require(Pair(37,73,12)==null);
Console.WriteLine($"Known pair: {checkedPairs} positive cases");

// For each possible leading rank digit, compare the projected strip with
// direct integer arithmetic, independently of any density or prime filters.
int strips=0, inside=0;
for (int d=1;d<=20;d++)
foreach (var e in new Range64[]{ new(1,1),new(2,1+d),new(1,d+1),new(1,31) })
{
    Box input=new(new(5,54),new(2,30),new(2,25),e);
    var direct=new HashSet<Hit>();
    for (int b=5;b<=54;b++)
    for (int a=Max(2,d+1);a<=Min(b-1,30);a++)
    for (int c=Max(2,d+1);c<=Min(b-1,25);c++)
    {
        int n=a*c;
        if (n/b!=d || !e.Has(n%b) || n%b>=c) continue;
        if (e.Width>=d && ranks[c*b+a]!=(n%b)*b+d) continue;
        direct.Add(new(b,a,c));
    }
    var observed=Points(d,input,QMax).ToList();
    Require(observed.Count==direct.Count && direct.SetEquals(observed));
    inside+=direct.Count;
    strips++;
}
Console.WriteLine($"Independent strips={strips}, total points={inside}");

// Direct oracle here does not use either inverse, primality, or pi(p).
const int digitMax = 64;
var first = new HashSet<Hit>();
var second = new HashSet<Hit>();
long calls = 0, slices = 0;
Range64 all = new(1,digitMax);
for (int a=2; a<=digitMax; a++)
for (int c=2; c<=digitMax; c++)
{
    for (int b=Max(a,c)+1; b<=a*c && Max(a*b+c,c*b+a)<=QMax; b++)
    {
        int n = a*c, e = n%b;
        if (e>0 && e<c && ranks[c*b+a]==e*b+n/b) first.Add(new(b,a,c));
    }
    for (int d=1; d<Min(a,c); d++)
    {
        var range = Domain(a,c,d,all,QMax);
        slices++;
        if (FromQ(a,c,d,range,v=>{ calls++; return Pi.Value[v]; }) is Hit h) Require(second.Add(h));
    }
}
Require(first.SetEquals(second));
Console.WriteLine($"Q-only: slices={slices}, calls={calls}, hits={first.Count}, p<q={first.Count(t=>t.P<t.Q)}, p>q={first.Count(t=>t.P>t.Q)}");
foreach (bool dir in new[]{true,false})
{
    var near = first.Where(t=>t.Distinct && Prime(t.P) && Prime(t.Q) && t.P!=73 && (t.P<t.Q)==dir)
        .OrderBy(t=>Abs(ranks[t.P]-t.N)).ThenBy(t=>t.P).ToArray();
    Console.WriteLine($"Other prime pairs={near.Length}");
    foreach (var h in near.Take(2)) Console.WriteLine($"{h} actual pi(p)={ranks[h.P]}");
}

// Thin strips for input digits. Inspect every surviving point with both rank bounds.
List<Hit> Inspect(long d, long e, out int count)
{
    count = 0;
    List<Hit> list = [];
    if (Contract(d,new(e,e),Numbers.Max) is not Box box) return list;
    foreach (var h in Points(d,box,Numbers.Max))
    {
        count++;
        Require(h.N/h.B==d && h.N%h.B==e);
        if (!h.Distinct || (d<e)!=(h.P<h.Q) || !Prime(h.P) || !Prime(h.Q)) continue;
        var rp=Bounds.Rank(h.P);
        var rq=Bounds.Rank(h.Q);
        if (h.N>=rp.Low && h.N<=rp.High && h.M>=rq.Low && h.M<=rq.High) list.Add(h);
    }
    return list;
}

int replay=0, raw=0, bounded=0;
foreach (var line in File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1))
{
    var s = line.Split(',').Skip(1).Select(long.Parse).ToArray();
    var hits = Inspect(s[3],s[4],out int count);
    Hit expected = new(s[0],s[1],s[2]);
    Require(hits.Contains(expected) && s[9]!=s[7]);
    Require(Pair(s[5],s[6],s[7])==expected && Pair(s[5],s[6],s[9])==null);
    replay++; raw+=count; bounded+=hits.Count;
    if (replay==1) Console.WriteLine($"Replay first: {Contract(s[3],new(s[4],s[4]),Numbers.Max)}");
}
Console.WriteLine($"Replay={replay}, strip={raw}, prime + bounds={bounded}");

// Preserve the ratio of the two rank digits or reverse it. These are isolated samples.
var scales = new SortedSet<long>();
const int last = 10_000_000;
for (long i=1;i<=last;i*=2)
for (long j=i;j<=last;j*=3)
for (long t=j;t<=last;t*=5) scales.Add(t);
foreach (bool forward in new[]{true,false})
{
    raw=bounded=0;
    int nonempty=0;
    foreach (long t in scales)
    {
        long d=forward ? 2*t : t, e=forward ? t : 2*t;
        var hits=Inspect(d,e,out int count);
        raw+=count; bounded+=hits.Count;
        if (count>0) nonempty++;
        if (t==1 || t==1_000_000)
            Console.WriteLine($"d={d}, e={e}: {Contract(d,new(e,e),Numbers.Max)}, points={count}");
        foreach (var h in hits) Console.WriteLine($"Candidate {h}");
    }
    Console.WriteLine($"Ratio {(forward ? "2/1" : "1/2")}: samples={scales.Count}, nonempty={nonempty}, strip={raw}, prime + bounds={bounded}");
}
