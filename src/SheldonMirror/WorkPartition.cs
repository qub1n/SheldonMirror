// Partition only the outstanding boxes. Never rebuild a root from its bounds.
internal static class WorkPartition
{
    internal static List<Box>[] Divide(List<Box> boxes, int count)
    {
        if (count < 1 || boxes.Count == 0) throw new ArgumentOutOfRangeException();
        if (count == 1 || boxes[0].K == 0) return [boxes];
        var pieces = new List<Box>(boxes);
        while (pieces.Count < count)
        {
            int best = -1, axis = -1;
            long width = 0;
            for (int i = 0; i < pieces.Count; i++)
                for (int j = 0; j < pieces[i].Axes.Length; j++)
                    if (pieces[i].Axes[j].Width > width)
                        (best, axis, width) = (i, j, pieces[i].Axes[j].Width);
            if (best < 0) break;
            var box = pieces[best];
            var left = box.Axes.ToArray();
            var right = box.Axes.ToArray();
            var r = left[axis];
            left[axis] = new(r.L, r.Mid);
            right[axis] = new(r.Mid + 1, r.H);
            pieces[best] = box with { Axes = left };
            pieces.Add(box with { Axes = right });
        }
        // Spread the largest boxes over the workers. Volume only affects order.
        var groups = Enumerable.Range(0, Math.Min(pieces.Count, count)).Select(_ => new List<Box>()).ToArray();
        int slot = 0;
        foreach (var piece in pieces.OrderByDescending(x => x.Axes.Aggregate(1d, (v, r) => v * (r.Width + 1))))
            groups[slot++ % groups.Length].Add(piece);
        return groups;
    }
}
