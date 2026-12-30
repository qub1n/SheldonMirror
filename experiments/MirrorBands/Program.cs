using System.Diagnostics;
using static System.Math;
using Hit = (long b,long p,long q,long n,long m);

if (args.Length > 0 && args[0] == "--catalogue")
{
    Catalogue.Verify(args.Length == 2 ? args[1] : "primecount");
    return;
}

if (args.Contains("--product-bench"))
{
    ProductBenchmark.Run(args.ElementAtOrDefault(Array.IndexOf(args,"--product-bench")+1));
    return;
}

if (args.Contains("--jump-bench")) { GapStudy.BenchmarkJumps(); return; }

if (args.Contains("--gaussian")) { GaussianRanks.Search(); return; }

if (args.Contains("--gap")) { GapStudy.Verify(); return; }

if (args.Contains("--gap-bench")) { GapStudy.Benchmark(); return; }

if (args.Contains("--proof")) { SignProof.Run(); return; }

if (args.Contains("--ratio")) { RatioTest.Run(); return; }

if (args.Contains("--billions")) {
    BillionBands.Run(args.Contains("--filter"));
    return;
}

static long Rev(long x,long b) {
    long y=0;
    while(x>0) { y=y*b+x%b; x/=b; }
    return y;
}
static long Place(long x,long b) {
    long w=1;
    while(w<=x/b) w*=b;
    return w;
}
static void Check(bool ok) {
    if(!ok) throw new Exception("invariant failed");
}
var rows=File.ReadLines("data/mirrors-316.csv").Skip(1).Select(line=>{
    var a=line.Split(',').Select(long.Parse).ToArray();
    return (b:a[0],p:a[1],q:a[2],n:a[3],m:a[4]);
}).ToHashSet();
int two=0,zeros=0,strict=0,positive=0;
foreach(var (b,p,q,n,m) in rows) {
    long B=Place(q,b), a=q%b, c=q/B;
    Check(p<q && n<m && p!=m && Rev(q,b)==p && Rev(p,b)==q && Rev(m,b)==n);
    Check(a==p/B && a>=1 && a<=c && p%b==c);
    if(a<c) strict++;
    if(m%b==0) zeros++;
    if(B==b) {
        two++;
        Check(a<c && m>=b && m<b*b);
        long d=m%b,e=m/b;
        Int128 det=(Int128)q*n-(Int128)p*m;
        Check(det!=0 && det==((Int128)b*b-1)*(c*d-a*e));
        if(det>0) positive++;
    }
}
Console.WriteLine($"rows={rows.Count} k2={two} positive={positive} a<c={strict} trailing zeros={zeros}");

