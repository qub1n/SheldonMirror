using static System.Math;

// Normalize Q by the triangular term first. The resulting P2 is monotone
// even across prime squares. Core - triangle = pi + P2 is monotone too.
readonly record struct GourdonPoint(long X,long Core,long Triangle,long? Q)
{
    public long Mass => Core-Triangle;
    public long Pairs => (Q ?? throw new InvalidOperationException("Missing end sum"))-Triangle;
    public long Rank => Mass-Pairs;
    public static long Correction(long piY,long piRoot)
    {
        if (piY<0 || piRoot<piY) throw new ArgumentOutOfRangeException();
        return (long)((Z)(piRoot-piY)*(piRoot+piY-1)/2);
    }
}

// One common y. Both endpoint sums are exact. At the middle only F is
// necessary. All windows use the same three immutable rank intervals.
sealed class SharedGourdon
{
    readonly GourdonPoint left,mid,right;
    readonly long cl,cm,cr;
    public Range64 Middle { get; }
    public long Worst(long width) => Max(Max(Middle.H-left.Rank,right.Rank-Middle.L),
        Middle.Width+width);
    public SharedGourdon(GourdonPoint a,GourdonPoint m,GourdonPoint b)
    {
        if (a.X<2 || a.X>=m.X || m.X>=b.X || b.X>Numbers.Max ||
            a.Pairs<0 || b.Pairs<a.Pairs || a.Rank<1 || b.Rank<a.Rank ||
            b.Rank>b.X || a.Mass>m.Mass || m.Mass>b.Mass)
            throw new ArgumentException("Incompatible sums");
        left=a;
        mid=m;
        right=b;
        cl=JumpSites.Count(a.X);
        cm=JumpSites.Count(m.X);
        cr=JumpSites.Count(b.X);
        Range64 raw=new(m.Mass-b.Pairs,m.Mass-a.Pairs);
        if (m.Q.HasValue) raw=raw.Meet(m.Rank,m.Rank);
        Middle=raw.Meet(Max(a.Rank,b.Rank-(cr-cm)),Min(b.Rank,a.Rank+cm-cl));
        if (Middle.Width<0) throw new ArgumentException("Incompatible middle");
    }

    Range64 At(long x,Range64 center)
    {
        if (x<2 || x>Numbers.Max) throw new ArgumentOutOfRangeException();
        long c=JumpSites.Count(x);
        if (x<left.X) return new(Max(1,left.Rank-(cl-c)),left.Rank);
        if (x>right.X) return new(right.Rank,right.Rank+(c-cr));
        long l=Max(left.Rank,right.Rank-(cr-c));
        long h=Min(right.Rank,left.Rank+c-cl);
        return new Range64(l,h).Meet(center.L-Max(0,cm-c),center.H+Max(0,c-cm));
    }

    // Both limits are monotone in the unknown central rank. Only the
    // largest lower and smallest upper estimate can shrink the window.
    public bool CanSkipQ(Range64 m)
    {
        if (m.Width<0) throw new ArgumentOutOfRangeException(nameof(m));
        return At(m.L,Middle).L==At(m.L,new(Middle.H,Middle.H)).L &&
            At(m.H,Middle).H==At(m.H,new(Middle.L,Middle.L)).H;
    }

    // Use this batch for both orientations. Pay for at most one extra B
    // term and reuse the result, even if only one window forces the read.
    public SharedGourdon ForBatch(IEnumerable<Range64> windows,Func<long> readQ)
    {
        if (mid.Q.HasValue || windows.All(CanSkipQ)) return this;
        return new SharedGourdon(left,mid with { Q=readQ() },right);
    }

    public RankProfile? For(Range64 m)
    {
        if (m.Width<0) throw new ArgumentOutOfRangeException(nameof(m));
        Range64 n=new(At(m.L,Middle).L,At(m.H,Middle).H);
        if (n.Width<0) throw new InvalidOperationException("Incompatible window");
        return new(n,new(n.L,m.H),new(n.H,m.L),m.Width,false);
    }
}
