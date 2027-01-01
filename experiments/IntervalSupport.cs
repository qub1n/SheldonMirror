#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// dotnet run --file experiments/IntervalSupport.cs -- maxBase [base a c] ...
// Small verification only. The interval calculation never reads the reference ranks.
if (args.Length < 1 || args.Length % 3 != 1)
    throw new ArgumentException("Expected maxBase followed by optional triples b a c.");
int limit = int.Parse(args[0]);
int max = limit * limit;
var examples = new List<(int b,int a,int c)>();
for (int i=1;i<args.Length;i+=3)
{
    int b=int.Parse(args[i]), a=int.Parse(args[i+1]), c=int.Parse(args[i+2]);
    if (b<2 || a<2 || c<2 || a>=b || c>=b) throw new ArgumentException("Invalid digits");
    max=Math.Max(max,Math.Max(a,c)*b+Math.Min(a,c));
    examples.Add((b,a,c));
}
static void Require(bool ok)
{
    if (!ok) throw new InvalidDataException("Interval support check failed.");
}

// Independent Eratosthenes oracle.
var composite=new bool[max+1];
for (int i=2;i<=max/i;i++)
    if (!composite[i])
        for (int j=i*i;j<=max;j+=i) composite[j]=true;
var rank=new int[max+1];
for (int i=2;i<=max;i++) rank[i]=rank[i-1]+(composite[i]?0:1);

static (int w,int hidden,int D,int lo,int hi) Recover(int y,int x)
{
    int h=x-y;
    Require(x>y && (long)(h+1)*(h+1)>x);
    int[] residual=new int[h];
    bool[] crossed=new bool[h], seen=new bool[y+1];
    for (int i=1;i<h;i++) residual[i]=y+i;
    // Factor only the open interval. Small trial divisors arise from a local sieve.
    int root=1;
    while (root+1<=x/(root+1)) root++;
    bool[] excluded=new bool[root+1];
    for (int t=2;t<=root;t++)
    {
        if (excluded[t]) continue;
        if (t<=root/t)
            for (int j=t*t;j<=root;j+=t) excluded[j]=true;
        for (int i=t-y%t;i<h;i+=t)
        {
            seen[t]=crossed[i]=true;
            while (residual[i]%t==0) residual[i]/=t;
        }
    }
    int D=1; // x itself
    for (int i=1;i<h;i++)
    {
        if (!crossed[i]) { D++; continue; }
        if (residual[i]>1 && residual[i]<=y) seen[residual[i]]=true;
    }
    int w=seen.Count(t=>t);
    // Sieve the missing intervals using only factors recovered from the interior.
    bool[] multiple=new bool[y+1];
    for (int t=2;t<=y/t;t++)
        if (seen[t])
            for (int j=t*t;j<=y;j+=t) multiple[j]=true;
    int hidden=0, hi=0, lo=h<y?1:0;
    for (int k=1;k<=(y-1)/h;k++)
    {
        int left=x/(k+1), right=y/k;
        hi+=(right+1)/2-(left+1)/2;
        for (int r=left+1;r<=right;r++)
        {
            Require(!seen[r] && r>h);
            if (!multiple[r]) hidden++;
        }
    }
    Require(lo<=hidden && hidden<=hi);
    return (w,hidden,D,lo,hi);
}
int tested=0, matches=0, rejected=0, exact=0;
bool Check(int b,int a,int c,bool show)
{
    int p=a*b+c, q=c*b+a, n=a*c;
    if (a==c || n<b || composite[p] || composite[q]) return false;
    long m=(long)(n%b)*b+n/b;
    if (n==m || m==p || m==q) return false;
    int y=Math.Min(p,q), x=Math.Max(p,q);
    long u=p<q?n:m, v=p<q?m:n;
    var (w,hidden,D,lo,hi)=Recover(y,x);
    Require(w+hidden==rank[y] && w+hidden+D==rank[x]);
    long lower=Math.Max(Math.Max(0L,(Math.Abs(D-(v-u))+1)/2),
        Math.Max(Math.Max(w+lo-u,u-w-hi),Math.Max(w+D+lo-v,v-w-D-hi)));
    long error=Math.Max(Math.Abs(rank[y]-u),Math.Abs(rank[x]-v));
    Require(lower<=error);
    if (show)
        Console.WriteLine($"b={b} Y={y} X={x} u={u} v={v} D={D} w={w} hidden={hidden} lower={lower} E={error}");
    else
    {
        tested++;
        if (D==v-u) matches++;
        if (lower>0) rejected++;
        if (error==0) exact++;
    }
    return true;
}
for (int b=2;b<=limit;b++)
    for (int a=2;a<b;a++)
        for (int c=2;c<b;c++) Check(b,a,c,false);
Console.WriteLine($"b<={limit} tested={tested} differenceMatched={matches} lowerPositive={rejected} exact={exact}");
foreach (var (b,a,c) in examples) Require(Check(b,a,c,true));
