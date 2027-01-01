#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// Exact minimax version of the row traversal in src/SheldonMirror/MinimumSkips.cs.
// Separate experiment, no interaction with the service's search ledger.
using System.Numerics;
using System.Diagnostics;
using System.Text.Json;

const int budget=600;
int nMax=args.Length==0 ? 999_999_999 : int.Parse(args[0]);
if (nMax is <5000 or >999_999_999) throw new ArgumentOutOfRangeException();
var timer=Stopwatch.StartNew();
var search=new Rows(nMax,budget);
var found=new List<Point>();
string folder="build/rank-minima";
Directory.CreateDirectory(folder);
string path=$"{folder}/progress-{nMax}-{budget}.json";
int first=2;
if (File.Exists(path))
{
    var state=JsonSerializer.Deserialize<Progress>(File.ReadAllText(path))!;
    first=state.Next;
    found=state.Found;
}
var last=timer.Elapsed;
bool stop=false;
search.Scan(found.Add,first,b=>{
    if ((b&127)!=0 || (timer.Elapsed-last).TotalSeconds<5) return;
    File.WriteAllText(path+".tmp",JsonSerializer.Serialize(new Progress(b+1,found)));
    File.Move(path+".tmp",path,true);
    last=timer.Elapsed;
    Console.WriteLine($"{last.TotalSeconds:F2}s b={b} points={found.Count}");
    stop=last.TotalSeconds>=75;
},()=>stop);
if (stop) { Console.WriteLine("Pending"); return 2; }
var ordered=found.OrderBy(x=>x.Size).ThenBy(x=>x.E).ThenBy(x=>x.B).ThenBy(x=>x.P).ToArray();
if (ordered.Distinct().Count()!=ordered.Length) throw new InvalidDataException("Duplicates");
CheckOracle(ordered,budget);
var lines=ordered.Select(t=>$"{t.B},{t.P},{t.Q},{t.N},{t.M},{t.PiP},{t.PiQ}");
File.WriteAllLines($"{folder}/points-{nMax}.csv",lines.Prepend("base,p,q,n,m,pi_p,pi_q"));
for (int x=10; x<=nMax; x*=10)
{
    var group=ordered.Where(t=>t.Size>=x && t.Size<10*x && t is not {B:10,P:73,Q:37}).ToArray();
    Console.WriteLine($"{x}: {group.Length} {group.MinBy(t=>t.E)}");
}
Console.WriteLine($"Done n={nMax} points={ordered.Length} elapsed={timer.Elapsed}");
return 0;

static void CheckOracle(Point[] hits,int budget)
{
    const int limit=5000;
    var rank=new int[limit+1];
    for (int i=2;i<=limit;i++)
    {
        bool prime=true;
        for (int j=2;j*j<=i;j++) if (i%j==0) {prime=false; break;}
        rank[i]=rank[i-1]+(prime?1:0);
    }
    var expected=new HashSet<Point>();
    for (int p=3;p<=limit;p++)
    {
        if (rank[p]==rank[p-1]) continue;
        for (int b=2;b<p;b++)
        {
            int q=0,n=1,m=0;
            for (int t=p;t>0;t/=b) { q=q*b+t%b; n*=t%b; }
            for (int t=n;t>0;t/=b) m=m*b+t%b;
            if (q<2 || q>limit || rank[q]==rank[q-1] || n==0 ||
                new[]{p,q,n,m}.Distinct().Count()!=4) continue;
            Point z=new(b,p,q,n,m,rank[p],rank[q]);
            if (z.E<=budget) expected.Add(z);
        }
    }
    if (!expected.SetEquals(hits.Where(t=>t.Size<=limit))) throw new InvalidDataException("Oracle");
    Console.WriteLine($"Oracle: {expected.Count} identical points");
}

record Progress(int Next,List<Point> Found);
readonly record struct Point(int B,int P,int Q,int N,long M,int PiP,int PiQ)
{
    public int Size=>Math.Max(P,Q);
    public long E=>Math.Max(Math.Abs(PiP-N),Math.Abs(PiQ-M));
}

sealed class Rows
{
    readonly int limit,budget,ratio;
    readonly ulong[] bits;
    readonly int[] before;

    public Rows(int max,int radius)
    {
        limit=max;
        budget=radius;
        bits=new ulong[(max>>7)+1];
        before=new int[bits.Length];
        // Eratosthenes on odd numbers, one prefix rank per 128 integers.
        Array.Fill(bits,ulong.MaxValue);
        bits[0]&=~1UL;
        for (int p=3;p<=max/p;p+=2)
            if (IsPrime(p))
                for (int j=p*p;j<=max;j+=2*p) bits[j>>7]&=~(1UL<<((j>>1)&63));
        before[0]=1;
        for (int i=1;i<bits.Length;i++) before[i]=before[i-1]+BitOperations.PopCount(bits[i-1]);
        ratio=2;
        for (int x=2;x<=127;x++) ratio=Math.Max(ratio,(x-1)/Rank(x)+1);
        for (int i=1;i<bits.Length;i++) ratio=Math.Max(ratio,((i<<7)+126)/before[i]+1);
        if (max==999_999_999 && Rank(max)!=50_847_534) throw new InvalidDataException("pi");
    }

