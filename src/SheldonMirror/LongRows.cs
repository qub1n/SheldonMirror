using static System.Math;

public sealed partial class MirrorSweep
{
    // For m = (H*b+i)*b+d, reverse(m) = d*w+i*(w/b)+rev(H).
    // H, rev(H), the place values and the quotients of both rank endpoints
    // are constant for b consecutive rows. d may be zero.
    static SweepLane ScanLongRows(PrimeTile large, PrimeTile small, long b, long m, long top,
        long place, int stride, List<Candidate> found, int budget)
    {
        long lo = Max(1,small.At(small.First)/place), hi = Min(b-1,small.High/place);
        if (lo>hi) return new(b+stride,1);
        long square = b*b;
        // b² <= pi(10^12). All dividends below are < 10^12+2*b.
        // With ceil(2^64/b) the excess is less than 1/b in this range.
        ulong reciprocal = ulong.MaxValue/(ulong)b+1;
        long Div(long value) => (long)BigMul((ulong)value,reciprocal,out _);
        for (long head=m/square; m<=top; head++)
        {
            long step = b, v = head;
            if (head>=b)
            {
                v = Rev(head,b);
                while (step<=head) step *= b;
            }
            long w = step*b, leading = head/(step/b);
            long minD = small.First/w, minV = small.First-minD*w;
            long maxD = small.Last/w, maxV = small.Last-maxD*w;
            long start = head*square, i = (m-start)/b;
            start += i*b;
            v += i*step;
            for (; i<b && start<=top; i++, start+=b, v+=step)
            {
                if (budget--<=0) return new(b,Max(m,start));
                long first = Max(m-start,minD+(v<minV ? 1:0));
                long last = Min(Min(leading,top-start),maxD-(v>maxV ? 1:0));
                if (first>last) continue;
                long rank = start+first, end = start+last;
                long origin = 0, upper = -1;
                while (rank<=end)
                {
                    if (budget--<=0 && rank!=start+first) return new(b,rank);
                    long q = large.At(rank);
                    if (q>upper)
                    {
                        origin = Div(q+b-1-hi)*b;
                        upper = origin+hi;
                    }
                    if (q<origin+lo)
                    {
                        if (rank==end || large.At(end)<origin+lo) break;
                        rank = large.LowerBound(rank+1,end,origin+lo);
                        continue;
                    }
                    long n = (rank-start)*w+v;
                    if (n<rank)
                    {
                        long p = (q-origin)*place+Rev(Div(q),b);
                        if (small.InRankBlock(n,p) && small.At(n)==p)
                        {
                            Candidate hit = new(b,p,q,n,rank);
                            if (Qualifies(hit)) found.Add(hit);
                        }
                    }
                    rank++;
                }
            }
            m = start;
        }
        return new(b+stride,1);
    }
}
