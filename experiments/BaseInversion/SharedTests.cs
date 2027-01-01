using static System.Math;
using System.Text.RegularExpressions;

static class SharedTests
{
    static void Check(bool test,string message)
    {
        if (!test) throw new Exception(message);
    }

    // Pair counts by direct enumeration of unordered pairs of primes.
    // Q is independently summed by looking up prime counts at quotients.
    static GourdonPoint Point(int[] pi,int x,int y)
    {
        int root=0,pairs=0,q=0;
        while ((root+1)*(root+1)<=x) root++;
        for (int p=y+1;p<=root;p++)
        {
            if (pi[p]==pi[p-1]) continue;
            q+=pi[x/p];
            for (int s=p;s<=x/p;s++) if (pi[s]>pi[s-1]) pairs++;
        }
        long triangle=GourdonPoint.Correction(pi[y],pi[root]);
        Check(q-triangle==pairs,"Pair correction");
        return new(x,pi[x]+q,triangle,q);
    }

    public static void Run(int[] pi,bool verify)
    {
        var random=new Random(73103711);
        int squares=0,strict=0,checks=0;
        for (int i=0;i<400;i++)
        {
            int a=random.Next(36,5000),b=random.Next(a+2,20001);
            int m=random.Next(a+1,b),y=random.Next(1,(int)Root(a,2)+1);
            var left=Point(pi,a,y);
            var mid=Point(pi,m,y);
            var right=Point(pi,b,y);
            var shared=new SharedGourdon(left,mid with { Q=null },right);
            var full=new SharedGourdon(left,mid,right);
            if (left.Triangle!=right.Triangle) squares++;
            if (shared.Middle.Width>0) strict++;
            Check(full.Middle==new Range64(pi[m],pi[m]) && shared.Middle.Has(pi[m]),"Missing midpoint");
            for (int j=0;j<20;j++)
            {
                int start=j==0 ? m-1 : random.Next(a,b+1);
                int end=j==0 ? m+1 : random.Next(start,b+1);
                Range64 window=new(start,end);
                var estimate=shared.For(window)!.Value.N;
                var exact=full.For(window)!.Value.N;
                Check(estimate.L<=exact.L && estimate.H>=exact.H &&
                    exact.L<=pi[start] && exact.H>=pi[end] &&
                    estimate.Width<=shared.Worst(window.Width) &&
                    (!shared.CanSkipQ(window) || estimate==exact),"Shared window");
                checks++;
            }
        }
        Check(squares>0 && strict>0,"Trivial oracle");
        Console.WriteLine($"oracle=400 squares={squares} uncertain={strict} checks={checks}");
        var test=new SharedGourdon(Point(pi,2,1),Point(pi,3000,1) with { Q=null },Point(pi,6000,1));
        foreach (bool inc in new[]{true,false}) MaximumTests.Small(pi,inc,500,test.For);
        Sample(verify);
    }

    const long A=Numbers.Max-10_000_000_000,M=A+312_500_000,B=A+625_000_000;
    const int Y=67143932;
    static readonly GourdonPoint Left=new(A,31382112629667602,0,6642158583200248);
    static readonly GourdonPoint Mid=new(M,304022511073261+49215879021422+10904680301298192+20124193947792890,0,6642158585173627);
    static readonly GourdonPoint Right=new(B,304022510429611+49215879044340+10904680305071306+20124193954158794,0,6642158587150795);

