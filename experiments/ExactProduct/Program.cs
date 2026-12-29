using System.Diagnostics;
using static Numbers;
using static System.Math;

// Independent exact-product experiment. No tolerance or cut on the reversed rank.
if (OperatingSystem.IsWindows()) Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Idle;
int limit = int.Parse(args[0]);
if (limit < 100 || limit > 1_000_000_000) throw new ArgumentOutOfRangeException();
using var output = new StreamWriter(args[1]);
output.WriteLine("base,k,p,q,n_product,m_reverse,pi_q,error");
var timer = Stopwatch.StartNew();
var primes = new List<int>(limit / 16) { 0 };
var composite = new bool[1 << 19];
for (int start = 2; start <= limit; start += composite.Length)
{
    int end = Min(limit + 1, start + composite.Length);
    Array.Clear(composite);
    for (int d = 2; d * d < end; d++)
    {
        if (start == 2 ? composite[d-2] : Pi.Value[d] == Pi.Value[d-1]) continue;
        for (int j = Max(d*d, (start + d - 1)/d*d); j < end; j += d) composite[j-start] = true;
    }
    for (int i = start; i < end; i++) if (!composite[i-start]) primes.Add(i);
}

int count = primes.Count - 1, hits = 0;
Console.WriteLine($"Primes {count} at {timer.Elapsed}");
void Record(int b, int k, int p, int q, int n)
{
    if (p == q || n < b || q == n) return;
    int actual = primes.BinarySearch(q);
    if (actual < 1) return;
    long m = (long)Reverse(n,b);
    if (m == n || m == p || m == q) return;
    if (primes[n] != p || Product(p,b) != n || Reverse(p,b) != q || Reverse(q,b) != p)
        throw new Exception("digit mismatch");
    output.WriteLine($"{b},{k},{p},{q},{n},{m},{actual},{actual-m}");
    hits++;
}

// a,c < b, so both a^2 and c^2 are smaller than the limit. The only
// possible p is the prime at index a*c. It fixes b uniquely.
int top = (int)Sqrt(limit - 1);
for (int a = 1; a <= top; a++)
{
    int last = Min(top, count / a);
    for (int c = 1; c <= last; c++)
    {
        int n = a*c, p = primes[n];
        if ((p-c) % a != 0) continue;
        int b = (p-c)/a;
        if (b <= a || b <= c || b > n || a == c) continue;
        long q = (long)c*b + a;
        if (q <= limit) Record(b, 2, p, (int)q, n);
    }
}
output.Flush();
Console.WriteLine($"K2 {hits} at {timer.Elapsed}");

// Longer representations use the same domain. Enumerate the
// nonzero prefix digits and solve for the last digit by monotonicity.
int cap = limit;
// Odd prime bits. Store the number of primes before each 128-integer block.
ulong[] odd = new ulong[limit / 128 + 1];
int[] before = new int[odd.Length];
for (int i = 2; i <= count; i++)
{
    int v = primes[i];
    odd[v >> 7] |= 1UL << ((v >> 1) & 63);
}
before[0] = 1;
for (int i = 1; i < before.Length; i++)
    before[i] = before[i-1] + System.Numerics.BitOperations.PopCount(odd[i-1]);
int Rank(int v)
{
    if (v < 2) return 0;
    int index = v >> 7;
    int offset = v & 127;
    if (offset == 0) return before[index];
    return before[index] + System.Numerics.BitOperations.PopCount(odd[index] << (63 - ((offset-1) >> 1)));
}
for (int i = 1; i <= count; i += 239)
    if (Rank(primes[i]) != i || Rank(primes[i]-1) != i-1) throw new Exception("rank index");
for (int b = 2; b*b < cap; b++)
{
    if (b % 500 == 0 && b <= 4000) { output.Flush(); Console.WriteLine($"b={b} hits={hits} at {timer.Elapsed}"); }
    int k = 3;
    for (long place = (long)b*b; place < cap; place *= b, k++)
    {
        int w = (int)place;
        int maxDigit = Min(b - 1, (cap - 1) / w);
        int middleMax = 1;
        for (int i = 0; i < k-2; i++) middleMax *= b-1;
        for (int a = 1; a <= maxDigit; a++)
        {
            if ((long)a * middleMax * maxDigit < Rank(a*w)) continue;
            Visit(b, k, w, a*w, a, a, w/b, b, middleMax, maxDigit);
        }
    }
}

void Visit(int b, int k, int w, int p0, int q0, int product, int weight, int back, int maxRest, int maxDigit)
{
    if (p0 >= cap || q0+w > cap || (long)product * maxRest * maxDigit < Rank(p0)) return;
    if (weight > 1)
    {
        int nextMax = maxRest / (b-1);
        long denom = (long)product * nextMax * maxDigit;
        int first = (int)Max(1, (Rank(p0)+denom-1)/denom);
        for (int v = first; v < b; v++)
            Visit(b, k, w, p0+v*weight, q0+v*back, product*v, weight/b, back*b, nextMax, maxDigit);
        return;
    }
    int last = Min(b-1, Min(cap-p0, (cap-q0)/w));
    if (last < 1) return;
    // A solution must have product*c >= pi(p0). If its value falls short
    // of pi(p0+c), jump to the next possible quotient. Check prime jumps.
    int c = Max(1,(Rank(p0)+product-1)/product);
    while (c <= last)
    {
        int rank = Rank(p0+c);
        if (product*c >= rank)
        {
            if (product*c == rank && Rank(p0+c-1) != rank)
                Record(b,k,p0+c,q0+c*w,rank);
            if (product > 1 || product*c > rank) break;
            c++;
        }
        else c = (rank+product-1)/product;
    }
}
Console.WriteLine($"Total {hits} at {timer.Elapsed}");
