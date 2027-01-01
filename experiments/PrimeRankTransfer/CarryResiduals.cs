// Sections 22-23. Correlated remainders after sieving all primes up to z.
static class CarryResiduals
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Carry remainder check failed");
    }

    internal record Row(int V,int Phi,int D,HashSet<int> Factors)
    {
        public int Constant=>V-D;
        public int SmallCarry=>V-Phi;
        public int Count(int[] pi)=>Constant-Factors.Count(r=>pi[r]>pi[r-1]);
    }

    static int Cut(int x)=>Math.Max(2,(int)Root(x,3));

    // No primality test above b. Pairs with one factor r>b supply binary variables.
    internal static Row Build(int b,int t,int j,int z,int[] pi)
    {
        int y=t*b,x=y+j;
        Check(1<=t && t<b && 1<=j && j<b && (long)(z+1)*(z+1)*(z+1)>x && z<=b);
        var removed=new bool[j+1];
        var small=new bool[j+1];
        var factors=new HashSet<int>();
        int bothSmall=0;
        for (int l=2; l<=b; l++)
        {
            if (pi[l]==pi[l-1]) continue;
            if (l<=z)
            {
                for (int k=l-y%l; k<=j; k+=l) removed[k]=true;
                for (int k=l; k<=j; k+=l) small[k]=true;
            }
            else
            {
                for (int r=Math.Max(l,y/l+1); r<=x/l; r++)
                {
                    if (r<=b) bothSmall+=pi[r]-pi[r-1];
                    else Check(factors.Add(r));
                }
            }
        }
        return new(j-removed.Count(v=>v),j-small.Count(v=>v),bothSmall,factors);
    }

    // Compare the unsieved carry remainder directly to the Mobius sum.
    static void Small(int[] pi)
    {
        int tested=0;
        for (int b=3; b<=40; b++)
        {
            int z=Cut(b*b-1);
            var ds=new List<(int d,int mu,bool tail)>{(1,1,false)};
            for (int p=2;p<=b;p++)
            {
                if (pi[p]==pi[p-1]) continue;
                for (int k=ds.Count-1;k>=0;k--)
                {
                    var (d,m,h)=ds[k];
                    if (p*d<b*b) ds.Add((p*d,-m,h || p>z));
                }
            }
            for (int t=1;t<b;t++)
            for (int j=1;j<b;j++)
            {
                var row=Build(b,t,j,z,pi);
                int tail=0;
                foreach (var (d,m,h) in ds)
                    if (h && t*b%d+j%d>=d) tail+=m;
                Check(row.Count(pi)==pi[t*b+j]-pi[t*b]);
                Check(tail==row.Count(pi)-1-row.SmallCarry);
                tested++;
            }
        }
        Console.WriteLine($"Direct Mobius checks: {tested}");
    }

    // The rank oracle is separate from the cofactor calculation.
    static int[] Oracle(int[] args)
    {
        int last=args.Max();
        var composite=new bool[last+1];
        for (int i=2;i*i<=last;i++)
            if (!composite[i])
                for (int n=i*i;n<=last;n+=i) composite[n]=true;
        var ranks=new Dictionary<int,int>();
        int rank=0;
        var wanted=args.ToHashSet();
        for (int n=2;n<=last;n++)
        {
            if (!composite[n]) rank++;
            if (wanted.Contains(n)) ranks[n]=rank;
        }
        return args.Select(x=>ranks[x]).ToArray();
    }

    record struct Band(int Low,int High)
    {
        public bool Contains(int v)=>Low<=v && v<=High;
        public override string ToString()=>$"[{Low},{High}]";
    }

    static int Dot(int[] signs,int[] v)=>signs.Zip(v,(s,x)=>s*x).Sum();

    // Among eligible sites in block h choose exactly pi((h+1)b)-pi(hb).
    // Only the endpoint ranks of those blocks are used, not the individual bits.
    static Band Envelope(Row[] rows,int[] signs,int b,int z,int X,int[] pi,bool trace=false)
    {
        var weights=new Dictionary<int,int>();
        for (int i=0;i<rows.Length;i++)
            foreach (int r in rows[i].Factors)
                weights[r]=weights.GetValueOrDefault(r)+signs[i];
        int low=Dot(signs,rows.Select(x=>x.Constant).ToArray()),high=low;
        for (int h=1;h<=X/(z+1)/b;h++)
        {
            int count=pi[(h+1)*b]-pi[h*b];
            var w=new List<int>();
            for (int r=h*b+1;r<=(h+1)*b;r++)
            {
                bool allowed=true;
                for (int k=2;k<=Math.Min(31,z);k++)
                    if (r%k==0) {allowed=false;break;}
                if (!allowed) continue;
                w.Add(weights.GetValueOrDefault(r));
                if (trace && rows.Count(x=>x.Factors.Contains(r))>=2)
                    Console.WriteLine($"  common r={r} weight={w[^1]}");
            }
            Check(w.Count>=count);
            w.Sort();
            low-=w.TakeLast(count).Sum();
            high-=w.Take(count).Sum();
        }
        return new(low,high);
    }

    static void Example(int[] pi,int b,int a,int c,int A,int C)
    {
        int[] t=[a,c,A,C],j=[c,a,C,A];
        Check(a<A && c>C && Z.GreatestCommonDivisor((Z)b*b-1,Z.GreatestCommonDivisor(A-a,c-C))==1);
        int[] y=t.Select(k=>k*b).ToArray();
        int[] x=y.Zip(j,(v,k)=>v+k).ToArray();
        int X=x.Max(),z=Cut(X);
        var rows=Enumerable.Range(0,4).Select(i=>Build(b,t[i],j[i],z,pi)).ToArray();
        var values=rows.Select(w=>w.Count(pi)).ToArray();
        var ranks=Oracle([..y,..x,..x.Select(v=>v-1)]);
        int[] target=new int[4];
        for (int i=0;i<4;i++)
        {
            int n=(ranks[i]+b/2)/b,m=(ranks[i^1]+b/2)/b;
            if (i%2==0) Check(t[i]*j[i]==n*b+m);
            target[i]=n*b+m-ranks[i];
            Check(ranks[i+4]-ranks[i+8]==1 && ranks[i+4]-ranks[i]==values[i]);
        }
        Check(values[0]+ranks[0]<values[2]+ranks[2]);
        var reduced=Enumerable.Range(0,4).Select(i=>Build(b,t[i],j[i],Math.Max(z,c),pi)).ToArray();
        for (int i=0;i<4;i++)
        {
            Check(reduced[i].Count(pi)==values[i]);
            if (i%2==1 || t[i]<j[i]) Check(reduced[i].Factors.Count==0);
            else Check(reduced[i].Factors.Count<=pi[t[i]]-pi[c]);
        }
        foreach (int r in reduced[0].Factors.Intersect(reduced[2].Factors))
            Check(r*Z.GreatestCommonDivisor(a,A)<(Z)A*c);
        Console.WriteLine($"b={b} z'={Math.Max(c,z)} candidate counts {string.Join(',',reduced.Select(r=>r.Factors.Count))}");
        var singles=Enumerable.Range(0,4).Select(i=>Envelope(rows,
            Enumerable.Range(0,4).Select(k=>k==i?1:0).ToArray(),b,z,X,pi)).ToArray();
        Console.WriteLine($"b={b} a={a},{A} z={z} intervals={string.Join(' ',singles)} actual={string.Join(',',values)}");
        foreach (int side in new[]{1,-1})
        {
            int[] signs=[-1,-side,1,side];
            var band=Envelope(rows,signs,b,z,X,pi,true);
            int min=0,max=0;
            for (int i=0;i<4;i++)
            {
                var r=singles[i];
                min+=signs[i]>0 ? r.Low : -r.High;
                max+=signs[i]>0 ? r.High : -r.Low;
            }
            int carry=Dot(signs,rows.Select(e=>e.SmallCarry).ToArray());
            int actual=Dot(signs,values),wanted=Dot(signs,target);
            Check(min<=band.Low && band.High<=max && band.Contains(actual));
            Check(!band.Contains(wanted));
            if (b==13976 && side==1)
                Check(wanted==91 && band==new Band(132,251) && wanted<=values[2]+values[3]-2);
            if (b==7904 && a==355 && side==1)
                Check(min==29 && max==90 && band==new Band(30,89) && pi[10193]>pi[10192]);
            Console.WriteLine($"  side={side} independent=[{min},{max}] joint={band} actual={actual} wanted={wanted} small={carry} rest={new Band(band.Low-carry,band.High-carry)}");
        }
    }

    public static void Run(int[] pi)
    {
        Small(pi);
        Example(pi,7149,35,614,398,521);
        Example(pi,5705,1276,389,5543,352);
        Example(pi,7904,355,579,1523,519);
        Example(pi,7904,165,623,355,579);
        Example(pi,13976,33,1273,3349,843);
    }
}