    static void Sample(bool verify)
    {
        // A common triangular offset cancels. Zero stands for the same
        // offset in every row, only after ruling out all prime squares.
        for (long r=Root(A,2)+1;r<=Root(B,2);r++) Check(!Prime(r),"Changed correction");
        if (verify)
        {
            foreach (var t in new[]{Left,Right,Mid})
            {
                var values=Read(t.X,"--gourdon");
                Check(values.Core==t.Core && values.Q==t.Q,"Gourdon reference");
            }
            long core=0;
            foreach (var mode in new[]{"--Sigma","--Phi0","--AC","--D"})
                core+=Read(M,mode).Core;
            Check(core==Mid.Core,"Shared core mismatch");
        }
        var shared=new SharedGourdon(Left,Mid with { Q=null },Right);
        var full=new SharedGourdon(Left,Mid,Right);
        Check(shared.Middle.Has(Mid.Rank) && Mid.Rank==24739954054012138,"Reference outside bracket");
        long worst=shared.Worst(9999);
        bool Fits(long width) => (Z)100*1_000_000_001*((Z)width*A+(Z)Right.Rank*9999)<=(Z)A*A;
        Check(Fits(worst) && !Fits(Right.Rank-Left.Rank),"Unexpected rank budget");
        Console.WriteLine($"middle={shared.Middle} leftGap={Mid.Mass-Left.Mass} rightGap={Right.Mass-Mid.Mass} worst={worst}");
        long max=0,exactMax=0,different=0,skip=0;
        var timer=Stopwatch.StartNew();
        for (long end=A;end<=B;end+=10000)
        {
            Range64 win=new(end-9999,end);
            var n=shared.For(win)!.Value.N;
            var e=full.For(win)!.Value.N;
            Check(n.L<=e.L && n.H>=e.H && n.Width<=worst,"Large profile");
            max=Max(max,n.Width);
            exactMax=Max(exactMax,e.Width);
            if (n!=e) different++;
            if (shared.CanSkipQ(win))
            {
                Check(n==e,"Unsafe skip");
                skip++;
            }
        }
        Console.WriteLine($"windows=62501 max={max} exactMax={exactMax} changed={different} skip={skip} bothProfiles={timer.ElapsedMilliseconds}ms");
        int reads=0;
        long ReadMiddle() { reads++; return Mid.Q!.Value; }
        var edge=Enumerable.Range(0,1000).Select(i=>new Range64(A+10000L*i-9999,A+10000L*i));
        Check(shared.ForBatch(edge,ReadMiddle)==shared && reads==0,"Extra Q on edge");
        var mixed=shared.ForBatch(edge.Append(new Range64(M-9999,M)),ReadMiddle);
        Check(mixed.Middle==full.Middle && mixed.ForBatch(edge,ReadMiddle)==mixed && reads==1,"Q cache");
        foreach (bool inc in new[]{true,false})
        foreach (long offset in new long[]{A-M,0,50_000_000,150_000_000,300_000_000})
        {
            Range64 win=new(M+offset-9999,M+offset);
            Z Count(SharedGourdon table) => MaximumStrip.Cover(win,inc,16,transfer:table.For)
                .Aggregate(Z.Zero,(s,t)=>s+t.Count(t.Leading.L,t.Leading.H));
            var a=Count(shared);
            var e=Count(full);
            Check(a>=e,"Wider rank lost points");
            Console.WriteLine($"inc={inc} offset={offset} shared={a} exact={e}");
        }
        // A bounded sample of the actual extra work, without running a search.
        foreach (bool inc in new[]{true,false})
        {
            var sample=new Range64(M-9999,M);
            var tiles=MaximumStrip.Cover(sample,inc,16,transfer:shared.For).ToArray();
            int Visit(int limit)
            {
                int points=0;
                foreach (var t in tiles)
                foreach (var (h,H) in t.Points(t.Leading.L,t.Leading.H))
                {
                    _=t.Bases(h,H);
                    if (++points==limit) return points;
                }
                return points;
            }
            Visit(1000);
            foreach (var src in new[]{full,shared})
            {
                tiles=MaximumStrip.Cover(sample,inc,16,transfer:src.For).ToArray();
                timer.Restart();
                int visited=Visit(20000);
                Console.WriteLine($"inc={inc} shared={src==shared} emitted={visited} withBases={timer.Elapsed.TotalMilliseconds:F2}ms");
            }
        }
    }

    static (long Core,long Q) Read(long x,string mode)
    {
        var timer=Stopwatch.StartNew();
        var info=new ProcessStartInfo("build/pc/primecount.exe"){
            RedirectStandardOutput=true,UseShellExecute=false,
            ArgumentList={x.ToString(),mode,"--threads=3","--alpha=67.144","--status"}};
        using var run=Process.Start(info) ?? throw new Exception("primecount unavailable");
        string output=run.StandardOutput.ReadToEnd();
        run.WaitForExit();
        long Field(string name) => long.Parse(Regex.Match(output,
            @"(?m)^"+Regex.Escape(name)+@" = (-?[0-9]+)").Groups[1].Value);
        Check(run.ExitCode==0 && Field("x")==x && Field("y")==Y,mode);
        Console.WriteLine($"x={x} {mode} elapsed={timer.ElapsedMilliseconds}ms");
        return mode switch {
            "--gourdon" => (Field("Sigma")+Field("Phi0")+Field("A + C")+Field("D"),Field("B")),
            "--AC" => (Field("A + C"),0),
            _ => (Field(mode[2..]),0)
        };
    }
}
