using static System.Math;

// Two-digit leaf in the existing exhaustive tree. Symbols are sorted here:
// a<c, P=ab+c < Q=cb+a. The stored axes still follow the product orientation.
public partial class Search
{
    internal static long InverseDigit(long c,long b)
    {
        long r=b, s=c, x=0, y=1;
        while (s!=0)
        {
            long k=r/s;
            (r,s)=(s,r-k*s);
            (x,y)=(y,x-k*y);
        }
        // Coefficients of successive Euclidean remainders have magnitude <= b.
        return r==1 ? (x<0 ? x+b : x) : 0;
    }

    internal bool ProductBand(Box box,long l,long h,long j,long t,long emin,long emax,Range64 rp,Range64 rq)
    {
        var axes=box.Axes;
        long minC=Max(axes[1].L,axes[2].L), maxC=Max(axes[1].H,axes[2].H);
        // Wide enclosures use the original polytope/lattice algorithm. Do not
        // submit a partial batch before deciding whether the leaf is complete.
        if (axes[0].Width>=48 || (maxC-minC+1) > 48/(axes[0].Width+1)) return false;
        List<(long b,long p,long q,long n)>? batch=null;
        long pairs=0;
        for (long b=axes[0].L;b<=axes[0].H;b++)
        {
            long end=Min(Min(maxC,b-1),box.To/b);
            for (long c=Max(minC,box.From/b);c<=end;c++)
            {
                long start=c*b;
                long lo=Max(1,box.From-start), hi=Min(c-1,box.To-start);
                if (lo>hi) continue;
                pairs++;
                // Reuse the parent enclosures when they already leave at
                // most two lattice points. Refine only a wider interval.
                long lower=0,upper=0;
                void Refine(Range64 rho)
                {
                    if (start+hi<=Limit)
                    {
                        long u=Pi.Value[start];
                        lower=u+1; upper=u+hi;
                    }
                    else
                    {
                        lower=(long)(((Int128)(start+lo)*rho.L+RankDigits.Unit-1)>>32);
                        upper=(long)(((Int128)(start+hi)*rho.H)>>32);
                    }
                }
                if (c>=axes[1].L && c<=axes[1].H)
                {
                    // Product on Q: lower <= ac <= upper.
                    long left=Max(lo,Max(axes[2].L,(l+c-1)/c));
                    long right=Min(hi,Min(axes[2].H,h/c));
                    if (right-left>1)
                    {
                        Refine(rp);
                        left=Max(left,(lower+c-1)/c);
                        right=Min(right,upper/c);
                    }
                    if (right-left>1) return false;
                    if (left<=right) Test(left,true);
                    if (left<right) Test(right,true);
                }
                if (c>=axes[2].L && c<=axes[2].H)
                {
                    // Product on P: ac mod b is the leading digit of pi(Q).
                    upper=0;
                    long first=Max(emin,j/b), last=Min(emax,t/b);
                    if (last-first>1)
                    {
                        Refine(rq);
                        first=Max(first,lower/b);
                        last=Min(last,upper/b);
                    }
                    if (last-first>1) return false;
                    if (first>last) continue;
                    long inv=InverseDigit(c,b);
                    if (inv==0) continue;
                    Test((long)((Int128)first*inv%b),false);
                    if (last>first) Test((long)((Int128)last*inv%b),false);
                }

                void Test(long a,bool larger)
                {
                    var axis=axes[larger ? 2 : 1];
                    if (a<lo || a>hi || a<axis.L || a>axis.H) return;
                    long n=a*c, d=n/b, e=n%b;
                    if (n<l || n>h || d<axes[3].L || d>axes[3].H || e<emin || e>emax || e==d) return;
                    Int128 m=(Int128)e*b+d;
                    if (m<j || m>t) return;
                    Int128 highRank=larger ? n : m;
                    if (upper!=0 && (highRank<lower || highRank>upper)) return;
                    long p=a*b+c, q=start+a;
                    (batch??=[]).Add((b,larger?q:p,larger?p:q,n));
                }
            }
        }
        Mark("product band");
        Stats["product pairs"]=Stats.GetValueOrDefault("product pairs")+pairs;
        if (batch!=null)
            foreach (var hit in batch) Check(box,hit.b,hit.p,hit.q,hit.n);
        return true;
    }
}
