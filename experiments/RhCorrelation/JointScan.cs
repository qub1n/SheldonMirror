using static System.Math;

// See docs/weil-joint.md. Prints every point after the congruence and parity tests.
// A nonzero remainder of the proof is an explicit open case, never a rejection.
internal static class JointScan
{
    static void Check(bool ok)
    {
        if(!ok) throw new InvalidDataException("Joint certificate failed");
    }
    internal static long Center(long d,bool extended=false)
    {
        double g=48;
        for(int i=0;i<15;i++)
        {
            double t=2*Log(d)+3*Log(g), w=1, sum=1;
            for(int j=1;j<=(extended?23:14);j++) { w*=j/t; sum+=w; }
            g=t/sum;
        }
        long a=(long)Round(d*g);
        Check(40*d<=a && a<=(extended?78:61)*d);
        Z x=(Z)a*a*a/d;
        var (lo,hi)=WeilExtension.Li(x);
        Check((a-1)*hi<=x*d && x*d<=(a+1)*lo);
        return a;
    }
    static long rows, hits, count, blocks;
    static void Point(long a,long d,int j,int sign,Int128 cap)
    {
        hits++;
        long c=a-sign*j;
        Int128 n=(Int128)a*c,b=(n+sign)/d-1;
        Check(b>Max(a,c) && n==d*b+(d-sign));
        if((b&1)!=0) return;
        Int128 p=a*b+c,q=c*b+a;
        Int128 x=Int128.Max(p,q);
        if(x<=10*(Int128)Numbers.Max || x>cap) return;
        count++;
        Console.WriteLine($"{j},{sign},{d},{a},{b},{p},{q}");
    }
    // Necessary d mod 3 and mod 4. If 3 divides J, a=c (mod 3)
    // is nonzero and b cannot be -1. Thus 3 divides d iff sign=-1.
    static bool Allowed(long d,int j,int sign)
        => ((d-(1-sign*j+sign))&3)==0 && (j%3!=0 || (d%3==0)==(sign==-1));
    static int[] Forbidden(int j,int sign)
    {
        var bad=new List<int>();
        for(int p=3;p<2048;p+=2)
        {
            if(bad.Any(v=>p%v==0)) continue;
            bool any=false;
            for(int a=0;a<p;a++) if((a*(a-sign*j)+sign)%p==0) {any=true; break;}
            if(!any) bad.Add(p);
        }
        return bad.ToArray();
    }
    static void Enumerate(long d,long mid,int j,int sign,Int128 cap, List<long>? test=null)
    {
        long start=(mid-32)|1;
        long a0=start%d;
        long z=d<3_000_000_000 ? (a0*(a0-sign*j)+sign)%d :
                     (long)(((Int128)a0*(a0-sign*j)+sign)%d);
        if(z<0) z+=d;
        long diff=(4*a0+4-2*sign*j)%d;
        if(diff<0) diff+=d;
        for(long a=start;a<=mid+32;a+=2)
        {
            if(z==0)
            {
                if(test!=null) test.Add(a);
                else Point(a,d,j,sign,cap);
            }
            z+=diff;
            if(z>=d) z-=d;
            diff+=8;
            if(diff>=d) diff-=d;
        }
    }
    static void Block(long l,long r,long al,long ar,int[] bad,int j,int sign,Int128 cap,bool[] skip)
    {
        int step=j%3==0 && sign==-1 ? 12 : 4;
        long first=l;
        while(!Allowed(first,j,sign)) first+=2;
        int len=(int)((r-first+step-1)/step);
        if(len<=0) return;
        Array.Clear(skip,0,len);
        if(j%3==0 && sign==1)
            for(int i=(int)((3-first%3)%3);i<len;i+=3) skip[i]=true;
        foreach(int p in bad)
        {
            if(step==12 && p%3==0) continue;
            int k=(int)(first%p);
            int i=0;
            // Modular inverse of 4 or 12 via a multiple of p.
            while(k%step!=0) k+=p;
            i=(p-k/step)%p;
            for(;i<len;i+=p) skip[i]=true;
        }
        for(int i=0;i<len;i++)
        {
            if(skip[i]) continue;
            long d=first+(long)i*step;
            rows++;
            long mid=al+(ar-al)*(d-l)/(r-l);
            Enumerate(d,mid,j,sign,cap);
        }
    }
    static void Oracle(int j,int sign,int[] bad)
    {
        long n=0;
        var actual=new List<long>();
        foreach(long d in Enumerable.Range(33,1500).Select(v=>2L*v).Concat(new[]{3_000_000_002L,6_543_210_002L,19_999_999_998L}))
        {
            long mid=48*d+d/2;
            actual.Clear();
            Enumerate(d,mid,j,sign,0,actual);
            for(long a=(mid-32)|1;a<=mid+32;a+=2)
            {
                Z w=(Z)a*(a-sign*j)+sign;
                Check(actual.Contains(a)==(w%d==0));
                if(w%d!=0) continue;
                Check(!bad.Any(v=>d%v==0));
                Z b=w/d-1;
                if(b.IsEven && (a*b+a-sign*j)%3!=0 && ((a-sign*j)*b+a)%3!=0)
                { Check(Allowed(d,j,sign)); n++; }
            }
        }
        Check(n>0);
        Console.Error.WriteLine($"oracle {j} {sign}: {n}");
    }
    public static void Run(int j,bool sample=false)
    {
        (long end,long mult)=j switch
        {
            46=>(2_270_000_000,800_000),48=>(6_700_000_000,8_000_000),
            50 when sample=>(285_000_000,80_000_000),
            _=>throw new ArgumentOutOfRangeException(nameof(j))
        };
        var plus=Forbidden(j,1);
        var minus=Forbidden(j,-1);
        Oracle(j,1,plus);
        Oracle(j,-1,minus);
        long l=sample ? 140_000_000 : 6_000_000,al=Center(l);
        var skip=new bool[65536];
        Int128 cap=(Int128)mult*Numbers.Max;
        Console.WriteLine("J,r,d,a,b,p,q");
        while(l<end)
        {
            long w=2*(long)Sqrt(0.5*l);
            Check(w>0 && w*w<=2*l);
            long r=Min(end,l+w),ar=Center(r);
            Check(10*(ar-al)*l>=9*(r-l)*al && 10*(ar-al)*l<=11*(r-l)*al);
            Check(10*(ar-al)*r>=9*(r-l)*ar && 10*(ar-al)*r<=11*(r-l)*ar);
            Block(l,r,al,ar,plus,j,1,cap,skip);
            Block(l,r,al,ar,minus,j,-1,cap,skip);
            l=r; al=ar;
            blocks++;
        }
        Console.Error.WriteLine($"J={j} sample={sample} end={l} blocks={blocks} rows={rows} hits={hits} count={count}");
    }
}
