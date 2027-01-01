using static System.Math;

static class SelectionTests
{
    static void Check(bool ok,string context)
    {
        if (!ok) throw new Exception(context);
    }

    public static void Run(int[] ranks)
    {
        CheckProjection();
        foreach (bool increasing in new[]{true,false})
        {
            CheckMaximum(ranks,increasing);
            foreach (int block in new[]{100,500,1250}) CompareBoxes(ranks,increasing,block);
            foreach (long x in new long[]{1_000_000_000_000,1_000_000_000_000_000_000})
            {
                var test=Selection.FromMaximum(new(x-x/100,x),increasing);
                if (test is Selection w)
                    Console.WriteLine($"inc={increasing} top 1% of {x}: B={w.W.B.L}..{w.W.B.H} D={w.D.L}..{w.D.H} E={w.E.L}..{w.E.H}");
            }
            var p=increasing ? new Range64(30,39) : new Range64(70,79);
            var q=increasing ? new Range64(70,79) : new Range64(30,39);
            Console.WriteLine($"Control P={p.L}..{p.H}, Q={q.L}..{q.H}: {Selection.Create(p,q,increasing)?.ToString() ?? "empty"}");
        }
        LargeIntervals();
    }

    static void CheckMaximum(int[] pi,bool inc)
    {
        const int hi=5000;
        var cover=Selection.FromMaximum(new(2,hi),inc) ?? throw new Exception("Empty cover");
        // Independently bound rank/value by direct rational extrema.
        Func<long,long,bool> Density(int start,int end)
        {
            int l=start,h=start;
            for (int i=start+1;i<=end;i++)
            {
                if (pi[i]*l<pi[l]*i) l=i;
                if (pi[i]*h>pi[h]*i) h=i;
            }
            return (n,p)=>pi[start]<=n && n<=pi[end] && n*l>=pi[l]*p && n*h<=pi[h]*p;
        }
        var first=inc ? Density(13,hi-1) : Density(2,hi);
        var second=inc ? Density(2,hi) : Density(12,hi-1);
        var actual=new HashSet<Hit>();
        var expected=new HashSet<Hit>();
        for (int b=3;b<=hi/2;b++)
        for (int a=2;a<b && a*b<=hi;a++)
        for (int c=2;c<b && c*b<=hi;c++)
        {
            int p=a*b+c,q=c*b+a,n=a*c,d=n/b,e=n%b;
            if (p>hi || q>hi || (inc ? p>=q || d>=e : p<=q || d<=e)) continue;
            if (d>=1 && e>=1 && 2*d<=a && 2*e<=c && first(n,p) && second(e*b+d,q))
                expected.Add(new(b,a,c));
        }
        foreach (var (a,c,_,b) in cover.Runs())
        for (long x=b.L;x<=b.H;x++)
        {
            Hit h=new(x,a,c);
            if (first(h.N,h.P) && second(h.M,h.Q)) Check(actual.Add(h),"Duplicate maximum point");
        }
        Check(expected.Count>0 && expected.SetEquals(actual),"Maximum cover");
        Console.WriteLine($"inc={inc} maximum only: hits after exact density ranges={actual.Count}");
    }

    static void CheckProjection()
    {
        var random = new Random(733721);
        Range64 Draw(int limit)
        {
            long l=random.Next(1,limit+1);
            return new(l,random.Next((int)l,limit+1));
        }
        foreach (bool inc in new[]{true,false})
        {
            int real=0,integer=0,bases=0,slices=0,empty=0;
            for (int test=0;test<3000;test++)
            {
                var w=new RankWindow(Draw(900),Draw(900),Draw(48),inc);
                var (n,m,b,_)=w;
                int d=random.Next(1,24);
                Range64 seed = test%2==0 ? new(1,24) : Draw(24);
                Range64 ds=new(1,23);
                var rows=w.Bands(ds,seed).ToDictionary(row=>row.d,row=>row.e);
                if (w.Wedge(ds,seed)==0) empty++;
                for (int digit=1;digit<=23;digit++)
                {
                    Range64 raw=w.Last(digit,seed);
                    Check(raw.Width<0 ? !rows.ContainsKey(digit) :
                        rows.TryGetValue(digit,out var row) && row==raw, "Wedge rejected a row");
                }
                var proposed=w.Last(d,seed);
                slices++;
                for (long e=seed.L;e<=seed.H;e++)
                {
                    bool ordered=inc ? d<e : d>e;
                    // Independent rational feasibility via all endpoints over d*e.
                    long left=Max(Max(b.L*d*e,(2*Max(d,e)+1)*d*e),Max((n.L-e)*e,(m.L-d)*d));
                    long right=Min(b.H*d*e,Min((n.H-e)*e,(m.H-d)*d));
                    bool possible=ordered && left<=right;
                    Check(possible==proposed.Has(e),"Real projection");
                    if (possible) real++;
                    Range64 actual=possible ? w.Bases(d,e) : new(1,0);
                    if (actual.Width>=0) integer++;
                    for (long x=b.L;x<=b.H;x++)
                    {
                        bool direct=ordered && 2*d<x && 2*e<x &&
                            n.Has(d*x+e) && m.Has(e*x+d);
                        if (direct) bases++;
                        Check(direct==actual.Has(x),"Integer projection");
                    }
                }
            }
            Console.WriteLine($"inc={inc}: slices={slices}, real pairs={real}, integer pairs={integer}, triples={bases}, empty wedges={empty}");
        }
        // b=11/2 yields n=12 and 7<m<8.
        var hole=new RankWindow(new(12,12),new(7,8),new(5,6),false);
        Check(hole.Last(2,new(1,2)).Has(1) && hole.Bases(2,1).Width<0,"Fractional base");
        long n0=100_000_000_000_000_000, m0=n0+200_000_000;
        var emptyBlock=new RankWindow(new(n0,n0),new(m0,m0),new(5,4_000_000_000),true);
        Range64 wide=new(1,100_000_000);
        Check(emptyBlock.Wedge(wide,wide)==0 && !emptyBlock.Bands(wide,wide).Any(),"Large empty wedge");
    }

