using static System.Math;

// See docs/weil-intervals.md. The floating-point proposal is always checked.
internal static class WeilExtension
{
    static readonly Z S=Z.One<<96;
    static readonly Z LogTwo=Series(2,1);
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidDataException("Unproved extension step");
    }

    // Lower sum for 2 atanh(z), 0 <= z <= 1/3.
    static Z Series(Z x,Z y)
    {
        Z z=(x-y)*S/(x+y), term=z, sum=0;
        for(int j=1;j<64;j+=2)
        {
            sum+=term/j;
            term=((term*z>>96)*z)>>96;
        }
        return sum*2;
    }
    internal static (Z lo,Z hi) Log96(Z x)
    {
        int k=(int)x.GetBitLength()-1;
        Check(k>=0 && k<=112);
        Z l=k*LogTwo+Series(x,Z.One<<k), h=l+1_000_000;
        return (l,h);
    }
    internal static (Z lo,Z hi) Li(Z x)
    {
        var (l,h)=Log96(x);
        Check(l>40*S && h<79*S);
        Z lo=0, hi=6*S, u=l,v=h;
        for(int j=1;j<=180;j++)
        {
            lo+=u/j;
            hi+=v/j+1;
            u=(u*l>>96)/(j+1);
            v=(v*h>>96)/(j+1)+1;
        }
        return (lo>>96,((hi+2*v)>>96)+1);
    }
    static long Center(int d)
    {
        double g=44;
        for(int i=0;i<15;i++)
        {
            double t=2*Log(d)+3*Log(g), w=1, sum=1;
            for(int j=1;j<=13;j++){ w*=j/t; sum+=w; }
            g=t/sum;
        }
        long a=(long)Round(d*g);
        Check(40L*d<=a && a<=53L*d);
        Z x=(Z)a*a*a/d;
        var (lo,hi)=Li(x);
        Check((a-1)*hi<=x*d && x*d<=(a+1)*lo);
        return a;
    }
    static bool Possible(Int128 x, Int128 n)
    {
        var (lo,hi)=Li((Z)x);
        Z err=3*(Root((Z)x,2)+1);
        return lo-err<=(Z)n && (Z)n<=hi+err;
    }

    static int[] Forbidden(int j,int sign)
    {
        var bad=new List<int>();
        for(int p=3;p<1500;p+=2)
        {
            bool any=false;
            for(int a=0;a<p;a++) if((a*(a-sign*j)+sign)%p==0){any=true; break;}
            if(!any) bad.Add(p);
        }
        return bad.ToArray();
    }
    static long rows, hits, candidates, passedP, passedQ;
    static void Test(long a,int d,int j,int sign,Int128 cap)
    {
        hits++;
        long c=a-sign*j;
        Int128 n=(Int128)a*c,b=(n+sign)/d-1;
        Check(b>Max(a,c) && n==d*b+(d-sign));
        if((b&1)!=0) return;
        Int128 p=a*b+c,q=c*b+a;
        Int128 x=Int128.Max(p,q);
        if(x<=(j==44 ? 8 : 10)*(Int128)Numbers.Max || x>cap) return;
        candidates++;
        if(!Possible(p,n)) return;
        passedP++;
        if(!Possible(q,(d-sign)*b+d)) return;
        passedQ++;
        for(long f=3;f<=100000;f+=2)
            if(p%f==0 || q%f==0)
            {
                Console.WriteLine($"witness j={j} d={d} a={a} b={b} p={p} q={q} factor={f}");
                return;
            }
        foreach (Z t in new Z[]{(Z)p,(Z)q})
        {
            Z residue=Z.ModPow(2,t-1,t);
            if(residue==1) continue;
            Console.WriteLine($"witness j={j} d={d} a={a} b={b} p={p} q={q} t={t} Fermat2={residue}");
            return;
        }
        throw new InvalidDataException($"Unresolved {j} {a} {b} {c} {d} {p} {q}");
    }
    static void Block(int l,int r,long al,long ar,int[] bad,int j,int sign,Int128 cap,bool[] skip)
    {
        Array.Clear(skip,0,(r-l)/2);
        foreach(int p in bad)
            for(int i=(p-l/2%p)%p;i<(r-l)/2;i+=p) skip[i]=true;
        // J=44, a odd: a*c+sign is 6 or 4 mod 8 and b+1 is odd.
        int step=j==44 ? (sign>0 ? 4 : 8) : 2;
        int first=j==44 ? l+(step+step/2-l%step)%step : l;
        for(int d=first;d<r;d+=step)
        {
            if(skip[(d-l)/2]) continue;
            rows++;
            long mid=al+(ar-al)*(d-l)/(r-l), start=(mid-32)|1;
            long a0=start%d, z=(a0*(a0-sign*j)+sign)%d;
            if(z<0) z+=d;
            long diff=(4*a0+4-2*sign*j)%d;
            if(diff<0) diff+=d;
            for(long a=start;a<=mid+32;a+=2)
            {
                if(z==0) Test(a,d,j,sign,cap);
                z+=diff;
                if(z>=d) z-=d;
                diff+=8;
                if(diff>=d) diff-=d;
            }
        }
    }
    static void Oracle(int j,int sign,int[] bad)
    {
        int count=0;
        for(int d=66;d<=1000;d+=2)
        {
            bool skip=bad.Any(p=>d%p==0);
            long start=42L*d+1;
            long z=(start*(start-sign*j)+sign)%d;
            long diff=(4*start+4-2*sign*j)%d;
            for(long a=start;a<start+d;a+=2)
            {
                bool direct=(a*(a-sign*j)+sign)%d==0;
                Check(direct==(!skip && z==0));
                if(direct) count++;
                z+=diff;
                if(z>=d) z-=d;
                diff+=8;
                if(diff>=d) diff-=d;
            }
        }
        Check(count>0);
        Console.WriteLine($"oracle j={j} sign={sign} hits={count}");
    }
    public static void Run(int j)
    {
        (int end,int mult)=j switch
        {
            38 => (36_000_000,80),40 => (113_000_000,800),42 => (355_000_000,8000),
            44 => (850_000_000,80000),
            _=>throw new ArgumentOutOfRangeException(nameof(j))
        };
        var plus=Forbidden(j,1);
        var minus=Forbidden(j,-1);
        Oracle(j,1,plus);
        Oracle(j,-1,minus);
        var skip=new bool[16384];
        Int128 cap=(Int128)mult*Numbers.Max;
        int blocks=0,l=j==44 ? 7_500_000 : 8_000_000;
        long al=Center(l);
        while(l<end)
        {
            int r=Min(end,l+2*(l/(l<355_000_000 ? 65536 : 98304)));
            long ar=Center(r);
            Check(40L*(r-l)<=ar-al && ar-al<=60L*(r-l));
            Block(l,r,al,ar,plus,j,1,cap,skip);
            Block(l,r,al,ar,minus,j,-1,cap,skip);
            blocks++;
            l=r; al=ar;
        }
        Console.WriteLine($"J={j} end={l} blocks={blocks} rows={rows} hits={hits} candidates={candidates} passedP={passedP} passedQ={passedQ}");
    }
}
