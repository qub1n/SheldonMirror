using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (OperatingSystem.IsWindows()) Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Idle;
int limit = args.Length == 0 ? 10_000_000 : int.Parse(args[0]);
if (limit is < 2 or > 100_000_000) throw new ArgumentOutOfRangeException(nameof(limit));
var composite = new bool[limit + 1];
for (int i = 2; i <= limit / i; i++)
    if (!composite[i]) for (int j = i * i; j <= limit; j += i) composite[j] = true;
List<int> primes = [0];
for (int i = 2; i <= limit; i++) if (!composite[i]) primes.Add(i);

long Reverse(int x, int b)
{
    long result = 0;
    while (x != 0) { result = result * b + x % b; x /= b; }
    return result;
}
int[] Digits(int x, int b)
{
    List<int> digits = [];
    while (x != 0) { digits.Add(x % b); x /= b; }
    digits.Reverse();
    return digits.ToArray();
}
Console.WriteLine("base,p,q,n,m,k,r,product,small_gap,large_gap,p_digits,q_digits,n_digits,m_digits");
int root = 1;
for (int m = 2; m < primes.Count; m++)
{
    int q = primes[m];
    while ((root + 1) * (root + 1) <= q) root++;
    // For q with >=3 digits, b <= floor(sqrt(q)).
    for (int b = 2; b <= root && b <= m; b++)
    {
        if (b * b > m && m % b >= m / b) continue;
        if (b * b <= m && (long)b * b * b > m && m % b > m / (b * b)) continue;
        long n = Reverse(m, b);
        if (n < m && Reverse(q, b) == primes[(int)n]) Report(b, (int)n, m);
    }
    // q with two digits implies m has at most two digits. A mirror
    // needs m=e*b+d and n=d*b+e with d<e, hence b=floor(m/e).
    for (int e = 1; e <= m / (root + 1); e++)
    {
        int b = m / e, d = m - e * b;
        if (e >= b || d >= e) continue;
        int n = d * b + e;
        int c = q / b, a = q - c * b;
        if (a > 0 && a < c && (long)a * b + c == primes[n]) Report(b, n, m);
    }
}
void Report(int b, int n, int m)
{
    int p = primes[n], q = primes[m];
    if (Reverse(p, b) != q || Reverse(m, b) != n || n >= m) throw new Exception();
    var digits = Digits(p, b);
    int product = digits.Aggregate(1, (a, v) => a * v);
    string Show(int x) => string.Join(" ", Digits(x, b));
    Console.WriteLine($"{b},{p},{q},{n},{m},{digits.Length},{Digits(m, b).Length},{product},{product - n},{product - m},{Show(p)},{Show(q)},{Show(n)},{Show(m)}");
}