    static void CompareBoxes(int[] pi,bool inc,int size)
    {
        const int limit=5000;
        Range64 Block(int i) => new(Max(2,i*size+1),(i+1)*size);
        var direct=new HashSet<Hit>();
        var viaBands=new HashSet<Hit>();
        var final=new HashSet<Hit>();
        for (int b=3;b<=limit/2;b++)
        for (int a=2;a<b && a*b<=limit;a++)
        for (int c=2;c<b && c*b<=limit;c++)
        {
            int p=a*b+c,q=c*b+a;
            if (p>limit || q>limit || (inc ? p>=q : p<=q)) continue;
            int n=a*c,d=n/b,e=n%b,m=e*b+d;
            if (d==0 || e==0 || (inc ? d>=e : d<=e) || 2*d>a || 2*e>c) continue;
            var P=Block((p-1)/size);
            var Q=Block((q-1)/size);
            if (pi[P.L]<=n && n<=pi[P.H] && pi[Q.L]<=m && m<=pi[Q.H]) direct.Add(new(b,a,c));
        }
        long boxes=0,selected=0,bands=0,rectangles=0,pairs=0,integer=0;
        for (int i=0;i<limit/size;i++)
        for (int j=0;j<limit/size;j++)
        {
            if (inc ? i>j : i<j) continue;
            boxes++;
            if (Selection.Create(Block(i),Block(j),inc) is not Selection box) continue;
            selected++;
            foreach (var (d,e) in box.Bands())
            {
                bands++;
                pairs+=e.Width+1;
                // Diagnostics only, the actual selector never iterates e.
                for (long v=e.L;v<=e.H;v++) if (box.W.Bases(d,v).Width>=0) integer++;
            }
            for (long d=box.D.L;d<=box.D.H;d++)
                rectangles+=Max(0,inc ? box.E.H-Max(d+1,box.E.L)+1 : Min(d-1,box.E.H)-box.E.L+1);
            foreach (var (a,c,d,b) in box.Runs())
            for (long x=b.L;x<=b.H;x++)
            {
                Hit h=new(x,a,c);
                Check(h.N/x==d && viaBands.Add(h),"Duplicate run");
                if (pi[h.P]==h.N && pi[h.Q]==h.M && h.Distinct &&
                    pi[h.P]>pi[h.P-1] && pi[h.Q]>pi[h.Q-1]) final.Add(h);
            }
        }
        if (!direct.SetEquals(viaBands))
            throw new Exception($"Missing {direct.Except(viaBands).FirstOrDefault()}, extra {viaBands.Except(direct).FirstOrDefault()}");
        Check(inc ? final.Count==0 : final.SetEquals([new Hit(10,7,3)]),"Small solutions");
        Console.WriteLine($"inc={inc} size={size}: boxes={boxes}->{selected}, rectangles={rectangles}, bands={bands}, pairs={pairs}->{integer}, hits={direct.Count}, full={final.Count}");
    }

    static void LargeIntervals()
    {
        foreach (int bits in new[]{8,16,24})
        {
            Range64 Block(long x)
            {
                long len=1L<<Max(0,System.Numerics.BitOperations.Log2((ulong)x)+1-bits);
                long l=x/len*len;
                return new(l,Min(Numbers.Max,l+len-1));
            }
            long dCount=0,eCount=0,singleD=0,singlePair=0,rows=0,runs=0,points=0,unique=0;
            foreach (var line in File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1))
            {
                var s=line.Split(',').Skip(1).Select(long.Parse).ToArray();
                var p=Block(s[5]);
                var q=Block(s[6]);
                var box=Selection.Create(p,q,s[5]<s[6]) ?? throw new Exception("Missing box");
                var outer=Selection.FromMaximum(q,true) ?? throw new Exception("Missing maximum");
                Check(outer.D.Has(s[3]) && outer.W.Last(s[3],outer.E).Has(s[4]) &&
                    outer.W.Bases(s[3],s[4]).Has(s[0]),"Lost large point in outer cover");
                var bands=box.Bands().ToArray();
                Check(bands.Any(row=>row.d==s[3] && row.e.Has(s[4])) &&
                    box.W.Bases(s[3],s[4]).Has(s[0]),"Lost large point");
                rows++;
                dCount+=bands.Length;
                eCount+=bands.Sum(row=>row.e.Width+1);
                if (bands.Length==1) singleD++;
                if (bands.Length==1 && bands[0].e.Width==0) singlePair++;
                if (bits>=16)
                {
                    long total=0;
                    bool found=false;
                    foreach (var run in box.Runs())
                    {
                        runs++;
                        total+=run.b.Width+1;
                        if (run.a==s[1] && run.c==s[2] && run.b.Has(s[0])) found=true;
                    }
                    Check(found,"Product projection lost a large point");
                    if (total==1) unique++;
                    points+=total;
                }
                if (rows==1) Console.WriteLine($"bits={bits}: P={p.L}..{p.H} Q={q.L}..{q.H} D={box.D.L}..{box.D.H} E(first d)={bands[0].e.L}..{bands[0].e.H}");
            }
            Console.WriteLine($"bits={bits}: rows={rows}, bands={dCount}, pairs={eCount}, single D={singleD}, single pair={singlePair}");
            if (bits>=16) Console.WriteLine($"runs={runs}, triples={points}, unique boxes={unique}");
        }
    }
}
