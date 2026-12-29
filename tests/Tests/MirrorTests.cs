public static class MirrorTests
{
    static IEnumerable<Candidate> Oracle(int max)
    {
        var ranks = new int[max + 1];
        for (int p = 2; p <= max; p++)
            ranks[p] = ranks[p - 1] + (Numbers.Prime(p) ? 1 : 0);
        for (int p = 2; p <= max; p++)
        {
            if (ranks[p] == ranks[p - 1]) continue;
            for (int b = 2; b < p; b++)
            {
                int q = 0, product = 1;
                for (int x = p; x > 0; x /= b) { q = q * b + x % b; product *= x % b; }
                if (q <= p || q > max || ranks[q] == ranks[q - 1]) continue;
                int n = ranks[p], m = ranks[q];
                if (m == p || product == n || product == m) continue;
                int rev = 0;
                for (int x = m; x > 0; x /= b) rev = rev * b + x % b;
                if (rev == n) yield return new(b, p, q, n, m);
            }
        }
    }

    public static void Run()
    {
        const int max = 10000;
        var expected = Oracle(max).ToHashSet();
        var sweep = new MirrorSweep(max, new(0, 1000));
        List<Candidate> hits = [];
        for (int i = 0; !sweep.Finished; i++)
        {
            hits.AddRange(sweep.Advance(TimeSpan.Zero, default));
            if (i % 19 == 3) sweep = new(max, sweep.Cursor);
        }
        if (hits.Count != expected.Count || !expected.SetEquals(hits) ||
            !hits.Contains(new(2, 67, 97, 19, 25)) || hits.Any(c => c.P == 37 && c.Q == 73))
            throw new Exception("independent mirrors");
        var large = new MirrorSweep(1000000);
        var actual = new HashSet<Candidate>();
        while (!large.Finished)
        {
            actual.UnionWith(large.Advance(TimeSpan.FromMilliseconds(20), default));
            if (large.Cursor.Base > 2 && large.Cursor.Base < 400) large = new(1000000, large.Cursor);
        }
        var reference = File.ReadLines("data/mirrors-100m.csv").Skip(1)
            .Select(s => s.Split(',').Take(5).Select(long.Parse).ToArray())
            .Where(a => a[2] <= 1000000 && a[2] != 73)
            .Select(a => new Candidate(a[0], a[1], a[2], a[3], a[4]));
        if (!actual.SetEquals(reference)) throw new Exception("mirror regression");
    }
}
