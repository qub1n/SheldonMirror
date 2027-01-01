#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// dotnet run --file experiments/ClosestNeighborhood.cs
// Local, closed cube centered on the candidate selected by the tray's relative score.
// Compare all prime pairs in the cube by max absolute rank error.
using System.Diagnostics;

const long b=107_617_773, a=3_558_727, c=3_306_620, radius=1000;
const long limit=535_833_618;
static long PrimeCount(long x)
{
    using var p=Process.Start(new ProcessStartInfo(Path.GetFullPath("build/pc/primecount.exe"))
    {
        UseShellExecute=false, CreateNoWindow=true, RedirectStandardOutput=true,
        ArgumentList={x.ToString(System.Globalization.CultureInfo.InvariantCulture),"-t2","--deleglise-rivat"}
    }) ?? throw new InvalidOperationException();
    var output=p.StandardOutput.ReadToEnd();
    p.WaitForExit();
    if (p.ExitCode!=0) throw new InvalidDataException("primecount failed");
    return long.Parse(output.Trim(),System.Globalization.CultureInfo.InvariantCulture);
}
static void Require(bool ok)
{
    if (!ok) throw new InvalidDataException("Check failed");
}

long bl=b-radius,bh=b+radius,al=a-radius,ah=a+radius,cl=c-radius,ch=c+radius;
long pl=PrimeCount(al*bl+cl)-limit,ph=PrimeCount(ah*bh+ch)+limit;
long ql=PrimeCount(cl*bl+al)-limit,qh=PrimeCount(ch*bh+ah)+limit;
long dl=pl/bh,dh=ph/bl,el=ql/bh,eh=qh/bl;
// All digits are legal; rank targets have two digits. The reversed orientation
// would have product bigger than every possible pi(Q) plus the tolerance.
Require(ah<bl && ch<al && al*cl>qh && al*cl>=bh && ah*ch<bl*bl);
Require(dl>0 && el>0 && eh<dl && dh<bl);
Console.WriteLine($"N in [{pl},{ph}], M in [{ql},{qh}], D in [{dl},{dh}], E in [{el},{eh}]");

// Exact trial division using precomputed primes up to sqrt(Pmax).
long largest=ah*bh+ch;
int bound=(int)Math.Sqrt(largest);
while ((long)bound*bound<largest) bound++;
var composite=new bool[bound+1];
var primes=new List<int>();
for (int i=2;i<=bound;i++)
{
    if (composite[i]) continue;
    primes.Add(i);
    if (i<=bound/i)
        for (int j=i*i;j<=bound;j+=i) composite[j]=true;
}
bool BothPrime(long x,long y)
{
    Require(x<=largest && x>y && y>bound);
    foreach (long r in primes)
    {
        if (r*r>x) break;
        if (x%r==0 || y%r==0) return false;
    }
    return true;
}

var results=new List<(long worst,long B,long A,long C,long dp,long dq)>();
int candidates=0,pairs=0;
// Iterate both digits and invert N=D*B+E. Since 0<E<D here, B=N/D and E=N%D.
for (long A=al;A<=ah;A++)
for (long C=cl;C<=ch;C++)
{
    long N=A*C;
    if (N<pl || N>ph) continue;
    long low=Math.Max(dl,(N-eh+bh-1)/bh),high=Math.Min(dh,(N-el)/bl);
    for (long D=low;D<=high;D++)
    {
        long B=N/D,E=N%D;
        if (B<bl || B>bh || E<el || E>eh) continue;
        Require(N/B==D && N%B==E);
        long M=E*B+D;
        if (M<ql || M>qh) continue;
        candidates++;
        long P=A*B+C,Q=C*B+A;
        if (!BothPrime(P,Q)) continue;
        pairs++;
        long dp=PrimeCount(P)-N,dq=PrimeCount(Q)-M;
        long worst=Math.Max(Math.Abs(dp),Math.Abs(dq));
        if (worst<=limit) results.Add((worst,B,A,C,dp,dq));
    }
}
results.Sort();
Console.WriteLine($"Cube={(2*radius+1)*(2*radius+1)*(2*radius+1)} candidates={candidates} prime pairs after bounds={pairs}");
foreach (var entry in results) Console.WriteLine(entry);
Require(results.Count==2 && results[0]==(232371,b,a,c,-8898,-232371)
    && results[1]==(limit,b-520,a-67,c+137,-limit,333821604));
