// Frozen mirror population. Exact ranks at block starts can be independently
// checked with the project's primecount executable. No contact with the service.
static partial class MirrorEnvelope
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidDataException("Mirror envelope check failed");
    }

    static long Count(long x)
    {
        using var proc=Process.Start(new ProcessStartInfo("build/pc/primecount.exe")
        {
            ArgumentList={x.ToString(),"--threads=1"},
            UseShellExecute=false, CreateNoWindow=true, RedirectStandardOutput=true
        })!;
        long answer=long.Parse(proc.StandardOutput.ReadToEnd());
        proc.WaitForExit();
        Check(proc.ExitCode==0);
        return answer;
    }

    static int[] primes=[];
    static long Reverse(long b,long x)
    {
        long y=0;
        for (;x!=0;x/=b) y=b*y+x%b;
        return y;
    }

    static bool Prime(long n)
    {
        foreach (long p in primes)
        {
            if (p*p>n) return true;
            if (n%p==0) return false;
        }
        throw new InvalidOperationException();
    }

    static long Increment(long start,long last)
    {
        var composite=new bool[last-start];
        foreach (long p in primes)
        {
            if (p*p>last) break;
            for (long x=Math.Max(p*p,(start/p+1)*p);x<=last;x+=p)
                composite[x-start-1]=true;
        }
        Check(!composite[^1]);
        return composite.Count(v=>!v);
    }

    record Row(long B,long A,long C,long D,long E,long U,long P0,long Gap,
        double Old,double Centered,double Scaled);

    static Row Measure(long b,long p,long q,long n,long m,bool verify)
    {
        long a=p/b,c=p%b,d=n/b,e=n%b;
        Check(a>0 && c>0 && d>0 && e>0 && q==b*c+a && m==b*e+d);
        long u=Increment(a*b,p),start=n-u;
        if (verify) Check(Count(a*b)==start);
        Check((start+b/2)/b==d && start>0);
        long num=a*(start-b*d);
        // Old residual = d * (a/d - log(ab) + 1). Certify the
        // comparison against a half-step by enclosing log(ab).
        int k=System.Numerics.BitOperations.Log2((ulong)(a*b));
        var (l,h)=StepBounds.LogRatio(a*b,1L<<k);
        var (l2,h2)=StepBounds.LogRatio(2,1);
        Z scale=StepBounds.Scale;
        Z lo=(a+d)*scale-(Z)d*(h+k*h2),hi=(a+d)*scale-(Z)d*(l+k*l2);
        double old=a+d-d*Math.Log(a*(double)b);
        double centered=num/(double)start;
        Check(Math.Abs(old)<.5 ? 2*lo> -scale && 2*hi<scale : 2*lo>scale || 2*hi< -scale);
        Check((Math.Abs(centered)<.5)==(2*Math.Abs(num)<start));
        return new(b,a,c,d,e,u,start,a*c-n,old,centered,centered*b/c);
    }

    static void Describe(List<Row> rows)
    {
        foreach (var (name,get) in new (string,Func<Row,double>)[]{
                ("old",x=>x.Old),("start",x=>x.Centered),("normalized",x=>x.Scaled),
                ("timesLog",x=>x.Centered*Math.Log(x.B))})
        {
            var v=rows.OrderBy(r=>Math.Abs(get(r))).ToArray();
            var worst=v[^1];
            Console.WriteLine($"{name} n={rows.Count} inside={v.Count(r=>Math.Abs(get(r))<.5)} min={rows.Min(get):G8} max={rows.Max(get):G8} medianAbs={Math.Abs(get(v[v.Length/2])):G8} largestAbsAt={worst.B}");
        }
        Console.WriteLine("worst: "+rows.MaxBy(r=>Math.Abs(r.Centered)));
    }

    static bool InEnvelope(Row x)
    {
        int k=System.Numerics.BitOperations.Log2((ulong)x.B);
        var (l,h)=StepBounds.LogRatio(x.B,1L<<k);
        var (l2,h2)=StepBounds.LogRatio(2,1);
        Z value=100*(Z)x.A*(x.P0-x.B*x.D);
        Z unit=(Z)x.P0*StepBounds.Scale;
        bool Inside(long t)=> -255*unit<value*t && value*t<70*unit;
        Check(Inside(l+k*l2)==Inside(h+k*h2));
        return Inside(l+k*l2);
    }

    static void Plot(List<Row>[] sides)
    {
        using var output=new StreamWriter("experiments/PrimeRankTransfer/envelope.svg");
        void Write(FormattableString s)=>output.WriteLine(FormattableString.Invariant(s));
        Write($"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1100 525' width='1100' height='525' font-family='Segoe UI, sans-serif' fill='#172c42'>");
        Write($"<rect width='100%' height='100%' fill='white'/><text x='27' y='38' font-size='24' font-weight='600'>Odchylka v násobcích kroku 1/d</text>");
        Write($"<text x='28' y='65' font-size='15'>546 dvojciferných zrcadel nad bází 32 768 v obou směrech. Pás je dokázán pro zrcadla se součinem.</text>");
        double xmax=Math.Ceiling(Math.Log2(sides[0].Max(r=>r.B)));
        double X(double l,int i)=>74+i*536+(l-15)*450/(xmax-15);
        double Y(double z)=>203-z*920;
        for(int i=0;i<2;i++)
        {
            double left=X(15,i),right=X(xmax,i);
            Write($"<text x='{left}' y='108' font-weight='600' font-size='19'>{(i==0?"p &lt; q":"p &gt; q")}</text>");
            Write($"<polygon fill='#e8f4ee' points='");
            foreach(double coef in new[]{.7,-2.55})
            for(int j=0;j<=180;j++)
            {
                double l=15+(xmax-15)*(coef>0?j:180-j)/180;
                Write($"{X(l,i):F2},{Y(coef/(l*Math.Log(2))):F2}");
            }
            Write($"'/>");
            foreach(double z in new[]{.05,0,-.05,-.10,-.15,-.20,-.25})
            {
                Write($"<path d='M{left} {Y(z)}h450' stroke='{(z==0?"#87999b":"#d0dbdc")}'/><text x='{left-8}' y='{Y(z)+5}' text-anchor='end' font-size='13'>{z.ToString("F2",System.Globalization.CultureInfo.InvariantCulture).Replace('.',',')}</text>");
            }
            for(int l=15;l<=xmax;l++)
                Write($"<text x='{X(l,i)}' y='460' font-size='13' text-anchor='middle'>{(1<<l)}</text>");
            foreach(var x in sides[i].Where(x=>x.B>32768).OrderByDescending(InEnvelope))
            {
                bool ok=InEnvelope(x);
                Write($"<circle cx='{X(Math.Log2(x.B),i):F2}' cy='{Y(x.Centered):F2}' r='{(ok?2:4)}' fill='{(ok?"#195689":"#c42d10")}' opacity='{(ok?"0.55":"1")}'><title>b = {x.B}, Z = {x.Centered:F6}</title></circle>");
                if (!ok) Write($"<text x='{X(Math.Log2(x.B),i)+9:F2}' y='{Y(x.Centered)-4:F2}' font-size='14' fill='#ac2f18'>b = {x.B}</text>");
            }
        }
        Write($"<text x='550' y='494' font-size='15' text-anchor='middle'>Základ b v logaritmickém měřítku</text></svg>");
    }

    public static void Run(int[] pi,bool verify,bool plot)
    {
        primes=Enumerable.Range(2,pi.Length-2).Where(i=>pi[i]>pi[i-1]).ToArray();
        var sides=new List<Row>[]{new(),new()};
        var all=new HashSet<(long,long,long)>();
        var bases=new HashSet<long>();
        var lines=File.ReadAllLines("experiments/PrimeRankTransfer/mirrors-geometry.csv");
        Check(lines[0]=="b,p,q,n,m");
        foreach (var line in lines.Skip(1))
        {
            long[] z=Array.ConvertAll(line.Split(','),long.Parse);
            long b=z[0],p=z[1],q=z[2],n=z[3],m=z[4];
            Check(p<q && q<(long)primes[^1]*primes[^1] && Prime(p) && Prime(q));
            Check(all.Add((b,p,q)) && z.Skip(1).Distinct().Count()==4);
            Check(Reverse(b,p)==q && Reverse(b,q)==p && Reverse(b,m)==n);
            if (q>=b*b)
            {
                if (verify) Check(Count(p)==n && Count(q)==m);
                continue;
            }
            Check(p>=b && bases.Add(b));
            sides[0].Add(Measure(b,p,q,n,m,verify));
            sides[1].Add(Measure(b,q,p,m,n,verify));
        }
        Console.WriteLine($"verifiedStarts={verify} rows={all.Count} k2={bases.Count}");
        foreach (var side in sides)
        {
            Describe(side);
            var large=side.Where(x=>x.B>32768).ToList();
            Describe(large);
            Console.WriteLine($"In envelope above 32768: {large.Count(InEnvelope)}/{large.Count}");
            foreach(var x in large.Where(x=>!InEnvelope(x))) Console.WriteLine($"outside {x}");
            foreach (var r in side.Where(r=>r.Gap==0)) Console.WriteLine("product: "+r);
        }
        Check(sides.SelectMany(s=>s).Single(r=>r.Gap==0).B==10);
        if (plot) Plot(sides);
    }
}
