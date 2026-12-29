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
        var tiled = new MirrorSweep(max, new(0, 1000, Width: 1500));
        var chunked = new List<Candidate>();
        bool resumed = false;
        while (!tiled.Finished)
        {
            chunked.AddRange(tiled.Advance(TimeSpan.Zero, default));
            if (!resumed && tiled.Cursor.Low > 0 && tiled.Cursor.Base > 4)
            {
                tiled = new(max, tiled.Cursor);
                resumed = true;
            }
        }
        if (!resumed || chunked.Count != expected.Count || !expected.SetEquals(chunked))
            throw new Exception("tiled mirrors");

        foreach (long width in new long[] { 0, 1500 })
        {
            var parallel = new MirrorSweep(max, new(0, 1000, Width: width));
            List<Candidate> all = [];
            bool changed = false;
            while (!parallel.Finished)
            {
                all.AddRange(parallel.Advance(TimeSpan.FromMilliseconds(1), default, changed ? 2 : 6));
                if (!changed && parallel.Cursor.Lanes != null)
                {
                    parallel = new(max, parallel.Cursor);
                    changed = true;
                }
            }
            if (!changed || all.Count != expected.Count || !expected.SetEquals(all))
                throw new Exception("parallel mirror coverage");
        }

        var upgraded = new MirrorSweep(Numbers.Max, new(1000000000, 1000000000), true);
        if (upgraded.Finished || upgraded.Cursor != new SweepCursor(1000000000, 10000000000,
            DoneRank: 50847534, Width: 1000000000)) throw new Exception("old mirror limit");
        // Exercise the final sieve segment and the transition at each milestone.
        foreach (var (end, before, rank) in new[] {
            (10000000000L, 455052470L, 455052511L), (100000000000L, 4118054767L, 4118054813L) })
        {
            var tail = new MirrorSweep(Numbers.Max, new(end-1000, end, rank/2+1,
                DoneRank: before, Low: end-1000, Before: before, Width: 1000000000), true);
            while (tail.Cursor.Done < end) tail.Advance(TimeSpan.Zero, default);
            if (tail.Cursor.DoneRank != rank || tail.Cursor.Target != 100000000000L ||
                tail.Finished != (end == 100000000000L)) throw new Exception("mirror milestone");
        }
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
        var blocks = new MirrorSweep(1000000, new(0, 1000000, Width: 600000));
        var more = new List<Candidate>();
        bool inside = false;
        while (!blocks.Finished)
        {
            more.AddRange(blocks.Advance(inside ? TimeSpan.FromMilliseconds(5) : TimeSpan.Zero,
                default, inside ? 6 : 1));
            if (!inside && blocks.Cursor.Rank > 1)
            {
                blocks = new(1000000, blocks.Cursor);
                inside = true;
            }
        }
        if (!inside || more.Count != actual.Count || !actual.SetEquals(more))
            throw new Exception("mirror resume inside base");
    }
}
