// A single set of unclaimed roots, shared by both policies under Ledger's lock.
// Removing the root on claim also prevents duplicate work across the two groups.
internal sealed class SearchSchedule
{
    internal const long PriorityLimit = 100_000_000_000;
    internal sealed record Job(string Id, long To, ScoredWork Work, Dictionary<string, long> Stats);
    readonly List<Job> waiting = [];

    internal static (int Small, int Score, int Mirrors) Split(int threads)
    {
        if (threads < 1) throw new ArgumentOutOfRangeException(nameof(threads));
        if (threads == 1) return (1, 0, 0); // alternate with a mirror slice
        int score = (int)Math.Round((threads - 1) * (3.0 / 11));
        return (threads - 1 - score, score, 1);
    }

    internal void Add(Job job) => waiting.Add(job);

    internal Job? Claim(bool smallest)
    {
        if (waiting.Count == 0) return null;
        // For a tie, keep the first job (FIFO after each time slice).
        (int Tier, long Upper, double Score) Key(Job job) =>
            (smallest && job.To > PriorityLimit ? 1 : 0,
             smallest ? job.To : 0, -job.Work.Next.Score);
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
