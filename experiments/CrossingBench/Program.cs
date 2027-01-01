using System.Diagnostics;
using System.Globalization;
using static System.Math;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Gap.CheckTable();
int[] modes = [-1,1,2,3,4,5,6,7,8,12,16,24,32,64];
var archived = Load("crossing-candidates").ToArray();
Require(archived.Length==96 && archived.Count(x=>x.Match)==1);
foreach (var x in archived)
{
    var c=x.C;
    Require(Numbers.Prime(c.P) && Numbers.Prime(c.Q) && Numbers.Reverse(c.P,c.B)==c.Q);
    Require(Numbers.Product(c.P,c.B)==c.N && Numbers.Reverse(c.N,c.B)==c.M);
    Require(x.G.A>Gap.Root(x.G.B) && x.G.Target>0 && x.G.Target%(c.B-1)==0);
}
int[] depths = [5000,9000,9900,9990,9999];
int maxFactor = (int)archived.Max(x=>x.G.B/(x.G.Depth(5000)+1));
var primes = Primes(maxFactor);
var oracle = new Dictionary<(Gap,int),long>();
using (var cuts = new StreamWriter("data/crossing-selectivity.csv"))
{
    cuts.WriteLine("depth_bp,parts,candidates,passed,matched");
    foreach (int d in depths)
    {
        int byUpper=0,byRows=0;
        foreach (var x in archived)
        {
            int z=x.G.Depth(d);
            long s=x.D+x.G.Composites(z,primes);
            long rowBound=x.G.Rows(z);
            Require(s-x.D<=rowBound);
            if (s>=x.G.Target) byUpper++;
            bool rowPass=s>=x.G.Target && s-x.G.Target<=rowBound;
            if (rowPass) byRows++;
            // If both extremes agree, all intermediate partitions agree too.
            Require(x.G.Pass(s,z,-1)==rowPass);
            oracle[(x.G,d)]=s;
            long previous=long.MaxValue;
            foreach (int k in modes)
            {
                long e=x.G.Error(z,k);
                Require(rowBound<=e);
                if (k==-1 || int.IsPow2(k))
                {
                    Require(e<=previous);
                    previous=e;
                }
            }
        }
        cuts.WriteLine($"{d},-2,{archived.Length},{byUpper},1");
        cuts.WriteLine($"{d},-4,{archived.Length},{byRows},1");
        foreach (int k in modes)
        {
            var passed=archived.Where(x=>x.G.Pass(oracle[(x.G,d)],x.G.Depth(d),k)).ToArray();
            Require(passed.Count(x=>x.Match)==1);
            cuts.WriteLine($"{d},{k},{archived.Length},{passed.Length},1");
            if (k is -1 or 1 or 8 or 64) Console.WriteLine($"depth={d} k={k} passed={passed.Length}");
        }
    }
}
if (args.Contains("--cuts")) return;

if (args.Contains("--cached") || args.Length==0)
{
    using var log=new StreamWriter("data/crossing-cached.csv");
    log.WriteLine("round,depth_bp,parts,candidates,passed,us_per_batch");
    foreach (int d in new[]{9990,9999})
    {
        var inputs=archived.Select(x=>(g:x.G,z:x.G.Depth(d),s:oracle[(x.G,d)])).ToArray();
        int expected=inputs.Count(t=>t.g.Pass(t.s,t.z,-1));
        const int repeats=256;
        for (int round=0; round<=10; round++)
        foreach (int k in Order(modes,round))
        {
            int passed=0;
            var timer=Stopwatch.StartNew();
            for (int i=0; i<repeats; i++)
                foreach (var t in inputs) if (t.g.Pass(t.s,t.z,k)) passed++;
            timer.Stop();
            Require(passed==repeats*expected);
            log.WriteLine($"{round},{d},{k},{inputs.Length},{expected},{timer.Elapsed.TotalMicroseconds/repeats:F4}");
        }
    }
}
if (args.Contains("--cached")) return;

var batch=archived.Where(x=>x.G.B<=100_000_000_000).ToArray();
var boxes=batch.Select(x=>{
    var c=x.C;
    var digits=Numbers.Digits(c.P,c.B).Reverse().ToArray();
    var axes=digits.Prepend(c.B).Select(v=>new Range64(v,v)).ToList();
    if (digits.Length==2) axes.Add(new(c.N/c.B,c.N/c.B));
    return new Box(17,x.G.B,axes.ToArray(),digits.Length);
}).ToArray();

