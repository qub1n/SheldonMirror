using System.Text.Json;
using System.Security.Cryptography;

// Separate queue. Neither a witness nor an empty D<=K box closes a strict search job.
public sealed class SkipSweep
{
    public const long Start = 1_000_000_000;
    const int Version = 1;
    public sealed record Band(long Low, long High, int Budget, List<Box> Two, List<Box> Longer)
    {
        public List<Candidate> Pending { get; init; } = [];
        public long Boxes { get; set; }
        public SkipHit? Best { get; set; }
        public SkipHit? Preserved { get; set; }
        public int Turn { get; set; }
        public bool Complete => Two.Count + Longer.Count + Pending.Count == 0;
        // Preserving the first 21 ranks is the stricter objective. The shared
        // search must still cover its optimum, even if Best is much smaller.
        [System.Text.Json.Serialization.JsonIgnore]
        public int ActiveBudget => (int)Math.Min(Budget,Preserved?.D ?? Budget);
        public void Offer(SkipHit hit)
        {
            if (Math.Max(hit.P,hit.Q) < Low || Math.Max(hit.P,hit.Q) > High) return;
            if (Best == null || hit.D < Best.D) Best = hit;
            if (hit.Keeps73 && (Preserved == null || hit.D < Preserved.D)) Preserved = hit;
        }
    }
    sealed record State(int Format, long Limit, List<Band> Bands, int Next);
    readonly string folder;
    readonly long max;
    readonly List<Band> bands;
    readonly Lock gate = new();
    readonly HashSet<int> active = [];
    // Reuse the same immutable reporting grid after changes of worker count.
    static readonly System.Collections.Concurrent.ConcurrentDictionary<(long Low,long High,int Budget),Reference> references = new();
    int next;
    public bool Finished { get { lock (gate) return bands.All(b => b.Complete); } }
    public WideReport Report
    {
        get
        {
            lock (gate) return new(bands.Select(Describe).ToList());
        }
    }

    // Include all axes of the initial plan, including the leading rank digit
    // for k=2. A pending point still needs its exact verification.
    static Z Volume(Band b) => b.Two.Concat(b.Longer).Aggregate((Z)b.Pending.Count,
        (sum,box) => sum + box.Axes.Aggregate(Z.One,(v,a) => v*(a.Width+1)));

    // Both denominators are fixed for the original pass, never recomputed
    // from a moving incumbent. The reference tree is for reporting only.
    sealed record Reference(Z Total, Z Reduced, List<Box> Two);
    static Reference BuildReference(Band b)
    {
        var plan = Plan(b.Low,b.High,b.Budget);
        Z total = Volume(plan);
        bool emitted = false;
        var solver = Search.ForSkips(_ => emitted = true,b.Budget);
        var cells = plan.Two;
        var terminal = new List<Box>();
        for (int depth=0; depth<8 && cells.Count!=0; depth++)
        {
            var children = new List<Box>();
            foreach (var cell in cells)
            {
                emitted = false;
                solver.Step(cell with { Axes = (Range64[])cell.Axes.Clone() },children);
                // A leaf that needs exact verification is not a geometric cut.
                if (emitted) terminal.Add(cell);
            }
            cells = children;
        }
        cells.AddRange(terminal);
        return new(total,Volume(plan with { Two=cells }),cells);
    }

    static Z Overlap(Box a, Box b)
    {
        Z size = 1;
        for (int i=0; i<a.Axes.Length; i++)
        {
            long lo=Math.Max(a.Axes[i].L,b.Axes[i].L), hi=Math.Min(a.Axes[i].H,b.Axes[i].H);
            if (hi < lo) return 0;
            size *= hi-lo+1;
        }
        return size;
    }

    static decimal Percent(Z total,Z left)
    {
        if (left < 0 || left > total) throw new InvalidDataException("Invalid D_min frontier volume");
        if (left == 0) return 100;
        const long scale = 1_000_000_000_000_000_000;
        return (decimal)((total-left)*100*scale/total)/scale;
    }

