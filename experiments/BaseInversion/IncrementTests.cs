using static System.Math;

static class IncrementTests
{
    static void Check(bool ok,string reason)
    {
        if (!ok) throw new Exception(reason);
    }
    static bool Allowed(long x)
    {
        if (x<2) return false;
        for (int d=2;d<=43 && d<x;d++) if (x%d==0) return false;
        return true;
    }

    public static void Run(int[] pi)
    {
        Console.WriteLine($"drift={JumpSites.Phi}/{JumpSites.Modulus}, error={JumpSites.Error}");
        var counts=new int[pi.Length];
        for (int x=2;x<pi.Length;x++)
        {
            counts[x]=counts[x-1]+(Allowed(x)?1:0);
            Check(JumpSites.Has(x)==Allowed(x) && JumpSites.Count(x)==counts[x],"Prefix count");
        }
        Profiles(pi,counts);
        Batch();
        foreach (bool inc in new[]{true,false})
        {
            foreach (int kind in new[]{0,1,2}) Small(pi,counts,inc,kind);
            var pin=new RankPin(Numbers.Max,24739954287740860);
            foreach (long offset in new long[]{0,10_000,100_000,1_000_000,10_000_000,100_000_000,1_000_000_000})
                Measure(pin,inc,offset);
        }
    }

    static void Profiles(int[] pi,int[] counts)
    {
        var random=new Random(731037);
        int windows=0,empty=0,interior=0,shortened=0,primeChecks=0;
        for (int t=0;t<600;t++)
        {
            int l=random.Next(2,90000),h=l+random.Next(0,t%5==0 ? 8 : 5000);
            int a=random.Next(1,l),b=random.Next(h,pi.Length);
            foreach (int kind in new[]{0,1,2})
            {
                int start=kind==1 ? 1 : a;
                var profile=new RankTransfer(kind==1 ? null : new(a,pi[a]),kind==0 ? null : new(b,pi[b]));
                var actual=profile.For(new(l,h));
                long lowest=long.MaxValue,highest=0,first=0,last=0;
                Fraction slow=new(2,1), fast=new(0,1);
                for (int x=l;x<=h;x++)
                {
                    if (pi[x]!=pi[x-1])
                    {
                        Check(actual is RankProfile v && v.N.Has(pi[x]) && profile.Accepts(x,pi[x]) &&
                            !new Fraction(pi[x],x).Below(v.Low) && !v.High.Below(new(pi[x],x)),"Prime lost");
                        primeChecks++;
                    }
                    if (counts[x]==counts[x-1]) continue;
                    // Exhaustive range of possible jumps before x, at x, after x.
                    int lo=pi[start]+1,hi=pi[start]+counts[x]-counts[start];
                    if (kind!=0)
                    {
                        lo=Max(lo,pi[b]-(counts[b]-counts[x]));
                        hi=Min(hi,pi[b]);
                    }
                    if (lo>hi) continue;
                    if (first==0) first=x;
                    last=x;
                    lowest=Min(lowest,lo);
                    highest=Max(highest,hi);
                    if (new Fraction(lo,x).Below(slow)) slow=new(lo,x);
                    if (fast.Below(new(hi,x))) fast=new(hi,x);
                }
                windows++;
                if (first==0) { empty++; Check(actual==null,"Phantom window"); continue; }
                var answer=actual ?? throw new Exception("Missing window");
                Check(answer.N==new Range64(lowest,highest) && answer.Sharp &&
                    !answer.Low.Below(slow) && !slow.Below(answer.Low) &&
                    !answer.High.Below(fast) && !fast.Below(answer.High),"Bad extrema");
                if ((slow.Den!=first && slow.Den!=last) || (fast.Den!=first && fast.Den!=last)) interior++;
                if (answer.Radius<h-l) shortened++;
            }
        }
        Console.WriteLine($"windows={windows} empty={empty} interior={interior} shortened={shortened} primeChecks={primeChecks}");
    }

