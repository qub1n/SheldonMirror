using static System.Math;

// See docs/pell-strip.md. Coordinates in the unimodular basis (1,t),(0,1).
internal static class PellStrip
{
    static void Check(bool ok)
    {
        if(!ok) throw new InvalidDataException("Pell strip certificate failed");
    }
    static (Z x,Z y) Unit(int D)
    {
        int a0=(int)Sqrt(D),a=a0,m=0,v=1;
        Check(a*a<D && D<(a+1)*(a+1));
        Z p=1,q=0,u=0,w=1;
        for(int i=0;i<1000;i++)
        {
            (p,u)=(a*p+u,p); (q,w)=(a*q+w,q);
            if(p*p-D*q*q==1) return (p,q);
            m=v*a-m;
            Check((D-m*m)%v==0);
            v=(D-m*m)/v; a=(a0+m)/v;
        }
        throw new InvalidDataException();
    }
    static long Root64(long n)
    {
        long a=(long)Sqrt(n);
        if(a*a>n) a--;
        if((a+1)*(a+1)<=n) a++;
        Check(a*a<=n && (a+1)*(a+1)>n);
        return a;
    }
    static Int128 Down(Int128 n,Int128 d)=>n/d-(n%d<0 ? 1:0);
    static (long lo,long hi) Limits(long l,long width,long slope,long y,int D,long k,int eps)
    {
        long s=Root64(k*l+D);
        Int128 den=2*(Int128)s*slope-eps*k*width;
        Check(den>0);
        Int128 mid=(Int128)k*width*(eps*s-y)+(Int128)slope*(k*l+D-s*s);
        Int128 err=(Int128)110*k*width;
        return (s-(long)Down(err-mid,den),s+(long)Down(mid+err,den));
    }
    static void Oracle()
    {
        int count=0;
        for(long l=10000;l<=10100;l+=20)
        foreach(int eps in new[]{1,-1})
        foreach(int D in new[]{728,730})
        for(long z=400;z<3400;z++)
        {
            long y=eps*z-123;
            for(long d=l;d<l+100;d++)
            {
                if((z*z-D)%d!=0 || Abs(y+2*(d-l)-eps*z)>80) continue;
                long k=(z*z-D)/d;
                var (lo,hi)=Limits(l,100,200,y,D,k,eps);
                Check(lo<=z && z<=hi);
                count++;
            }
        }
        Check(count>0);
        Console.Error.WriteLine($"oracle {count}");
    }
    public static void Run()
    {
        Oracle();
        Console.WriteLine("J,sign,d,a,b,p,q,K,x");
        (int t,int lower,int upper,long start,long stop)[] ranges=[
          (50,509340,511077,325727498,353436471),
          (51,519517,520891,525643343,560754804),
          (52,529657,530743,847288469,891771169),
          (53,539767,540625,1364600311,1420961519),
          (54,549854,550531,2196573516,2267931756),
          (55,559921,560456,3534299636,3624825330),
          (56,569974,570396,5685806414,5800490993),
          (57,580015,580348,9146276514,9291690144),
          (58,590047,590310,14713426785,14898048160),
          (59,600072,600279,23671965853,23905656938),
          (60,610091,610254,38090743773,38386803349),
          (61,620105,620234,61303219867,61680331014),
          (62,630116,630218,98687229213,99167339927),
          (63,640124,640204,158908332060,159514845488),
          (64,650130,650193,255950278518,256719876089),
          (65,660134,660184,412365722249,413350219227)];
        for(int j=54;j<=64;j+=2)
        foreach(var (t,lower,upper,start,stop) in ranges)
        {
            Z low=CharacterCheck.Exp(lower,10000).lo,high=CharacterCheck.Exp(upper,10000).hi;
            Check(Z.Pow(WeilExtension.Li(low).lo,3)>Z.Pow((start+10)*low,2));
            Check(Z.Pow(WeilExtension.Li(high).hi,3)<Z.Pow((stop-10)*high,2));
            long blocks=0,ks=0,trials=0,hits=0,points=0,open=0;
            foreach(int sign in new[]{1,-1})
            {
                int D=j*j/4-sign;
                var (u,v)=Unit(D);
                if(t==50) Console.Error.WriteLine($"D={D} unit={u},{v}");
                long l=start,al=JointScan.Center(l,true);
                while(l<stop)
                {
                    long r=Min(stop,l+Root64(2*l)),width=r-l,ar=JointScan.Center(r,true);
                    Int128 m=10*(Int128)(ar-al);
                    Check(m*l>=9*(Int128)width*al && m*l<=11*(Int128)width*al);
                    Check(m*r>=9*(Int128)width*ar && m*r<=11*(Int128)width*ar);
                    long y=al-t*l-sign*j/2,slope=ar-al-t*width;
                    Check(slope>=width && slope<=3*width);
                    long zmax=Max(Abs(y),Abs(y+slope))+80;
                    long zmin=Max(0,Max(y,-y-slope)-80);
                    long bottom=Max(1,(zmin*zmin-D)/r),top=(zmax*zmax-D)/l;
                    Check(top<3000000);
                    for(long k=bottom|1;k<=top;k+=2)
                    {
                        ks++;
                        for(int eps=-1;eps<=1;eps+=2)
                        {
                            if(eps<0 && y>80 || eps>0 && y+slope< -80) continue;
                            var (lo,hi)=Limits(l,width,slope,y,D,k,eps);
                            for(long z=Max(lo,zmin);z<=Min(hi,zmax);z++)
                            {
                                trials++;
                                if((z*z-D)%k!=0) continue;
                                long d=(z*z-D)/k,x=eps*z;
                                if(d<l || d>=r || Abs((x-y)*width-slope*(d-l))>80*width) continue;
                                hits++;
                                long A=t*d+x,a=A+sign*j/2,c=a-sign*j;
                                long b=k+2*t*x+t*t*d-1;
                                Check((Int128)d*(b+1)==(Int128)a*c+sign);
                                if(d%2!=0 || a%2==0 || b%2!=0) continue;
                                Check(b>Max(a,c) && Min(a,c)>0 && d+1<b);
                                Z p=(Z)a*b+c,q=(Z)c*b+a;
                                // In the transformed basis the form is [k,-2x,d].
                                Z i=u+v*x,h=v*k;
                                Check(k*i*i-2*x*i*h+d*h*h==k);
                                Console.WriteLine($"{j},{sign},{d},{a},{b},{p},{q},{k},{x}");
                                points++;
                                if(Z.ModPow(2,p-1,p)==1 && Z.ModPow(2,q-1,q)==1) open++;
                            }
                        }
                    }
                    blocks++; l=r; al=ar;
                }
            }
            Console.Error.WriteLine($"J={j} t={t} blocks={blocks} K={ks} trials={trials} hits={hits} points={points} pending={open}");
            Check(open==0);
        }
    }
}
