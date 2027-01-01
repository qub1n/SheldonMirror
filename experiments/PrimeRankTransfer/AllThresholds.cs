// Sections 26-28. Small instances only. Reuse the block sweep from section 25.
static partial class ProductCells
{
    record struct CutEvent(int Prime,int Row,int A,int B,int Count);

    // Independent check of the upper endpoint for q2 in section 26.
    // Minimize each remaining prefix by filling its cells from the right.
    static void Check7904(int[] pi,Data data,List<CutEvent> events,SortedDictionary<int,int> fresh)
    {
        var cuts=new SortedSet<int>(data.FourBlocks.Keys);
        foreach (var e in events.Where(e=>e.Prime<=307)) cuts.Add(e.B);
        Check(cuts.Contains(9139) && !fresh.ContainsKey(9139));
        Check(fresh.Keys.Last(h=>h<=9139)==9136 && fresh.Keys.First(h=>h>9139)==9153);
        bool Allowed(int h)=>Enumerable.Range(2,30).All(d=>h%d!=0);
        Check(Enumerable.Range(9137,17).Where(Allowed).SequenceEqual(new[]{9137,9143,9151}));
        Check(pi[9139]-pi[9136]==1 && pi[9153]-pi[9136]==2);
        var losses=new List<(int prime,int count)>();
        foreach (var e in events.Where(e=>e.Row==3 && e.Prime>307 && e.Count>0))
        {
            int left=cuts.GetViewBetween(e.A,e.B).Max;
            if (left==e.B) continue;
            int right=cuts.GetViewBetween(e.B+1,cuts.Max).Min;
            int capacity=Enumerable.Range(e.B+1,right-e.B).Count(Allowed);
            int minimum=pi[left]-pi[e.A]+Math.Max(0,pi[right]-pi[left]-capacity);
            if (minimum<e.Count) losses.Add((e.Prime,e.Count-minimum));
        }
        Check(losses.SequenceEqual(new[]{(353,1),(431,1)}));
    }

    static void Thresholds(int[] pi,int b,int a,int c,int A,int C)
    {
        int[] t=[a,c,A,C],j=[c,a,C,A];
        int top=t.Max(),z0=(int)Root(b*(top+1),3);
        var data=Sieve(b,t,j,z0,pi);
        var exact=Four.Of(i=>data.Rank[i+4]-data.Rank[i]);
        var f=Four.Of(i=>(data.Rank[i]+b/2)/b);
        var target=Four.Of(i=>b*f[i]+f[i^1]-data.Rank[i]);
        Check(a*c==b*f.P+f.Q && A*C==b*f.S+f.T);
        CarryResiduals.Row[] Rows(int z)=>Enumerable.Range(0,4)
            .Select(i=>CarryResiduals.Build(b,t[i],j[i],z,pi)).ToArray();
        var rows=Rows(z0);
        var events=new List<CutEvent>();
        var removed=new HashSet<int>[4];
        for (int i=0;i<4;i++) removed[i]=new();
        for (int l=z0+1;l<=top;l++)
        {
            if (pi[l]==pi[l-1]) continue;
            for (int i=0;i<4;i++)
            {
                if (l>t[i]) continue;
                int left=t[i]*b/l,right=(t[i]*b+j[i])/l;
                if (left==right) continue;
                int count=0;
                for (int h=left+1;h<=right;h++)
                {
                    Check(h>b && h<l*l && removed[i].Add(h));
                    int d=2;
                    while (d<l && h%d!=0) d++;
                    if (d==l) count++;
                }
                Check(count==pi[right]-pi[left]);
                events.Add(new(l,i,left,right,count));
            }
        }
        var end=Rows(top);
        for (int i=0;i<4;i++)
        {
            Check(removed[i].SetEquals(rows[i].Factors) && end[i].Factors.Count==0);
            Check(rows[i].Constant-events.Where(e=>e.Row==i).Sum(e=>e.Count)==exact[i]);
            Check(end[i].Constant==exact[i]);
        }
        HashSet<Four> Common(int through)
        {
            var cuts=new SortedDictionary<int,int>(data.FourBlocks);
            foreach (var e in events)
            {
                if (e.Prime>through) break;
                Check(cuts[e.A]+e.Count==pi[e.B]);
                cuts[e.B]=cuts[e.A]+e.Count;
            }
            return Attainable(rows,cuts,z0,false);
        }
        var start=Common(z0);
        Check(start.Contains(exact) && !start.Contains(target));
        int lo=z0,hi=top;
        while (lo<hi)
        {
            int z=(lo+hi)/2;
            if (Common(z).Count==1) hi=z;
            else lo=z+1;
        }
        Check(Common(lo).SetEquals(new[]{exact}));
        var before=Common(Math.Max(z0,lo-1));
        Check(lo==z0 || before.Count>1);
        // Allow a fresh assignment at each stage as a comparison.
        var intersection=new HashSet<Four>(start);
        bool strict=false,certificate=false;
        for (int z=z0+1;z<=lo && intersection.Count>1;z++)
        {
            if (pi[z]==pi[z-1]) continue;
            var cuts=new SortedDictionary<int,int>{{b,pi[b]}};
            for (int l=z+1;l<=top+1;l++)
            {
                if (pi[l]==pi[l-1]) continue;
                foreach (int k in t)
                for (int m=k;m<=k+1;m++)
                    if (m>=l) cuts[m*b/l]=pi[m*b/l];
            }
            int last=cuts.Last().Key;
            for (int h=b*2;h<=last;h+=b) cuts[h]=pi[h];
            var current=Rows(z);
            for (int i=0;i<4;i++)
                Check(current[i].Constant==rows[i].Constant-
                    events.Where(e=>e.Prime<=z && e.Row==i).Sum(e=>e.Count));
            intersection.IntersectWith(Attainable(current,cuts,z0,false));
            if (!strict && events.Any(e=>e.Prime==z))
            {
                var joint=Common(z);
                Check(joint.IsSubsetOf(intersection));
                if (joint.Count<intersection.Count)
                {
                    strict=true;
                    Console.WriteLine($"b={b} z={z} common={joint.Count} separate={intersection.Count} example={intersection.Except(joint).First()}");
                    if (b==7904 && a==355 && z==307)
                    {
                        Check7904(pi,data,events,cuts);
                        var witness=new Four(44,33,32,102);
                        Check(joint.Count==384 && intersection.Count==432 &&
                            intersection.Contains(witness) && !joint.Contains(witness));
                        Check(Describe(joint)==(new Four(43,31,25,94),new Four(44,33,32,101),384));
                        Check(Describe(intersection)==(new Four(43,31,25,94),new Four(44,33,32,102),432));
                        certificate=true;
                        Console.WriteLine($"joint={Describe(joint)} intersection={Describe(intersection)}");
                        foreach(var e in events.Where(e=>e.Prime==z)) Console.WriteLine(e);
                    }
                }
            }
        }
        Check(intersection.SetEquals(new[]{exact}));
        if (b==7904 && a==355) Check(certificate);
        Console.WriteLine($"b={b} a={a} z0={z0} start={start.Count} first={lo} before={before.Count} common={exact} separate={intersection.Count}");
        if (b==5705) Spectrum(b,a,c,A,C,data,f,start,exact);
    }

