// All policies share one set of unclaimed partitions under Ledger's lock.
// Removing a partition on claim prevents duplicate work across the groups.
internal sealed class SearchSchedule
{
    internal const long PriorityLimit = 100_000_000_000;
    // Only the ledger lock may inspect or change shared root state.
    // Saved holds immutable JSON, never arrays a solver could be mutating.
    internal sealed class Root(string id, long to, int capacity, Dictionary<string, long> stats, int digits = 0)
    {
        internal readonly bool TwoDigits = digits == 2;
        internal readonly string Id = id;
        internal readonly long To = to;
        internal readonly int Capacity = capacity;
        internal readonly Dictionary<string, long> Stats = stats;
        internal readonly Dictionary<int, string> Saved = [];
        internal int Active, Serial;
        internal bool Failed;

        internal string Combined(int slot, string replacement)
        {
            var others = Saved.Where(kv => kv.Key != slot).Select(kv => kv.Value);
            return "[" + string.Join(",", others.Append(replacement).Where(s => s != "[]").Select(s => s[1..^1])) + "]";
        }
    }
    internal sealed record Job(Root Root, int Slot, ScoredWork Work);
    readonly List<Job> waiting = [];

    internal static (int Small, int Score, int Mirrors) Split(int threads)
    {
        if (threads < 1) throw new ArgumentOutOfRangeException(nameof(threads));
        if (threads == 1) return (1, 0, 0); // alternate with a mirror slice
        int mirrors = Math.Min(6, threads / 2);
        int score = (int)Math.Round((threads - mirrors) * (3.0 / 11));
        return (threads - mirrors - score, score, mirrors);
    }

    internal void Add(Job job) => waiting.Add(job);

    internal static (int Small, int Direct, int Score, int Mirrors) Roles(int threads)
    {
        var (small,score,mirrors) = Split(threads);
        int direct = Math.Min(2, (small+score-1)/2);
        int fromScore = score >= 2 && direct == 2 ? 1 : 0;
        return (small-direct+fromScore, direct, score-fromScore, mirrors);
    }

    internal Job? Claim(bool smallest, bool direct = false, bool reserve = false)
    {
        if (waiting.Count == 0) return null;
        // For a tie, keep the first job (FIFO after each time slice).
        (int Policy, int Tier, int Busy, long Upper, double Score) Key(Job job) =>
            (reserve && direct != job.Root.TwoDigits ? 1 : 0,
             smallest && job.Root.To > PriorityLimit ? 1 : 0,
             smallest ? job.Root.Active : 0, smallest ? job.Root.To : 0, -job.Work.Next.Score);
        int best = 0;
        var key = Key(waiting[0]);
        for (int i = 1; i < waiting.Count; i++)
        {
            var next = Key(waiting[i]);
            if (next.CompareTo(key) >= 0) continue;
            best = i;
            key = next;
        }
        var result = waiting[best];
        waiting.RemoveAt(best);
        return result;
    }
}
