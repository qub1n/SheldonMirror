using System.Numerics;
using System.Runtime.Intrinsics;

// Each worker owns a disjoint interval. Only the ordered merge assigns ranks.
internal sealed class TileSieve
{
    const int Period = 3 * 5 * 7 * 11 * 13;
    const int Odds = 1 << 18;
    internal const int Length = 2 * Odds;
    static readonly byte[] pattern = Pattern();
    static readonly Lazy<int[]> divisors = new(() =>
    {
        int[] pi = Numbers.Pi.Value;
        List<int> primes = [];
        for (int p = 17; (long)p*p <= MirrorSweep.LimitQ; p++)
            if (pi[p] != pi[p-1]) primes.Add(p);
        return primes.ToArray();
    });

    static byte[] Pattern()
    {
        var result = new byte[Period + Odds];
        Array.Fill(result, byte.MaxValue);
        foreach (int p in (ReadOnlySpan<int>)[3,5,7,11,13])
            for (int i = p/2; i < result.Length; i += p) result[i] = 0;
        return result;
    }

    internal sealed class Segment
    {
        readonly byte[] flags = new byte[Odds];
        readonly int[] values = new int[Odds + 1];
        int count;
        internal ReadOnlySpan<int> Values => values.AsSpan(0, count);

        internal void Fill(long low, long high, long origin)
        {
            count = 0;
            foreach (int p in (ReadOnlySpan<int>)[2,3,5,7,11,13])
                if (p > low && p <= high) values[count++] = (int)(p-origin);
            long first = Math.Max(17, (low+1) | 1);
            if (first > high) return;
            int size = (int)((high-first)/2+1);
            pattern.AsSpan((int)((first/2)%Period), size).CopyTo(flags);
            foreach (int p in divisors.Value)
            {
                long square = (long)p*p;
                if (square > high) break;
                long multiple = Math.Max(square, (first+p-1)/p*p);
                if ((multiple & 1) == 0) multiple += p;
                for (int i = (int)((multiple-first)/2); i < size; i += p) flags[i] = 0;
            }
            int offset = (int)(first-origin);
            int at = 0;
            for (; at <= size-32; at += 32)
            {
                uint mask = Vector256.LoadUnsafe(ref flags[at]).ExtractMostSignificantBits();
                while (mask != 0)
                {
                    values[count++] = offset+2*(at+BitOperations.TrailingZeroCount(mask));
                    mask &= mask-1;
                }
            }
            for (; at < size; at++)
                if (flags[at] != 0) values[count++] = offset+2*at;
        }
    }

    readonly List<Segment> buffers = [];
    internal Segment this[int index] => buffers[index];
    internal void Fill(long start, long end, long origin, int parts)
    {
        while (buffers.Count < parts) buffers.Add(new());
        void Run(int i)
        {
            long low = start+(long)i*Length;
            buffers[i].Fill(low, Math.Min(low+Length, end), origin);
        }
        if (parts == 1) Run(0);
        else Parallel.For(0, parts, new ParallelOptions { MaxDegreeOfParallelism = parts }, Run);
    }
}

internal sealed partial class PrimeTile
{
    internal void Extend(TileSieve sieve, int workers)
    {
        int parts = (int)Math.Min(Math.Max(workers,1), (High-sieved+TileSieve.Length-1)/TileSieve.Length);
        if (parts == 0) return;
        long end = Math.Min(High, sieved+parts*TileSieve.Length);
        sieve.Fill(sieved, end, origin, parts);
        for (int i = 0; i < parts; i++)
        {
            var primes = sieve[i].Values;
            while (!primes.IsEmpty)
            {
                int pos = count & (Size-1);
                if (pos == 0) pages.Add(new int[Math.Min(Size, High-origin)]);
                int len = Math.Min(Size-pos, primes.Length);
                primes[..len].CopyTo(pages[^1].AsSpan(pos));
                count += len;
                primes = primes[len..];
            }
        }
        sieved = end;
        if (Ready) BuildIndex();
    }
}
