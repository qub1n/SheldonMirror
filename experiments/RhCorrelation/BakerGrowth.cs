internal static class BakerGrowth
{
    static void Check(bool ok)
    {
        if(!ok) throw new InvalidDataException("Growth enclosure failed");
    }
    static long SqrtFloor(long x)
    {
        long a=(long)Math.Sqrt(x);
        Check(a*a<=x && (a+1)*(a+1)>x);
        return a;
    }
    static long Center(int m,int v)
    {
        double r=(double)m/v, u=r+1;
        for(int i=0;i<8;i++)
        {
            double term=1,sum=1;
            for(int j=1;j<=16;j++){term*=j/u; sum+=term;}
            u+=r-u/sum;
        }
        Z x=(Z)Math.Exp(u), delta=x/1_000_000_000_000;
        Z l=x-delta,h=x+delta;
        Check(WeilExtension.Log96(l).lo>53*(Z.One<<96) && WeilExtension.Log96(h).hi<66*(Z.One<<96));
        Check(l*v<m*WeilExtension.Li(l).lo && h*v>m*WeilExtension.Li(h).hi);
        long low=Root(l*v*v*v/m/m/m,2), high=Root(h*v*v*v/m/m/m,2)+1;
        Check(low>=800_000_000 && high-low<=3 && high<500_000_000_000);
        return high;
    }
    static bool Near(Z x,int m,int v,long B)
    {
        var (lo,hi)=WeilExtension.Li(x);
        return x*v*B>=(m*B-16)*lo && x*v*B<=(m*B+16)*hi;
    }
    public static void Run()
    {
        var (l,h)=CharacterCheck.Exp(53,1);
        Check(10*l>519*WeilExtension.Li(h).hi && h<52*WeilExtension.Li(l).lo);
        int count=0;
        long[] forms=new long[33],near=new long[33],open=new long[33];
        for(int v=1;v<=32;v++)
        for(int m=53*v;m<=63*v;m++)
        {
            if(Z.GreatestCommonDivisor(m,v)!=1) continue;
            long H=Center(m,v),B=SqrtFloor(H)+1;
            count++;
            if(m==109 && v==2) Console.WriteLine($"109/2 H={H} B={B}");
            for(int n=27;n<=32;n++)
            for(int s=-1;s<=1;s+=2)
            for(int k=1;k<=270;k++)
            {
                long D=n*n-s, w=D*v*v, root=SqrtFloor(k*H+w);
                int pad=2+k/v;
                for(long i=root-pad;i<=root+pad;i++)
                {
                    long num=i*i-w;
                    if(num%(2*k)!=0) continue;
                    long d=num/k;
                    for(long z=-i;z<=i;z+=2*i)
                    {
                        if((z+m*d)%v!=0) continue;
                        long A=(z+m*d)/v;
                        if(((A+n)&1)==0) continue;
                        Z sq=(Z)A*A-D;
                        if(sq%(2*d)!=d) continue;
                        forms[n]++;
                        Z M=sq/d,X=(A+n)*M-2*n,Y=(A-n)*M+2*n;
                        if(!Near(X,m,v,B)) continue;
                        var (lo,hi)=WeilExtension.Li(X);
                        if((A-100)*lo>d*X || (A+100)*hi<d*X) continue;
                        near[n]++;
                        Console.WriteLine($"point {n} {s} {m} {v} {B} {d} {A}");
                        if(Z.ModPow(2,X-1,X)!=1 || Z.ModPow(2,Y-1,Y)!=1) continue;
                        Console.WriteLine($"pending J={2*n} sign={s} r={m}/{v} d={d} A={A}");
                        open[n]++;
                    }
                }
            }
        }
        Console.WriteLine($"centers={count}");
        for(int n=27;n<=32;n++) Console.WriteLine($"J={2*n} forms={forms[n]} near={near[n]} pending={open[n]}");
    }
}