    SkipBand Describe(Band b)
    {
        var result = new SkipBand(b.Low,b.High,b.Budget,b.Boxes,b.Complete,b.Pending.Count,
            b.Best,b.Preserved,ActiveBudget:b.ActiveBudget);
        if (b.Complete) return result with { Coverage=100, AfterCuts=100 };
        var key = (b.Low,b.High,b.Budget);
        var reference = references.GetOrAdd(key,static (_,band) => BuildReference(band),b);
        Z left = Volume(b with { Two=[], Pending=[] });
        foreach (var box in b.Two)
            foreach (var cell in reference.Two)
                left += Overlap(box,cell);
        foreach (var point in b.Pending)
        {
            long a = point.P/point.B;
            if (a >= point.B || reference.Two.Any(cell =>
                cell.Axes[0].Has(point.B) && cell.Axes[1].Has(a) &&
                cell.Axes[2].Has(point.P%point.B) && cell.Axes[3].Has(point.N/point.B))) left++;
        }
        // An old frontier can still hold boxes outside the reference tree.
        // Keep 100% reserved for an empty queue, including exact checks.
        return result with {
            Coverage=Percent(reference.Total,Volume(b)),
            AfterCuts=reference.Reduced.IsZero ? null : Percent(reference.Reduced,Z.Max(1,left))
        };
    }

    // n >= pi(p)-K and n <= a*U/b imply b^k <= 42*(U+Kb).
    // For k=2 first bound b by sqrt(42U)+42K. For k>=3 use b^(k-1)<=U.
    public static Band Plan(long low, long high, int budget)
    {
        if (low < 17 || high < low || high > Max || budget is < 0 or > 10_000_000)
            throw new ArgumentOutOfRangeException();
        Band result = new(low, high, budget, [], []);
        for (int k = 2; Z.Pow(2,k-1) <= high; k++)
        {
            long l = Root(low,k)+1, h = Root(high,k-1);
            if (k == 2) h = Math.Min(h, Root(42*(Z)high,2)+42L*budget);
            h = Math.Min(h, Root(42*((Z)high+(Z)budget*h),k));
            if (l > h) continue;
            long top = Math.Min(h-1,(long)(high/Z.Pow(l,k-1)));
            if (k == 2)
            {
                top = Math.Min(top,Root(high,2));
                if (top < 2) continue;
                // Prioritise small leading digits. Keep the complementary box.
                void Add(long a, long z) => result.Two.Add(new(low, high,
                    [new(l,h),new(a,z),new(2,top),new(1,z-1)],2));
                if (top > 128) Add(129,top);
                Add(2,Math.Min(128,top));
            }
            else
            {
                var axes = new Range64[k+1];
                axes[0] = new(l,h);
                for (int i=1;i<=k;i++) axes[i] = new(1,i==1 || i==k ? top : h-1);
                result.Longer.Add(new(low,high,axes,k));
            }
        }
        result.Longer.Reverse();
        return result;
    }

    public static void ScanBand(Band band, Action<SkipHit> emit, CancellationToken token = default)
    {
        var verifier = new Verifier(token);
        var search = Search.ForSkips(c =>
        {
            var hit = Verify(c,verifier);
            if (hit != null && hit.D <= band.Budget) emit(hit);
        },band.Budget);
        foreach (var stack in new[] { band.Two,band.Longer })
            while (stack.Count != 0)
            {
                token.ThrowIfCancellationRequested();
                var box = stack[^1];
                stack.RemoveAt(stack.Count-1);
                search.Step(box,stack);
            }
    }

    static SkipHit? Verify(Candidate c, Verifier verifier, long? incumbent = null)
    {
        if (incumbent.HasValue)
        {
            // Pending candidates may predate a better witness. Count the
            // smaller endpoint first: its deficit is a lower bound for D.
            long x = Math.Min(c.P,c.Q), y = Math.Max(c.P,c.Q);
            long u = c.P < c.Q ? c.N : c.M, v = c.P < c.Q ? c.M : c.N;
            if (u >= v || Bounds.Rank(y).Low-v > incumbent.Value) return null;
            long f = verifier.Count(x)-u;
            if (f < 0 || f > incumbent.Value || Bounds.Rank(y).High-v < f) return null;
        }
        var e = verifier.Verify(c);
        if (e.State == "unresolved" || e.PiP is not long i || e.PiQ is not long j)
            throw new IOException($"D_min pending {c}: {e.Backend}");
        return SkipHit.FromRanks(c.B,c.P,c.Q,c.N,c.M,i,j);
    }