    static void Small(int[] pi,int[] counts,bool inc,int kind)
    {
        const int hi=20000, width=500, step=5000;
        bool Accept(int x,int n)
        {
            int root=(x-1)/step*step;
            int left=kind==1 ? 1 : Max(2,root),right=root+step;
            return Allowed(x) && n>pi[left] && n<=pi[left]+counts[x]-counts[left] &&
                (kind==0 || (n<=pi[right] && n>=pi[right]-counts[right]+counts[x]));
        }
        bool Full(Hit h) => h.Distinct && pi[h.P]==h.N && pi[h.Q]==h.M &&
            pi[h.P]>pi[h.P-1] && pi[h.Q]>pi[h.Q-1];
        var direct=new HashSet<Hit>();
        var via=new HashSet<Hit>();
        var exact=new HashSet<Hit>();
        var restored=new HashSet<Hit>();
        // For each Y tile, require its rank surrogate to be within the exact
        // density extrema. Use trial-division ranks only in the oracle.
        var cache=new Dictionary<Range64,(long l,long h)>();
        bool Fits(long y,long j,Range64 window)
        {
            if (!cache.TryGetValue(window,out var idx))
            {
                long l=window.L,h=window.L;
                for (long x=l+1;x<=window.H;x++)
                {
                    if (pi[x]*l<pi[l]*x) l=x;
                    if (pi[x]*h>pi[h]*x) h=x;
                }
                cache[window]=idx=(l,h);
            }
            return j*idx.l>=pi[idx.l]*y && j*idx.h<=pi[idx.h]*y;
        }
        for (int b=3;b<=hi/2;b++)
        for (int h=3;h<b && h*b<=hi;h++)
        for (int l=2;l<h && h*b+l<=hi;l++)
        {
            int m=h*b+l,y=l*b+h,n=l*h;
            Hit hit=inc ? new(b,l,h) : new(b,h,l);
            if (Full(hit)) exact.Add(hit);
            int H=inc ? n%b : n/b,r=inc ? n/b : n%b;
            if (r<1 || H<=r || 2*H>h || 2*r>l || Z.GreatestCommonDivisor(h,b)!=1 || !Accept(m,H*b+r)) continue;
            int upper=((m-1)/width+1)*width,lower=Max(3,upper-width+1);
            int b0=5;
            while (b0*b0<=lower) b0++;
            int start=inc ? 2*b0+3 : Max(2*b0+2,b0*b0/42+1);
            if (y<start) continue;
            while (start*2<y) start=start*2+1;
            if (Fits(y,r*b+H,new(start,Min(upper-1,start*2)))) direct.Add(hit);
        }
        long points=0,passed=0;
        for (int root=0;root<hi;root+=step)
        {
            int a=Max(2,root),bEnd=root+step;
            var source=new RankTransfer(kind==1 ? null : new(a,pi[a]),kind==0 ? null : new(bEnd,pi[bEnd]));
            for (int top=root+width;top<=bEnd;top+=width)
            foreach (var t in MaximumStrip.Cover(new(Max(3,top-width+1),top),inc,1,transfer:source.For))
            {
                long emitted=0;
                foreach (var (h,H) in t.Points(t.Leading.L,t.Leading.H))
                {
                    emitted++;
                    var b=t.Bases(h,H);
                    for (long x=b.L;x<=b.H;x++)
                    {
                        if (t.Restore(h,H,x) is not Hit hit) continue;
                        if (!source.Accepts(inc ? hit.Q : hit.P,inc ? hit.M : hit.N)) continue;
                        passed++;
                        if (Full(hit)) restored.Add(hit);
                        if (Fits(inc ? hit.P : hit.Q,inc ? hit.N : hit.M,t.Y))
                            Check(via.Add(hit),"Duplicate restored point");
                    }
                }
                Check(emitted==t.Count(t.Leading.L,t.Leading.H),"Lattice count");
                points+=emitted;
            }
        }
        Check(direct.SetEquals(via) && exact.SetEquals(restored) &&
            (inc ? restored.Count==0 : restored.SetEquals([new Hit(10,7,3)])),"Small candidates");
        Console.WriteLine($"inc={inc} kind={kind} points={points} accepted={passed} relaxed={via.Count} full={restored.Count}");
    }

