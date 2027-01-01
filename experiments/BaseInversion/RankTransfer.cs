using static System.Math;

// Positions at which the prime count could jump. No query to pi.
static class JumpSites
{
    const int Period=510510; // through 17
    static readonly int[] Prefix=new int[Period+1];
    static readonly int[] Small=[2,3,5,7,11,13,17,19,23,29,31,37,41,43];
    public static readonly Z Phi,Modulus,Error;

    static JumpSites()
    {
        for (int i=0;i<7;i++)
            for (int j=Small[i];j<=Period;j+=Small[i]) Prefix[j]=-1;
        for (int j=1;j<=Period;j++) Prefix[j]+=1+Prefix[j-1];
        long low=0,high=0;
        for (int j=0;j<=Period;j++)
        {
            long residue=(long)Prefix[j]*Period-(long)Prefix[Period]*j;
            low=Min(low,residue);
            high=Max(high,residue);
        }
        // For the drift only, subtract a union bound for the extra primes.
        // Counting their overlaps twice is safe in this lower estimate.
        Z product=1;
        for (int j=7;j<Small.Length;j++) product*=Small[j];
        Z remaining=product;
        for (int j=7;j<Small.Length;j++) remaining-=product/Small[j];
        Phi=Prefix[Period]*remaining;
        Modulus=Period*product;
        Error=Ceil((Z)(high-low+Prefix[Period])*(Small.Length-7+1),Period);
    }

    static long Sift(long x,int k)
    {
        if (x==0) return 0;
        if (k<7) return x/Period*Prefix[Period]+Prefix[x%Period];
        return Sift(x,k-1)-Sift(x/Small[k],k-1);
    }

    public static long Count(long x)
    {
        if (x<2) return 0;
        int add=0;
        foreach (int p in Small) if (p<=x) add++;
        return Sift(x,Small.Length-1)-1+add;
    }

    public static bool Has(long x)
    {
        if (x<2) return false;
        foreach (int p in Small) if (x%p==0) return x==p;
        return true;
    }

    // Only called for existing indices in [l,h].
    public static long Position(long index,long l,long h)
    {
        while (l<h)
        {
            long mid=l+(h-l)/2;
            if (Count(mid)<index) l=mid+1; else h=mid;
        }
        return l;
    }
}

readonly record struct RankPin(long X,long Rank);
readonly record struct Fraction(long Num,long Den)
{
    public bool Below(Fraction other) => (Int128)Num*other.Den<(Int128)other.Num*Den;
}
readonly record struct RankProfile(Range64 N,Fraction Low,Fraction High,long Radius,bool Sharp);

// Sparse absolute ranks on one or both sides of any number of short windows.
// A missing left endpoint is equivalent to pi(1)=0.
sealed class RankTransfer
{
    readonly RankPin left;
    readonly RankPin? right;
    readonly long before,after;
    public RankTransfer(RankPin? start,RankPin? end)
    {
        left=start ?? new RankPin(1,0);
        right=end;
        if (left.X<1 || left.X>=Numbers.Max || left.Rank<0 ||
            left.Rank>JumpSites.Count(left.X)) throw new ArgumentOutOfRangeException(nameof(start));
        before=JumpSites.Count(left.X)-left.Rank;
        if (end is RankPin p)
        {
            if (p.X<=left.X || p.X>Numbers.Max || p.Rank<left.Rank)
                throw new ArgumentOutOfRangeException(nameof(end));
            after=JumpSites.Count(p.X)-p.Rank;
            if (after<before) throw new ArgumentException("Inconsistent anchor increments");
        }
    }

    Range64 AtIndex(long i) => new(
        right.HasValue ? Max(left.Rank+1,i-after) : left.Rank+1,
        right is RankPin p ? Min(p.Rank,i-before) : i-before);

    public bool Accepts(long x,long n) => x>left.X && x<=(right?.X ?? Numbers.Max)
        && JumpSites.Has(x) && AtIndex(JumpSites.Count(x)).Has(n);

    // Budget only for the part of the strip width due to rho_M. Input size
    // counts integers, offset is the distance from the right pin to Z.
    public long? FarthestOffset(long size,long maxDigit,Fraction tolerance)
    {
        if (right is not RankPin pin || size<1 || maxDigit<1 || maxDigit>1_000_000_000 ||
            tolerance.Num<0 || tolerance.Den<1) throw new ArgumentOutOfRangeException();
        long l=0,h=pin.X-left.X-size;
        bool Fits(long offset)
        {
            long z=pin.X-offset,x=z-size+1;
            long delta=after+pin.Rank-JumpSites.Count(x);
            return (maxDigit+1)*((Z)delta*z+(Z)pin.Rank*(size-1))*tolerance.Den
                <= (Z)tolerance.Num*x*z;
        }
        if (h<0 || !Fits(0)) return null;
        while (l<h)
        {
            long mid=l+(h-l+1)/2;
            if (Fits(mid)) l=mid; else h=mid-1;
        }
        return l;
    }

    public RankProfile? For(Range64 m)
    {
        if (m.Width<0 || m.L<=left.X || m.H>(right?.X ?? Numbers.Max))
            throw new ArgumentOutOfRangeException(nameof(m));
        long i0=JumpSites.Count(m.L-1)+1,i1=JumpSites.Count(m.H);
        if (i0>i1 || right?.Rank==left.Rank) return null;
        Range64 n=new(AtIndex(i0).L,AtIndex(i1).H);
        if (n.Width<0) throw new InvalidOperationException("Bad transfer interval");
        // On each sloping part of the rank bound, x -> (Count(x)-offset)/x
        // cannot decrease across a distance >= radius. Inspect just the edge.
        Z gap=JumpSites.Phi*m.L-JumpSites.Modulus*n.H;
        Z radius=gap>0 ? Ceil(JumpSites.Error*JumpSites.Modulus*m.L,gap) : m.Width;
        long distance=(long)Z.Min(m.Width,radius);
        if (distance>65536) // conservative constant-time fallback
            return new(n,new(n.L,m.H),new(n.H,m.L),distance,false);

        Fraction Edge(bool minimum)
        {
            long index=right is RankPin r ?
                Clamp(minimum ? left.Rank+1+after : r.Rank+before,i0,i1)
                : i1;
            long x=JumpSites.Position(index,m.L,m.H);
            long Bound(long i) => minimum ? AtIndex(i).L : AtIndex(i).H;
            Fraction best=new(Bound(index),x);
            long step=minimum ? 1 : -1;
            if (minimum && !right.HasValue) return best;
            for (long j=1;j<=distance;j++)
            {
                x+=step;
                if (!m.Has(x)) break;
                if (!JumpSites.Has(x)) continue;
                index+=step;
                Fraction candidate=new(Bound(index),x);
                if (minimum ? candidate.Below(best) : best.Below(candidate)) best=candidate;
            }
            return best;
        }
        return new(n,Edge(true),Edge(false),distance,true);
    }
}
