using System.Diagnostics;
using System.Numerics;
using static System.Math;
using static Numbers;

Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Idle;
long start = long.Parse(args[0]), end = long.Parse(args[1]);
int workers = int.Parse(args[2]);
if (start < 0 || end <= start || end > 10_000_000_000_000 || workers < 1)
    throw new ArgumentException();
const int span = 1 << 23;
// Sieve whole aligned blocks, but emit only p in [start, end).
long origin = start / span * span;
long blocks = (end - origin + span - 1) / span;
var timer = Stopwatch.StartNew();
var factors = new List<int>();
var composite = new bool[(int)Sqrt(end) + 2];
for (int i = 3; i < composite.Length; i += 2)
{
    if (composite[i]) continue;
    factors.Add(i);
    if ((long)i*i < composite.Length)
        for (int j = i*i; j < composite.Length; j += 2*i) composite[j] = true;
}
long Count(long x)
{
    if (x == 0) return 0;
    using var proc = Process.Start(new ProcessStartInfo(args[3], $"{x} -t1")
        { RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true })!;
    string result = proc.StandardOutput.ReadToEnd();
    proc.WaitForExit();
    if (proc.ExitCode != 0) throw new Exception(result);
    return long.Parse(result);
}
using var output = new StreamWriter(args[4]) { AutoFlush = true };
int hits = 0, done = 0;
Parallel.For(0, workers, id =>
{
    long lo = origin + blocks*id/workers*span;
    long stop = Min(end, origin + blocks*(id+1)/workers*span);
    if (lo >= stop) return;
    long total = lo == 0 ? 1 : Count(lo);
    var bits = new ulong[span/128];
    var ranks = new long[bits.Length];
    long hi = 0, initial = 0;
    // Each word stores odd prime flags for 128 consecutive integers.
    // Prefixes below the block only need a lower bound for p in this block.
    long Rank(long x)
    {
        if (x < lo) return initial;
        int offset = (int)(x-lo);
        int i = offset >> 7;
        return ranks[i] + BitOperations.PopCount(bits[i] & ((1UL << ((offset & 127)/2)) - 1))
            + ((offset & 1) == 1 ? (long)((bits[i] >> ((offset & 127)/2)) & 1) : 0);
    }
    void Visit(int b, int k, long prefix, long prod, long place, long remaining)
    {
        long lowRank = Rank(prefix);
        if (prod * remaining < lowRank) return;
        // prod*c - pi(prefix+c) is nondecreasing. When negative we can
        // jump to ceil(pi(prefix+c)/prod) without skipping an equality.
        if (place == 1)
        {
            long last = Min(b-1, hi-1-prefix);
            long c = Max(Max(1,lo-prefix), (lowRank+prod-1)/prod);
            while (c <= last)
            {
                long p = prefix+c, n = Rank(p);
                if (prod*c < n) { c = (n+prod-1)/prod; continue; }
                if (prod*c > n) return;
                if (p >= start && n >= b && (p&1) != 0 && Rank(p-1) < n)
                {
                    long q = (long)Reverse(p,b), m = (long)Reverse(n,b);
                    if (q != p && q != n && m != n && m != p && m != q && Prime(q))
                    {
                        if (Product(p,b) != n || !Prime(p)) throw new Exception();
                        lock (output) { output.WriteLine($"{b},{k},{p},{q},{n},{m}"); hits++; }
                    }
                }
                if (prod > 1) return;
                c++;
            }
            return;
        }
        long next = remaining/(b-1);
        long denom = prod*next;
        int first = (int)Max(Max(1,(lo-prefix)/place), (lowRank+denom-1)/denom);
        long lastDigit = Min(b-1,(hi-1-prefix)/place);
        for (int d = first; d <= lastDigit; d++)
            Visit(b,k,prefix+d*place,prod*d,place/b,next);
    }
    for (; lo < stop; lo += span)
    {
        hi = Min(stop,lo+span);
        initial = total;
        Array.Fill(bits,ulong.MaxValue);
        if (lo == 0) bits[0]--;
        foreach (int d in factors)
        {
            if ((long)d*d >= hi) break;
            long first = Max((long)d*d, (lo+d-1)/d*d);
            if ((first&1)==0) first += d;
            for (int j = (int)((first-lo)/2); j < span/2; j += d)
                bits[j>>6] &= ~(1UL << (j&63));
        }
        for (int i=0; i<bits.Length; i++)
        {
            ranks[i]=total;
            total += BitOperations.PopCount(bits[i]);
        }
        for (int b=2; (long)b*b*b < hi; b++)
        {
            long place=(long)b*b*b, rem=(long)(b-1)*(b-1)*(b-1);
            for (int k=4; place < hi; k++, place*=b, rem*=b-1)
            {
                if (place*b <= lo) continue;
                long last=Min(b-1,(hi-1)/place);
                for (long a=Max(1,lo/place); a<=last; a++)
                    Visit(b,k,a*place,a,place/b,rem);
            }
        }
        if (hi == stop && Rank(hi-1) != Count(hi-1)) throw new Exception("rank");
        if (Interlocked.Increment(ref done)%500==0)
            Console.WriteLine($"{done}/{blocks} hits={hits} {timer.Elapsed}");
    }
});
Console.WriteLine($"Total {hits} at {timer.Elapsed}");