    static void Batch()
    {
        const int length=100_000,width=10_000;
        const long end=Numbers.Max,start=end-length;
        RankPin right=new(end,24739954287740860);
        // The extra ranks here are for validation and comparison only.
        // The single-pin run receives no information from this reference.
        int[] sites=new int[length+1],primes=new int[length+1];
        for (int i=1;i<=length;i++)
        {
            sites[i]=sites[i-1]+(Allowed(start+i) ? 1 : 0);
            primes[i]=primes[i-1]+(Prime(start+i) ? 1 : 0);
        }
        RankPin left=new(start,right.Rank-primes[length]);
        RankTransfer one=new(null,right),two=new(left,right);
        foreach (long den in new long[]{100_000,10_000})
        {
            const long maxH=1_000_000_000;
            var offset=one.FarthestOffset(width,maxH,new(1,den))
                ?? throw new Exception("No usable right anchor");
            bool Fits(long j)
            {
                long z=end-j,x=z-width+1;
                Z delta=JumpSites.Count(end)-JumpSites.Count(x);
                return (maxH+1)*den*(delta*z+(Z)right.Rank*(width-1))<=(Z)x*z;
            }
            Check(Fits(offset) && !Fits(offset+1),"Incorrect budget boundary");
            Console.WriteLine($"tolerance=1/{den} maxOffset={offset}");
        }
        Check(JumpSites.Count(end)-JumpSites.Count(start)==sites[length],"Large prefix difference");
        Console.WriteLine($"batch: sites={sites[length]} primes={primes[length]}");
        foreach (bool inc in new[]{true,false})
        {
            Z unpinned=0,local=0,shared=0,paired=0;
            Z Count(Range64 m,RankTransfer? transfer,long? rank=null) =>
                MaximumStrip.Cover(m,inc,16,rank,transfer==null ? null : transfer.For)
                    .Aggregate(Z.Zero,(s,t)=>s+t.Count(t.Leading.L,t.Leading.H));
            for (int h=width;h<=length;h+=width)
            {
                Range64 m=new(start+h-width+1,start+h);
                var span=two.For(m) ?? throw new Exception("Missing reference band");
                Fraction slow=new(2,1), fast=new(0,1);
                for (int i=h-width+1;i<=h;i++)
                {
                    if (sites[i]==sites[i-1]) continue;
                    long min=Max(left.Rank+1,right.Rank-(sites[length]-sites[i]));
                    long max=Min(right.Rank,left.Rank+sites[i]);
                    if (new Fraction(min,start+i).Below(slow)) slow=new(min,start+i);
                    if (fast.Below(new(max,start+i))) fast=new(max,start+i);
                    if (primes[i]>primes[i-1])
                    {
                        long n=left.Rank+primes[i];
                        Check(one.Accepts(start+i,n) && two.Accepts(start+i,n),"Large rank");
                    }
                }
                Check(!slow.Below(span.Low) && !span.Low.Below(slow) &&
                      !fast.Below(span.High) && !span.High.Below(fast),"Large density");
                unpinned+=Count(m,null);
                local+=Count(m,null,left.Rank+primes[h]);
                shared+=Count(m,one);
                paired+=Count(m,two);
            }
            Range64 entire=new(start+1,end);
            Z pooled=Count(entire,one),pooledTwo=Count(entire,two);
            Console.WriteLine($"batch inc={inc} unpinned={unpinned} localOdd={local} shared={shared} paired={paired} pooled={pooled} pooledTwo={pooledTwo}");
            // Only a short test, with a single supplied rank and both orientations.
            if (pooled>50_000) throw new Exception("Unexpected benchmark size");
            long emitted=0,common=0,restored=0,remaining=0;
            foreach (var tile in MaximumStrip.Cover(entire,inc,16,transfer:one.For))
            foreach (var (h,H) in tile.Points(tile.Leading.L,tile.Leading.H))
            {
                emitted++;
                var b=tile.Bases(h,H);
                Check(b.Width<=1,"Unexpected number of bases");
                for (long x=b.L;x<=b.H;x++)
                {
                    common++;
                    if (tile.Restore(h,H,x) is not Hit hit) continue;
                    restored++;
                    if (!one.Accepts(inc ? hit.Q : hit.P,inc ? hit.M : hit.N)) continue;
                    if (hit.Distinct && Prime(hit.P) && Prime(hit.Q))
                    {
                        Console.WriteLine($"unresolved {hit}");
                        remaining++;
                    }
                }
            }
            Check(emitted==pooled,"Incomplete batch");
            Console.WriteLine($"pooled inc={inc} common={common} restored={restored} unresolved={remaining}");
        }
    }

    static void Measure(RankPin pin,bool inc,long offset)
    {
        Range64 m=new(pin.X-offset-9999,pin.X-offset);
        var source=new RankTransfer(null,pin);
        var profile=source.For(m) ?? throw new Exception("Missing upper window");
        RankProfile? Odd(Range64 x)
        {
            long l=pin.Rank-(pin.X-x.L+1)/2;
            return new RankProfile(new(l,pin.Rank),new(l,x.H),new(pin.Rank,x.L),x.Width,false);
        }
        Z Size(Func<Range64,RankProfile?>? f) =>
            MaximumStrip.Cover(m,inc,16,transfer:f).Aggregate(Z.Zero,(s,t)=>s+t.Count(t.Leading.L,t.Leading.H));
        var analytic=Size(null);
        var odd=Size(Odd);
        var refined=Size(source.For);
        Check(refined<=odd && refined<=analytic,"Wider than a reference bound");
        Console.WriteLine($"inc={inc} offset={offset} radius={profile.Radius} rankWidth={profile.N.Width} analytic={analytic} odd={odd} refined={refined}");
    }
}
