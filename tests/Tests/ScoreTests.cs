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
        Check(SearchSchedule.Split(12) == (4, 2, 6));
        Check(SearchSchedule.Roles(11) == (3, 2, 1, 5));
        Check(SearchSchedule.Roles(10) == (2, 2, 1, 5));
        for (int threads = 1; threads <= 128; threads++)
        {
            var (small, score, mirrors) = SearchSchedule.Split(threads);
            Check(small > 0 && score >= 0 && small + score + mirrors == threads);
            Check(mirrors == Math.Min(6, threads / 2));
            var roles = SearchSchedule.Roles(threads);
            Check(roles.Small>0 && roles.Score>=0 && roles.Direct<=2 &&
                  roles.Small+roles.Score+roles.Direct+roles.Mirrors==threads && roles.Mirrors==mirrors);
        }
        var queue = new SearchSchedule();
        SearchSchedule.Job Job(string id, long upper, long b) =>
            new(new(id, upper, 1, new()), 0, new ScoredWork([new Box(17, upper, [new(b, b)], 2)]));
        var high = Job("high", Numbers.Max, 29);
        var low = Job("low", 9999999999, 6);
        var edge = Job("edge", SearchSchedule.PriorityLimit, 7);
        queue.Add(high);
        queue.Add(edge);
        queue.Add(low);
        queue.Add(Job("other", 9999999999, 6));
        Check(queue.Claim(true) == low);
        queue.Add(low);
        Check(queue.Claim(false) == high);
        Check(queue.Claim(true)?.Root.Id == "other");
        Check(queue.Claim(true) == low);
        Check(queue.Claim(true) == edge);
        Check(queue.Claim(false) == null);
        queue.Add(high);
        Check(queue.Claim(true) == high);
        var product = new SearchSchedule.Job(new("product", Numbers.Max, 2, new(), 2), 0,
            new ScoredWork([new Box(17, Numbers.Max, [new(10,10)], 2)]));
        queue.Add(low);
        queue.Add(product);
        Check(queue.Claim(true, true, true) == product);
        Check(queue.Claim(true, true, true) == low);
    }

    static void Partitions()
    {
        var rnd = new Random(601);
        for (int i = 0; i < 200; i++)
        {
            var boxes = new List<Box> { new(17, 100000, [new(10, 10 + rnd.Next(4)), new(2, 2 + rnd.Next(7)),
                new(2, 2 + rnd.Next(7)), new(1, 1 + rnd.Next(4))], 2) };
            static IEnumerable<(long, long, long, long)> Points(Box box)
            {
                var x = box.Axes;
                for (long b = x[0].L; b <= x[0].H; b++)
                    for (long a = x[1].L; a <= x[1].H; a++)
                        for (long c = x[2].L; c <= x[2].H; c++)
                            for (long d = x[3].L; d <= x[3].H; d++)
                                yield return (b, a, c, d);
            }
            var expected = boxes.SelectMany(Points).ToHashSet();
            foreach (int count in new[] { 12, 3, 17, 1 })
            {
                var groups = WorkPartition.Divide(boxes, count);
                Check(groups.All(g => g.Count != 0));
                boxes = groups.SelectMany(g => g).ToList();
                var actual = boxes.SelectMany(Points).ToList();
                Check(actual.Count == expected.Count && expected.SetEquals(actual));
            }
        }

        // Two workers publish in reverse order. A sibling still in progress
        // must stay in the durable stack even when the first one finishes.
        var root = new SearchSchedule.Root("test", 100, 2, new());
        root.Saved[0] = "[1,2]";
        root.Saved[1] = "[3,4]";
        Check(root.Combined(1, "[]") == "[1,2]");
        root.Saved.Remove(1);
        Check(root.Combined(0, "[2]") == "[2]");
        Check(root.Combined(0, "[]") == "[]");

        var queue = new SearchSchedule();
        var other = new SearchSchedule.Root("second", 1000, 2, new());
        var work = new ScoredWork([new Box(17, 100, [new(5, 5)], 2)]);
        queue.Add(new(root, 0, work));
        queue.Add(new(root, 1, work));
        queue.Add(new(other, 0, work));
        Check(queue.Claim(true)?.Root == root);
        root.Active++;
        Check(queue.Claim(true)?.Root == other);
        Check(queue.Claim(true)?.Root == root);
    }

    public static void Run()
    {
        Partitions();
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
