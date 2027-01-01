public partial class Search
{
    // At fixed b and prefix, write p = P + bx + c and n = Axc.
    // Enclose ranks once for the whole short run of x, then intersect
    // the hyperbola with each vertical line using integer division.
    internal static bool LocalPairs(Box box, long l, long h, long j, long t, Range64 rho,
        long volume, Action<long[]> emit)
    {
        var axes = box.Axes;
        int k = box.K;
        var last = axes[k];
        long b = axes[0].L, minProduct = 1;
        for (int i=1; i<k; i++) minProduct *= axes[i].L;
        // Cost gate only. Decline the entire leaf before reporting anything.
        Int128 spread = ((Int128)rho.Width*box.To + rho.H*(b*axes[k-1].Width+last.Width)) >> 32;
        if (last.Width >= 4 && spread/minProduct >= 16384/volume) return false;
        long w = 1;
        while (w <= l/b) w *= b;
        if (h/b >= w) return false;
        long low = j/w, high = Math.Min(b-1,t/w);
        if (low <= high) Walk(1,1,0,stackalloc long[k]);
        return true;

        void Walk(int i, long product, long prefix, Span<long> digits)
        {
            long first = axes[i].L, end = Math.Min(axes[i].H,h/product);
            if (first > end) return;
            if (i < k-1)
            {
                for (long v=first; v<=end; v++)
                {
                    digits[i-1] = v;
                    Walk(i+1,product*v,prefix*b+v,digits);
                }
                return;
            }
            long start = prefix*b*b;
            long minP = start+first*b+last.L, maxP = Math.Min(box.To,start+end*b+last.H);
            if (minP > maxP) return;
            var band = PairRanks(minP,maxP,rho,l,h);
            if (band.L > band.H) return;
            long minPair = (band.L+product-1)/product, maxPair = band.H/product;
            first = Math.Max(first,(minPair+last.H-1)/last.H);
            end = Math.Min(end,maxPair/last.L);
            for (long x=first; x<=end; x++)
            {
                long from = Math.Max(last.L,(minPair+x-1)/x), to = Math.Min(last.H,maxPair/x);
                for (long c=from; c<=to; c++)
                {
                    long n = product*x*c;
                    if (!ReversedInRange(n,b,low,high,j,t)) continue;
                    digits[k-2] = x;
                    digits[k-1] = c;
                    emit(digits.ToArray());
                }
            }
        }
    }

    internal static Range64 PairRanks(long p, long upper, Range64 rho, long l, long h)
    {
        if (upper <= Limit)
            return new(Math.Max(l,Pi.Value[p]), Math.Min(h,Pi.Value[upper]));
        long lo = (long)(((Int128)p*rho.L + RankDigits.Unit-1)>>32);
        long hi = (long)(((Int128)upper*rho.H)>>32);
        return new(Math.Max(l,lo),Math.Min(h,hi));
    }
}
