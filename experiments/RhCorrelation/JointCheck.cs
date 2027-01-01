internal static class JointCheck
{
    static readonly Z S=Z.One<<96;
    static void Check(bool ok)
    {
        if(!ok) throw new InvalidDataException("Joint witness failed");
    }

    // Prove lo/1000 < 1+(rank-li(x))*log(x)/sqrt(x) < hi/1000.
    // These two specific rank residuals are negative.
    static void Error(Z x,Z rank,int lo,int hi)
    {
        var (l,h)=WeilExtension.Log96(x);
        var (u,v)=WeilExtension.Li(x);
        Z y=Root(x,2);
        Check(v>=u && u>rank);
        Check(1000*(rank-v)*h>(lo-1000)*S*y);
        Check(1000*(rank-u)*l<(hi-1000)*S*(y+1));
    }

    static void Joint(Z p,Z q,Z n,Z m)
    {
        Check(p>q);
        Error(p,n,-49063,-49062);
        Error(q,m,-94964,-94963);
        // H/(26p) <= delta <= H/(26q), u=log(1/delta).
        var (lo,_)=WeilExtension.Log96(26*q);
        var (_,hi)=WeilExtension.Log96(26*p);
        var (hL,hH)=WeilExtension.Log96(p-q);
        Check(100000*(lo-hH)>2366100*S && 100000*(hi-hL)<2366154*S);
        Check(1000*(p-q)*(Root(p,2)+1)<12683*26*q);

        // These decimal literals are exact. F, G, B and lambda are from the note.
        Check(2.371m*(23.662m-1.39m)-4.21m<48.65m);
        Check(.975m*(23.661m-1.45m)-2.33m>18.8m);
        Check(23.66154m-1.1447m<22.517m);
        Check(22.517m*22.517m+2*22.517m+2<176.37m*3.14159m);
        const decimal t=.94m;
        decimal upper=12.683m+.21m+(1-t)*48.65m+t*176.37m-t*(1-t)*18.8m/2;
        decimal lower=45.900m+t*144.02m;
        Check(upper<lower);
        Console.WriteLine($"p={p} q={q} joint lower={lower} upper={upper}");
    }
    public static void Example()
    {
        Z a=7927976743,c=a-50,d=163644900,b=384080498940;
        Z p=a*b+c,q=c*b+a,n=a*c,m=(d-1)*b+d;
        Check(n==d*(b+1)-1 && p%227==0 && p>227);
        Check(Z.GreatestCommonDivisor(p,q)==1 && Z.GreatestCommonDivisor(p*q,b)==1);
        Error(p,n,-14732,-14731);
        Error(q,m,-11027,-11026);
        Console.WriteLine($"J=50 p={p} q={q} divisor=227");
    }
    public static void Run(string path)
    {
        int count=0,fermat=0,joint=0;
        var seen=new HashSet<(Z,Z)>();
        foreach(string row in File.ReadLines(path).Skip(1))
        {
            var v=row.Split(',').Select(s=>Z.Parse(s)).ToArray();
            Check(v.Length==7);
            Z j=v[0],r=v[1],d=v[2],a=v[3],b=v[4],p=v[5],q=v[6];
            Z c=a-r*j,n=a*c,m=(d-r)*b+d;
            Check((j==46 || j==48) && Z.Abs(r)==1 && seen.Add((p,q)));
            Check(0<c && c<b && a>0 && a<b && 1<d && d+1<b && b.IsEven && d.IsEven);
            Check(p==a*b+c && q==c*b+a && n==d*(b+1)-r);
            count++;
            if(Z.ModPow(2,p-1,p)!=1 || Z.ModPow(2,q-1,q)!=1) fermat++;
            else {Joint(p,q,n,m); joint++;}
        }
        Check(count>0);
        Console.WriteLine($"points={count} Fermat={fermat} joint={joint}");
    }
}