foreach(var (low,high,step) in new[]{(0,5000,1),(90_000_000,100_000_000,args.Contains("--full")?1:101)}) {
    var setup=Stopwatch.StartNew();
    var composite=new bool[high+1];
    var primes=new List<int>{0};
    for(int i=2;i<=high;i++) {
        if(composite[i]) continue;
        primes.Add(i);
        if(i<=high/i) for(int j=i*i;j<=high;j+=i) composite[j]=true;
    }
    var P=primes.ToArray();
    int bottom=Array.FindIndex(P,x=>x>low),top=P.Length-1;
    Console.WriteLine($"Reference sieve {high}: {setup.ElapsedMilliseconds} ms");
    if(low>0 && args.Contains("--service")) {
        // Time production TileStep through the public cursor, no database.
        var sweep=new MirrorSweep(high,new SweepCursor(low,high,DoneRank:bottom-1,Width:high),true);
        var timer=Stopwatch.StartNew();
        var found=new HashSet<Hit>();
        void Run(TimeSpan budget) {
            foreach(var r in sweep.Advance(budget,CancellationToken.None))
                found.Add((r.B,r.P,r.Q,r.N,r.M));
        }
        while(sweep.Cursor.Base==2 && sweep.Cursor.Rank==1) Run(TimeSpan.Zero);
        Console.WriteLine($"Production tiles + first chunk {timer.ElapsedMilliseconds} ms");
        timer.Restart();
        while(!sweep.Finished) Run(TimeSpan.FromMilliseconds(20));
        Check(found.SetEquals(rows.Where(r=>r.q>low && r.q<=high)));
        Console.WriteLine($"Production scan {timer.ElapsedMilliseconds} ms, hits {found.Count}");
    }
    var bases=new SortedSet<long>();
    for(long b=2;b<=top/2;b+=step) bases.Add(b);
    var expected=rows.Where(r=>r.q>low && r.q<=high).ToHashSet();
    foreach(var r in expected) bases.Add(r.b);
    if(low==0) {
        var oracle=new HashSet<Hit>();
        for(int m=2;m<=top;m++) for(int b=2;b<P[m];b++) {
            long p=Rev(P[m],b);
            if(p>=P[m] || p==m || Rev(p,b)!=P[m]) continue;
            int n=Array.BinarySearch(P,(int)p);
            if(n>0 && Rev(m,b)==n) oracle.Add((b,p,P[m],n,m));
        }
        Check(oracle.SetEquals(expected));
    }
    // Same rank blocks for both variants. One p tile (0,high].
    foreach(var (minB,maxB) in new[]{(2,9999),(10000,99999),(100000,int.MaxValue)}) {
        var selected=bases.Where(b=>b>=minB && b<=maxB).ToArray();
        if(selected.Length==0) continue;
        var target=expected.Where(r=>r.b>=minB && r.b<=maxB).ToHashSet();
        foreach(bool bands in new[]{false,true}) {
            long reads=0,blocks=0,skips=0;
            var hits=new HashSet<Hit>();
            var watch=Stopwatch.StartNew();
            foreach(long b in selected) {
                long B=Place(high,b);
                bool stable=low+1>=B;
                for(long m=Max(bottom,2*b);m<=top;) {
                    long h=m/b,start=h*b,w=Place(h,b)*b,v=Rev(h,b);
                    long first=m-start,last=Min(top-start,start/w);
                    if(v>top) last=-1;
                    else last=Min(last,(top-v)/w);
                    if(last>=first && last*w+v>=start+last) last--;
                    m=start+b;
                    if(last<first) continue;
                    blocks++;
                    long lo=1,hi=b-1;
                    bool filter=bands && (stable || (low==0 && P[start+first]>=B)) && (low==0 || last-first>=12);
                    if(filter) {
                        lo=Max(1,P[first*w+v]/B);
                        hi=Min(P[last*w+v]/B,P[start+last]/B-(B==b?1:0));
                        reads+=2;
                        if(lo>hi) { skips++; continue; }
                    }
                    long end=-1;
                    for(long d=first;d<=last;d++) {
                        long rank=start+d,q=P[rank];
                        if(filter && q>end) {
                            long origin=q-q%b;
                            if(q>origin+hi) origin+=b;
                            end=origin+hi;
                            if(q<origin+lo) {
                                if(P[start+last]<origin+lo) { if(d==first) skips++; break; }
                                long l=d+1,r=last;
                                while(l<r) {
                                    long mid=(l+r)/2;
                                    if(P[start+mid]<origin+lo) l=mid+1; else r=mid;
                                }
                                d=l-1;
                                continue;
                            }
                        }
                        long n=d*w+v,p=P[n];
                        reads++;
                        if(p>b && p!=rank && (q-p)%(b-1)==0 && Rev(p,b)==q)
                            hits.Add((b,p,q,n,rank));
                    }
                }
            }
            watch.Stop();
            Check(hits.SetEquals(target));
            Console.WriteLine($"{high} b>={minB} bands={bands} blocks={blocks} skipped={skips} reads={reads} hits={hits.Count} ms={watch.ElapsedMilliseconds}");
        }
    }
}
var complete=rows.Where(r=>r.q<=6_000_000_000 && r.q<r.b*r.b).ToArray();
Console.WriteLine($"distinct bases {rows.Select(r=>r.b).Distinct().Count()}");
foreach(var group in rows.GroupBy(r=>r.b).Where(g=>g.Count()>1))
    Console.WriteLine($"repeated {group.Key}: {group.Count()}");
foreach(var sample in new[]{complete,complete.Where(r=>r.q>400_000_000).ToArray()}) {
    Console.WriteLine($"k2 sample {sample.Length} mod 6: "+string.Join(",",Enumerable.Range(0,6).Select(i=>sample.Count(r=>r.b%6==i))));
    foreach(long t in new long[]{2,3})
        Console.WriteLine($"b < {t} sqrt(q): {sample.Count(r=>r.b*r.b<t*t*r.q)}");
}
