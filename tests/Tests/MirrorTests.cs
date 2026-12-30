public static class MirrorTests
{
    static PrimeTile Tile(long low, long high, long before)
    {
        var tile = new PrimeTile(low, high, before);
        var buffer = new bool[1 << 18];
        while (!tile.Ready) tile.Extend(buffer);
        return tile;
    }

    static void CheckRankBlocks()
    {
        // Check local indexing after a non-aligned rank offset, including a
        // short final block and values on both sides of each half-open cut.
        var tile = Tile(1_000_000, 1_100_007, 78498);
        for (long n = tile.First; n <= tile.Last; n++)
        {
            long first = n - (n-tile.First)%1024;
            var (low, high) = tile.RankBlock(n);
            if (low != tile.At(first) ||
                high != (first+1024 <= tile.Last ? tile.At(first+1024)-1 : tile.At(tile.Last)) ||
                !tile.InRankBlock(n,tile.At(n)) || tile.InRankBlock(n,low-1) ||
                tile.InRankBlock(n,high+1)) throw new Exception("rank block boundary");
        }

        // Exact hit in a shifted p tile. Resume an old cursor in the middle
        // of a two-digit prefix and compare a fragmented pass to the old code.
        var small = Tile(1_000_000, 3_000_000, 78498);
        var large = Tile(48_000_000, 50_000_000, 2_888_144);
        Candidate hit = new(9319,2828951,49335089,205336,2963464);
        var reference = new List<Candidate>();
        var actual = new List<Candidate>();
        var lane = new SweepLane(hit.B,hit.M-7);
        MirrorSweep.ScanTile(large,small,lane,6,reference,rankBlocks:false);
        int resumes = 0;
        while (lane.Base==hit.B)
        {
            var next = MirrorSweep.ScanTile(large,small,lane,6,actual,3);
            if (next.Base==hit.B && next.Rank<=lane.Rank) throw new Exception("rank block cursor");
            lane=next;
            resumes++;
        }
        if (resumes<2 || !reference.Contains(hit) || !reference.SequenceEqual(actual))
            throw new Exception("rank block resume");
    }

    static void CheckLastBase()
    {
        foreach (var large in new[] {Tile(0, 1_000_000, 0), Tile(1_000_000, 1_100_000, 78498)})
        foreach (var small in new[] {Tile(0, 10_000, 0), Tile(10_000, 20_000, 1229), large})
        {
            bool skipped = false;
            List<Candidate> hits = [];
            for (long b = 2; b <= large.Last / 2;)
            {
                long next = MirrorSweep.BaseFloor(large, small, b);
                if (next == b)
                {
                    b++;
                    continue;
                }
                skipped = true;
                if (next < b) throw new Exception("base cursor");
                for (; b < next && b <= large.Last/2; b++)
                {
                    // Independently enumerate feasible ranks, including m ending
                    // in zero. No assumptions about the primality of a reversal.
                    for (long e = 2; e*b <= large.Last; e++)
                    for (long d = Math.Max(0, large.First-e*b); d < e && e*b+d <= large.Last; d++)
                    {
                        long n = d*b+e;
                        if (n >= small.First && n <= small.Last && small.At(n) > b)
                            throw new Exception("admissible rank skipped");
                    }
                    SweepLane lane = new(b, 1);
                    while (lane.Base == b)
                        lane = MirrorSweep.ScanTile(large, small, lane, 1, hits, rankBlocks:false);
                }
            }
            if ((!skipped && small != large) || hits.Count != 0) throw new Exception("last base exclusion");
        }
    }

    static void CheckBands()
    {
        // Compare visited results with independent rank enumeration. Force
        // checkpoint boundaries both inside windows and after jumps.
        var tile = Tile(0, 1_000_000, 0);
        var expected = new HashSet<Candidate>();
        var actual = new List<Candidate>();
        int resumes = 0;
        for (long b = 2; b <= 1500; b++)
        {
            for (long m = 2*b; m <= tile.Last; m++)
            {
                long n = 0;
                for (long x = m; x > 0; x /= b) n = n*b+x%b;
                if (n >= m) continue;
                Candidate hit = new(b, tile.At(n), tile.At(m), n, m);
                if (MirrorSweep.Qualifies(hit)) expected.Add(hit);
            }
            SweepLane lane = new(b, 1);
            while (lane.Base == b)
            {
                var next = MirrorSweep.ScanTile(tile, tile, lane, 6, actual, 31);
                if (next.Base == b)
                {
                    if (next.Rank <= lane.Rank) throw new Exception("stalled window");
                    resumes++;
                }
                else if (next != new SweepLane(b+6,1)) throw new Exception("window stride");
                lane = next;
            }
        }
        if (resumes == 0 || expected.Count == 0 || expected.Count != actual.Count ||
            !expected.SetEquals(actual)) throw new Exception("window enumeration");

        // The larger rank ends in zero in base 635. A tile may start at the match.
        var small = Tile(1811758, 2011758, 135895);
        var large = Tile(42134158, 42234158, 2555239);
        actual.Clear();
        MirrorSweep.ScanTile(large, small, new(635, 2555240), 1, actual);
        if (!actual.Contains(new(635,1811759,42134159,135896,2555240)))
            throw new Exception("window trailing zero");
    }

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
        CheckRankBlocks();
        CheckLastBase();
        CheckBands();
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
