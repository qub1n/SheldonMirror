// Logarithmic coordinates in sections 33-35. Rational arithmetic throughout.
static class RankGeometry
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Rank geometry check failed");
    }

    readonly record struct R(Z N,Z D)
    {
        public static implicit operator R(int n)=>new(n,1);
        public static R operator +(R x,R y)=>new(x.N*y.D+y.N*x.D,x.D*y.D);
        public static R operator -(R x,R y)=>new(x.N*y.D-y.N*x.D,x.D*y.D);
        public static R operator *(R x,R y)=>new(x.N*y.N,x.D*y.D);
        public static R operator /(R x,R y)
        {
            Check(y.N>0);
            return new(x.N*y.D,x.D*y.N);
        }
        public static bool operator <(R x,R y)=>x.N*y.D<y.N*x.D;
        public static bool operator >(R x,R y)=>y<x;
        public static R Min(R x,R y)=>x<y?x:y;
        public static R Max(R x,R y)=>x>y?x:y;
        public Z Million()=>Floor(1000000*N,D);
    }

    static R Log(R x,bool upper)
    {
        Check(!(x<1));
        Z den=x.D;
        int k=0;
        while (2*den<=x.N) { den*=2;k++; }
        var (l,h)=StepBounds.LogRatio((long)x.N,(long)den);
        var (a,b)=StepBounds.LogRatio(2,1);
        return new R(upper?h+k*b:l+k*a,StepBounds.Scale);
    }

    record Band(int A,R Lower,R Upper);
    static Band? GetBand(int a,int d)
    {
        R A=new R(a,d),H=A-new R(62,1000*d);
        R t=A+new R(93,100),T=A+new R(12,10);
        R l=Log(a+1/A,false),h=Log(a+1/H,true);
        R lo=R.Max(new R(1039,100),t-h),hi=R.Min(40,T-l);
        if (hi<lo) return null;
        R y=2*lo-Log(A,true),Y=2*hi-Log(H,false)+new R(1,1000);
        R w=(T-2)/(T*T+T+2);
        R W=t<22?new R(1,10):(1334*t-2334)/(1000*(t*t+t)+2334);
        R eLo=1/(Y-1)-new R(1,10000),eHi=new R(1001,1000)/(y-new R(11,10));
        lo=R.Max(lo,A+1+w+new R(1,a)-eHi/d-h);
        hi=R.Min(hi,A+1+W+new R(1,a)-eLo/d-l);
        return hi<lo?null:new Band(a,lo,hi);
    }

    static void Bands()
    {
        Check(Log(32768,false)>new R(1039,100) && Log(new R(2953652287,1),true)<22);
        Check(Log(2,false)>new R(693,1000) && Log(2,true)<new R(694,1000));
        Check(Log(3,false)>new R(1098,1000) && Log(3,true)<new R(1099,1000));
        var sets=new List<Band>[4];
        for (int d=1;d<=3;d++)
        {
            sets[d]=new();
            for (int a=11*d;a<=80*d;a++)
                if (GetBand(a,d) is Band row) sets[d].Add(row);
            Console.WriteLine($"d={d} bands={sets[d].Count}");
            for (int j=1;j<d;j++)
            {
                R best=100;
                (int a,int c) at=default;
                foreach (var x in sets[j])
                foreach (var y in sets[d])
                {
                    R gap=R.Max(x.Lower,y.Lower)-R.Min(x.Upper,y.Upper);
                    if (gap<best) {best=gap;at=(x.A,y.A);}
                }
                Check(best>new R(6,1000));
                Console.WriteLine($"d={j},{d} closest={at} gap*10^6 floor={best.Million()}");
            }
        }
    }

    // Exercise the modular rounding independently, including classes near zero.
    static void Rounding()
    {
        int tested=0;
        foreach (int P in new[]{2,6})
        {
            int T=P*P*P*P,b=T*T;
            foreach (int h in new[]{1,1+P,T-P+1})
            {
                int c=1+T*h;
                var grid=new bool[T/P];
                for (int i=0;i<T/P;i++)
                {
                    int a=1+i*P;
                    int e=(int)((long)a*c%b);
                    int index=((a*h)%T-1)/P;
                    Check(!grid[index] && e==T*(1+P*index)+a);
                    grid[index]=true;
                    tested++;
                }
                Check(grid.All(v=>v));
            }
        }
        Console.WriteLine($"modular grid samples={tested}");
    }

    static void Small(int[] pi)
    {
        int tested=0,exact=0;
        for (int b=3;b<=512;b++)
        for (int a=2;a<b;a++)
        for (int c=2;c<b && a*c<4*b;c++)
        {
            int p=a*b+c,q=c*b+a,n=a*c,d=n/b,e=n%b;
            if (a==c || d==0 || e==0 || d==e || (a<c)!=(d<e)) continue;
            if (pi[p]==pi[p-1] || pi[q]==pi[q-1]) continue;
            tested++;
            if (pi[p]!=n || pi[q]!=e*b+d) continue;
            Check(b==10 && p==73 && q==37);
            exact++;
        }
        Check(exact==1);
        Console.WriteLine($"small={tested} exact={exact}");
    }

    public static void Run(int[] pi)
    {
        Small(pi);
        Bands();
        Rounding();
    }
}
