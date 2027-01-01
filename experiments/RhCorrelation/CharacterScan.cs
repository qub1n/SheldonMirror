using System.Numerics;
using System.Runtime.Intrinsics;
using static System.Math;

// See docs/dirichlet-mirror.md. All ranges in d are half-open.
// Writes the entire list after the congruence filters, before testing ranks.
internal static class CharacterScan
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidDataException("Character certificate failed");
    }

    // (D/n) for n odd, including ramified factors.
    static int Jacobi(int D,long n)
    {
        int result=1;
        long a=D;
        while(a>0)
        {
            while((a&1)==0)
            {
                a/=2;
                if((n&7) is 3 or 5) result=-result;
            }
            if((a&n&3)==3) result=-result;
            (n,a)=(a,n%a);
        }
        return n==1 ? result : 0;
    }
    sealed class Wheel
    {
        public readonly int Sign,J,Off,Disc;
        readonly ulong[] cyclic;
        readonly (int P,int Offset)[] primes;
        public Wheel(int j,int sign)
        {
            Sign=sign; J=j; Off=(1-sign*j+sign)&3;
            Disc=j*j/4-sign;
            int odd=Disc;
            while((odd&1)==0) odd/=2;
            // Period in i for d=4*i+Off, v2(d)<=5; multiples of 64 pass.
            int period=64*odd;
            cyclic=new ulong[period];
            ulong mask=0;
            for(int i=period+62;i>=0;i--)
            {
                long d=4L*i+Off;
                bool ok=(d&63)==0 || Jacobi(Disc,d>>BitOperations.TrailingZeroCount((ulong)d))>=0;
                // For J=52 the odd square A^2 is 1 mod 8. 675=3*15^2.
                if(j==52 && sign==-1 && d%8==0) ok=false;
                if(j==52 && sign==1 && d%27!=0)
                {
                    long m=d/2;
                    while(m%3==0) m/=3;
                    if(m%5==0) m/=5;
                    if(m%5==0) m/=5;
                    if(Jacobi(3,m)<0) ok=false;
                }
                mask=(mask<<1)|(ok ? 1UL:0UL);
                if(i<period) cyclic[i]=mask;
            }
            var list=new List<(int,int)>();
            for(int p=3;p<2048;p+=2)
            {
                int f=3;
                while(f*f<=p && p%f!=0) f+=2;
                if(f*f<=p || Jacobi(Disc,p)!=-1) continue;
                int off=0;
                while((4*off+Off)%p!=0) off++;
                list.Add((p,off));
            }
            primes=list.ToArray();
        }
        // Each bit represents exactly one row. The last word is truncated.
        public void Fill(long first,int size,ulong[] bits)
        {
            int len=(size+63)/64, c=(int)(first%cyclic.Length);
            for(int w=0;w<len;w++)
            {
                bits[w]=cyclic[c];
                c+=64;
                if(c>=cyclic.Length) c-=cyclic.Length;
            }
            foreach(var (p,offset) in primes)
            {
                int i=offset-(int)(first%p);
                if(i<0) i+=p;
                for(;i<size;i+=p) bits[i>>6]&=~(1UL<<(i&63));
            }
            if((size&63)!=0) bits[len-1]&=(1UL<<(size&63))-1;
        }
    }
    static readonly Vector256<ushort> Index=Vector256.Create(
        (ushort)0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15);
    // An intentional calculation in Z/(2^16). Only necessary conditions.
    // The quotient proposal in double is checked via the exact remainder.
    static ulong Near(long d,long a,int j,int sign,bool wide)
    {
        long t=a%d;
        Int128 P=(Int128)t*(t-sign*j)+sign;
        long q=(long)((double)t*(t-sign*j)/d);
        Int128 rem=P-(Int128)q*d;
        if(rem<0) rem+=d;
        if(rem>=d) rem-=d;
        if(rem<0 || rem>=d) throw new InvalidDataException("Quotient");
        long diff=4*t-2*sign*j+4;
        if(diff<0) diff+=d;
        ushort u=(ushort)(((long)rem<<16)/d);
        ushort v=(ushort)(((diff<<16)/d)&65535);
        ushort tol=d>=1_000_000_000 ? (wide ? (ushort)49 : (ushort)33)
                : wide ? (ushort)160 : (ushort)80;
        var step=Vector256.Create(v);
        var z=Vector256.Create(u)+step*Index+Vector256.Create(tol);
        var jump=step<<4;
        var cap=Vector256.Create((ushort)(2*tol+1));
        ulong res=Vector256.LessThan(z,cap).ExtractMostSignificantBits();
        z+=jump;
        res|=(ulong)Vector256.LessThan(z,cap).ExtractMostSignificantBits()<<16;
        if(wide) res|=(ulong)Vector256.LessThan(z+jump,cap).ExtractMostSignificantBits()<<32;
        return res;
    }
    sealed class Result
    {
        public long Rows,Tests,Hits,Blocks;
        public List<(long d,string row)> Points=new();
        public void Point(long a,long d,int j,int sign)
        {
            Tests++;
            long c=a-sign*j;
            Int128 n=(Int128)a*c;
            if((n+sign)%d!=0) return;
            Hits++;
            Int128 b=(n+sign)/d-1;
            if((b&1)!=0) return;
            Check(b>Max(a,c) && n==d*b+(d-sign));
            Int128 p=a*b+c,q=c*b+a;
            if(Int128.Max(p,q)<=10*(Int128)Numbers.Max) return;
            Points.Add((d,$"{j},{sign},{d},{a},{b},{p},{q}"));
        }
    }
    static void Block(Wheel wh,long l,long r,long al,long ar,ulong[] bits,Result result)
    {
        long first=(l+3-wh.Off)/4;
        int n=(int)((r+3-wh.Off)/4-first);
        if(n==0) return;
        wh.Fill(first,n,bits);
        bool wide=wh.J>52;
        for(int w=0;w<(n+63)/64;w++)
        {
            ulong mask=bits[w];
            result.Rows+=BitOperations.PopCount(mask);
            while(mask!=0)
            {
                long d=4*(first+w*64+BitOperations.TrailingZeroCount(mask))+wh.Off;
                mask&=mask-1;
                long mid=al+((ar-al)*(d-l)+(r-l)/2)/(r-l);
                long a=(mid-(wide?47:31))|1;
                ulong good=Near(d,a,wh.J,wh.Sign,wide);
                while(good!=0)
                {
                    result.Point(a+2*BitOperations.TrailingZeroCount(good),d,wh.J,wh.Sign);
                    good&=good-1;
                }
            }
        }
    }
    static Result Chunk(long l,long stop,Wheel[] wheels)
    {
        var res=new Result();
        var bits=new ulong[2048];
        long al=JointScan.Center(l,true);
        while(l<stop)
        {
            long width=Min(500000L,(long)Sqrt(2*l));
            Check(width>0 && width*width<=2*l);
            long r=Min(stop,l+width),ar=JointScan.Center(r,true);
            Int128 slope=10*(Int128)(ar-al);
            Check(slope*l>=9*(Int128)(r-l)*al && slope*l<=11*(Int128)(r-l)*al);
            Check(slope*r>=9*(Int128)(r-l)*ar && slope*r<=11*(Int128)(r-l)*ar);
            foreach(var wh in wheels) Block(wh,l,r,al,ar,bits,res);
            res.Blocks++; l=r; al=ar;
        }
        return res;
    }
    static void Oracle(Wheel wh)
    {
        int hits=0,j=wh.J,s=wh.Sign;
        var bits=new ulong[2048];
        wh.Fill(0,4096,bits);
        for(int i=0;i<4096;i++)
        {
            int d=4*i+wh.Off;
            if(d<6) continue;
            for(int a=1;a<d;a+=2)
                if((a*(a-s*j)+s)%d==0)
                {
                    Check((bits[i>>6]&(1UL<<(i&63)))!=0); hits++;
                }
        }
        Check(hits>0);
        // Construct large positive rows from a true divisor d=P(a).
        int tested=0;
        for(long a=2501;a<=5_500_001;a=a*2+1)
        {
            long d=a*(a-s*j)+s;
            if(d<6_000_000) continue;
            long idx=(d-wh.Off)/4;
            int offset=(int)(a%501);
            wh.Fill(idx-offset,502,bits);
            Check((bits[offset>>6]&(1UL<<(offset&63)))!=0);
            for(int k=0;k<(j>52?48:32);k++)
            {
                long start=48*d+a-2*k;
                Check((Near(d,start,j,s,j>52)&(1UL<<k))!=0);
                tested++;
            }
        }
        Console.Error.WriteLine($"oracle J={j} sign={s} roots={hits} large={tested}");
    }
    public static void Run(int j,long start,long stop)
    {
        Check(j>=50 && j<=64 && j%2==0 && start>=6_000_000 && stop>start && stop<=32_000_000_000_000);
        Wheel[] wheels=[new(j,1),new(j,-1)];
        foreach(var w in wheels) Oracle(w);
        const long span=250_000_000;
        int chunks=(int)((stop-start+span-1)/span);
        var result=new Result[chunks];
        Parallel.For(0,chunks,new ParallelOptions{MaxDegreeOfParallelism=2},i=>
        {
            long l=start+span*i;
            result[i]=Chunk(l,Min(stop,l+span),wheels);
        });
        Console.WriteLine("J,r,d,a,b,p,q");
        foreach(var r in result) foreach(var v in r.Points.OrderBy(t=>t.d)) Console.WriteLine(v.row);
        Console.Error.WriteLine($"J={j} d=[{start},{stop}) blocks={result.Sum(r=>r.Blocks)} rows={result.Sum(r=>r.Rows)} tests={result.Sum(r=>r.Tests)} hits={result.Sum(r=>r.Hits)} count={result.Sum(r=>r.Points.Count)}");
    }
}