bool confirm=args.Contains("--confirm");
if (!args.Contains("--short") && !confirm)
{
    using var log=new StreamWriter("data/crossing-verifier.csv") { AutoFlush=true };
    log.WriteLine("round,depth_bp,parts,candidates,passed,phi_calls,rank_calls,matches,filter_ms,total_ms");
    (int depth,int k)[] configs=[(0,0),(9990,-1),(9990,1),(9990,8),(9999,-1),(9999,1),(9999,8),(9999,64)];
    for (int round=0; round<=6; round++)
    foreach (var (depth,k) in Order(configs,round))
    {
        int index=0,passed=0,phiCalls=0,matches=0;
        long ticks=0;
        var timer=Stopwatch.StartNew();
        var verifier=new Verifier(default);
        var search=new Search(c=>{
            var x=batch[index++];
            Require(c==x.C);
            if (k!=0 && x.G.B>Numbers.Limit)
            {
                long start=Stopwatch.GetTimestamp();
                int z=x.G.Depth(depth), count=Numbers.Pi.Value[z];
                long s=Phi(x.G.B,count)-Phi(x.G.A,count);
                bool pass=x.G.Pass(s,z,k);
                ticks+=Stopwatch.GetTimestamp()-start;
                phiCalls+=2;
                Require(s==oracle[(x.G,depth)]);
                if (!pass) { Require(!x.Match); return; }
            }
            passed++;
            var result=verifier.Verify(c);
            Require(result.PiP==x.PiP && result.PiQ==x.PiQ);
            Require(result.State==(x.Match ? "control" : "rejected"));
            if (result.State=="control") matches++;
        },productBands:true);
        var stack=new List<Box>();
        foreach (var box in boxes)
        {
            search.Step(box with {Axes=box.Axes.ToArray()},stack);
            Require(stack.Count==0);
        }
        timer.Stop();
        Require(index==batch.Length && matches==1);
        log.WriteLine($"{round},{depth},{k},{index},{passed},{phiCalls},{verifier.Calls},{matches},{1000.0*ticks/Stopwatch.Frequency:F3},{timer.Elapsed.TotalMilliseconds:F3}");
    }
}

if (!args.Contains("--verify"))
{
    var close=Load("rank-windows").Concat(Load("mirrors"))
        .Where(x=>x.G.B-x.G.A<=1_000_000).ToArray();
    int[] smallPrimes=Primes(2*Gap.Root(close.Max(x=>x.G.B))+10);
    byte[] buffer=new byte[500_000];
    using var log=new StreamWriter(confirm ? "data/crossing-repeat.csv" : "data/crossing-short.csv");
    log.WriteLine("round,depth_bp,parts,candidates,finished_sieves,matches,total_ms");
    var configs=(from d in new[]{5000,9000,9900}
                 from k in modes.Prepend(-2).Append(-3).Append(-4)
                 select (d,k)).Prepend((0,0)).ToArray();
    var results=new bool[close.Length];
    if (confirm) configs=[(0,0),(5000,-2),(5000,1),(5000,-3),(9000,1),(9000,2)];
    for (int round=0; round<=(confirm ? 24 : 8); round++)
    foreach (var (depth,k) in Order(configs,round))
    {
        int finished=0;
        var timer=Stopwatch.StartNew();
        for (int i=0; i<close.Length; i++)
        {
            var g=close[i].G;
            int root=Gap.Root(g.B), z=k==0 ? root : g.Depth(depth);
            // Both endpoints are odd primes and A > sqrt(B).
            var odd=buffer.AsSpan(0,(int)((g.B-g.A)/2));
            odd.Clear();
            int next=Mark(odd,g.A,smallPrimes,1,z);
            long s=odd.Count((byte)0);
            if (k==0)
            {
                finished++;
                results[i]=s==g.Target;
            }
            else if (k==-3)
            {
                results[i]=s-g.Composites(z,smallPrimes)==g.Target;
            }
            else if (s<g.Target || (k!=-2 && s-g.Target>(k==-4 ? g.Rows(z) : g.Error(z,k))))
                results[i]=false;
            else
            {
                finished++;
                Mark(odd,g.A,smallPrimes,next,root);
                results[i]=odd.Count((byte)0)==g.Target;
            }
        }
        timer.Stop();
        for (int i=0; i<close.Length; i++)
        {
            var x=close[i];
            Require(x.G.A>Gap.Root(x.G.B) && x.G.A%2==1 && x.G.B%2==1);
            Require(results[i]==(x.D==x.G.Target));
        }
        log.WriteLine($"{round},{depth},{k},{close.Length},{finished},{results.Count(x=>x)},{timer.Elapsed.TotalMilliseconds:F3}");
    }
}

