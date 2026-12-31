using System.Diagnostics;
using System.Globalization;
using Z = System.Numerics.BigInteger;
using static System.Math;

internal static class GapStudy
{
    const long Billion = 1_000_000_000;
    static readonly Candidate[] Rows = File.ReadLines("data/mirror-gap.csv").Skip(1)
        .Select(s=>s.Split(',').Select(long.Parse).ToArray())
        .Select(a=>new Candidate(a[0],a[1],a[2],a[3],a[4])).ToArray();

    static PrimeTile Sieve(long low, long high, long before)
    {
        var tile = new PrimeTile(low,high,before);
        var buffer = new bool[1 << 18];
        while (!tile.Ready) tile.Extend(buffer);
        return tile;
    }

    // Only b,c,d are inputs. Monotonicity is required of pi, not of its enclosures.
    static IEnumerable<Candidate> Recover(long b,long c,long d)
    {
        long minE = Max(d+1,(Bounds.Analytic(c*b+1).Low-d+b-1)/b);
        long maxE = Min(b-1,(Bounds.Analytic(c*b+c-1).High-d)/b);
        for (long e=minE; e<=maxE; e++)
        {
            long n=d*b+e, m=e*b+d;
            long left=1, right=c;
            while (left<right)
            {
                long mid=(left+right)/2;
                if (Bounds.Analytic(mid*b+c).High<n) left=mid+1;
                else right=mid;
            }
            long start=left;
            right=c;
            while (left<right)
            {
                long mid=(left+right)/2;
                if (Bounds.Analytic(mid*b+c).Low>n) right=mid;
                else left=mid+1;
            }
            for (long a=start; a<left; a++)
            {
                long p=a*b+c, q=c*b+a;
                var u=Bounds.Analytic(p);
                var v=Bounds.Analytic(q);
                if (u.Low<=n && n<=u.High && v.Low<=m && m<=v.High && p!=m)
                    yield return new(b,p,q,n,m);
            }
        }
    }

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidDataException("gap invariant");
    }

    // Check the initial rational inequalities in the complex bound at x=10^7.
    static void CheckAnchor()
    {
        const long x=10_000_000;
        // log(x)=7(3 log(2)+log(5/4)). The tail of 2 atanh(1/r)
        // after 12 terms is below 3/r^25 for r>=3.
        Z scale=Z.Pow(10,20);
        Z LogLow(int r) => Enumerable.Range(0,12).Aggregate(Z.Zero,
            (s,i)=>s+2*scale/((2*i+1)*Z.Pow(r,2*i+1)));
        Z lo=7*(3*LogLow(3)+LogLow(9));
        Z hi=lo+28*(13+3*scale/Z.Pow(3,25));
        Check(1000*lo>16118*scale && 1000*hi<16119*scale);
        var bounds=Bounds.Analytic(x);
        Console.WriteLine($"anchor pi enclosure {bounds}");
        // Lower endpoint <= li. The upper endpoint plus 1 exceeds li.
        Z l=16118;
        Check(bounds.Low*(l-1000)*Z.Pow(l,3) > x*(1000*Z.Pow(l,3)+Z.Pow(1000,3)*(l-1000)));
        Check((bounds.High+1)*15019 < x*1000);
    }

    // Illustrative floating-point root only. No rejection depends on this value.
    static double Li(double x)
    {
        double t=Log(x), term=t, sum=0.5772156649015329+Log(t);
        for (int j=1; j<=120; j++) { sum+=term/j; term*=t/(j+1); }
        return sum;
    }

    static (double a,double e)? Smooth(long b,long c,long d,bool corrected=false)
    {
        double Curve(double x) => corrected ? Li(x)-Li(Sqrt(x))/2 : Li(x);
        double F(double a) => b*Curve(b*a+c)-Curve(c*b+a)-(b*b-1)*d;
        double l=1,h=c-1;
        if(F(l)>0 || F(h)<0) return null;
        for(int i=0;i<60;i++)
        {
            double mid=(l+h)/2;
            if(F(mid)<0) l=mid; else h=mid;
        }
        double x=(l+h)/2;
        return (x,(Curve(c*b+x)-d)/b);
    }

    public static void Verify()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        int two=0, unique=0, uniquePrime=0, squares=0, positive=0, candidates=0;
        CheckAnchor();
        var widths=new List<double>();
        int rounded=0, roundedE=0, correctedDigits=0, nearOdd=0, up=0;
        var smoothErrors=new List<double>();
        var deviations=new List<double>();
        var corrected=new List<double>();
        int disk=0, uniqueRanks=0;
        var radii=new List<double>();
        var imaginary=new List<double>();
        int sameE=0, sameA=0, both=0, parity=0, mod6=0, mod30=0;
        var multiplicity=new Dictionary<int,int>();
        var values=new List<double>();
        var errors=new List<double>();
        Check(Rows.Distinct().Count()==Rows.Length);
        foreach (var hit in Rows)
        {
            var (b,p,q,n,m)=hit;
            Check(p<q && p!=m && n<m && Numbers.Prime(p) && Numbers.Prime(q) &&
                Numbers.Reverse(p,b)==q && Numbers.Reverse(q,b)==p && Numbers.Reverse(m,b)==n);
            var (l,h)=Bounds.Analytic(p);
            var (j,k)=Bounds.Analytic(q);
            l=Max(1,l); j=Max(2,j);
            Check(l<=n && n<=h && j<=m && m<=k);
            Z num=2*((Z)q*n-(Z)p*m), den=(Z)(m-n)*(m+n);
            Z minGap=Max(1,j-h), maxGap=k-l, minSum=l+j, maxSum=h+k;
            Z ln=(q-p)*minSum-(q+p)*maxGap, ld=maxGap*minSum;
            Z un=(q-p)*maxSum-(q+p)*minGap, ud=minGap*maxSum;
            Check(ln*den<=num*ld && num*ud<=un*den);
            if (ln>0) positive++;
            widths.Add((double)un/(double)ud-(double)ln/(double)ld);
            double value=(double)num/(double)den, r=(double)q/p;
            values.Add(value);
            errors.Add(Abs(value-2*r*Log(r)/(r*r-1)));
            Z norm=(Z)m*m+(Z)n*n;
            Z delta=(Z)q*n-(Z)p*m;
            Z dot=(Z)q*m+(Z)p*n;
            Check(dot*dot-norm*((Z)p*p+(Z)q*q)==-delta*delta);
            if(p>=10_000_000) Check(5*Z.Abs(delta)<2*norm);
            imaginary.Add((double)delta/(double)norm);
            corrected.Add(Abs(value-Log(r)/Sinh(Log((double)m/n))));
            if (q>=b*b) continue;
            two++;
            Z radius2=(Z)(h-l)*(h-l)+(Z)(k-j)*(k-j);
            if (radius2<(Z)(b-1)*(b-1)) disk++;
            radii.Add(Sqrt((double)radius2)/(2*(b-1)));
            var inferred=GaussianRanks.Candidates(b,p,q).ToList();
            Check(inferred.Contains((n,m)));
            if(inferred.Count==1) uniqueRanks++;
            else Console.WriteLine($"rank ambiguity b={b} count={inferred.Count}");
            long a=p/b,c=p%b,d=n/b,e=n%b;
            if(Smooth(b,c,d) is { } point)
            {
                var (x,y)=point;
                deviations.Add(Abs(x-a));
                if(Round(y)==e) roundedE++;
                if(Ceiling(x)==a && Round(y)==e) up++;
                if(Round(x)==a && Round(y)==e) rounded++;
                if(b==10 || b==89 || b==104199 || b==131799)
                    Console.WriteLine($"b={b} smooth a={x:F8} e={y:F8}");
            }
            if(Smooth(b,c,d,true) is { } adjusted)
            {
                var (x,y)=adjusted;
                smoothErrors.Add(Abs(x-a));
                if(Round(x)==a && Round(y)==e) correctedDigits++;
                long residue=1-((b*c)&1);
                if(2*Round((x-residue)/2)+residue==a && Round(y)==e) nearOdd++;
                if(b==10 || b==89 || b==104199 || b==131799 || Round(x)!=a)
                    Console.WriteLine($"b={b} adjusted a={x:F8} e={y:F8} true a={a} c={c} d={d} e={e}");
            }
            Z det=(Z)c*d-(Z)a*e;
            Check(num*((Z)e*e-(Z)d*d)==den*2*det);
            Z disc=(Z)(c+d)*(c+d)-4*det;
            long root=Numbers.Root(disc,2);
            if ((Z)root*root==disc) squares++;
            Z middle=(Z)c*d+(Z)a*e;
            Check(middle*middle-4*(Z)c*e*a*d==det*det);
            var list=Recover(b,c,d).ToArray();
            Check(list.Contains(hit));
            if (list.Length==1) unique++;
            if (list.Count(t=>Numbers.Prime(t.P) && Numbers.Prime(t.Q))==1) uniquePrime++;
            candidates+=list.Length;
            multiplicity[list.Length]=multiplicity.GetValueOrDefault(list.Length)+1;
            foreach (var t in list.Where(t=>t!=hit))
            {
                if(t.M==m) sameE++;
                else if(t.P==p) sameA++;
                else both++;
                bool Allows(long r) => (t.P==r || t.P%r!=0) && (t.Q==r || t.Q%r!=0);
                if (Allows(2)) parity++;
                if (Allows(2) && Allows(3)) mod6++;
                if (Allows(2) && Allows(3) && Allows(5)) mod30++;
                if (b==10 || Allows(2))
                    Console.WriteLine($"b={b} real a,e={a},{e} false a,e={t.P/b},{t.M/b} p,q={t.P},{t.Q} rank={t.N} {Bounds.Analytic(t.P)} true {Bounds.Analytic(p)}");
            }
            if (b==10 || b==104199 || b==89 || b==131799 || b==477)
                Console.WriteLine($"geometry={b},{p},{q},{n},{m},{l},{h},{j},{k}");
            if (b==10 || b==104199 || b==89 || b==131799)
                Console.WriteLine($"b,c,d={b},{c},{d}: {list.Length} candidates, a={a} e={e} gap={value:F7} [{(double)ln/(double)ld:F7},{(double)un/(double)ud:F7}]");
        }
        static double Median(List<double> a)
        {
            a.Sort();
            return (a[(a.Count-1)/2]+a[a.Count/2])/2;
        }
        Console.WriteLine($"adjusted count={smoothErrors.Count} both={correctedDigits} nearest parity={nearOdd} median error={Median(smoothErrors):F8} max={smoothErrors.Max():F8} unadjusted ceil={up}");
        Console.WriteLine($"smooth roots={deviations.Count} correct e={roundedE} both={rounded} median error a={Median(deviations):F8} max={deviations.Max():F8}");
        Console.WriteLine($"N={Rows.Length} two={two} squares={squares} positive lower={positive} unique={unique} uniquePrime={uniquePrime} candidates={candidates}");
        Console.WriteLine($"gap min,median,max={values.Min():F8},{Median(values):F8},{values.Max():F8} median width={Median(widths):F8} median model error={Median(errors):F8}");
        Console.WriteLine($"counts={string.Join(",",multiplicity)} sameE={sameE} sameA={sameA} both={both} passing 2/6/30: {parity}/{mod6}/{mod30}");
        Console.WriteLine($"imaginary min,median,max={imaginary.Min():F8},{Median(imaginary):F8},{imaginary.Max():F8} corrected error={Median(corrected):F8} max error={corrected.Max():F8}");
        Console.WriteLine($"circle={disk} uniqueRanks={uniqueRanks} median radius={Median(radii):F8} max={radii.Max():F8}");
        if (Environment.GetCommandLineArgs().Contains("--analytic-only")) return;
        long before=0;
        int checkedRanks=0;
        for (long low=0; low<Rows.Max(t=>t.Q); low+=Billion)
        {
            var tile=Sieve(low,low+Billion,before);
            foreach (var (b,p,q,n,m) in Rows)
            {
                if (low<q && q<=tile.High) { Check(tile.At(m)==q); checkedRanks++; }
                if (p<=low || p>tile.High) continue;
                Check(tile.At(n)==p && tile.InRankBlock(n,p));
                checkedRanks++;
                var (left,right)=tile.RankBlock(n);
                Z delta=(Z)q*n-(Z)p*m;
                Check((Z)q*n-(Z)right*m<=delta && delta<=(Z)q*n-(Z)left*m);
            }
            before=tile.Last;
        }
        Check(checkedRanks==2*Rows.Length);
        Console.WriteLine($"Verified ranks={checkedRanks}");
    }

    public static void BenchmarkJumps()
    {
        var small = Sieve(Billion, 11*Billion/10, 50_847_534);
        var large = Sieve(9*Billion, 93*Billion/10, 411_523_195);
        var hit = new Candidate(110171, 1030843991, 9267043021, 52335066, 423167286);
        foreach (var tile in new[] {small, large})
        {
            const int stride = 53;
            List<Candidate>? reference = null;
            foreach (bool jump in new[] {false,true,true,false})
            {
                var hits = new List<Candidate>();
                var lane = new SweepLane(hit.B, 1);
                int calls = 0;
                var timer = Stopwatch.StartNew();
                while (lane.Base <= large.Last/2)
                {
                    lane = jump ? MirrorSweep.ScanWithJumps(large, tile, lane, stride, hits)
                                : MirrorSweep.ScanTile(large, tile, lane, stride, hits);
                    calls++;
                }
                timer.Stop();
                reference ??= hits;
                Check(reference.SequenceEqual(hits) && (tile != small || hits.Contains(hit)));
                Console.WriteLine($"p<={tile.High} q<={large.High} jumps={jump} calls={calls} ms={timer.Elapsed.TotalMilliseconds:F2} hits={hits.Count}");
            }
        }
    }

    public static void Benchmark()
    {
        foreach (var (pLow,pRank,qLow,qRank,width,step) in new[]{
            (0L,0L,Billion,50847534L,Billion/10,61),
            (0L,0L,5*Billion,234954223L,Billion/10,61),
            (2*Billion,98222287L,7*Billion,323804352L,Billion/10,61),
            (Billion,50847534L,Billion,50847534L,Billion,601)})
        {
            var small=Sieve(pLow,pLow+Billion,pRank);
            var large=pLow==qLow ? small : Sieve(qLow,qLow+width,qRank);
            int first=(int)Numbers.Root(large.High,2)+1;
            int last=(int)Numbers.Root(9*large.High,2);
            var target=Rows.Where(r=>r.P>pLow && r.P<=small.High && r.Q>qLow &&
                r.Q<=large.High && r.B>=first && r.B<=last).ToHashSet();
            var bases=Enumerable.Range(first,last-first+1).Where(b=>(b-first)%step==0)
                .Select(b=>(long)b).Concat(target.Select(r=>r.B)).Distinct().Order().ToArray();
            Console.WriteLine($"p>{pLow}, q>{qLow} to {large.High}, bases={bases.Length}, hits={target.Count}");
            Check(target.Count>0);
            foreach (bool use in new[]{false,true})
                foreach(long b in bases.Take(10))
                    MirrorSweep.ScanTile(large,small,new(b,1),1,[],rankBlocks:use);
            foreach (int workers in new[]{1,5})
            {
                foreach (bool use in new[]{false,true,true,false})
                {
                    var results=Enumerable.Range(0,workers).Select(_=>new List<Candidate>()).ToArray();
                    void Scan(int i)
                    {
                        for(int j=i;j<bases.Length;j+=workers)
                        {
                            long b=bases[j];
                            SweepLane lane=new(b,1);
                            do {
                                lane=MirrorSweep.ScanTile(large,small,lane,1,results[i],rankBlocks:use);
                            } while(lane.Base==b);
                        }
                    }
                    var clock=Stopwatch.StartNew();
                    if(workers==1) Scan(0);
                    else Parallel.For(0,workers,Scan);
                    clock.Stop();
                    var actual=results.SelectMany(list=>list).ToList();
                    Check(actual.Count==target.Count && target.SetEquals(actual));
                    Console.WriteLine($"workers={workers} index={use} ms={clock.ElapsedMilliseconds}");
                }
            }
        }
    }
}
