internal static class CharacterCheck
{
    static readonly Z S=Z.One<<96;
    static readonly (int J,int Lo,int Hi,long From,long To,int Count)[] Bands=[
        (50,4370,5941,6_000_000,18_000_000_000,183),
        (52,4418,6166,6_000_000,52_300_000_000,182),
        (54,5332,5456,1_000_000_000,1_800_000_000,24),
        (56,5585,5614,3_300_000_000,3_800_000_000,9),
        (58,5790,5810,8_700_000_000,9_600_000_000,1),
        (60,5995,6005,23_000_000_000,24_200_000_000,2),
        (62,6199,6201,60_600_000_000,61_400_000_000,0),
        (64,6399,6401,157_200_000_000,158_800_000_000,1)
    ];
    static void Check(bool ok)
    {
        if(!ok) throw new InvalidDataException("Character check failed");
    }

    // Lower/upper integer enclosure of exp(t/100).
    internal static (Z lo,Z hi) Exp(long t,long den=100)
    {
        Check(t>=43*den && t<=67*den);
        Z u=S,v=S,l=S,h=S;
        for(int i=1;i<=240;i++)
        {
            u=u*t/(den*i);
            v=Ceil(v*t,den*i);
            l+=u; h+=v;
        }
        return (l/S,Ceil(h+v,S));
    }

    public static void Determinants()
    {
        (int j,int prime,long center)[] bands=[
            (54,23,560189693674),(56,37,580182641759),(58,47,600176053533),
            (60,7,620169751712),(62,19,640164182302),(64,17,660158919974)];
        foreach(var (j,p,t) in bands)
        {
            for(int i=2;i*i<=p;i++) Check(p%i!=0);
            foreach(int sign in new[]{1,-1})
                for(int i=0;i<p;i++) Check((i*i-j*j/4+sign)%p!=0);
            foreach(long v in new[]{t-100,t+100})
            {
                var (x,y)=Exp(v,10_000_000_000);
                var a=WeilExtension.Li(x).lo;
                var b=WeilExtension.Li(y).hi;
                Check(x>(j+1)*b);
                Check(100*Z.Pow(x-(j+1)*b,4)>Z.Pow((10*p-3)*y,2)*b);
                Check(100*Z.Pow(y-(j+1)*a,4)<Z.Pow((10*p+3)*x,2)*a);
            }
            Console.WriteLine($"J={j} forbidden K={p} center={t}/10^10");
        }
    }

    static void Windows()
    {
        foreach(var w in Bands)
        {
            Z x=Exp(w.Lo).lo,y=Exp(w.Hi).hi;
            Z a=WeilExtension.Li(x).lo,b=WeilExtension.Li(y).hi;
            Check(a*a*a>Z.Pow((w.From+10)*x,2));
            Check(b*b*b<Z.Pow((w.To-10)*y,2));
            Console.WriteLine($"J={w.J} L=[{w.Lo}/100,{w.Hi}/100] d=[{w.From},{w.To})");
        }
    }

    // Test the whole congruence class, using 25 < 8*pi.
    static bool MissesClass(Z x,Z rank,Z modulus)
    {
        var (lo,hi)=WeilExtension.Li(x);
        Z t=WeilExtension.Log96(x).hi;
        Z root=Root(x,2)+1;
        Check((root-1)*(root-1)<=x && root*root>x);
        Z err=Ceil(root*t,25*S);
        Z l=lo-rank-err,h=hi-rank+err;
        if(Ceil(l,modulus)<=Floor(h,modulus)) return false;
        Console.WriteLine($"x={x} rank={rank} pi-rank in [{l},{h}] modulus={modulus}");
        return true;
    }

    public static void Run()
    {
        Windows();
        var seen=new HashSet<(Z,Z)>();
        var fermat=new int[65]; var rank=new int[65];
        foreach(string name in new[]{"characters-50","characters-central","determinant-52"})
        foreach(string line in File.ReadLines(Path.Combine("data",name+".csv")).Skip(1))
        {
            Z[] v=line.Split(',').Select(s=>Z.Parse(s)).ToArray();
            Check(v.Length==7);
            int j=(int)v[0],sign=(int)v[1];
            Z d=v[2],a=v[3],b=v[4],p=v[5],q=v[6],c=a-sign*j,e=d-sign;
            var w=Bands.Single(k=>k.J==j);
            Check(seen.Add((p,q)) && d>=w.From && d<w.To && sign is 1 or -1);
            Check(0<a && a<b && 0<c && c<b && 0<d && d<b && 0<e && e<b);
            Check(b.IsEven && d.IsEven && p==a*b+c && q==c*b+a && a*c==d*b+e);
            if(Z.ModPow(2,p-1,p)!=1 || Z.ModPow(2,q-1,q)!=1) fermat[j]++;
            else if(MissesClass(p,a*c,b+1) || MissesClass(q,e*b+d,b+1)) rank[j]++;
            else throw new InvalidDataException($"Unresolved {line}");
        }
        foreach(var w in Bands)
        {
            Check(fermat[w.J]+rank[w.J]==w.Count);
            Console.WriteLine($"J={w.J} Fermat={fermat[w.J]} rank={rank[w.J]}");
        }
    }
}
