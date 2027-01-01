using static System.Math;

static class MaximumTests
{
    static void Check(bool ok,string reason)
    {
        if (!ok) throw new Exception(reason);
    }

    public static void Run(int[] pi)
    {
        Replay();
        foreach (bool increasing in new[]{true,false})
        {
            CheckRestore(increasing);
            foreach (int width in new[]{1,100,500,1250}) Small(pi,increasing,width);
            foreach (long right in new[]{1_000_000_000_000L,Numbers.Max})
            {
                long n=right==Numbers.Max ? 24739954287740860 : 37607912018;
                Measure(new(right-right/100,right),increasing,null,false);
                if (right==Numbers.Max)
                {
                    Measure(new(right-999999,right),increasing,n,false);
                    Measure(new(right-99999999,right),increasing,n,false);
                }
                Measure(new(right-9999,right),increasing,null,right<Numbers.Max);
                Measure(new(right-9999,right),increasing,n,true);
            }
        }
    }

    // Test the modular inverse and quotient independently of rank estimates.
    static void CheckRestore(bool inc)
    {
        int checks=0;
        for (int b=5;b<=96;b++)
        for (int h=4;h<b;h++)
        {
            if (Z.GreatestCommonDivisor(h,b)!=1) continue;
            for (int l=2;l<h;l++)
            {
                int n=h*l, d=n/b,e=n%b;
                int H=inc ? e : d,r=inc ? d : e;
                if (r<1 || H<=r || 2*H>h || 2*r>l) continue;
                int m=h*b+l, y=l*b+h, rank=H*b+r;
                var test=new MaximumStrip(new(m,m),new(rank,rank),new(y,y),inc,
                    new(h,h),0,0,0,0);
                Check(test.Bases(h,H)==new Range64(b,b) &&
                    test.Restore(h,H,b)==(inc ? new Hit(b,l,h) : new Hit(b,h,l)),"Digit recovery");
                checks++;
            }
        }
        Check(checks>0,"No digit cases");
        Console.WriteLine($"inc={inc} digit recovery={checks}");
    }