    public SkipSweep(string folder, long max)
    {
        if (max < Start || max > Max) throw new ArgumentOutOfRangeException(nameof(max));
        this.folder = folder;
        this.max = max;
        Directory.CreateDirectory(folder);
        string file = Path.Combine(folder,"frontier.bin");
        if (File.Exists(file))
        {
            var bytes = File.ReadAllBytes(file);
            if (bytes.Length < 32 || !SHA256.HashData(bytes.AsSpan(32)).AsSpan().SequenceEqual(bytes.AsSpan(0,32)))
                throw new InvalidDataException("D_min checkpoint checksum mismatch");
            var state = JsonSerializer.Deserialize<State>(bytes.AsSpan(32));
            if (state == null || state.Format != Version || state.Limit != max)
                throw new InvalidDataException("Different D_min plan. Use another output directory.");
            bands = state.Bands;
            next = state.Next;
            return;
        }
        bands = [];
        for (long x = Start; x <= max && x < Max; x *= 10)
        {
            var band = Plan(x,Math.Min(max,x*10-1),x < 100_000_000_000 ? 10000 : 100000);
            bands.Add(band);
        }
        // 10^18 itself is composite and cannot be either prime.
    }

    public void Offer(SkipHit hit)
    {
        lock (gate) foreach (var b in bands) b.Offer(hit);
    }

    public void Save()
    {
        void Write(string name, byte[] bytes, bool checksum)
        {
            string path = Path.Combine(folder,name);
            using (var stream = File.Create(path+".tmp"))
            {
                if (checksum) stream.Write(SHA256.HashData(bytes));
                stream.Write(bytes);
                stream.Flush(true);
            }
            File.Move(path+".tmp",path,true);
        }
        lock (gate)
        {
            var report = Report;
            Write("frontier.bin",JsonSerializer.SerializeToUtf8Bytes(new State(Version,max,bands,next)),true);
            Write(WideReport.FileName,JsonSerializer.SerializeToUtf8Bytes(report),false);
        }
    }

    // Each worker owns a private frontier. While it computes, a checkpoint
    // may safely serialize the last committed version of the same band.
    public bool Advance(TimeSpan slice, CancellationToken token, Action<long>? claimed = null)
    {
        static List<Box> Copy(List<Box> boxes) =>
            boxes.Select(box => box with { Axes = (Range64[])box.Axes.Clone() }).ToList();
        int index;
        Band work;
        lock (gate)
        {
            int tried = 0;
            while (bands[next].Complete || active.Contains(next))
            {
                if (++tried == bands.Count) return false;
                next = (next+1)%bands.Count;
            }
            index = next;
            next = (next+1)%bands.Count;
            var b = bands[index];
            work = b with { Two=Copy(b.Two), Longer=Copy(b.Longer), Pending=[..b.Pending] };
            active.Add(index);
        }
        try
        {
            claimed?.Invoke(work.Low);
            work = ProcessBand(work,slice,token);
            lock (gate)
            {
                // The ledger may have supplied a better witness meanwhile.
                if (bands[index].Best is { } best) work.Offer(best);
                if (bands[index].Preserved is { } kept) work.Offer(kept);
                bands[index] = work;
            }
            return true;
        }
        finally { lock (gate) active.Remove(index); }
    }

    internal static Band ProcessBand(Band band, TimeSpan slice, CancellationToken token)
    {
        var timer = Stopwatch.StartNew();
        var verifier = new Verifier(token);
        int limit = band.ActiveBudget;
        var search = Search.ForSkips(band.Pending.Add,limit);
        var stack = band.Turn++ % 5 == 4 ? band.Longer : band.Two;
        if (stack.Count == 0) stack = band.Two.Count > 0 ? band.Two : band.Longer;
        do
        {
            if (token.IsCancellationRequested) break;
            if (band.Pending.Count > 0)
            {
                var c = band.Pending[^1];
                try
                {
                    if (Verify(c,verifier,band.Preserved?.D) is { } hit)
                    {
                        band.Offer(hit);
                        if (band.ActiveBudget < limit)
                        {
                            limit = band.ActiveBudget;
                            search = Search.ForSkips(band.Pending.Add,limit);
                        }
                    }
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { break; }
                band.Pending.RemoveAt(band.Pending.Count-1);
            }
            else if (stack.Count != 0)
            {
                var box = stack[^1];
                stack.RemoveAt(stack.Count-1);
                search.Step(box,stack);
                band.Boxes++;
            }
            else break;
        } while (timer.Elapsed < slice);
        // A verified witness outside K is still an upper bound. Only after
        // exhausting K may we restart with a wider admissible interval.
        if (band.Complete && band.Best is { D: <= 10_000_000 } best && best.D > band.Budget)
            return Plan(band.Low,band.High,(int)best.D) with
                { Best = best, Preserved = band.Preserved, Boxes = band.Boxes };
        return band;
    }
}
