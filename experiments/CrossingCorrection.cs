#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// dotnet run --file experiments/CrossingCorrection.cs
// Bounded verification for docs/crossing-sieve-bound.md. No search ledger.
using static System.Math;

static void Require(bool ok, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(ok))] string? check = null)
{
    if (!ok) throw new InvalidDataException($"Crossing bound mismatch: {check}");
}

static long Root(long n)
{
    long lo = 0, hi = n + 1;
    while (hi - lo > 1)
    {
        long m = lo + (hi - lo) / 2;
        if (m <= n / m) lo = m;
        else hi = m;
    }
    return lo;
}

static bool Unit(long x, int w)
{
    long y = w;
    while (y != 0) (x, y) = (y, x % y);
    return x == 1;
}

// Original triangular count with a variable lower cutoff for both factors.
static long F(long h, long t, int w)
{
    if (t < 2 * h) return 0;
    long total = 0;
    for (long u = h; u < h + w; u++)
    {
        if (!Unit(u, w)) continue;
        if (t >= 2*u) total += 1 + (t - 2*u) / (2*w);
        for (long v = h; v < h + w && u + v <= t; v++)
        {
            if (!Unit(v, w)) continue;
            long k = (t - u - v) / w;
            total += (k + 1) * (k + 2) / 2;
        }
    }
    Require(total % 2 == 0);
    return total / 2;
}

static long Strips(long a, long b, int z, int w, int parts)
{
    long h = z + 1L, end = Root(b) + 1, total = 0;
    if (end <= h) return 0;
    for (int i = 0; i < parts; i++)
    {
        long l = h + (end-h)*i/parts, u = h + (end-h)*(i+1)/parts - 1;
        if (l > u) continue;
        long low = u*u <= a ? u + a/u : Root(4*a), high = l + b/l;
        long Band(long t) => F(l, t, w) - F(u+1, t, w);
        total += Band(high) - Band(low);
    }
    return total;
}

// Only divisors <= z are used. Called separately with sqrt(B) for the reference.
static bool[] Removed(long first, long last, int z)
{
    var composite = new bool[z+1];
    var removed = new bool[last-first+1];
    for (long p = 2; p <= z; p++)
    {
        if (composite[p]) continue;
        for (long j = p*p; j <= z; j += p) composite[j] = true;
        for (long j = (first+p-1)/p*p; j <= last; j += p) removed[j-first] = true;
    }
    return removed;
}

static Estimate Bounds(long a, long b, int z, int w, long survivors)
{
    Require(2 <= z && z <= a && a < b && w >= 1);
    int remaining = w;
    for (int p = 2; p <= z && remaining > 1; p++)
        while (remaining % p == 0) remaining /= p;
    Require(remaining == 1);
    long h = z + 1L;
    long old = F(h, h+b/h, w) - F(h, Root(4*a), w);
    long split = Strips(a,b,z,w,8);
    long single = Strips(a,b,z,w,1);
    Require(old >= single && single >= split);

    long last = b/h;
    var removed = Removed(1, last, z);
    var units = new int[last+1];
    var rough = new int[last+1];
    for (int i = 1; i <= last; i++)
    {
        units[i] = units[i-1] + (Unit(i,w) ? 1 : 0);
        rough[i] = rough[i-1] + (removed[i-1] ? 0 : 1);
    }
    long wheel = 0, pairs = 0, rest = 0, extra = 0;
    long cut = b/h/h < h*h ? b : h*h*h*h-1; // min(b, h^4-1), avoiding overflow
    for (long r = h; r <= b/r; r++)
    {
        long lo = Max(r-1,a/r), hi = b/r;
        if (Unit(r,w)) wheel += units[hi] - units[lo];
        if (removed[r-1]) continue;
        pairs += rough[hi] - rough[lo];
        long end = cut/r;
        rest += rough[hi] - rough[Max(lo,end)];

        // For rst < h^4 the three rough factors must all be prime.
        // Each strict step r < s or s < t adds one duplicate factor pair.
        for (long s = r; a < cut && s <= end/s; s++)
        {
            if (removed[s-1]) continue;
            long lower = Max(s-1,a/(r*s)), upper = end/s;
            if (lower >= upper) continue;
            if (r < s) extra += rough[upper] - rough[lower];
            extra += rough[upper] - rough[Max(s,lower)];
        }
    }
    Require(split >= wheel && wheel >= pairs && pairs >= rest + extra);
    long low = Max(0,survivors - pairs + extra), high = survivors - (pairs - rest - extra);
    if (rest > 0)
    {
        // At most 2^(floor(log_h b)-1)-1 unordered nontrivial pairs per integer.
        long power = 1;
        for (long x = b/h; x >= h; x /= h) power *= 2;
        Require(power >= 8);
        high -= 1 + (rest-1)/(power-1);
    }
    return new(old,split,wheel,pairs,extra,rest,low,high);
}

// Independent small oracle: trial division of each integer and direct factor pairs.
static bool Prime(int n)
{
    for (int i = 2; i <= n/i; i++) if (n%i == 0) return false;
    return n >= 2;
}

