using System.Diagnostics;
using static Numbers;

// Two additional rows from the running sweep. Fixed for repeatable comparisons.
var rows = File.ReadLines("data/mirrors-316.csv").Skip(1).Concat(new[]{
    "131799,1250561801,6970726799,62870570,322512630",
    "118687,3666060199,6663475129,174828554,308943734"
}).Select(s=>s.Split(',').Select(long.Parse).ToArray()).ToArray();
static int[] Dig(long x,long b) {
    var a=new List<int>();
    while(x>0) { a.Add((int)(x%b)); x/=b; }
    a.Reverse();
    return a.ToArray();
}
static long Gcd(long x,long y) {
    while(y!=0) (x,y)=(y,x%y);
    return x;
}
var two=rows.Where(r=>r[2]<r[0]*r[0]).ToArray();
foreach(var group in new[]{rows,two}) {
    Console.WriteLine($"N={group.Length}, shared={group.Count(r=>Gcd(r[3],r[4])>1)}, qn>pm={group.Count(r=>r[2]*r[3]>r[1]*r[4])}");
    foreach(int t in new[]{2,3,5,7,11,13})
        Console.WriteLine($"r={t}: {group.Count(r=>r[3]%t==0)} {group.Count(r=>r[4]%t==0)} {group.Count(r=>Gcd(r[3],r[4])%t==0)}");
    Console.WriteLine($"prime ranks {group.Count(r=>Prime(r[3]))} {group.Count(r=>Prime(r[4]))} both {group.Count(r=>Prime(r[3])&&Prime(r[4]))}");
}
double control=0;
foreach(var r in two) {
    long b=r[0],n=r[3],m=r[4],d=n/b,e=n%b,h=Gcd(d,e);
    if(d==0 || e<=d || h*Gcd(n/h,b*b-1)!=Gcd(n,m)) throw new Exception();
    int shared=0;
    for(long j=1;j<e;j++) if(Gcd(j*b+e,e*b+j)>1) shared++;
    control+=(double)shared/(e-1);
}
Console.WriteLine($"expected shared with fixed b,e = {control:F2}");
if(args.Contains("--indices")) return;
var counts=new int[15];
var pairs=new List<(int k,long b,long p,long q,bool original)>();
int normal=0,cross=0,above=0,below=0,rankPeak=0,fullRanks=0;
double model=1;
foreach(var row in rows) {
    long b=row[0],p=row[1],q=row[2],n=row[3],m=row[4];
    var digits=Dig(p,b);
    int k=digits.Length;
    if(Reverse(p,b)!=q || Reverse(m,b)!=n) throw new Exception();
    if(k==2) {
        long a=p/b,c=p%b,d=n/b,e=n%b;
        if(d<e && e<a && a<c) normal++;
        else if(d<a && a<e && e<c) cross++;
        else throw new Exception();
        continue;
    }
    if(k==3) {
        int a=digits[0],c=digits[2];
        if(digits[1]>c) above++;
        if(digits[1]<a) below++;
        var nd=Dig(n,b);
        if(nd.Length==3) {
            fullRanks++;
            if(nd[1]>nd[0] && nd[1]>nd[2]) rankPeak++;
        }
        int total=0,outside=0;
        for(int x=0;x<b;x++) {
            if(!Prime((a*b+x)*b+c) || !Prime((c*b+x)*b+a)) continue;
            total++;
            if(x<a || x>c) outside++;
        }
        model*=(double)outside/total;
    }
    // Enumerate each multiset permutation once. Count reversed pairs only once.
    var keys=digits.Distinct().Order().ToArray();
    var left=keys.Select(x=>digits.Count(y=>y==x)).ToArray();
    void Visit(int i,long u) {
        if(i==k) {
            long v=(long)Reverse(u,b);
            if(u>=v) return;
            if(u!=p) counts[k]++;
            if(Prime(u) && Prime(v)) pairs.Add((k,b,u,v,u==p));
            return;
        }
        for(int j=0;j<keys.Length;j++) {
            if(left[j]==0 || (keys[j]==0 && (i==0 || i==k-1))) continue;
            left[j]--;
            Visit(i+1,checked(u*b+keys[j]));
            left[j]++;
        }
    }
    Visit(0,0);
}
Console.WriteLine($"two {normal} {cross}, three {above} {below}, rank peaks {rankPeak}/{fullRanks}, control {model}");
foreach(var g in pairs.GroupBy(r=>r.k).OrderBy(g=>g.Key))
    Console.WriteLine($"k={g.Key}, alternatives={counts[g.Key]}, prime pairs={g.Count(r=>!r.original)}");
var xs=pairs.SelectMany(r=>new[]{r.p,r.q}).Distinct().Order().ToArray();
var ranks=new Dictionary<long,long>();
// Odd segmented sieve. Only count ranks once per requested prime.
var mark=new bool[1<<17];
var divisors=Enumerable.Range(3,80000).Where(x=>x%2==1 && Prime(x)).ToArray();
long count=1;
int index=0;
for(long start=3;index<xs.Length && xs[index]<=6_103_515_625L;start+=2*mark.Length) {
    Array.Clear(mark);
    long end=start+2*mark.Length;
    foreach(long d in divisors) {
        if(d*d>=end) break;
        long j=Math.Max(d*d,(start+d-1)/d*d);
        if(j%2==0) j+=d;
        for(int i=(int)((j-start)/2);i<mark.Length;i+=(int)d) mark[i]=true;
    }
    int pos=0;
    while(index<xs.Length && xs[index]<end) {
        int at=(int)((xs[index]-start)/2);
        if(mark[at]) throw new Exception();
        for(;pos<=at;pos++) if(!mark[pos]) count++;
        ranks.Add(xs[index++],count);
    }
    for(;pos<mark.Length;pos++) if(!mark[pos]) count++;
}
for(;index<xs.Length;index++) {
    using var proc=Process.Start(new ProcessStartInfo(args[0],xs[index].ToString()){
        UseShellExecute=false,RedirectStandardOutput=true,CreateNoWindow=true})!;
    var value=proc.StandardOutput.ReadToEnd();
    proc.WaitForExit();
    if(proc.ExitCode!=0) throw new Exception(value);
    ranks.Add(xs[index],long.Parse(value));
}
int originals=0;
foreach(var (k,b,p,q,original) in pairs) {
    long n=ranks[p],m=ranks[q];
    if(original) {
        if(!rows.Any(r=>r.SequenceEqual(new[]{b,p,q,n,m}))) throw new Exception();
        originals++;
    }
    if(Reverse(m,b)==n && !original) Console.WriteLine($"NEW {b} {p} {q} {n} {m}");
    if(!original && k==3) Console.WriteLine($"base={b} {p} {q} ranks={n} {m} rev={Reverse(m,b)}");
}
Console.WriteLine($"originals={originals}, total alternatives={counts.Sum()}, prime alternatives={pairs.Count-originals}");
