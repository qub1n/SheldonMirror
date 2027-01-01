static class Congruence
{
    static long Reverse(long x,long b)
    {
        long r=0;
        for(;x>0;x/=b) r=r*b+x%b;
        return r;
    }

    static long Product(long x,long b)
    {
        long w=1;
        for(;x>0;x/=b) w*=x%b;
        return w;
    }

    static void Require(bool ok)
    {
        if(!ok) throw new InvalidDataException("Congruence check failed");
    }

    static void Verify(long p,long n)
    {
        Require(p>=2 && n==MirrorAudit.Rank(p));
        for(long j=2;j<=p/j;j++) Require(p%j!=0);
    }

    public static void Check()
    {
        foreach(var (b,p,q,n,m) in new (long,long,long,long,long)[]{
            (11,157327,76207,14470,7500),(10,73,37,21,12),
            (850,5953,2557,781,375),(1690,11833,5077,1420,678)})
        {
            Verify(p,n);
            Verify(q,m);
            Require(Reverse(p,b)==q);
            long w=Product(p,b);
            if(b==11) Require(w==1600 && n-w==117*b*(b-1) && Reverse(n,b)==7490);
            else Require(b%210==10 && p==7*b+3 && w==21);
            Console.WriteLine($"b={b} p={p} q={q} n={n} w={w} rev(n)={Reverse(n,b)} m={m} n%30={n%30}");
        }
        var seen=new HashSet<(long,long,long)>();
        int fresh=0,hits=0,orientations=0,zero=0;
        foreach(bool delta in new[]{false,true})
        {
            string file=delta?"mirrors-delta.csv":"mirrors-snapshot.csv";
            string path=Path.Combine(AppContext.BaseDirectory,"../../..",file);
            foreach(string row in File.ReadLines(path).Skip(1))
            {
                var f=Array.ConvertAll(row.Split(','),long.Parse);
                long b=f[0],p=f[1],q=f[2],n=f[3],m=f[4];
                Require(b>1 && p<q && seen.Add((b,p,q)) && f.Skip(1).Distinct().Count()==4);
                Require(Reverse(p,b)==q && Reverse(q,b)==p && Reverse(m,b)==n);
                if(delta){ Verify(p,n); Verify(q,m); fresh++; }
                long w=Product(p,b);
                if(w==0) zero++;
                foreach(var (x,y) in new[]{(n,m),(m,n)})
                {
                    if(Reverse(x,b)!=y) continue;
                    orientations++;
                    if((x-w)%b!=0 || (x-w)%(b-1)!=0) continue;
                    hits++;
                    Console.WriteLine($"hit {row} n={x}");
                    Require(b==10 && q==73 && x==21);
                }
            }
        }
        Console.WriteLine($"rows={seen.Count} new={fresh} zero={zero} orientations={orientations} hits={hits}");
        Require(hits==1 && fresh==17 && seen.Count==592);
    }
}
