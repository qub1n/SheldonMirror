// The durable representation remains a list of ordinary, disjoint boxes.
// A partition is owned by one worker for one checkpoint interval.
public sealed class ScoredWork
{
    readonly int capacity;
    readonly PriorityQueue<(Box Box, BasePriority Best), double> waiting = new();
    readonly List<Box> active = [];
    BasePriority current;
    public bool Empty => active.Count == 0 && waiting.Count == 0;
    public BasePriority Next => active.Count > 0 ? current : waiting.Peek().Best;
    public IEnumerable<Box> Snapshot() => waiting.UnorderedItems.Select(x => x.Element.Box).Concat(active);

    public ScoredWork(IEnumerable<Box> boxes, int capacity = 256)
    {
        this.capacity = Math.Max(2, capacity);
        foreach (var box in boxes)
        {
            if (waiting.Count < this.capacity) Add(box);
            else active.Add(box);
        }
        if (active.Count > 0) current = Priority(active[^1]);
    }

    static BasePriority Priority(Box box) => box.K == 0
        ? new(0, double.MaxValue) : BasePriority.Best(box.Axes[0]);

    void Add(Box box)
    {
        var best = Priority(box);
        waiting.Enqueue((box, best), -best.Score);
    }

    static Box Slice(Box source, long lo, long hi)
    {
        var axes = (Range64[])source.Axes.Clone();
        axes[0] = new(lo, hi);
        return source with { Axes = axes };
    }

    public void Step(Search search)
    {
        if (active.Count == 0)
        {
            var (box, best) = waiting.Dequeue();
            current = best;
            if (box.K == 0 || box.Axes[0].Width == 0) active.Add(box);
            else
            {
                var r = box.Axes[0];
                // Keep the larger side in competition at the frontier limit.
                // Drain only the shorter side locally after the winner.
                long left = best.Base - r.L, right = r.H - best.Base;
                bool full = waiting.Count + 2 > capacity && left > 0 && right > 0;
                if (left > 0)
                {
                    var side = Slice(box, r.L, best.Base - 1);
                    if (full && left <= right) active.Add(side);
                    else Add(side);
                }
                if (right > 0)
                {
                    var side = Slice(box, best.Base + 1, r.H);
                    if (full && right < left) active.Add(side);
                    else Add(side);
                }
                active.Add(Slice(box, best.Base, best.Base));
            }
        }
        var task = active[^1];
        active.RemoveAt(active.Count - 1);
        int start = active.Count;
        search.Step(task, active);
        // Even in bounded depth-first mode favor the better half on base splits.
        if (active.Count == start + 2 && active[^1].Axes[0] != active[^2].Axes[0] &&
            Priority(active[^2]).Score > Priority(active[^1]).Score)
            (active[^1], active[^2]) = (active[^2], active[^1]);
    }

    public void Refresh()
    {
        if (active.Count > 0) current = Priority(active[^1]);
    }
}
