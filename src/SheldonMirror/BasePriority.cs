// Scheduling only. Neither scores nor bounds below participate in rejection.
public readonly record struct BasePriority(long Base, double Score)
{
    static readonly int[] Primes = Sieve();
    static int[] Sieve()
    {
        // The largest planned base is below sqrt(42 * 10^18).
        var composite = new bool[81001];
        var primes = new List<int>();
        for (int i = 2; i < composite.Length; i++)
            if (!composite[i])
            {
                primes.Add(i);
                for (int j = i + i; j < composite.Length; j += i) composite[j] = true;
            }
        return primes.ToArray();
    }

    public static double Value(long b)
    {
        long left = b - 1, right = b + 1;
        double score = 1;
        foreach (long p in Primes)
        {
            if (p * p > Math.Max(left, right)) break;
            if (left % p != 0 && right % p != 0) continue;
            score *= (double)p / (p - 1);
            while (left % p == 0) left /= p;
            while (right % p == 0) right /= p;
        }
        if (left > 1) score *= (double)left / (left - 1);
        if (right > 1 && right != left) score *= (double)right / (right - 1);
        return score;
    }

    public static BasePriority Best(Range64 range)
    {
        if (range.L < 2 || range.H > 6480740698 || range.Width < 0)
            throw new ArgumentOutOfRangeException(nameof(range));
        var best = new BasePriority(range.L, Value(range.L));
        if (range.Width == 0) return best;
        double limit = (double)range.H * range.H;
        Visit(range.L, 1, 0, 1);
        return best;

        // Walk arithmetic progressions satisfying b = +/-1 for the chosen
        // primes. Skipping p needs no negative constraint: duplicates are OK.
        void Visit(long first, long step, int index, double score)
        {
            if (first > range.H) return;
            if (range.H - first < step * 4 || index >= 24)
            {
                for (long b = first; b <= range.H; b += step)
                {
                    double value = Value(b);
                    if (value > best.Score) best = new(b, value);
                }
                return;
            }
            // Distinct selected prime factors have product <= H^2. The
            // smallest available primes maximize the optimistic multiplier.
            double bound = score, product = step;
            for (int i = index; (product *= Primes[i]) <= limit * 1.000000001; i++)
                bound *= (double)Primes[i] / (Primes[i] - 1);
            if (bound * 1.000000001 < best.Score) return;
            int p = Primes[index];
            long next = step * p;
            for (long b = first; b < first + next && b <= range.H; b += step)
            {
                long rem = b % p;
                if (rem == 1 || rem == p - 1)
                    Visit(b, next, index + 1, score * p / (p - 1));
            }
            Visit(first, step, index + 1, score);
        }
    }
}
