static class Circle
{
    static long Reverse(long b,long x)
    {
        long r=0;
        for(;x>0;x/=b) r=r*b+x%b;
        return r;
    }

    static long Product(long b,long x)
    {
        long w=1;
        for(;x>0;x/=b) w*=x%b;
        return w;
    }

    static void Require(bool ok)
    {
        if(!ok) throw new InvalidDataException("circle audit failed");
    }

    public static void Check()
    {
        int positive=0,raw=0,center=0,hit=0;
        foreach(string name in new[]{"mirrors-snapshot.csv","mirrors-delta.csv"})
        foreach(string row in File.ReadLines(Path.Combine(AppContext.BaseDirectory,"../../..",name)).Skip(1))
        {
            long[] f=Array.ConvertAll(row.Split(','),long.Parse);
            long b=f[0],w=Product(b,f[1]),v=Reverse(b,w);
            if(w==0) continue;
            foreach(var (p,q,n,m) in new[]{(f[1],f[2],f[3],f[4]),(f[2],f[1],f[4],f[3])})
            {
                if(Reverse(b,n)!=m) continue;
                positive++;
                long x=n-w,y=m-v;
                if((b*n-m)%(b*b-1)==0) raw++;
                if((b*x-y)%(b*b-1)==0) center++;
                bool exact=x==0 && y==0;
                Require(exact==(v<q && ((Int128)q*x-(Int128)p*y)%((Int128)p*q)==0));
                if(exact) hit++;
                if(p==991 && b==17)
                {
                    Require(Reverse(b,p)==q && MirrorAudit.Rank(p)==n && MirrorAudit.Rank(q)==m);
                    Require(MirrorAudit.Rank(p-1)==n-1 && MirrorAudit.Rank(q-1)==m-1);
                    Console.WriteLine($"b={b} p={p} q={q} n={n} m={m} w={w} v={v} x={x} y={y} start={MirrorAudit.Rank(p-p%b)},{MirrorAudit.Rank(q-q%b)}");
                }
            }
        }
        Console.WriteLine($"archive positive={positive} raw={raw} centered={center} exact={hit}");
        Require(hit==1);

        const int cap=5000;
        var ranks=new int[cap+1];
        for(int p=2;p<=cap;p++)
        {
            bool prime=true;
            for(int j=2;j<=p/j;j++) if(p%j==0){prime=false;break;}
            ranks[p]=ranks[p-1]+(prime?1:0);
        }
        int eligible=0,filtered=0,correct=0,bad=0;
        for(int p=3;p<=cap;p++)
        {
            if(ranks[p]==ranks[p-1]) continue;
            for(int b=2;b<p;b++)
            {
                long q=Reverse(b,p),w=Product(b,p),v=Reverse(b,w);
                if(w==0 || q>cap || ranks[q]==ranks[q-1] || q==p || w==v || w==q || v==p || v==q) continue;
                eligible++;
                long x=ranks[p]-w,y=ranks[q]-v;
                bool exact=x==0 && y==0;
                bool unit=(b*x-y)%(b*b-1)==0;
                if(unit && !exact) bad++;
                long c=p%b,a=q%b,u=(c+1)/2,t=(a+1)/2;
                long left=w-ranks[p-c],right=v-ranks[q-a];
                bool pass=1<=left && left<=u && 1<=right && right<=t;
                Require(exact==(pass && unit));
                Require(exact==(pass && (x+u*y)%(u*t)==0));
                Require(exact==(v<q && (q*x-p*y)%(p*q)==0));
                if(pass) filtered++;
                if(exact){ Require(b==10 && p==73); correct++; }
            }
        }
        Console.WriteLine($"cap={cap} eligible={eligible} false={bad} after blocks={filtered} exact={correct}");
        Require(correct==1);
    }
}
