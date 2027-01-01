using static System.Math;
using System.Text.RegularExpressions;

static class QuotientTests
{
    const long B=Numbers.Max,K=24739954287740860,A=B-10_000_000_000;
    const int L=66299933,Y=67143932,H=67999932;
    static void Check(bool ok,string reason)
    {
        if (!ok) throw new Exception(reason);
    }

    // Independent small core. Count integers with NO prime factor <= y
    // directly, then add back the triangular term for the ordered pairs.
    static Range64 Oracle(int[] pi,int x,int b,int l,int y,int h)
    {
        Check(y*y*y>=x && h*h<=x,"Small parameters");
        int rough=0;
        for (int n=1;n<=x;n++)
        {
            int p=2;
            while (p<=y && n%p!=0) p++;
            if (p>y) rough++;
        }
        long core=rough-1+pi[y];
        for (int r=y+1;r*r<=x;r++) if (pi[r]>pi[r-1]) core+=pi[r]-1;
        long Q(int n,int u)
        {
            long sum=0;
            for (int r=u+1;r*r<=n;r++) if (pi[r]>pi[r-1]) sum+=pi[n/r];
            return sum;
        }
        var solver=new QuotientTransfer(new(b,pi[b]),x,l,y,h);
        QuotientTerms data=new(core,Q(x,l),Q(x,h),Q(b,l),Q(b,y),Q(b,h));
        var result=solver.BoundsFor(data,pi[y]-pi[l],pi[h]-pi[y]);
        // Count actual pairs by trial-division primality flags, without
        // using a difference of pi at quotient endpoints.
        long Pairs(int left,int right)
        {
            long total=0;
            for (int r=left+1;r<=right;r++)
            {
                if (pi[r]==pi[r-1]) continue;
                for (int s=x/r+1;r*s<=b;s++) if (pi[s]>pi[s-1]) total++;
            }
            return total;
        }
        long exact=pi[b]-pi[x];
        Check(result.Bracket==new Range64(exact-Pairs(l,y),exact+Pairs(y,h)) &&
            result.Combined.Has(exact) && result.OneBand.Has(exact),"Prime pair bounds");
        return result.Combined;
    }

    public static void Run(int[] pi,bool refresh)
    {
        var random=new Random(73103710);
        int strict=0,zeros=0;
        for (int i=0;i<400;i++)
        {
            int x=random.Next(900,20001);
            if (i%7==0) x=(int)Root(x,2)*(int)Root(x,2);
            int b=i%11==0 ? x : random.Next(x,pi.Length);
            int y=random.Next((int)Root(x,3)+1,(int)Root(x,2));
            int l=random.Next(1,y),h=random.Next(y+1,(int)Root(x,2)+1);
            var d=Oracle(pi,x,b,l,y,h);
            if (d.Width==0) zeros++;
            if (d.L<pi[b]-pi[x] && d.H>pi[b]-pi[x]) strict++;
        }
        Check(zeros>0 && strict>0,"Trivial comparisons");
        Console.WriteLine($"oracle=400 strict={strict} exact={zeros}");
        var small=new LongTransfer(new(6000,pi[6000]),3000,Oracle(pi,3000,6000,19,29,43));
        foreach (bool inc in new[]{true,false}) MaximumTests.Small(pi,inc,500,small.For);

        // B is composite. B-1 has the same rank and the same integer
        // cube root as A. Verify the actual y output in every CLI call.
        long Term(long x,string mode,string alpha,int cut,string label,long value)
        {
            if (!refresh) return value;
            var p=new ProcessStartInfo("build/pc/primecount.exe"){
                RedirectStandardOutput=true,UseShellExecute=false,
                ArgumentList={x.ToString(),"--"+mode,"--alpha="+alpha,"--threads=3","--status"}};
            using var run=Process.Start(p) ?? throw new Exception("primecount unavailable");
            string output=run.StandardOutput.ReadToEnd();
            run.WaitForExit();
            long Field(string name) => long.Parse(Regex.Match(output,
                @"(?m)^"+Regex.Escape(name)+@" = (-?[0-9]+)").Groups[1].Value);
            Check(run.ExitCode==0 && Field("x")==x && Field("y")==cut && Field(label)==value,mode);
            Console.WriteLine($"verified {mode} x={x} cut={cut} value={value}");
            return value;
        }
        long core=Term(A,"Sigma","67.144",Y,"Sigma",304022511479660)
            +Term(A,"Phi0","67.144",Y,"Phi0",49215879007773)
            +Term(A,"AC","67.144",Y,"A + C",10904680297760935)
            +Term(A,"D","67.144",Y,"D",20124193941419234);
        QuotientTerms data=new(core,
            Term(A,"B","66.3",L,"B",6673548691166509),
            Term(A,"B","68",H,"B",6610646527058762),
            Term(B-1,"B","66.3",L,"B",6673548754711123),
            Term(B-1,"B","67.144",Y,"B",6642158646444377),
            Term(B-1,"B","68",H,"B",6610646590002201));
        var transfer=new QuotientTransfer(new(B-1,K),A,L,Y,H);
        // No exact auxiliary small ranks required for the width proof.
        int Count(int l,int h) => (int)(Bounds.Analytic(h).High-Bounds.Analytic(l).Low);
        var d0=transfer.BoundsFor(data,Count(L,Y),Count(Y,H));
        Console.WriteLine($"bracket={d0.Bracket} one={d0.OneBand} combined={d0.Combined}");
        long reference=K-core+Term(A,"B","67.144",Y,"B",6642158583200248);
        Check(d0.Combined.Has(reference),"Reference count");
        Console.WriteLine($"reference={reference}");
        var previous=new LongTransfer(new(B,K),B,new(0,0));
        var one=new LongTransfer(new(B,K),A,d0.OneBand);
        var two=new LongTransfer(new(B,K),A,d0.Combined);
        foreach (long offset in new long[]{0,50_000_000,-50_000_000})
        foreach (bool inc in new[]{true,false})
        {
            Range64 m=new(A+offset-9999,A+offset);
            Z Size(LongTransfer src) => MaximumStrip.Cover(m,inc,16,transfer:src.For)
                .Aggregate(Z.Zero,(s,t)=>s+t.Count(t.Leading.L,t.Leading.H));
            var before=Size(previous);
            var after=Size(two);
            Check(after<before,"No improvement");
            Console.WriteLine($"offset={offset} inc={inc} before={before} one={Size(one)} both={after}");
        }
        Budget(d0.OneBand.Width);
    }

    static void Budget(long cap)
    {
        const long step=100_000_000,w=9999;
        long maxExtra=0;
        // Only bound costs between hypothetical checkpoints. Evaluating
        // the other 99 cores is NOT part of this test.
        for (long p=A;p<=B;p+=step)
        {
            long left=Max(A,p-step/2),right=Min(B,p+step/2);
            long loss=JumpSites.Count(p)-JumpSites.Count(left-w);
            long gain=JumpSites.Count(right)-JumpSites.Count(p);
            // A window can straddle the checkpoint, in which case the
            // combined number of additional sites is at most w.
            maxExtra=Max(maxExtra,Max(w,Max(loss,gain)));
        }
        Z den=(Z)(A-w)*A;
        Z num=1_000_000_001*((Z)(cap+maxExtra)*A+(Z)K*w);
        Console.WriteLine($"grid=101 maxExtra={maxExtra} budgetMillionths={Ceil(num*1_000_000,den)}");
        Check(100*num<=den,"Budget exceeded");
    }
}
