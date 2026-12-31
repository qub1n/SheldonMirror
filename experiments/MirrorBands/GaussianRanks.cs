using Z = System.Numerics.BigInteger;

// Inverse of W = bV - i conjugate(V), W=m-in and V=e-id.
// Return every lattice point in the bounding rectangle, even for small b.
internal static class GaussianRanks
{
    internal static (long Low,long High) Enclose(long x) => Bounds.Analytic(x);

    internal static IEnumerable<(long n,long m)> Candidates(long b, long p, long q)
    {
        if (b<2 || p<=b || p>=q || q>= (Z)b*b || q>Numbers.Max || Numbers.Reverse(p,b)!=q)
            throw new ArgumentOutOfRangeException();
        var (l,h)=Enclose(p);
        var (j,k)=Enclose(q);
        Z det=(Z)b*b-1;
        long dl=(long)Z.Max(0,Numbers.Ceil((Z)b*l-k,det));
        long dh=(long)Z.Min(b-1,Numbers.Floor((Z)b*h-j,det));
        long el=(long)Z.Max(1,Numbers.Ceil((Z)b*j-h,det));
        long eh=(long)Z.Min(b-1,Numbers.Floor((Z)b*k-l,det));
        for(long d=dl;d<=dh;d++)
        for(long e=System.Math.Max(el,d+1);e<=eh;e++)
        {
            long n=checked(b*d+e), m=checked(b*e+d);
            if(l<=n && n<=h && j<=m && m<=k && p!=m) yield return (n,m);
        }
    }

    // Start from the base alone. Do not query the reference sieve or the
    // recorded mirrors until after all analytic candidates have been collected.
    internal static void Search()
    {
        foreach(int b in new[]{10,89,454,477,509})
        {
            int twins=0;
            List<Candidate> pending=[];
            for(int c=2;c<b;c++)
            for(int a=1;a<c;a++)
            {
                long p=a*b+c, q=c*b+a;
                if(!Numbers.Prime(p) || !Numbers.Prime(q)) continue;
                twins++;
                foreach(var (n,m) in Candidates(b,p,q)) pending.Add(new(b,p,q,n,m));
            }
            var pi=Numbers.Pi.Value;
            var hits=pending.Where(t=>pi[t.P]==t.N && pi[t.Q]==t.M).ToArray();
            Console.WriteLine($"b={b} primePairs={twins} survivors={pending.Count} exact={hits.Length}");
            foreach(var hit in hits) Console.WriteLine(hit);
            if(b==89)
                foreach(var t in pending)
                    Console.WriteLine($"{t} true ranks={pi[t.P]},{pi[t.Q]}, bounds={Enclose(t.P)},{Enclose(t.Q)}");
        }
    }
}
