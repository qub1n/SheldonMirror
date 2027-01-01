internal static class StableFractions
{
    const long Scale=1_000_000_000;
    static void Check(bool ok)
    {
        if(!ok) throw new InvalidDataException("Stability check failed");
    }
    static int Gcd(int a,int b)
    {
        while(b>0) (a,b)=(b,a%b);
        return a;
    }
    static void Cycles(int disc)
    {
        var states=new HashSet<(int,int,int)>();
        for(int b=-32;b<=32;b++)
        {
            int n=disc-b*b;
            for(int a=1;a<=n;a++) if(n%a==0) states.Add((a,b,-n/a));
        }
        int total=states.Count,cycles=0,longest=0;
        while(states.Count>0)
        {
            var start=states.First();
            var (a,b,c)=start;
            int len=0;
            do
            {
                Check(states.Remove((a,b,c)));
                int s=a+2*b+c;
                Check(s!=0);
                if(s>0) (a,b)=(s,b+c);
                else (b,c)=(a+b,s);
                len++;
            }while((a,b,c)!=start);
            cycles++;
            longest=Math.Max(longest,len);
        }
        Console.Error.WriteLine($"D={disc} states={total} cycles={cycles} longest={longest}");
    }
    public static void Run()
    {
        for(int n=27;n<=32;n++){Cycles(n*n-1);Cycles(n*n+1);}
        long count=0,length=0;
        Console.WriteLine("L10,A,B,left9,right9,count,width9");
        for(int l=530;l<599;l++)
        {
            var (x,x1)=CharacterCheck.Exp(l,10);
            var (y,y1)=CharacterCheck.Exp(l+1,10);
            long a=Root(999*x/Z.Pow(l+1,3),4);
            long b=Root(1001*y1/Z.Pow(l-12,3),4)+1;
            Check(a>26000 && b<180000);
            long left=(long)Ceil(x1*Scale,WeilExtension.Li(x).lo)+100000;
            long right=(long)(y*Scale/WeilExtension.Li(y1).hi)-100000;
            Check(right>left);
            if(l==555)
            {
                var (p,_)=CharacterCheck.Exp(5_551_906_856L,100_000_000);
                var (_,q)=CharacterCheck.Exp(5_551_907_056L,100_000_000);
                Check(left<54500000000 && right>54500000000);
                Check(p*Scale>54499998000*WeilExtension.Li(p).hi);
                Check(q*Scale<54500002000*WeilExtension.Li(q).lo);
                foreach(long z in new[]{a,b}) Check(Scale*(7*z-550)>2000*10*z*z);
            }
            long num=0,w=0;
            for(int v=1;v<=a/40;v++)
            {
                long c=v%2==1 ? 5 : 7;
                long Radius(long z)=> Math.Max(0,Scale*(c*z-275L*v)/(5L*v*z*z));
                long radius=Math.Min(Radius(a),Radius(b));
                if(radius==0) continue;
                Check(radius<100000);
                int lo=(int)((v*left+Scale-1)/Scale),hi=(int)(v*right/Scale);
                for(int t=lo;t<=hi;t++) if(Gcd(t,v)==1)
                {
                    num++;
                    w+=2*radius;
                }
            }
            Console.WriteLine($"{l},{a},{b},{left},{right},{num},{w}");
            count+=num; length+=w;
        }
        Console.Error.WriteLine($"count={count} width={length}/{Scale}");
    }
}