    int Rank(int x)
    {
        if (x < 2) return 0;
        int i = x >> 7, count = ((x & 127) + 1) >> 1;
        ulong mask = count == 0 ? 0 : ulong.MaxValue >> (64 - count);
        return before[i] + BitOperations.PopCount(bits[i] & mask);
    }

    bool IsPrime(int x) => x == 2 || ((x & 1) != 0 && (bits[x >> 7] & (1UL << ((x >> 1) & 63))) != 0);

    public void Scan(Action<Point> emit, int firstBase, Action<int> completedBase, Func<bool> stop)
    {
        if (firstBase < 2) throw new ArgumentOutOfRangeException(nameof(firstBase));
        int[] forbidden = new int[31624]; // min(b-1, limit/b) < sqrt(10^9)
        for (int b = firstBase; b <= limit / 2; b++)
        {
            // Beyond sqrt(limit) only k=2 remains. Its lower bound increases
            // and its upper bound decreases at every subsequent base.
            if (b > limit / b && Rank(2*b) - budget > (long)(limit/b)*(limit/b)) break;
            ScanBase(b, forbidden, emit);
            completedBase(b);
            if (stop()) break;
        }
    }

    void ScanBase(int b, int[] forbidden, Action<Point> emit)
    {
        // place = b^(k-1). Both outer digits are bounded by limit/place.
        for (int place = b; ; place *= b)
        {
            int high = Math.Min(b-1, limit/place);
            int lastA = high;
            if (place == b)
            {
                // a*b <= ratio*pi(p) <= ratio*(a*high+budget).
                if (b > ratio*high)
                    lastA = (int)Math.Min(high,(long)ratio*budget/(b-ratio*high));
                if (lastA >= 64)
                {
                    int rest = b;
                    for (int r = 2; r*r <= rest; r++)
                    {
                        if (rest%r != 0) continue;
                        for (int j = r; j <= lastA; j += r) forbidden[j] = b;
                        do { rest /= r; } while (rest%r == 0);
                    }
                    if (rest > 1)
                        for (int j = rest; j <= lastA; j += rest) forbidden[j] = b;
                }
            }
            for (int a = place == b ? 2 : 1; a <= lastA; a++)
            {
                if (place == b && lastA >= 64 ? forbidden[a] == b : Gcd(a,b) != 1) continue;
                int start = a*place;
                int floor = Math.Max(b, Rank(start)-budget);
                if (place == b)
                {
                    // Fixed leading digit. The product strip eliminates e.
                    Row(b, place, start, a, a, high, floor, emit);
                }
                else
                {
                    // Factor off the outer digits. A middle block of width w
                    // has digit product at most w, even before removing zeros.
                    Middle(b, place, place/b, start, a, a, high, floor, emit);
                }
            }
            if (place > limit/b) break;
        }
    }

    static int Gcd(int a, int b)
    {
        while (a != 0) (a,b) = (b%a,a);
        return b;
    }

    void Middle(int b, int place, int width, int prefix, int reversed, int factor,
                int high, int floor, Action<Point> emit)
    {
        if (prefix >= limit || (long)factor*width*high < floor) return;
        int next = width/b;
        long unit = (long)factor*next*high;
        int minDigit = (int)((floor-1)/unit+1);
        int end = Math.Min(b-1, (limit-prefix-1)/width);
        for (int d = minDigit; d <= end; d++)
        {
            int left = prefix+d*width, right = reversed+d*(place/width);
            if (next == 1)
                Row(b, place, left, right, factor*d, high, Math.Max(b,Rank(left)-budget), emit);
            else
                Middle(b, place, next, left, right, factor*d, high, floor, emit);
        }
    }

    void Row(int b, int place, int prefix, int reversed, int factor,
             int high, int floor, Action<Point> emit)
    {
        if (factor < 2) return;
        int lo = (floor-1)/factor+1;
        int hi = Math.Min(high, Math.Min(limit-prefix,(limit-reversed)/place));
        if (lo > hi) return;
        // Both signs are allowed. (factor-1)c <= pi(prefix)+budget.
        hi=Math.Min(hi,(Rank(prefix)+budget)/(factor-1));
        for (int c=lo;c<=hi;c++)
        {
            int p=prefix+c, q=c*place+reversed;
            if (p==q || !IsPrime(p) || !IsPrime(q)) continue;
            int n=factor*c,i=Rank(p);
            if (Math.Abs(i-n)>budget) continue;
            long m=0;
            for (int t=n;t>0;t/=b) m=m*b+t%b;
            if (n==q || m==n || m==p || m==q) continue;
            int j=Rank(q);
            if (Math.Abs(j-m)<=budget) emit(new(b,p,q,n,m,i,j));
        }
    }
}
