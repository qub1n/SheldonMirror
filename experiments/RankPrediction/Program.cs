using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (OperatingSystem.IsWindows()) Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Idle;
// Target asymmetric mirrors beyond the original survey. This experiment
// does not require the digit product and is independent of the service.
bool survey = args.Contains("--bases");
int limit = survey ? 400_000_001 : 1_500_000_000;
int[] primes = new int[survey ? 22_000_000 : 80_000_000];
int count = 0;
bool[] block = new bool[1 << 19];
for (int first = 2; first < limit; first += block.Length)
{
    int end = Math.Min(limit, first + block.Length);
    Array.Clear(block);
    for (int p = 2; p <= end / p; p++)
    {
        if (first == 2 && block[p - first]) continue;
        int start = Math.Max(p * p, (first + p - 1) / p * p);
        for (int x = start; x < end; x += p) block[x - first] = true;
    }
    for (int i = first; i < end; i++) if (!block[i - first]) primes[++count] = i;
}
if (survey)
{
    // Independent enumeration from reversed rank pairs, tiled to keep
    // accesses to both the rank matrix and its transpose local.
    Console.WriteLine("base,p,q,n,m");
    int last = 0;
    for (int b = 2; b <= 40000; b++)
    {
        while (last<count && primes[last+1]<(long)b*b) last++;
        int top=last/b;
        const int tile=64;
        for(int row=1;row<=top;row+=tile)
        for(int col=1;col<=row;col+=tile)
        for(int e=row;e<=Math.Min(row+tile-1,top);e++)
        {
            int end=Math.Min(Math.Min(col+tile,e),last-e*b+1);
            for(int d=col;d<end;d++)
            {
                int m=e*b+d,n=d*b+e;
                int q=primes[m],p=primes[n];
                if ((p+q)%(b+1)!=0) continue;
                if (q/b==p%b && p/b==q%b)
                    Console.WriteLine($"{b},{p},{q},{n},{m}");
            }
        }
    }
    return;
}
Console.WriteLine($"sieve {count} primes");
for (int b = 21000; b <= 45000; b++)
{
    for (int e = 900; e <= count / b; e++)
    {
        int offset = e * b;
        if (primes[offset] / b >= b) break;
        int top = Math.Min(e / 5, count - offset);
        for (int d = 1; d <= top; d++)
        {
            int q = primes[offset + d], c = q / b, a = q - c * b;
            if (c >= b) break;
            if (a <= 0 || a >= c || a > 22 * (d + 1)) continue;
            int n = d * b + e, p = primes[n];
            if (a * b + c != p) continue;
            double prediction = c / ((double)a / d + Math.Log((double)c / a));
            Console.WriteLine($"b={b} a={a} c={c} d={d} e={e} p={p} q={q} n={n} m={offset + d} prediction={prediction:R}");
            if (Math.Abs(prediction - e) > 0.50001) return;
        }
    }
}
