// Sections 29-30. Arcs are given in turns with common denominator b*b-1.
// No evaluation of transcendental functions or endpoint ranks in the test.
static partial class BlockRelations
{
    readonly record struct Arc(long Low,long High);

    static long ModN(long value,long n)=>((value%n)+n)%n;

    // k = r + s*b. Reducing the two coefficients separately avoids a
    // wrap for k=b: k*(b*x-y) = x-b*y modulo b^2-1.
    static Arc Image(int b,Point row,int r,int s,long n,int cutoff)
    {
        long w=(long)r*b+s,z=-r-(long)s*b;
        int up=cutoff==2?(row.C+1)/2:Available(b,row.A,row.C,cutoff);
        int uq=cutoff==2?(row.A+1)/2:Available(b,row.C,row.A,cutoff);
        long origin= -w*row.WantP-z*row.WantQ;
        long lo=origin+Math.Min(w,w*up)+Math.Min(z,z*uq);
        long hi=origin+Math.Max(w,w*up)+Math.Max(z,z*uq);
        long start=ModN(lo,n);
        return new(start,start+(hi-lo));
    }

    // Two points must be distinct. For three require every cyclic gap
    // strictly below half a turn, even at the outward interval endpoints.
    static bool Separates(Arc[] arcs,long n,bool single=true)
    {
        if (single && arcs.Length>3) return false;
        var ordered=arcs.OrderBy(a=>a.Low).ToArray();
        for (int i=0;i<ordered.Length;i++)
        {
            var a=ordered[i];
            var b=ordered[(i+1)%ordered.Length];
            long shift=i+1==ordered.Length?n:0;
            if (a.High>=b.Low+shift) return false;
            if (single && ordered.Length==3 && 2*(b.High+shift-a.Low)>=n) return false;
        }
        return true;
    }

    static void CheckExact(int b,List<Point> rows,long n,int r,int s,Arc[] arcs)
    {
        var seen=new HashSet<long>();
        for (int i=0;i<rows.Count;i++)
        {
            var a=rows[i];
            long x=a.ActualP-a.WantP,y=a.ActualQ-a.WantQ;
            long residue=ModN(b*x-y,n);
            Check((residue==0)==(x==0 && y==0));
            long phase=ModN((r+(long)s*b)*residue,n);
            Check(ModN(phase-arcs[i].Low,n)<=arcs[i].High-arcs[i].Low);
            seen.Add(phase);
        }
        if (Separates(arcs,n,false)) Check(seen.Count==rows.Count);
    }

    // Independent integer criterion for equality of two residues.
    static bool Alias(int b,int dxLo,int dxHi,int dyLo,int dyHi)
    {
        for (int j=-1;j<=1;j++)
        for (int k=-1;k<=1;k++)
            if (dxLo<=b*j+k && b*j+k<=dxHi && dyLo<=j+b*k && j+b*k<=dyHi)
                return true;
        return false;
    }

    public static void Fourier(int[] oracle)
    {
        const int cap=Last;
        for (int b=3;b<=40;b++)
        for (int dx=3-2*b;dx<=2*b-3;dx++)
        for (int dy=3-2*b;dy<=2*b-3;dy++)
            Check(Alias(b,dx,dx,dy,dy)==((b*dx-dy)%(b*b-1)==0));
        Sieve(oracle);
        int[] f=new int[cap],start=new int[cap];
        var counts=new Dictionary<string,int>();
        int total=0,pairs=0,triples=0,hits=0,first=0,second=0,old=0;
        int[] types=new int[3];
        for (int b=2;b<=cap;b++)
        {
            var rows=Candidates(b,f,start).ToList();
            if (b<=511) SmallCheck(b,oracle,rows);
            long n=(long)b*b-1;
            total+=rows.Count;
            hits+=rows.Count(a=>a.ActualP==a.WantP && a.ActualQ==a.WantQ);
            if (rows.Count==0) continue;
            CheckExact(b,rows,n,1,0,rows.Select(x=>Image(b,x,1,0,n,2)).ToArray());
            if (rows.Count<2) continue;
            bool FirstOrSecond(int r,int s)
            {
                var test=rows.Select(x=>Image(b,x,r,s,n,2)).ToArray();
                CheckExact(b,rows,n,r,s,test);
                return Separates(test,n,false);
            }
            if (FirstOrSecond(1,0)) first++;
            else if (FirstOrSecond(0,1)) second++;
            else throw new InvalidOperationException($"Gram pending {b}");
            if (rows.Count==2) pairs++;
            if (rows.Count==3) triples++;
            Check(rows.Count<=3);
            for (int i=0;i<rows.Count;i++)
            for (int j=i+1;j<rows.Count;j++)
            {
                types[(rows[i].A>rows[i].C?1:0)+(rows[j].A>rows[j].C?1:0)]++;
                var x=rows[i]; var y=rows[j];
                var u=((x.C+1)/2,(x.A+1)/2); var v=((y.C+1)/2,(y.A+1)/2);
                int dx=x.WantP-y.WantP,dy=x.WantQ-y.WantQ;
                Check(!Alias(b,dx+1-u.Item1,dx+v.Item1-1,dy+1-u.Item2,dy+v.Item2-1));
                if (Project(x,y,u,v,1) && Project(x,y,u,v,-1))
                {
                    old++;
                    Console.WriteLine($"both projections survive b={b} a={x.A},{y.A}");
                }
            }
            bool success=false;
            foreach (int z in new[]{2,3})
            {
                foreach (var (r,s) in new[]{(1,0),(0,1),(2,0)})
                {
                    var arcs=rows.Select(x=>Image(b,x,r,s,n,z)).ToArray();
                    CheckExact(b,rows,n,r,s,arcs);
                    if (!Separates(arcs,n)) continue;
                    string key=$"z={z} r={r} s={s}";
                    counts[key]=counts.GetValueOrDefault(key)+1;
                    if (rows.Count==3 || z!=2 || (r,s)!=(1,0))
                        Console.WriteLine($"b={b} {key} {string.Join(' ',arcs)}");
                    success=true;
                    break;
                }
                if (success) break;
            }
            Check(success);
        }
        Console.WriteLine($"cap={cap} total={total} pairs={pairs} triples={triples} types={string.Join(',',types)} hits={hits} gram={first},{second} projections={old}");
        foreach (var pair in counts) Console.WriteLine(pair);
        Check(total==2677 && pairs==124 && triples==2 && hits==1 && old==3);
        Check(types.SequenceEqual(new[]{67,51,12}) && first==116 && second==10);
        Check(counts["z=2 r=1 s=0"]==114 && counts["z=2 r=0 s=1"]==10 &&
            counts["z=2 r=2 s=0"]==1 && counts["z=3 r=0 s=1"]==1);
    }
}