    static void Replay()
    {
        int kept=0;
        foreach (var line in File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1))
        {
            long[] s=line.Split(',').Skip(1).Select(long.Parse).ToArray();
            var expected=new Hit(s[0],s[1],s[2]);
            // Only the maximum is passed, without its rank or the smaller value.
            long m=expected.Q;
            var tile=MaximumStrip.Cover(new(m,m),true).Single(t=>t.Y.Has(expected.P));
            Check(tile.Leading.Has(expected.C) &&
                tile.Points(expected.C,expected.C).Contains((expected.C,s[4])) &&
                tile.Bases(expected.C,s[4]).Has(s[0]) &&
                tile.Restore(expected.C,s[4],s[0])==expected,"Lost replay candidate");
            kept++;
        }
        Console.WriteLine($"Retained at exact maximum (rank bounds only)={kept}");
    }

    static void Measure(Range64 m,bool inc,long? n,bool enumerate)
    {
        Z points=0,columns=0;
        var tiles=MaximumStrip.Cover(m,inc,16,n).ToArray();
        foreach (var t in tiles)
        {
            columns+=t.Leading.Width+1;
            points+=t.Count(t.Leading.L,t.Leading.H);
        }
        Console.Write($"inc={inc} M={m.H} width={m.Width+1} anchor={n.HasValue} tiles={tiles.Length} h={columns} strip={points}");
        if (!enumerate || points>100_000) { Console.WriteLine(" count only"); return; }
        long emitted=0,common=0,restored=0,both=0,ranks=0;
        foreach (var t in tiles)
        foreach (var (h,H) in t.Points(t.Leading.L,t.Leading.H))
        {
            emitted++;
            var b=t.Bases(h,H);
            Check(b.Width<=4,"Unexpectedly wide base interval");
            for (long x=b.L;x<=b.H;x++)
            {
                common++;
                if (t.Restore(h,H,x) is not Hit hit) continue;
                restored++;
                if (!hit.Distinct || !Prime(hit.P) || !Prime(hit.Q)) continue;
                both++;
                var p=Bounds.Analytic(hit.P);
                var q=Bounds.Analytic(hit.Q);
                if (p.Low>hit.N || p.High<hit.N || q.Low>hit.M || q.High<hit.M) continue;
                ranks++;
                Console.Write($" unresolved={hit}");
            }
        }
        Check(emitted==points,"Wrong point count");
        Console.WriteLine($" common={common} restored={restored} prime={both} rankBounds={ranks}");
    }

    public static void Small(int[] pi,bool inc,int width,Func<Range64,RankProfile?>? transfer=null)
    {
        const int hi=5000;
        var ranks=new Dictionary<int,Range64>();
        for (int top=width;top<=hi;top+=width)
        {
            if (top<2) continue;
            int lower=Max(2,top-width+1);
            ranks[top]=transfer==null ? new(pi[lower],pi[top]) :
                transfer(new(lower,top))?.N ?? new Range64(1,0);
            Check(ranks[top].Has(pi[lower]) && ranks[top].Has(pi[top]),"Lost extreme rank");
        }
        var brute=new HashSet<Hit>();
        var via=new HashSet<Hit>();
        var exact=new HashSet<Hit>();
        var exactVia=new HashSet<Hit>();

        // Independent relaxed oracle. N is restricted only by the maximum
        // block, the smaller rank/value by exact extrema on its Y tile.
        var density=new Dictionary<Range64,(long min,long max)>();
        bool Valid(long y,long rank,Range64 window)
        {
            if (!density.TryGetValue(window,out var idx))
            {
                long l=window.L,h=window.L;
                for (long x=window.L+1;x<=window.H;x++)
                {
                    if (pi[x]*l<pi[l]*x) l=x;
                    if (pi[x]*h>pi[h]*x) h=x;
                }
                density[window]=idx=(l,h);
            }
            return rank*idx.min>=pi[idx.min]*y && rank*idx.max<=pi[idx.max]*y;
        }
        bool Solves(Hit hit) => hit.Distinct && pi[hit.P]>pi[hit.P-1] && pi[hit.Q]>pi[hit.Q-1]
            && hit.N==pi[hit.P] && hit.M==pi[hit.Q];

        for (int b=3;b<=hi/2;b++)
        for (int h=3;h<b && h*b<=hi;h++)
        for (int l=2;l<h && h*b+l<=hi;l++)
        {
            int m=h*b+l, y=l*b+h,n=l*h;
            int p=inc ? y : m,q=inc ? m : y;
            Hit hit=new(b,p/b,p%b);
            if (Solves(hit)) exact.Add(hit);
            int H=inc ? n%b : n/b, r=inc ? n/b : n%b;
            if (r<1 || H<=r || 2*H>h || 2*r>l || Z.GreatestCommonDivisor(h,b)!=1) continue;
            int upper=((m-1)/width+1)*width, lower=Max(2,upper-width+1);
            if (!ranks[upper].Has(H*b+r)) continue;
            int minBase=5;
            while (minBase*minBase<=lower) minBase++;
            int start=inc ? 2*minBase+3 : Max(2*minBase+2,minBase*minBase/42+1);
            if (y<start) continue;
            while (start+start/4<y) start+=start/4+1;
            if (Valid(y,r*b+H,new(start,Min(upper-1,start+start/4)))) brute.Add(hit);
        }

        long count=0,common=0;
        for (int top=width;top<=hi;top+=width)
        {
            if (top<2) continue;
            var m=new Range64(Max(2,top-width+1),top);
            foreach (var t in MaximumStrip.Cover(m,inc,4,transfer:transfer))
            {
                long emitted=0;
                foreach (var (h,H) in t.Points(t.Leading.L,t.Leading.H))
                {
                    emitted++;
                    var b=t.Bases(h,H);
                    for (long x=b.L;x<=b.H;x++)
                    {
                        common++;
                        if (t.Restore(h,H,x) is not Hit hit) continue;
                        if (Solves(hit)) Check(exactVia.Add(hit),"Exact duplicate");
                        if (Valid(inc ? hit.P : hit.Q,inc ? hit.N : hit.M,t.Y))
                            Check(via.Add(hit),"Relaxed duplicate");
                    }
                }
                Check(emitted==t.Count(t.Leading.L,t.Leading.H),"Point count");
                count+=emitted;
            }
        }
        if (!via.SetEquals(brute))
            throw new Exception($"inc={inc} width={width} missed {brute.Except(via).FirstOrDefault()} extra {via.Except(brute).FirstOrDefault()}");
        Check(exactVia.SetEquals(exact) && (inc ? exact.Count==0 : exact.SetEquals([new Hit(10,7,3)])),"Small solutions");
        Console.WriteLine($"inc={inc} width={width} strip={count} common={common} relaxed={via.Count} full={exact.Count}");
    }
}
