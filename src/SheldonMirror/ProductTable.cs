using System.Numerics;
using static System.Math;

// For a prefix of product A, the two remaining digits satisfy L <= A*x*c <= H.
// Index the short multiplication table once, retaining ALL ordered factor pairs.
internal sealed class ProductTable
{
    const int Capacity = 2048;
    readonly int[] heads = new int[Capacity];
    readonly (long Product, long X, long C, int Next)[] cells = new (long,long,long,int)[Capacity];
    [ThreadStatic] static ProductTable? scratch;

    internal static bool TryVisit(Box box, long l, long h, long j, long t, Range64 rho, Action<long[]> emit,
        bool transfers=true)
    {
        int k = box.K;
        var axes = box.Axes;
        long b = axes[0].L;
        var x = axes[k-1];
        var c = axes[k];
        long size = (x.Width+1)*(c.Width+1);
        if (size < 16 || size > Capacity) return false;
        long prefixes = 1;
        for (int i=1; i<k-1; i++)
        {
            prefixes *= axes[i].Width+1;
            if (prefixes > Capacity) return false;
        }
        if (prefixes<32 || prefixes*size<4096 || prefixes*size>1_048_576) return false;
        long w = 1;
        while (w <= l/b) w *= b;
        if (h/b >= w) return false;
        long low = j/w, high = Min(b-1,t/w);
        if (low > high) return true;
        var table = scratch ??= new();
        long origin = x.L*c.L, last = x.H*c.H;
        // A power-of-two bucket width. No rounding of the tested products.
        int bits = Max(0,BitOperations.Log2((ulong)(last-origin))+1-Min(11,BitOperations.Log2((ulong)size)+2));
        int Bin(long v) => (int)((v-origin)>>bits);
        int[] heads = table.heads;
        var cells = table.cells;
        Array.Fill(heads,-1,0,Bin(last)+1);
        int count = 0;
        for (long u=x.L; u<=x.H; u++)
        for (long v=c.L; v<=c.H; v++)
        {
            long value = u*v;
            int bucket = Bin(value);
            cells[count] = (value,u,v,heads[bucket]);
            heads[bucket] = count++;
        }
        Walk(1,1,0,stackalloc long[k]);
        return true;

        void Walk(int i, long product, long prefix, Span<long> digits)
        {
            if (i<k-1)
            {
                long end = Min(axes[i].H,h/product);
                long first=axes[i].L;
                if (transfers && i==k-2 && end-first>=3)
                {
                    // Bound every continuation of the prefix together:
                    // L <= product*v*x*c <= H, origin <= x*c <= last.
                    long left=((prefix*b+first)*b+x.L)*b+c.L;
                    long right=Min(box.To,((prefix*b+end)*b+x.H)*b+c.H);
                    if (left>right) return;
                    var outer=Bounds.CachedBand(left,right,Search.PairRanks(left,right,rho,l,h));
                    first=Max(first,1+(outer.L-1)/product/last);
                    end=Min(end,outer.H/product/origin);
                }
                for (long v=first; v<=end; v++)
                {
                    digits[i-1] = v;
                    Walk(i+1,product*v,prefix*b+v,digits);
                }
                return;
            }
            long start = prefix*b*b;
            long minP = start+x.L*b+c.L, maxP = Min(box.To,start+x.H*b+c.H);
            if (minP>maxP) return;
            var band = Search.PairRanks(minP,maxP,rho,l,h);
            band = Bounds.CachedBand(minP,maxP,band);
            long from = Max(origin,(band.L+product-1)/product), to = Min(last,band.H/product);
            if (from>to) return;
            int endBin = Bin(to);
            for (int bucket=Bin(from); bucket<=endBin; bucket++)
            for (int z=heads[bucket]; z>=0; z=cells[z].Next)
            {
                ref readonly var cell = ref cells[z];
                if (cell.Product<from || cell.Product>to) continue;
                if (!Search.ReversedInRange(product*cell.Product,b,low,high,j,t)) continue;
                digits[k-2] = cell.X;
                digits[k-1] = cell.C;
                emit(digits.ToArray());
            }
        }
    }
}
