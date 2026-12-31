using System.Diagnostics;
using static System.Math;

// Two-digit, one small tile from 0 to 1e9. No change to the live scanner.
internal static class RatioTest
{
    const long Scale = 1L << 20;
    static PrimeTile Sieve(long low, long high, long before)
    {
        var t = new PrimeTile(low, high, before);
        var segment = new bool[1 << 18];
        while (!t.Ready) t.Extend(segment);
        return t;
    }

    public static void Run()
    {
        var rows = File.ReadLines("data/mirrors-316.csv").Skip(1).Concat(new[]{
            "131799,1250561801,6970726799,62870570,322512630",
            "118687,3666060199,6663475129,174828554,308943734"
        }).Select(s => s.Split(',').Select(long.Parse).ToArray())
          .Select(a=>new Candidate(a[0],a[1],a[2],a[3],a[4])).ToArray();
        int direct=0, lattice=0, sieve=0;
        foreach(var (b,p,q,n,m) in rows)
        {
            long x=n/b, y=n%b;
            while (y!=0) (x,y)=(y,x%y);
            Int128 step = b*b>q ? (Int128)(b*b-1)*x : 1;
            Int128 bound=(Int128)q*Bounds.Analytic(p).Low-(Int128)p*Bounds.Analytic(q).High;
            if(bound>0) direct++; else Console.WriteLine($"needs sieve p={p}, q={q}");
            if(bound>-step) lattice++;
            if((Int128)q*Bounds.Rank(p).Low-(Int128)p*Bounds.Rank(q).High > -step) sieve++;
            Int128 delta=(Int128)q*n-(Int128)p*m;
            if(delta<=0 || delta%step!=0) throw new Exception();
        }
        Console.WriteLine($"analytic={direct}, with step={lattice}, cached + small sieve={sieve}, exact={rows.Length}");
        var small=Sieve(0,1_000_000_000,0);
        // Upper envelope of P_n/n, rounded outwards, and a local interval
        // per 1024 consecutive ranks. Products fit long for these specific tiles.
        var timer=Stopwatch.StartNew();
        var limits=new (long min,long max)[(small.Last+1023)/1024];
        long cap=0;
        for(long n=1;n<=small.Last;n++) {
            long value=small.At(n)*Scale;
            long floor=value/n, ceil=(value+n-1)/n;
            ref var r=ref limits[(n-1)>>10];
            if(r.min==0 || floor<r.min) r.min=floor;
            if(ceil>r.max) r.max=ceil;
            cap=Max(cap,ceil);
        }
        Console.WriteLine($"preparation ms={timer.ElapsedMilliseconds}, upper={cap}/{Scale}");
        timer.Restart();
        var outer=new (long min,long max)[limits.Length];
        for(long first=1;first<=small.Last;first+=1024) {
            long last=Min(first+1023,small.Last);
            int i=(int)((first-1)>>10);
            outer[i]=(small.At(first)*Scale/last,(small.At(last)*Scale+first-1)/first);
            if(outer[i].min>limits[i].min || outer[i].max<limits[i].max) throw new Exception();
        }
        Console.WriteLine($"endpoint preparation ms={timer.Elapsed.TotalMilliseconds:F3}");
        foreach(var (low,offset) in new[]{(1_000_000_000L,50847534),(5_000_000_000L,234954223)})
        {
            long high=low+100_000_000;
            var large=Sieve(low,high,offset);
            int first=(int)Numbers.Root(high,2)+1, last=(int)Numbers.Root(9*high,2);
            var expected=rows.Where(r=>r.P<=small.High && r.Q>low && r.Q<=high && r.B>=first && r.B<=last).ToHashSet();
            var bases=Enumerable.Range(first,last-first+1).Where(b=>(b-first)%41==0)
                .Select(b=>(long)b).Concat(expected.Select(r=>r.B)).Distinct().Order().ToArray();
            foreach(int mode in new[]{4,0,1,2,3,3,2,1,0,4})
            {
                List<Candidate> hits=[];
                long seen=0, reads=0, proved=0;
                timer.Restart();
                var table=mode==3 ? outer : limits;
                foreach(long b in bases) {
                if(mode==4) {
                    var lane=new SweepLane(b,1);
                    do { lane=MirrorSweep.ScanTile(large,small,lane,1,hits,rankBlocks:false); } while(lane.Base==b);
                    continue;
                }
                for(long e=large.First/b;e<=large.Last/b;e++) {
                    long start=e*b, i=Max(0,large.First-start);
                    long j=Min(Min(e-1,large.Last-start),(small.Last-e)/b);
                    long end=long.MaxValue,lo=1,hi=b-1;
                    if(j-i>=12) {
                        lo=Max(1,small.At(i*b+e)/b);
                        hi=Min(small.At(j*b+e)/b,large.At(start+j)/b-1);
                        if(lo>hi) continue;
                        end=-1;
                    }
                    for(long d=i;d<=j;d++) {
                        long n=d*b+e,m=start+d,q=large.At(m);
                        if(q>end) {
                            long origin=q-q%b;
                            if(q>origin+hi) origin+=b;
                            end=origin+hi;
                            if(q<origin+lo) {
                                if(large.At(start+j)<origin+lo) break;
                                d=large.LowerBound(m+1,start+j,origin+lo)-start-1;
                                continue;
                            }
                        }
                        seen++;
                        long c=q/b,a=q%b;
                        if(mode==1 && q*Scale>cap*m) {
                            proved++;
                            if(c*d<=a*e) continue;
                        }
                        if(mode==2 || mode==3) {
                            var r=table[(n-1)>>10];
                            long candidate=(a*b+c)*Scale;
                            if(candidate<r.min*n || candidate>r.max*n) continue;
                        }
                        reads++;
                        long p=small.At(n);
                        if(p!=a*b+c || a==0 || p==m) continue;
                        Candidate hit=new(b,p,q,n,m);
                        if(MirrorSweep.Qualifies(hit)) hits.Add(hit);
                    }
                }
                }
                timer.Stop();
                if(hits.Count!=expected.Count || !expected.SetEquals(hits)) throw new Exception();
                Console.WriteLine($"low={low} bases={bases.Length} mode={mode} ms={timer.ElapsedMilliseconds} seen={seen} sign={proved} reads={reads} hits={hits.Count}");
            }
        }
    }
}
