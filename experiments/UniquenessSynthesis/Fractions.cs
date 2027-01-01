// Integer checks of the common convergent and the archived mirrors.
static class Fractions
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Fraction check failed");
    }

    static long Gcd(long x,long y) => (long)Z.GreatestCommonDivisor(x,y);

    static bool IsConvergent(long x,long y,long f,long g)
    {
        Z a=0,b=1,c=1,d=0;
        while (y!=0)
        {
            long j=x/y;
            (a,b)=(b,a+j*b);
            (c,d)=(d,c+j*d);
            if (b==f && d==g) return true;
            (x,y)=(y,x%y);
        }
        return false;
    }

    static bool Trial(long x)
    {
        for (long j=2;j<=x/j;j++) if (x%j==0) return false;
        return x>=2;
    }

    static (long flip,long product) Digits(long x,long b)
    {
        long r=0,t=1;
        for (;x>0;x/=b) { r=r*b+x%b; t*=x%b; }
        return (r,t);
    }

    static void Archive(string path)
    {
        var rows=new HashSet<(long b,long x,long y)>();
        var hits=new List<(long,long,long,long,long)>();
        int shortened=0;
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            long[] w=line.Split(',').Select(long.Parse).ToArray();
            Check(w.Length==5);
            long b=w[0],x=w[1],y=w[2],u=w[3],v=w[4];
            Check(b>=2 && x<y && 0<u && u<v && w.Skip(1).Distinct().Count()==4);
            Check(rows.Add((b,x,y)) && Trial(x) && Trial(y));
            Check(Digits(x,b).flip==y && Digits(y,b).flip==x && Digits(v,b).flip==u);
            if (Digits(u,b).flip!=v) shortened++;
            foreach (var (p,q,n,m) in new[]{(x,y,u,v),(y,x,v,u)})
                if (Digits(p,b).product==n && Digits(n,b).flip==m) hits.Add((b,p,q,n,m));
        }
        Console.WriteLine($"archive rows={rows.Count} bases={rows.Select(x=>x.b).Distinct().Count()} oneWay={shortened} hits={hits.Count}");
        foreach(var hit in hits) Console.WriteLine(hit);
        Check(hits.Contains((10,73,37,21,12)));
    }

    public static void Run(string path)
    {
        Archive(path);
        int count=0,common=0,strict=0,small=0;
        var byEnd=new Dictionary<(int u,int v),int>();
        for (int b=2;b<=120;b++)
        for (int a=2;a<b;a++)
        for (int c=2;c<b;c++)
        {
            int p=a*b+c,q=c*b+a,n=a*c,d=n/b,e=n%b,m=e*b+d;
            if (d==0 || e==0 || d==e || (a-c)*(d-e)<=0 || !Trial(p) || !Trial(q)) continue;
            if (new[]{p,q,n,m}.Distinct().Count()!=4) continue;
            int h=a-c,r=d-e,k=a*e-c*d,B=b+1;
            long g=Gcd(h,r),f=Math.Abs(h)/g,l=Math.Abs(r)/g;
            Check(k!=0 && (long)k*B==h*n-r*p && h*m-r*q==(long)k*B);
            long s=(long)r*r*B+2L*h*k-(long)h*h*e;
            Check(s*d==(long)k*k+(long)k*h*r+(long)r*r*r && s%(g*g)==0);
            bool all=IsConvergent(a,d,f,l) && IsConvergent(c,e,f,l)
                && IsConvergent(p,n,f,l) && IsConvergent(q,m,f,l);
            count++;
            if (all) common++;
            if (p==73 && b==10) Check(!all);
            if (2L*Math.Abs(k)*Math.Abs(r)<g*g*Math.Min(d,e))
            {
                strict++;
                Check(all);
            }
            foreach (var (u,v,H,R) in new[]{(p,n,h,r),(q,m,-h,-r)})
            {
                Check((f*v-l*u)%B==0 && Gcd(u+H,v+R)%B==0);
                Check(Gcd((u+H)/B,(v+R)/B)<=Math.Abs(R));
                // A fixed box for every occurrence of the same (u,v).
                if (B<8 || B>11 || Math.Abs(H)>3 || Math.Abs(R)>1 || Math.Abs(k)>1 || v<=33) continue;
                small++;
                Check(byEnd.TryAdd((u,v),b));
            }
        }
        Console.WriteLine($"algebraic={count} common={common} strict={strict} boxEnds={small}");
        Check(strict>0 && small>0);
    }
}
