public partial class Search
{
    readonly record struct Domain(long Pmin,long Pmax,long Qmin,long Qmax,long L,long H,long J,long T);

    // At fixed b the plan ensures b^(k-1) <= To. After trimming the
    // two outside digits, both values are < To+b^(k-1), and the product
    // is bounded by the value. Variable b is used only for the guarded
    // two-digit case (both values below 6.51e18). All operations checked.
    bool NarrowDomain(Box box, out Domain result)
    {
        result = default;
        var x = box.Axes;
        int k = box.K;
        var b = x[0];
        long place = b.L;
        for (int i=2; i<k; i++)
        {
            if (place>box.To/b.L) { Mark("digits"); return false; }
            place *= b.L;
        }
        long top = Math.Min(b.H-1,box.To/place);
        for (int i=1; i<=k; i++)
        {
            bool outside = i==1 || i==k;
            long lo = Math.Max(x[i].L,i==1 ? 1 : b.L/42+1);
            long hi = Math.Min(x[i].H,outside ? top : b.H-1);
            if (lo>hi) { Mark("digits"); return false; }
            x[i] = new(lo,hi);
            if (outside && b.Width==0 && lo==hi && Z.GreatestCommonDivisor(b.L,lo)!=1)
            { Mark("gcd"); return false; }
        }
        long p=0, P=0, q=0, Q=0, n=1, N=1;
        for (int i=1; i<=k; i++)
        {
            var a = x[i]; var c = x[k+1-i];
            p=p*b.L+a.L; P=P*b.H+a.H;
            q=q*b.L+c.L; Q=Q*b.H+c.H;
            n*=a.L; N*=a.H;
        }
        p=Math.Max(17,p); P=Math.Min(P,box.To); Q=Math.Min(Q,box.To);
        if (P<box.From) q=Math.Max(q,box.From);
        if (Q<box.From) p=Math.Max(p,box.From);
        if (p>P || q>Q || N<b.L) { Mark("domain"); return false; }
        long l = Math.Max(b.L,Bounds.Rank(p).Low), h = Bounds.Rank(P).High;
        if (n>h || N<l) { Mark("product"); return false; }
        l=Math.Max(l,n); h=Math.Min(h,N);
        for (int i=1; i<=k; i++)
        {
            var digit = x[i];
            long lo = Math.Max(digit.L,1+(l-1)/(N/digit.H));
            long hi = Math.Min(digit.H,h/(n/digit.L));
            if (lo>hi) { Mark("inverse"); return false; }
            x[i] = new(lo,hi);
        }
        result = new(p,P,q,Q,l,h,Bounds.Rank(q).Low,Bounds.Rank(Q).High);
        return true;
    }
}
