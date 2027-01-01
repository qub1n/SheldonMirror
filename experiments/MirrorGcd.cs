#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// dotnet run --file experiments/MirrorGcd.cs
// Uses the frozen input verified separately by UniquenessSynthesis --audit-mirrors.
using System.Globalization;
using System.Numerics;

static long G(long a,long b) => (long)BigInteger.GreatestCommonDivisor(a,b);
static long LargestFactor(long x)
{
    long last = 1;
    for (long j=2; j<=x/j; j+=j==2?1:2)
        while (x%j==0) { last=j; x/=j; }
    return Math.Max(last,x);
}
static void Require(bool ok)
{
    if (!ok) throw new InvalidDataException("Mirror or arithmetic mismatch");
}
// Dusart 6.9 (6.5)-(6.7). Compute outer integer bounds without floating point.
static (long Low,long High) Band(long x)
{
    const int h=128;
    BigInteger j=BigInteger.Pow(x,h).GetBitLength()-1;
    BigInteger v=h*1_000_000, l=693147*j, r=693148*(j+1);
    static long Ceil(BigInteger a,BigInteger b) => (long)((a+b-1)/b);
    long low=x<=599 ? 1 : Ceil(x*v*(r+v),r*r);
    long high=(long)(x*v*(10000*l+12762*v)/(10000*l*l));
    if(x>5393) low=Math.Max(low,Ceil(x*v,r-v));
    if(x>60184) high=Math.Min(high,(long)(x*v/(l-11*v/10)));
    if(x>88783) low=Math.Max(low,Ceil(x*v*(r*r+v*r+2*v*v),r*r*r));
    if(x>2953652287) high=Math.Min(high,(long)(x*v*(1000*l*l+1000*v*l+2334*v*v)/(1000*l*l*l)));
    return (low,high);
}
// Certify log(x)<24.062803 and then li(x)<1,225,560,426 at the one
// remaining unconfirmed point. All series terms are bounded outwards.
static void CheckLi()
{
    BigInteger scale=BigInteger.Pow(10,18), num=scale, den=1, lower=scale, upper=6*scale;
    for (int k=1; k<=89; k++)
    {
        num*=24062803;
        den*=1000000*k;
        lower+=num/den;
        upper+=(num+den*k-1)/(den*k);
    }
    // At k >= 89 ratios of successive terms are < 1/3, so the remaining
    // sum is smaller than the last included term. gamma+log(24.062803)<6.
    upper+=(num+den*89-1)/(den*89);
    Require(lower>28206059989L*scale && upper<1225560426L*scale);
}
// Small frozen sample only. The certificate uses b,p,q. The stored ranks are
// checked afterwards, independently of the projection test.
static void MultipleBounds(string[] rows)
{
    static long Floor(long x,long y) => x/y - (x%y<0 ? 1 : 0);
    static IEnumerable<long> Divisors(long x)
    {
        for(long j=1;j<=x/j;j++)
            if(x%j==0)
            {
                yield return j;
                if(j!=x/j) yield return x/j;
            }
    }
    static (long lo,long hi,long left,long right) Box(long b,long p,long q)
    {
        long a=p/b,c=p%b, gap=Math.Abs(c-a)/3;
        var (L,H)=Band(p);
        var (U,V)=Band(q);
        long lo=Math.Max(1,L/b), hi=Math.Min(a/2,H/b);
        long left=Math.Max(1,U/b), right=Math.Min(c/2,V/b);
        var (minDiff,maxDiff)=c>a ? (1L,gap) : (-gap,-1L);
        while(true)
        {
            var old=(lo,hi,left,right);
            lo=Math.Max(lo,Math.Max(-Floor(right-L,b),Math.Max(U-b*right,left-maxDiff)));
            hi=Math.Min(hi,Math.Min(Floor(H-left,b),Math.Min(V-b*left,right-minDiff)));
            left=Math.Max(left,Math.Max(-Floor(hi-U,b),Math.Max(L-b*hi,lo+minDiff)));
            right=Math.Min(right,Math.Min(Floor(V-lo,b),Math.Min(H-b*lo,hi+maxDiff)));
            Require(lo<=hi && left<=right);
            if(old==(lo,hi,left,right)) return old;
        }
    }
    int[] limits=[1,2,8,32,128,512,1024,2048];
    int[] all=new int[limits.Length], coprime=new int[limits.Length];
    int total=0,unit=0,exact=0,exactUnit=0;
    foreach(string row in rows)
    {
        var data=Array.ConvertAll(row.Split(','),long.Parse);
        long b=data[0],x=data[1],y=data[2];
        if(x<b || y>=b*b) continue;
        Require(x<y && x%b*b+x/b==y);
        foreach(var (p,q,n) in new[]{(x,y,data[3]),(y,x,data[4])})
        {
            long a=p/b,c=p%b,A=Math.Min(a,c),w=a*c;
            Require(G(a,c)==1);
            bool isUnit=G(w,b+1)==1;
            total++;
            if(isUnit) unit++;
            var (lo,hi,left,right)=Box(b,p,q);
            int needed=0;
            bool possible=false;
            foreach(long h in from f in Divisors(a) from t in Divisors(c) where f*t>=A select f*t)
            {
                int j=1;
                for(;j<=limits[^1];j++)
                {
                    long r=(j*b+h/2)%h-h/2;
                    long low=Math.Min(r*lo,r*hi)+j*left, high=Math.Max(r*lo,r*hi)+j*right;
                    if(Floor(low-1,h)==Floor(high,h)) break;
                }
                needed=Math.Max(needed,j);
                // Exact count in the rectangle, independently checked by direct enumeration.
                long count=0, direct=0;
                for(long i=lo;i<=hi;i++)
                {
                    count+=(i*b+right)/h-(i*b+left-1)/h;
                    for(long k=left;k<=right;k++)
                        if((i*b+k)%h==0) direct++;
                }
                Require(count==direct && (count==0 || j>limits[^1]));
                possible|=count!=0;
            }
            Require(n/b>=lo && n/b<=hi && n%b>=left && n%b<=right);
            Require(possible || G(n,w)<A);
            for(int i=0;i<limits.Length;i++)
                if(needed<=limits[i]) { all[i]++; if(isUnit) coprime[i]++; }
            if(!possible) { exact++; if(isUnit) exactUnit++; }
            else Console.WriteLine($"Box survivor b={b} p={p} D={G(w,b+1)}");
        }
    }
    Console.WriteLine($"Sample={total} D=1 subset={unit}");
    for(int i=0;i<limits.Length;i++)
        Console.WriteLine($"T={limits[i]} excluded={all[i]} subset={coprime[i]}");
    Console.WriteLine($"Exact rectangle excluded={exact} subset={exactUnit}");
}
bool multiples=args is ["--multiples"];
bool extend=multiples || args is ["--min"];
var original = File.ReadLines("data/mirrors.csv").Skip(1).ToHashSet();
var file=extend?"mirror-gcd-extended.csv":"mirror-gcd-all.csv";
var all = File.ReadLines("experiments/UniquenessSynthesis/"+file).Skip(1).ToArray();
if(extend) CheckLi();
Require(all.Distinct().Count()==all.Length && original.IsSubsetOf(all));
if(multiples) { MultipleBounds(all); return; }
foreach (string sample in new[]{"archive","additional","combined"})
{
    int rows=0, pairs=0, unit=0, high=0, highUnit=0, first=0, last=0;
    int minFailures=0, weightedFailures=0, certified=0, minCertified=0;
    int grid=0,possible=0,excluded=0;
    int survivors=0,afterLi=0;
    var fractions = new List<double>();
    (long top,long bottom,long prime) peak=(0,1,0);
    foreach (string row in all)
    {
        if (sample!="combined" && original.Contains(row)!=(sample=="archive")) continue;
        rows++;
        var r=Array.ConvertAll(row.Split(','),long.Parse);
        long b=r[0],x=r[1],y=r[2],u=r[3],v=r[4];
        if (x<b || y>=b*b) continue;
        Require(x<y && x%b*b+x/b==y && u>=b && u%b*b+u/b==v);
        ++pairs;
        long minus=G(y-x,v-u), plus=G(y+x,v+u);
        Require(minus%(b-1)==0 && plus%(b+1)==0);
        long s=minus/(b-1),t=plus/(b+1), weight=s*t;
        if (weight==1) unit++;
        foreach (var (p,n) in new[]{(x,u),(y,v)})
        {
            long a=p/b,c=p%b,d=n/b,e=n%b,w=a*c,g=G(w,n),factor=LargestFactor(n);
            Require(a>1 && c>1 && G(a,c)==1 && s==G(a-c,d-e) && t==G(a+c,d+e));
            Require(G(w,weight)==1 && g==G(n,a)*G(n,c));
            if (n%a==0) first++;
            if (n%c==0) last++;
            if (a>22*d) { high++; if (weight==1) highUnit++; }
            if (g>=Math.Min(a,c)) minFailures++;
            if (g*weight>=b) weightedFailures++;
            if(sample=="combined")
            {
                var (L,H)=Band(p);
                var (U,V)=Band(p==x?y:x);
                int count=0;
                bool sawTrue=false;
                for(long i=Math.Max(1,L/b);i<=Math.Min(H/b,a/2);++i)
                for(long j=Math.Max(1,U/b);j<=Math.Min(V/b,c/2);++j)
                {
                    if ((i-j)*(a-c)<=0) continue;
                    long nn=i*b+j,mm=j*b+i;
                    if(nn<L || nn>H || mm<U || mm>V) continue;
                    grid++;
                    if(i==d && j==e) sawTrue=true;
                    long gg=G(w,nn),ss=G(a-c,i-j),tt=G(a+c,i+j);
                    if(extend && gg>=Math.Min(a,c))
                    {
                        survivors++;
                        Console.WriteLine($"Min witness b={b} p={p} i={i} j={j} g={gg} candidate rank={nn}");
                        if(p!=28206059989L || nn<1225560426L)
                        {
                            afterLi++;
                            Require(b==10 && x==37 && y==73 && nn==n);
                        }
                    }
                    if ((Int128)gg*ss*tt<b) continue;
                    long period=gg*ss*tt/G(ss,tt);
                    Require(2*period>=b && 2*j<b);
                    Require((nn%gg)==0 && (i-j)%ss==0 && (i+j)%tt==0);
                    count++;
                    Console.WriteLine($"Band witness b={b} p={p} i={i} j={j} g={gg} s={ss} t={tt} rank errors={nn-n},{mm-(p==x?v:u)}");
                }
                Require(sawTrue);
                possible+=count;
                if(count==0) excluded++;
            }
            if (w%factor!=0 && (Int128)factor*b>(Int128)n*weight)
            {
                Require(g*weight<b);
                certified++;
            }
            if (w%factor!=0 && factor*Math.Min(a,c)>n)
            {
                Require(g<Math.Min(a,c));
                minCertified++;
            }
            if (b==10 && x==37 && y==73) continue;
            if (p==x) fractions.Add((a-1)*(c-1)/(double)w);
            if ((Int128)g*weight*peak.bottom>(Int128)peak.top*b) peak=(g*weight,b,p);
        }
    }
    fractions.Sort();
    double median=(fractions[fractions.Count/2]+fractions[(fractions.Count-1)/2])/2;
    Console.WriteLine($"{sample}: rows={rows} pairs={pairs} unit={unit} high={high} highUnit={highUnit}");
    Console.WriteLine($"a|n={first} c|n={last} g>=min={minFailures} g*s*t>=b={weightedFailures}");
    Console.WriteLine($"largest-prime certificates: min={minCertified}, weighted={certified}, peak outside control={peak}");
    Console.WriteLine("Median fraction outside control: "+median.ToString("P6",CultureInfo.InvariantCulture));
    if(sample=="combined") Console.WriteLine($"Grid={grid} possible={possible} excluded orientations={excluded}");
    if(extend && sample=="combined")
    {
        Console.WriteLine($"Min inequality: grid={grid}, possible={survivors}, after Li={afterLi}");
        Require(afterLi==2 && minFailures==2);
    }
}
