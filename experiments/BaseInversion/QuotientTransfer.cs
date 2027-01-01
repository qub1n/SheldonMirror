using static System.Math;

// Q(t,u) = sum_{u<p<=sqrt(t)} pi(floor(t/p)), the B term of Gourdon.
// Core = pi(x) + Q(x,y), evaluated without the B term.
// Anchor b and x must have the same ordering of cuts below both square roots.
readonly record struct QuotientTerms(long Core,long XLow,long XHigh,
    long BLow,long BMid,long BHigh);

readonly record struct QuotientTransfer(RankPin Pin,long X,int Low,int Mid,int High)
{
    // Weight of one band. For a fixed prime r in (start,stop], at most
    // ceil((b-x)/(start+1)) integers can occur as the larger factor.
    public long BandCap(int start,int stop,int primeCount)
    {
        if (start<1 || start>stop || stop>X/stop || X>Pin.X || Pin.X>Numbers.Max ||
            primeCount<0 || primeCount>stop-start) throw new ArgumentOutOfRangeException();
        long length=(long)Ceil(Pin.X-X,start+1);
        long slots=X/(long)stop>=5 ? Min(length,8*((length+29)/30)) : length;
        return checked(slots*primeCount);
    }

    // Both cut differences use the same r on each side, even when floor
    // sqrt(x) and floor sqrt(b) differ. No value of Q(x,Mid) is needed.
    public (Range64 Bracket,Range64 OneBand,Range64 Combined) BoundsFor(
        QuotientTerms q,int countLow,int countHigh)
    {
        if (Low<1 || Low>=Mid || Mid>=High || X<2 || X>Pin.X || Pin.Rank<0 ||
            Pin.Rank>Pin.X || High>X/High || q.BLow<q.BMid || q.BMid<q.BHigh || q.XLow<q.XHigh)
            throw new ArgumentOutOfRangeException();
        long lower=Pin.Rank-q.Core+q.XLow-(q.BLow-q.BMid);
        long upper=Pin.Rank-q.Core+q.XHigh+(q.BMid-q.BHigh);
        long loCap=BandCap(Low,Mid,countLow),hiCap=BandCap(Mid,High,countHigh);
        var bracket=new Range64(lower,upper);
        var one=new Range64(upper-hiCap,upper);
        var both=bracket.Meet(one.L,lower+loCap).Meet(0,Pin.X-X);
        if (both.Width<0) throw new InvalidOperationException("Incompatible quotient sums");
        return (bracket,one,both);
    }
}
