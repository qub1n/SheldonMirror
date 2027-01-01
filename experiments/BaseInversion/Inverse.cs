using static System.Math;

// Local stand-in for the value type from Search.cs. No service dependencies.
public readonly record struct Range64(long L, long H)
{
    public long Width => H - L;
    public Range64 Meet(long l, long h) => new(Max(L, l), Min(H, h));
    public bool Has(long x) => L <= x && x <= H;
}

readonly record struct Box(Range64 B, Range64 A, Range64 C, Range64 E);
readonly record struct Hit(long B, long A, long C)
{
    public long P => A * B + C;
    public long Q => C * B + A;
    public long N => A * C;
    public long M => N % B * B + N / B;
    public bool Distinct => P != Q && N != M && P != N && P != M && Q != N && Q != M;
}

static class Inverse
{
    // Product and both values are known. Compare the rational product by
    // cross multiplication, then require actual digits (including n >= b).
    public static Hit? Pair(long p, long q, long n)
    {
        long big = Max(p,q), small = Min(p,q);
        long l = Max(Root(big,2),2*big/small)+1, h = Min(n,(small-2)/2);
        if (l > h) return null;
        Z Gap(Z b) => (b*p-q)*(b*q-p)-n*Z.Pow(b*b-1,2);
        while (l < h)
        {
            long mid = l+(h-l)/2;
            if (Gap(mid)>0) l=mid+1;
            else h=mid;
        }
        if (Gap(l)!=0 || p%l<2 || (p%l)*(p/l)!=n) return null;
        Hit hit = new(l,p/l,p%l);
        return (Z)hit.C*l+hit.A==q ? hit : null;
    }

    // Small reference only. Trial division is not a proposed large factorizer.
    static IEnumerable<long> Divisors(long x)
    {
        for (long i = 1; i <= x / i; i++)
            if (x % i == 0)
            {
                yield return i;
                if (i != x / i) yield return x / i;
            }
    }

    // Exact first side only, including composite q, equal endpoints, etc.
    public static IEnumerable<long> Known(long n, long p)
    {
        foreach (long c in Divisors(n))
        {
            long a = n / c;
            long radix = (p - c) / a;
            if (radix > Max(c, a) && radix <= n && a * radix + c == p) yield return radix;
            // At least three digits: b^2 <= p and b divides p-c.
            foreach (long b in Divisors(p - c))
                if (b > c && b <= n && b <= p / b && Product((p - c) / b, b) == a)
                    yield return b;
        }
    }

    // This part does not require pi(p), primality or even coprimality.
    public static Range64 Domain(long a, long c, long d, Range64 e, long limit)
    {
        long lo = Max(Max(a,c) + 1, (long)Ceil((Z)a*c - Min(c-1,e.H),d));
        long hi = Min(Min((limit-c)/a,(limit-a)/c), (a*c - e.L)/d);
        return new(lo, hi);
    }

    public static Hit? FromQ(long a, long c, long d, Range64 b, Func<long,long> pi)
    {
        long l = b.L, h = b.H;
        if (l > h) return null;
        Z Gap(long x) => ((Z)a*c - d*x)*x + d - pi(c*x + a);
        while (l < h)
        {
            long x = l + (h-l)/2;
            if (Gap(x) > 0) l = x+1;
            else h = x;
        }
        return Gap(l) == 0 ? new Hit(l,a,c) : null;
    }

    // Input is d and an interval for the last rank digit, no n, p, q or base.
    public static Box? Contract(long d, Range64 e, long limit)
    {
        if (limit is < 2 or > Numbers.Max || d is < 1 or > 1_000_000_000 ||
            e.L < 1 || e.H > 1_000_000_000 || e.L > e.H) throw new ArgumentOutOfRangeException();
        long top = Root(limit,2);
        Range64 a = new(d+1,Min(top,42*(d+1)-1));
        Range64 c = new(Max(d,e.L)+1,Min(top,42*(e.H+1)-1));
        Range64 b = new(Max(a.L,c.L)+1,Min(Root(42*(Z)limit-1,2),42*c.H-1));
        Range64 rank = new(d,d);
        while (a.Width >= 0 && c.Width >= 0 && b.Width >= 0 && e.Width >= 0)
        {
            Box old = new(b,a,c,e);
            b = b.Meet(Max(Max(a.L,c.L)+1,(long)Ceil(a.L*c.L-e.H,d)),
                Min((a.H*c.H-e.L)/d,Min((limit-c.L)/a.L,(limit-a.L)/c.L)));
            if (b.Width < 0) return null;
            a = a.Meet(d+1, Min(b.H-1,(limit-c.L)/b.L));
            c = c.Meet(Max(d,e.L)+1, Min(b.H-1,(limit-a.L)/b.L));
            e = e.Meet(1,c.H-1);
            if (a.Width < 0 || c.Width < 0 || e.Width < 0) return null;
            var rp = RankDigits.Density(a.L*b.L+c.L, Min(limit,a.H*b.H+c.H));
            var rq = RankDigits.Density(c.L*b.L+a.L, Min(limit,c.H*b.H+a.H));
            if (!RankDigits.Pair(ref a,ref rank,rp,rq) ||
                !RankDigits.Pair(ref c,ref e,rq,rp) ||
                !RankDigits.Product(ref b,a,ref c,rp)) return null;
            if (old == new Box(b,a,c,e)) return old;
        }
        return null;
    }

    // Project the whole strip onto the shorter digit axis. With width < d,
    // a point has at most one base. Otherwise use FromQ with the small sieve.
    public static IEnumerable<Hit> Points(long d, Box box, long limit)
    {
        var (b,a,c,e) = box;
        bool swap = a.Width > c.Width;
        var (x,y) = swap ? (c,a) : (a,c);
        for (long i=x.L; i<=x.H; i++)
        {
            if (e.Width < d)
            {
                Strip strip = new(i,-e.H,-e.L,d);
                foreach (var (j,z) in strip.Points(y.L,y.H))
                {
                    if (z < b.L || z > b.H) continue;
                    Hit h = swap ? new((long)z,j,i) : new((long)z,i,j);
                    if (Domain(h.A,h.C,d,e,limit).Has(h.B)) yield return h;
                }
            }
            else
            {
                if (limit > Limit) throw new InvalidOperationException("Wide strip needs exact pi.");
                for (long j=y.L; j<=y.H; j++)
                {
                    var (u,v) = swap ? (j,i) : (i,j);
                    var domain = Domain(u,v,d,e,limit).Meet(b.L,b.H);
                    if (FromQ(u,v,d,domain,t => Pi.Value[t]) is Hit h) yield return h;
                }
            }
        }
    }
}