if (confirm)
{
    // Same first non-control submission. Compare actual segmented work to
    // direct verification without allocating a bitmap over the full gap.
    var x=batch.First(t=>!t.Match);
    var g=x.G;
    int[] factors=Primes(Gap.Root(g.B));
    byte[] buffer=new byte[1<<17];
    using var log=new StreamWriter("data/crossing-segment.csv");
    log.WriteLine("round,depth_bp,parts,passed,rank_calls,filter_ms,total_ms");
    (int depth,int k)[] configs=[(0,0),(5000,1),(9999,1)];
    for (int round=0; round<=6; round++)
    foreach (var (depth,k) in Order(configs,round))
    {
        var timer=Stopwatch.StartNew();
        var verifier=new Verifier(default);
        bool passed=true;
        double filter=0;
        if (k!=0)
        {
            long s=0;
            int z=g.Depth(depth);
            for (long a=g.A; a<g.B; a+=2*buffer.Length)
            {
                var odd=buffer.AsSpan(0,(int)Min(buffer.Length,(g.B-a)/2));
                odd.Clear();
                Mark(odd,a,factors,1,z);
                s+=odd.Count((byte)0);
            }
            passed=g.Pass(s,z,k);
            filter=timer.Elapsed.TotalMilliseconds;
            Require(s==oracle[(g,depth)]);
        }
        if (passed)
        {
            var result=verifier.Verify(x.C);
            Require(result.State=="rejected" && result.PiP==x.PiP && result.PiQ==x.PiQ);
        }
        timer.Stop();
        log.WriteLine($"{round},{depth},{k},{(passed ? 1 : 0)},{verifier.Calls},{filter:F3},{timer.Elapsed.TotalMilliseconds:F3}");
    }
}

static int Mark(Span<byte> odd,long a,int[] primes,int next,int stop)
{
    while (next<primes.Length && primes[next]<=stop)
    {
        int p=primes[next++];
        long first=((a/p+1)|1)*p;
        for (int i=(int)((first-a-2)/2); i<odd.Length; i+=p) odd[i]=1;
    }
    return next;
}

static IEnumerable<T> Order<T>(T[] configs,int round)
{
    int offset=round/2%configs.Length;
    var rotated=configs.Skip(offset).Concat(configs.Take(offset));
    return round%2==0 ? rotated : rotated.Reverse();
}

static long Phi(long x,int depth)
{
    var info=new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory,"primecount.exe"),$"{x} -t1 --phi {depth}")
        {UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true};
    using var child=Process.Start(info) ?? throw new IOException("primecount");
    if (OperatingSystem.IsWindows() && !child.HasExited)
        try { child.PriorityClass=ProcessPriorityClass.Idle; } catch (InvalidOperationException) {}
    string result=child.StandardOutput.ReadToEnd();
    child.WaitForExit();
    Require(child.ExitCode==0);
    return long.Parse(result);
}

static void Require(bool ok, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(ok))] string? reason=null)
{
    if (!ok) throw new InvalidDataException(reason);
}

static int[] Primes(int limit)
{
    var composite=new bool[limit+1];
    for (int p=2; p<=limit/p; p++)
        if (!composite[p])
            for (int j=p*p; j<=limit; j+=p) composite[j]=true;
    var result=new List<int>();
    for (int i=2; i<=limit; i++) if (!composite[i]) result.Add(i);
    return result.ToArray();
}

static IEnumerable<Sample> Load(string file)
{
    foreach (var line in File.ReadLines("data/"+file+".csv").Skip(1))
    {
        var a=line.Split(',').Select(long.Parse).ToArray();
        Candidate c=new(a[0],a[1],a[2],a[3],a[4]);
        if ((c.P<c.Q)!=(c.N<c.M)) continue;
        long p=a.Length==5 ? c.N : a[5], q=a.Length==5 ? c.M : a[6];
        yield return new(c,p,q);
    }
}

readonly record struct Sample(Candidate C,long PiP,long PiQ)
{
    public Gap G => new(Min(C.P,C.Q),Max(C.P,C.Q),Abs(C.N-C.M));
    public long D => Abs(PiP-PiQ);
    public bool Match => C.N==PiP && C.M==PiQ;
}
