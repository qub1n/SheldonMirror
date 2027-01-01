#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// Small independent check of docs/mirror-sieve.md. Run from repository root.
const int limit = 100;
static void Require(bool ok)
{
    if (!ok) throw new InvalidDataException("Sieve or rank mismatch");
}

// Independent reference, including primes at the endpoints.
static bool Prime(int n)
{
    if (n<2) return false;
    for (int i=2;i*i<=n;i++) if (n%i==0) return false;
    return true;
}
int[] rank = new int[limit*limit+1];
for (int i=1;i<rank.Length;i++) rank[i]=rank[i-1]+(Prime(i)?1:0);

int pairs=0, endpoints=0, both=0, solutions=0;
for (int C=3;C<limit;C++)
{
    // The test itself uses only the primes up to the larger digit.
    bool[] crossed = new bool[limit*limit+1];
    int start=0;
    for (int i=2;i<=C;i++)
    {
        if (crossed[i]) continue;
        start++;
        for (int j=i;j<crossed.Length;j+=i) crossed[j]=true;
    }
    int[] survivors=new int[crossed.Length];
    for (int i=C+1;i<crossed.Length;i++)
        survivors[i]=survivors[i-1]+(crossed[i]?0:1);
    for (int b=C+1;b<=limit && b<C*C;b++)
    {
        var u=Enumerable.Range(C+1,b-C-1).Where(i=>!crossed[i]).ToArray();
        var products=new HashSet<int>();
        foreach (int i in u)
        foreach (int j in u)
            if (i<=j) Require(products.Add(i*j));
        (int rankAtX,bool isPrime,int count) Measure(int x)
        {
            int count=products.Count(t=>t<=x);
            int value=start+survivors[x]-count;
            bool isPrime=!crossed[x] && !products.Contains(x);
            Require(value==rank[x] && isPrime==Prime(x));
            endpoints++;
            return (value,isPrime,count);
        }
        for (int A=2;A<C;A++)
        {
            int n=A*C;
            if (n<b) continue;
            int y=A*b+C, x=C*b+A;
            Require(x<C*C*C);
            var low=Measure(y);
            var high=Measure(x);
            pairs++;
            if (!low.isPrime || !high.isPrime) continue;
            both++;
            int m=n%b*b+n/b;
            if ((b,C,A) is (10,7,3) or (32,13,5) or (25,7,4))
                Console.WriteLine($"b={b} Y={y} X={x} S={survivors[y]},{survivors[x]} T={low.count},{high.count} ranks={low.rankAtX},{high.rankAtX} n={n} m={m}");
            foreach (bool reversed in new[]{false,true})
            {
                var (p,q)=reversed?(x,y):(y,x);
                var (np,nq)=reversed?(high.rankAtX,low.rankAtX):(low.rankAtX,high.rankAtX);
                if (np!=n || nq!=m || new HashSet<int>{p,q,n,m}.Count!=4) continue;
                Console.WriteLine($"solution b={b} p={p} q={q}");
                solutions++;
            }
        }
    }
}
Console.WriteLine($"bases<= {limit}, digit pairs={pairs}, endpoints={endpoints}, prime pairs={both}, solutions={solutions}");

// Independently verify the proposed crossing count, including both possible
// signs of the common offset. Neither rank is used to construct the grid.
static void CheckStrip(int b,int a,int c,int expectedShift)
{
    int C=Math.Max(a,c), p=a*b+c, q=c*b+a;
    int x=Math.Max(p,q), y=Math.Min(p,q), n=a*c, m=n%b*b+n/b;
    Require(a>=2 && c>=2 && C<b && n>=b && n%b!=0);
    Require(new HashSet<int>{p,q,n,m}.Count==4 && (p<q)==(n<m));
    var composite=new bool[x+1];
    int initial=0;
    for (int i=2;i<=C;i++)
    {
        if (composite[i]) continue;
        initial++;
        for (int j=i*i;j<=x;j+=i) composite[j]=true;
    }
    int sy=0,sx=0;
    var u=new List<int>();
    for (int v=C+1;v<=x;v++)
    {
        if (composite[v]) continue;
        if (v<b) u.Add(v);
        if (v<=y) sy++;
        sx++;
    }
    int ty=0,tx=0;
    for (int i=0;i<u.Count;i++)
    for (int j=i;j<u.Count;j++)
    {
        int z=u[i]*u[j];
        if (z>x) break;
        Require(!composite[z]);
        composite[z]=true;
        if (z<=y) ty++;
        tx++;
    }
    Require(!composite[x] && !composite[y] && Prime(x) && Prime(y));
    // Independent Eratosthenes sieve. Compare every position, not only the endpoints.
    var reference=new bool[x+1];
    for (int i=2;i<=x/i;i++)
        if (!reference[i])
            for (int j=i*i;j<=x;j+=i) reference[j]=true;
    int np=0,nq=0;
    for (int i=2;i<=x;i++)
    {
        Require(composite[i]==reference[i]);
        if (reference[i]) continue;
        if (i<=p) np++;
        if (i<=q) nq++;
    }
    Require(initial+sy-ty==Math.Min(np,nq) && initial+sx-tx==Math.Max(np,nq));
    Require(tx-ty==sx-sy-Math.Abs(n-m));
    Require(np-n==expectedShift && nq-m==expectedShift);
    Console.WriteLine($"b={b} p={p} q={q} n={n} m={m} ranks={np},{nq} S={sy},{sx} T={ty},{tx} strip={tx-ty} shift={np-n}");
}
CheckStrip(10,7,3,0);
CheckStrip(30,11,17,-118);
CheckStrip(32,29,9,-102);
CheckStrip(715,58,37,2194);
CheckStrip(11601,541,386,221708);