int tested = 0, tightened = 0, corrected = 0, unresolved = 0;
foreach (var (z,w) in new[] { (2,1), (2,2), (3,6), (4,12), (5,30), (7,30), (11,6) })
{
    int limit = z == 4 ? 650 : 350;
    int cut = (z+1)*(z+1)*(z+1)*(z+1);
    int[] primes = new int[limit+1], live = new int[limit+1], pairs = new int[limit+1];
    int[] roughPairs = new int[limit+1], duplicates = new int[limit+1], residual = new int[limit+1];
    for (int n = 1; n <= limit; n++)
    {
        primes[n] = primes[n-1] + (Prime(n) ? 1 : 0);
        bool survives = true;
        for (int i = 2; i <= z; i++) if (n%i == 0) survives = false;
        live[n] = live[n-1] + (survives ? 1 : 0);
        int representations = 0;
        for (int r = z+1; r <= n/r; r++)
            if (n%r == 0) representations++;
        pairs[n] = pairs[n-1] + (Unit(n,w) ? representations : 0);
        if (!survives) representations = 0;
        roughPairs[n] = roughPairs[n-1] + representations;
        duplicates[n] = duplicates[n-1] + (n < cut ? Max(0,representations-1) : 0);
        residual[n] = residual[n-1] + (n >= cut ? representations : 0);
    }
    for (int a = z; a < limit; a++)
    for (int b = a+1; b <= limit; b++)
    {
        int d = primes[b]-primes[a], s = live[b]-live[a];
        var m = Bounds(a,b,z,w,s);
        Require(m.Wheel == pairs[b]-pairs[a] && m.Low <= d && d <= m.High);
        Require(m.Pairs == roughPairs[b]-roughPairs[a] && m.Extra == duplicates[b]-duplicates[a]);
        Require(m.Residual == residual[b]-residual[a]);
        if (m.Residual == 0) Require(m.Low == d && m.High == d);
        if (m.Split < m.Old) tightened++;
        if (m.Extra > 0) corrected++;
        if (m.Low < m.High) unresolved++;
        tested++;
    }
}
Require(tightened > 0 && corrected > 0 && unresolved > 0);
Console.WriteLine($"intervals={tested} tighterStrips={tightened} duplicatesCorrected={corrected} nonExact={unresolved}");

// Necessary rank-gap congruence alone, without a digit product condition.
const int maxBase = 100;
var rank = new int[maxBase*maxBase];
for (int i = 1; i < rank.Length; i++) rank[i] = rank[i-1] + (Prime(i) ? 1 : 0);
int mirrors = 0, oldPass = 0, splitPass = 0, wheelPass = 0, actualPass = 0;
for (int radix = 3; radix <= maxBase; radix++)
for (int i = 1; i < radix; i++)
for (int j = i+1; j < radix; j++)
{
    int a = i*radix+j, b = j*radix+i;
    if (rank[a] == rank[a-1] || rank[b] == rank[b-1]) continue;
    int z = Max(5,(int)Root(b)/2);
    int s = Removed(a+1,b,z).Count(x => !x);
    var m = Bounds(a,b,z,30,s);
    int d = rank[b]-rank[a];
    Require(m.Low <= d && d <= m.High);
    int target = s/(radix-1)*(radix-1);
    bool Pass(long error) => target > 0 && target >= s-error;
    mirrors++;
    if (Pass(m.Old)) oldPass++;
    if (Pass(m.Split)) splitPass++;
    if (Pass(m.Wheel)) wheelPass++;
    if (d%(radix-1) == 0)
    {
        Require(Pass(m.Wheel));
        actualPass++;
    }
}
Require(oldPass > splitPass && splitPass >= wheelPass && wheelPass >= actualPass && actualPass > 0);
Console.WriteLine($"primePairs={mirrors} oldPass={oldPass} splitPass={splitPass} wheelPass={wheelPass} exactGapPass={actualPass}");

Console.WriteLine("base A B z W S old split wheel pairs extra rest low high D");
foreach (var (radix,a,b,z,w,expected) in new (int,long,long,int,int,long)[] {
    (10,37,73,3,6,9), (89,2447,3943,53,30,184),
    (5909,1897139,2068471,1300,30,11816),
    (103354,10419734971,10486501009,100000,210,2893884),
    (103354,10408159211,10474925249,102300,30,2893481),
    (19,71,269,5,30,37), (21,61,401,4,6,61)
})
{
    Require(a >= Root(b) && a%radix*radix+a/radix == b);
    int s = Removed(a+1,b,z).Count(x => !x);
    var m = Bounds(a,b,z,w,s);
    int d = Removed(a+1,b,(int)Root(b)).Count(x => !x);
    Require(d == expected && m.Low == d && m.High == d);
    if (radix == 19) Require(s-m.Old <= 36 && s-m.Split > 36);
    if (radix == 21) Require(m.Extra > 0);
    Console.WriteLine($"{radix} {a} {b} {z} {w} {s} {m.Old} {m.Split} {m.Wheel} {m.Pairs} {m.Extra} {m.Residual} {m.Low} {m.High} {d}");
}

readonly record struct Estimate(long Old, long Split, long Wheel, long Pairs, long Extra,
                                long Residual, long Low, long High);
