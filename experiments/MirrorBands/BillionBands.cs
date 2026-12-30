using System.Diagnostics;

internal static class BillionBands
{
    static PrimeTile Sieve(long low, long high, long rank)
    {
        var tile = new PrimeTile(low, high, rank);
        var segment = new bool[1 << 18];
        while (!tile.Ready) tile.Extend(segment);
        return tile;
    }

    public static void Run(bool compareFilter)
    {
        var rows = File.ReadLines("data/mirrors-316.csv").Skip(1)
            .Select(s => s.Split(',').Select(long.Parse).ToArray())
            .Select(a => new Candidate(a[0], a[1], a[2], a[3], a[4])).ToArray();
        var small = Sieve(0, 1_000_000_000, 0);
        foreach (var (low, rank) in new[] { (1_000_000_000L, 50847534), (5_000_000_000L, 234954223) })
        {
            long high = low + 100_000_000;
            var large = Sieve(low, high, rank);
            int first = (int)Numbers.Root(low, 2)+1;
            int last = (int)Numbers.Root(9*high, 2);
            var expected = rows.Where(r => r.P <= small.High && r.Q > low && r.Q <= high &&
                r.B >= first && r.B <= last).ToHashSet();
            if (compareFilter)
            {
                // Performance sample and positive controls, not a discovery-rate estimate.
                var sample = Enumerable.Range(2, last-1).Where(b => (b-2)%101==0)
                    .Concat(expected.Select(r => (int)r.B)).Distinct().Order().ToArray();
                var reference = rows.Where(r => r.P <= small.High && r.Q > low && r.Q <= high &&
                    sample.Contains((int)r.B)).ToHashSet();
                foreach (bool bands in new[]{false,true,true,false})
                {
                    var found = new List<Candidate>();
                    var timer = Stopwatch.StartNew();
                    foreach (int b in sample)
                    {
                        var lane = new SweepLane(b,1);
                        do {
                            lane = MirrorSweep.ScanTile(large,small,lane,1,found,bands:bands,rankBlocks:false);
                        } while (lane.Base==b);
                    }
                    timer.Stop();
                    if (found.Count != reference.Count || !reference.SetEquals(found))
                        throw new Exception("filter regression");
                    Console.WriteLine($"q>{low} sample={sample.Length} bands={bands} hits={found.Count} ms={timer.ElapsedMilliseconds}");
                }
                continue;
            }
            // Alternate order between ranges. Include planning time.
            foreach (bool priority in low == 1_000_000_000 ? new[]{false,true} : new[]{true,false})
            {
                var timer = Stopwatch.StartNew();
                IEnumerable<int> bases = Enumerable.Range(first, last-first+1);
                if (priority) bases = bases.OrderByDescending(b => (long)b*b <= 4*high)
                    .ThenByDescending(b => BasePriority.Value(b));
                var found = new List<Candidate>();
                var times = new List<long>();
                foreach (int b in bases)
                {
                    var lane = new SweepLane(b,1);
                    do {
                        lane = MirrorSweep.ScanTile(large,small,lane,1,found,rankBlocks:false);
                    } while (lane.Base==b);
                    while (times.Count < found.Count) times.Add(timer.ElapsedMilliseconds);
                }
                timer.Stop();
                if (found.Count != expected.Count || !expected.SetEquals(found))
                    throw new Exception("billion regression");
                Console.WriteLine($"q>{low} bases={first}..{last} priority={priority} hits={found.Count} ms={timer.ElapsedMilliseconds} discoveries={string.Join(',',times)}");
            }
        }
    }
}
