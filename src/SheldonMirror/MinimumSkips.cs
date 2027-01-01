using System.Numerics;

// Exact bounded experiment, independent of the service's coverage ledger.
public sealed class MinimumSkips
{
    public const int LimitN = 1_000_000_000;
    readonly int limit, budget;
    readonly ulong[] bits;
    readonly int[] before;
    readonly int ratio;
    readonly CancellationToken cancel;

    public MinimumSkips(int max, int maxSkip, CancellationToken token = default)
    {
        if (max is < 2 or > LimitN) throw new ArgumentOutOfRangeException(nameof(max));
        if (maxSkip is < 0 or > LimitN) throw new ArgumentOutOfRangeException(nameof(maxSkip));
        limit = max;
        budget = maxSkip;
        cancel = token;
        // One bit per odd number, with a rank directory every 128 values.
        bits = new ulong[(max >> 7) + 1];
        before = new int[bits.Length];
        var tile = new TileSieve.Segment();
        for (int low = 0; low < max; low += TileSieve.Length)
        {
            token.ThrowIfCancellationRequested();
            tile.Fill(low, Math.Min(low + TileSieve.Length, max), 0);
            foreach (int p in tile.Values)
                if (p != 2) bits[p >> 7] |= 1UL << ((p >> 1) & 63);
        }
        before[0] = 1; // 2, handled separately below
        for (int i = 1; i < bits.Length; i++)
            before[i] = before[i - 1] + BitOperations.PopCount(bits[i - 1]);
        // For each block, upper-bound x/pi(x) using opposite endpoints.
        ratio = 2;
        for (int x = 2; x <= Math.Min(max,127); x++) ratio = Math.Max(ratio,(x-1)/Rank(x)+1);
        for (int i = 1; i < bits.Length; i++)
            ratio = Math.Max(ratio,((i << 7)+126)/before[i]+1);
    }

    int Rank(int x)
    {
        if (x < 2) return 0;
        int i = x >> 7, count = ((x & 127) + 1) >> 1;
        ulong mask = count == 0 ? 0 : ulong.MaxValue >> (64 - count);
        return before[i] + BitOperations.PopCount(bits[i] & mask);
    }

    bool IsPrime(int x) => x == 2 || ((x & 1) != 0 && (bits[x >> 7] & (1UL << ((x >> 1) & 63))) != 0);

    public void Scan(Action<SkipHit> emit, int firstBase = 2, Action<int>? completedBase = null)
    {
        if (firstBase < 2) throw new ArgumentOutOfRangeException(nameof(firstBase));
        int[] forbidden = new int[(int)Numbers.Root(limit,2)+2];
        for (int b = firstBase; b <= limit / 2; b++)
        {
            cancel.ThrowIfCancellationRequested();
            // Beyond sqrt(limit) only k=2 remains. Its lower bound increases
            // and its upper bound decreases at every subsequent base.
            if (b > limit / b && Rank(2*b) - budget > (long)(limit/b)*(limit/b)) break;
            ScanBase(b, forbidden, emit);
            completedBase?.Invoke(b);
        }
    }

    void ScanBase(int b, int[] forbidden, Action<SkipHit> emit)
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
                if ((a & 4095) == 0) cancel.ThrowIfCancellationRequested();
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
                int high, int floor, Action<SkipHit> emit)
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
             int high, int floor, Action<SkipHit> emit)
    {
        if (factor < 2) return;
        int lo = (floor-1)/factor+1;
        int hi = Math.Min(high, Math.Min(limit-prefix,(limit-reversed)/place));
        if (lo > hi) return;
        // pi(prefix+c) <= pi(prefix)+c, so (factor-1)c <= pi(prefix).
        hi = Math.Min(hi, Rank(prefix)/(factor-1));
        for (int c = lo; c <= hi; c++)
        {
            int p = prefix+c, q = c*place+reversed;
            if (p == q || !IsPrime(p) || !IsPrime(q)) continue;
            int n = factor*c, i = Rank(p), delta = i-n;
            if (delta < 0 || delta > budget) continue;
            long rev = 0;
            for (int t = n; t > 0; t /= b) rev = rev*b+t%b;
            int j = Rank(q);
            if (rev > j || j-rev > budget) continue;
            if (SkipHit.FromRanks(b,p,q,n,rev,i,j) is { } hit) emit(hit);
        }
    }
}
