// Sections 24-25. Use counts from whole blocks at successive sieve stages.
// All bounds in this experiment are integer bounds.
static partial class ProductCells
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Product cell certificate failed");
    }

    record struct Four(int P,int Q,int S,int T)
    {
        public int this[int i]=>i switch {0=>P,1=>Q,2=>S,3=>T,_=>throw new ArgumentOutOfRangeException()};
        public static Four Of(Func<int,int> f)=>new(f(0),f(1),f(2),f(3));
        public static Four operator +(Four a,Four b)=>new(a.P+b.P,a.Q+b.Q,a.S+b.S,a.T+b.T);
        public static Four operator -(Four a,Four b)=>new(a.P-b.P,a.Q-b.Q,a.S-b.S,a.T-b.T);
        public int Plus=>S+T-P-Q;
        public int Minus=>S-T-P+Q;
        public override string ToString()=>$"({P},{Q},{S},{T})";
    }

    record Data(int[] Rank,SortedDictionary<int,int> FourBlocks,SortedDictionary<int,int> AllBlocks);

    static Data Sieve(int b,int[] t,int[] j,int z,int[] pi)
    {
        int last=t.Max()+1,limit=b*last;
        Check((long)(z+1)*(z+1)*(z+1)>limit && limit<=50_000_000);
        var composite=new bool[limit+1];
        var special=t.Concat(t.Select(i=>i+1)).ToHashSet();
        var shortCuts=new SortedDictionary<int,int>{{b,pi[b]}};
        var allCuts=new SortedDictionary<int,int>{{b,pi[b]}};
        // Counting only newly struck products l*m, m>=l. The prime l itself
        // is not struck, so the offset is pi(l-1).
        for (int l=2;l<=b;l++)
        {
            if (composite[l]) continue;
            int n=l*l;
            if (l<=z)
            {
                for (;n<=limit;n+=l) composite[n]=true;
                continue;
            }
            int total=pi[l-1];
            for (int k=l;k<=last;k++)
            {
                for (;n<=b*k;n+=l)
                    if (!composite[n]) {composite[n]=true;total++;}
                int h=b*k/l;
                Check(total==pi[h]);
                allCuts[h]=total;
                if (special.Contains(k)) shortCuts[h]=total;
            }
            for (;n<=limit;n+=l) composite[n]=true;
        }
        // Keep the original boundaries of cofactor blocks from section 22.
        int lastCut=allCuts.Last().Key;
        for (int n=2*b;n<=lastCut;n+=b) shortCuts[n]=allCuts[n]=pi[n];
        Check(shortCuts.Last().Key==lastCut);
        int[] ranks=new int[8];
        int rank=0;
        var knots=new HashSet<int>();
        for (int i=0;i<4;i++)
        {
            int y=b*t[i];
            knots.Add(y); knots.Add(y+j[i]);
            Check(!composite[y+j[i]]);
        }
        for (int n=2;n<=limit;n++)
        {
            if (!composite[n]) rank++;
            if (!knots.Contains(n)) continue;
            for (int i=0;i<4;i++)
            {
                if (n==t[i]*b) ranks[i]=rank;
                if (n==t[i]*b+j[i]) ranks[i+4]=rank;
            }
        }
        return new Data(ranks,shortCuts,allCuts);
    }

    // Only the cardinality per cell is used. Values at specific h from the
    // trial-division oracle are accessed separately for validation.
    static HashSet<Four> Attainable(CarryResiduals.Row[] rows,SortedDictionary<int,int> cuts,
        int z,bool reduced)
    {
        var baseline=Four.Of(i=>rows[i].Constant);
        var sums=new HashSet<Four>{new Four()};
        int left=cuts.First().Key,prev=cuts.First().Value;
        int last=cuts.Last().Key;
        Check(rows.All(r=>r.Factors.All(h=>h>left && h<=last)));
        foreach (var (right,rank) in cuts.Skip(1))
        {
            int quota=rank-prev;
            var groups=new List<(Four w,int count)>();
            for (int h=left+1;h<=right;h++)
            {
                bool allowed=true;
                for (int k=2;k<=Math.Min(31,z);k++) if (h%k==0) {allowed=false;break;}
                if (!allowed) continue;
                var w=Four.Of(i=>rows[i].Factors.Contains(h)?1:0);
                if (groups.Count==0 || !groups[^1].w.Equals(w))
                {
                    if (groups.Count>0)
                        for (int i=0;i<4;i++) Check(groups[^1].w[i]>=w[i]);
                    groups.Add((w,1));
                }
                else groups[^1]=(w,groups[^1].count+1);
            }
            int capacity=groups.Sum(g=>g.count);
            Check(0<=quota && quota<=capacity && groups.Count<=5);
            if (quota>0)
            {
                var cell=new HashSet<Four>();
                void Choose(int g,int need,int spaces,Four sum)
                {
                    if (need==0) {cell.Add(sum);return;}
                    var (w,count)=groups[g];
                    for (int take=Math.Max(0,need-spaces+count);take<=Math.Min(need,count);take++)
                        Choose(g+1,need-take,spaces-count,sum+Four.Of(i=>w[i]*take));
                }
                Choose(0,quota,capacity,default);
                if (cell.Count==1) baseline-=cell.First();
                else
                {
                    if (reduced) Check(cell.Count==2 && cell.Contains(default) &&
                        cell.All(w=>w.Q==0 && w.T==0 && w.P<=1 && w.S<=1));
                    var next=new HashSet<Four>();
                    foreach (var x in sums)
                        foreach (var y in cell) next.Add(x+y);
                    sums=next;
                }
            }
            left=right;prev=rank;
        }
        return sums.Select(s=>baseline-s).ToHashSet();
    }

    static (Four lo,Four hi,int box) Describe(HashSet<Four> feasible)
    {
        var lo=Four.Of(i=>feasible.Min(s=>s[i]));
        var hi=Four.Of(i=>feasible.Max(s=>s[i]));
        int box=1;
        for (int i=0;i<4;i++) box*=hi[i]-lo[i]+1;
        return (lo,hi,box);
    }

    // Independent enumeration for 7149. Test all bit patterns in the cells
    // affecting either Q coordinate, without using the groups in Attainable.
    static void Control(int[] pi,CarryResiduals.Row[] rows,SortedDictionary<int,int> cuts,HashSet<Four> feasible)
    {
        int left=cuts.First().Key;
        var counts=new HashSet<(int x,int y)>{(rows[1].Constant,rows[3].Constant)};
        foreach (int right in cuts.Keys.Skip(1))
        {
            int quota=pi[right]-pi[left];
            var allowed=Enumerable.Range(left+1,right-left)
                .Where(h=>Enumerable.Range(2,30).All(d=>h%d!=0)).ToArray();
            if (left==13846)
                Check(right==13869 && quota==1 && allowed.SequenceEqual(new[]{13847,13859,13861}));
            left=right;
            if (!allowed.Any(h=>rows[1].Factors.Contains(h) || rows[3].Factors.Contains(h))) continue;
            var choices=new HashSet<(int x,int y)>();
            Check(allowed.Length<20);
            for (int bits=0;bits<(1<<allowed.Length);bits++)
            {
                if (System.Numerics.BitOperations.PopCount((uint)bits)!=quota) continue;
                int x=0,y=0;
                for (int k=0;k<allowed.Length;k++)
                    if ((bits&(1<<k))!=0)
                    {
                        if (rows[1].Factors.Contains(allowed[k])) x++;
                        if (rows[3].Factors.Contains(allowed[k])) y++;
                    }
                choices.Add((x,y));
            }
            counts=(from m in counts from n in choices select (m.x-n.x,m.y-n.y)).ToHashSet();
        }
        Check(counts.SetEquals(feasible.Select(t=>(t.Q,t.T))) && counts.Count==19);
        Check(!counts.Contains((3,33)) && !counts.Contains((5,27)));
        var q=new Four(40,3,31,33);
        Check(!feasible.Contains(q) && feasible.Any(x=>x.Plus==q.Plus) && feasible.Any(x=>x.Minus==q.Minus));
        Check(feasible.Count==228 && Describe(feasible).box==252);
        Console.WriteLine($"Control {q} fails jointly, passes separate projections {q.Plus},{q.Minus}");
    }

    static void Example(int[] pi,int b,int a,int c,int A,int C)
    {
        int[] t=[a,c,A,C],j=[c,a,C,A];
        Check(a<A && C<c && Z.GreatestCommonDivisor((Z)b*b-1,Z.GreatestCommonDivisor(A-a,c-C))==1);
        int cutoff=(int)Root(b*(t.Max()+1),3);
        HashSet<Four>? intersection=null;
        foreach (bool reduced in new[]{false,true})
        {
            int z=reduced ? Math.Max(c,cutoff) : cutoff;
            var data=Sieve(b,t,j,z,pi);
            var rows=Enumerable.Range(0,4).Select(i=>CarryResiduals.Build(b,t[i],j[i],z,pi)).ToArray();
            var exact=Four.Of(i=>data.Rank[i+4]-data.Rank[i]);
            Check(exact==Four.Of(i=>rows[i].Count(pi)));
            var target=Four.Of(i=>(data.Rank[i]+b/2)/b*b+(data.Rank[i^1]+b/2)/b-data.Rank[i]);
            Check(target.P+data.Rank[0]==a*c && target.S+data.Rank[2]==A*C);
            var sets=Attainable(rows,data.FourBlocks,z,reduced);
            var full=Attainable(rows,data.AllBlocks,z,reduced);
            Check(full.Contains(exact) && full.IsSubsetOf(sets) && !sets.Contains(target));
            if (intersection==null) intersection=new HashSet<Four>(full);
            else intersection.IntersectWith(full);
            if (reduced) Check(intersection.SetEquals(new[]{exact}));
            var (low,high,box)=Describe(sets);
            var (lower,upper,allBox)=Describe(full);
            Console.WriteLine($"b={b} a={a} z={z} exact={exact} target={target} four={low}..{high} {sets.Count}/{box} all={lower}..{upper} {full.Count}/{allBox}");
            if (reduced)
            {
                Check(low.Q==high.Q && low.T==high.T);
                int min=sets.Min(x=>x.P-x.S),max=sets.Max(x=>x.P-x.S);
                for (int r=low.P;r<=high.P;r++)
                for (int s=low.S;s<=high.S;s++)
                    Check(sets.Contains(new Four(r,low.Q,s,low.T))==(min<=r-s && r-s<=max));
            }
            if (b==7149 && !reduced) Control(pi,rows,data.FourBlocks,sets);
        }
    }

    public static void Run(int[] pi)
    {
        // Include the true 73,37 together with a second mirrored prime pair.
        // This is a control for the counts only, not a second root.
        int[] t=[7,3,1,7],j=[3,7,7,1];
        int z=4;
        var data=Sieve(10,t,j,z,pi);
        var control=Enumerable.Range(0,4).Select(i=>CarryResiduals.Build(10,t[i],j[i],z,pi)).ToArray();
        var expected=Four.Of(i=>pi[10*t[i]+j[i]]-pi[10*t[i]]);
        Check(expected.P==2 && expected.Q==2 && expected==Four.Of(i=>control[i].Count(pi)));
        Check(Attainable(control,data.FourBlocks,z,false).Contains(expected));
        Example(pi,7149,35,614,398,521);
        Example(pi,5705,1276,389,5543,352);
        Example(pi,7904,355,579,1523,519);
        Example(pi,7904,165,623,355,579);
        Example(pi,13976,33,1273,3349,843);
    }
}