    static void Spectrum(int b,int a,int c,int A,int C,Data data,Four f,HashSet<Four> set,Four exact)
    {
        Z u=A-a,v=c-C,r=f.S-f.P,s=f.Q-f.T;
        Z dp=b*u-v,dq=b*v-u;
        Z scale=10*dp*dq*u*v;
        Check(set.Count==77);
        var values=new List<Z>();
        foreach (var h in set)
        {
            Z alpha=(data.Rank[2]-data.Rank[0]+h.S-h.P)*(scale/dp);
            Z beta=(data.Rank[1]-data.Rank[3]+h.Q-h.T)*(scale/dq);
            Z w=b*alpha-(c+C)*scale/2,z=alpha-(a+A)*scale/2;
            Z l=beta-r*(scale/u),m=b*(beta-s*(scale/v));
            Z X=(data.Rank[2]+h.S-A*C)-(data.Rank[0]+h.P-a*c);
            Z Y=(data.Rank[3]+h.T-b*f.T-f.S)-(data.Rank[1]+h.Q-b*f.Q-f.P);
            Check(w*u-z*v==X*scale && l*u-m*v==Y*scale);
            Z delta=(w-2*m/5)*(w-2*m/5)+8*z*l/5;
            values.Add(delta);
            Check(-48*scale*scale<delta && delta< -47*scale*scale && (w-m)*(w-m)+4*z*l>0);
            if (h==exact)
            {
                Check(X==2811 && Y==2685);
                Console.WriteLine($"secant delta errors=({X},{Y}) w,z,l,m=({w},{z},{l},{m})/{scale}");
            }
        }
        Console.WriteLine($"D(2/5) range times 1000, truncated: {1000*values.Min()/(scale*scale)}..{1000*values.Max()/(scale*scale)}");
    }

    static void Areas(int[] pi)
    {
        int roots=0,passed=0;
        for (int b=3;b<=512;b++)
        for (int a=2;a<b;a++)
        {
            int d=(pi[a*b]+b/2)/b;
            for (int c=Math.Max(2,b*d/a);c<b;c++)
            {
                int e=(pi[c*b]+b/2)/b;
                if (a*c>b*d+e) break;
                if (a*c!=b*d+e || d==0 || e==0 || a==c || d==e) continue;
                int p=b*a+c,q=b*c+a,L=pi[p],M=pi[q];
                if (L==pi[p-1] || M==pi[q-1]) continue;
                roots++;
                Z n=b*d+e,m=b*e+d,N=b*b-1;
                Z area=q*(Z)L-p*(Z)M;
                Z delta=4*Z.Pow(q*(Z)M+p*(Z)L,2)-4*(p*(Z)p+q*(Z)q)*(L*(Z)L+M*(Z)M);
                Check(delta== -4*area*area && q*n-p*m==N*(c*d-a*e));
                bool match=L==n && M==m;
                Check((delta%(4*N*N)==0)==match && ((b*L-M)%N==0)==match);
                if (match) passed++;
                if (match || b==215 && a==14)
                    Console.WriteLine($"b={b} {p},{q} actual={L},{M} target={n},{m} area={area} D={delta}");
            }
        }
        Check(roots==66 && passed==1);
        Console.WriteLine($"area roots={roots} matches={passed}");
    }

    public static void RunThresholds(int[] pi)
    {
        Areas(pi);
        Thresholds(pi,7149,35,614,398,521);
        Thresholds(pi,5705,1276,389,5543,352);
        Thresholds(pi,7904,355,579,1523,519);
        Thresholds(pi,7904,165,623,355,579);
        Thresholds(pi,13976,33,1273,3349,843);
    }
}
