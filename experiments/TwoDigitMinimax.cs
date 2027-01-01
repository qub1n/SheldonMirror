#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// dotnet run --file experiments/TwoDigitMinimax.cs
// Minimize max(|pi(p)-ac|, |pi(q)-reverse(ac)|), allowing either sign.
const int bound=9_999_999, budget=200;
bool[] composite=new bool[bound+1];
composite[0]=composite[1]=true;
for (int i=2;i<=bound/i;i++)
    if (!composite[i])
        for (int j=i*i;j<=bound;j+=i) composite[j]=true;
var primes=new List<int>{0};
var rank=new int[bound+1];
for (int i=2;i<=bound;i++)
{
    if (!composite[i]) primes.Add(i);
    rank[i]=primes.Count-1;
}

IEnumerable<(int b,int p,int q,int n,int m)> Candidates(int limit,bool brute)
{
    for (int a=2;a<=limit/a;a++)
    for (int c=2;c<=limit/c;c++)
    {
        int n=a*c;
        if (a==c || (!brute && n>rank[limit]+budget)) continue;
        int lo=Math.Max(a,c)+1, hi=Math.Min(n,Math.Min((limit-c)/a,(limit-a)/c));
        if (!brute)
        {
            lo=Math.Max(lo,(primes[Math.Max(1,n-budget)]-c+a-1)/a);
            hi=Math.Min(hi,(primes[Math.Min(rank[limit],n+budget)]-c)/a);
        }
        for (int b=lo;b<=hi;b++)
        {
            int p=a*b+c,q=c*b+a;
            if (composite[p] || composite[q]) continue;
            long rev=(long)(n%b)*b+n/b;
            if (rev==n || rev==p || rev==q) continue;
            if (Math.Abs(rank[p]-n)>budget || Math.Abs(rank[q]-rev)>budget) continue;
            yield return (b,p,q,n,(int)rev);
        }
    }
}
var oracle=Candidates(5000,true).ToHashSet();
if (!oracle.SetEquals(Candidates(5000,false))) throw new InvalidDataException();
Console.WriteLine($"Oracle (limit=5000): {oracle.Count}");
var hits=Candidates(bound,false).ToArray();
for (int start=10;start<=bound;start*=10)
{
    var segment=hits.Where(t=>start<=Math.Max(t.p,t.q) && Math.Max(t.p,t.q)<10*start)
        .Select(t=>(t.b,t.p,t.q,t.n,t.m,dp:rank[t.p]-t.n,dq:rank[t.q]-t.m))
        .OrderBy(t=>Math.Max(Math.Abs(t.dp),Math.Abs(t.dq))).ToArray();
    if (segment.Length==0) Console.WriteLine($"{start}: >{budget}");
    else Console.WriteLine($"{start}: {segment[0]}");
}
