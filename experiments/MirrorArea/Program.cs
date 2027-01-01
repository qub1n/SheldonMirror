// For the derivation and the sign convention see docs/mirror-area.md.
const int bound = 32, threshold = 10_000, testBase = 120;
var pi = Pi.Value;
bool IsPrime(long x) => pi[x] != pi[x-1];
static bool Distinct(long p,long q,long n,long m) =>
    p != q && p != n && p != m && q != n && q != m && n != m;

// Keep the smaller leading rank digit 1 of the seed, drop the product condition.
var primes = Enumerable.Range(2, 256*256-2).Where(x => IsPrime(x)).Prepend(0).ToArray();
for (int b=3; b<=256; b++)
for (int d=2; d<b && d*b+1<=pi[b*b-1]; d++)
{
    int p=primes[d*b+1], q=primes[b+d];
    if (q<=b || p%b==0 || Reverse(p,b)!=q || !Distinct(p,q,d*b+1,b+d)) continue;
    Console.WriteLine($"rank mirror b={b} p={p} q={q} n={d*b+1} m={b+d} product={Product(p,b)}");
}

// Factor the constants C using a smallest-prime-factor sieve.
const int maxR=2*bound+6, maxH=42*maxR+bound;
const int maxC=bound*bound+bound*maxH*maxR+maxR*maxR*maxR;
var spf=new int[maxC+1];
for (int f=2; f*f<=maxC; f++)
    if (spf[f]==0)
        for (int u=f*f; u<=maxC; u+=f)
            if (spf[u]==0) spf[u]=f;
var divs=new List<int>(512);
void Divisors(int t)
{
    if (t<=0) throw new InvalidOperationException("Zero resultant");
    divs.Clear(); divs.Add(1);
    while (t>1)
    {
        int f=spf[t]==0?t:spf[t], count=divs.Count, power=1;
        do
        {
            power*=f; t/=f;
            for (int j=0; j<count; j++) divs.Add(power*divs[j]);
        } while (t%f==0);
    }
}

static bool Fits(long x,long n)
{
    var (lo,hi)=Bounds.Rank(x);
    return lo<=n && n<=hi;
}

var found=new HashSet<(long b,long a,long c)>();
long strips=0, divisors=0, digits=0, both=0, first=0, pending=0, maxP=0, outside=0;
int hits=0;
for (int abs=1; abs<=bound; abs++)
{
    for (int k=-abs; k<=abs; k+=2*abs)
    for (int R=1; R<=2*Math.Max(k,0)+6; R++)
    for (int H=2*R+1; H<=42*R+Math.Max(k,0); H++)
    {
        // gcd(H,R) divides k = H*i - R*s.
        int g=H, z=R;
        while (z!=0) (g,z)=(z,g%z);
        if (k%g!=0) continue;
        for (int sign=-1; sign<=1; sign+=2)
        {
            int C=k*k+sign*R*(k*H+R*R);
            Divisors(Math.Abs(C));
            strips++;
            divisors+=divs.Count;
            foreach (long d in divs)
            {
                long e=d-sign*R, i=Math.Min(d,e);
                if (i<1) continue;
                long t=H*i-k;
                if (t%R!=0) continue;
                long s=t/R, l=s+H;
                if (s<=i || l>1_000_000_000) continue;
                long a=sign>0 ? l:s, c=sign>0 ? s:l, n=a*c;
                if ((n-e)%d!=0) continue;
                long b=(n-e)/d;
                if (b<=l || b>(Max-s)/l) continue;
                if (b<=testBase && !found.Add((b,a,c))) throw new Exception("Duplicate");
                long p=a*b+c, q=c*b+a, m=e*b+d;
                if (Math.Min(p,q)<threshold || !Distinct(p,q,n,m)) continue;
                digits++;
                if (!Prime(p) || !Prime(q)) continue;
                both++;
                maxP=Math.Max(maxP,p);
                if (p>Limit)
                {
                    outside++;
                    if (abs==1 && args.Contains("--unit"))
                        Console.WriteLine($"unit {b} {p} {q} {n} {m}");
                    var direct=Bounds.Analytic(p);
                    if (direct.Low<=n && n<=direct.High)
                        Console.WriteLine($"pointwise candidate b={b} p={p} n={n}");
                }
                if (!Fits(p,n)) continue;
                first++;
                if (!Fits(q,m)) continue;
                if (p<=Limit && q<=Limit) hits++; else pending++;
                Console.WriteLine($"survivor b={b} p={p} q={q} n={n} m={m} K={sign*k}");
            }
        }
    }
    if (abs==1 || abs==bound)
        Console.WriteLine($"area<={abs} strips={strips} divisors={divisors} digits={digits} primes={both} first={first} hits={hits} pending={pending} maxP={maxP} outside={outside}");
}

// Independent direct oracle for every algebraic point in the same strips.
var oracle=new HashSet<(long b,long a,long c)>();
for (int b=2; b<=testBase; b++)
for (int a=1; a<b; a++)
for (int c=1; c<b; c++)
{
    int d=a*c/b, e=a*c%b;
    if (d<1 || e<1 || d>=a || e>=c || (a-c)*(d-e)<=0) continue;
    int k=Math.Sign(a-c)*(a*e-c*d);
    int R=Math.Abs(d-e), H=Math.Abs(a-c);
    if (k==0 || Math.Abs(k)>bound || R>2*Math.Max(k,0)+6 ||
        H<=2*R || H>42*R+Math.Max(k,0)) continue;
    oracle.Add((b,a,c));
}
if (oracle.Count==0 || !found.SetEquals(oracle)) throw new Exception($"Oracle mismatch {found.Count}/{oracle.Count}");
Console.WriteLine($"oracle equal: {oracle.Count} points for b <= {testBase}");
