public static class ScoreTests
{
    static void Check(bool ok)
    {
        if (!ok) throw new Exception("base priority");
    }

    static double Direct(long b)
    {
        double s = 1;
        long n = b * b - 1;
        for (long p = 2; p * p <= n; p++)
        {
            if (n % p != 0) continue;
            s *= (double)p / (p - 1);
            do n /= p; while (n % p == 0);
        }
        return n > 1 ? s * n / (n - 1) : s;
    }

    static void Schedule()
    {
        Check(SearchSchedule.Split(12) == (8, 3, 1));
        for (int threads = 1; threads <= 128; threads++)
        {
            var (small, score, mirrors) = SearchSchedule.Split(threads);
            Check(small > 0 && score >= 0 && small + score + mirrors == threads);
            Check(mirrors == (threads == 1 ? 0 : 1));
        }
        var queue = new SearchSchedule();
        SearchSchedule.Job Job(string id, long upper, long b) =>
            new(id, upper, new ScoredWork([new Box(17, upper, [new(b, b)], 2)]), new());
        var high = Job("high", Numbers.Max, 29);
        var low = Job("low", 9999999999, 6);
        var edge = Job("edge", SearchSchedule.PriorityLimit, 7);
        queue.Add(high);
        queue.Add(edge);
        queue.Add(low);
        queue.Add(low with { Id = "other" });
        Check(queue.Claim(true) == low);
        queue.Add(low);
        Check(queue.Claim(false) == high);
        Check(queue.Claim(true)?.Id == "other");
        Check(queue.Claim(true) == low);
        Check(queue.Claim(true) == edge);
        Check(queue.Claim(false) == null);
        queue.Add(high);
        Check(queue.Claim(true) == high);
    }

    public static void Run()
    {
        Schedule();
        for (int b = 2; b < 5000; b++)
            Check(Math.Abs(BasePriority.Value(b) - Direct(b)) < 1e-12);
        var rnd = new Random(73);
        for (int i = 0; i < 80; i++)
        {
            long l = i < 75 ? rnd.Next(2, 1000000) : 6480740000 - i;
            int width = rnd.Next(1, 600);
            var winner = BasePriority.Best(new(l, l + width));
            Check(winner.Base >= l && winner.Base <= l + width);
            Check(winner.Score == Enumerable.Range(0, width + 1).Max(j => BasePriority.Value(l + j)));
        }

        // Every synthetic singleton fails immediately. The other intervals
        // must still cover every unvisited base once after each restart.
        var left = Enumerable.Range(20, 900).Select(i => (long)i).ToHashSet();
        var work = new ScoredWork([new Box(17, 17, [new(20, 919), new(2, 2), new(2, 2), new(1, 1)], 2)]);
        var search = new Search(_ => throw new Exception());
        while (!work.Empty)
        {
            if (left.Count > 650) Check(work.Next.Score == left.Max(BasePriority.Value));
            var before = work.Next;
            var count = work.Snapshot().Count();
            work.Step(search);
            work.Refresh();
            var after = work.Snapshot().ToList();
            var remaining = after.SelectMany(x => Enumerable.Range((int)x.Axes[0].L, (int)x.Axes[0].Width + 1)).ToList();
            Check(remaining.Distinct().Count() == remaining.Count && remaining.All(b => left.Contains(b)));
            Check(remaining.Count < left.Count && !remaining.Contains((int)before.Base));
            if (count < 256) Check(remaining.Count == left.Count - 1);
            left = remaining.Select(b => (long)b).ToHashSet();
            if (left.Count % 17 == 0) work = new ScoredWork(after);
        }
        Check(left.Count == 0);
        var expected = new List<Candidate>();
        var actual = new List<Candidate>();
        foreach (var root in Search.Plan(10000))
        {
            var solver = new Search(expected.Add);
            var stack = new List<Box> { root with { Axes = (Range64[])root.Axes.Clone() } };
            while (stack.Count > 0)
            {
                var box = stack[^1];
                stack.RemoveAt(stack.Count - 1);
                solver.Step(box, stack);
            }
            work = new ScoredWork([root]);
            solver = new Search(actual.Add);
            while (!work.Empty) work.Step(solver);
        }
        Check(expected.Count > 0 && expected.Count == actual.Count && expected.ToHashSet().SetEquals(actual));
    }
}
