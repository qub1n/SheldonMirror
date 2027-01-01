// Finite checks of the two-digit determinant. See docs/determinant-bound.md for notation. No search coverage is claimed.
static void Check(bool value)
{
    if (!value) throw new InvalidOperationException("Arithmetic check failed");
}

static (long p,long q,long n,long m,long K) Inspect(long a,long c,long b)
{
    long p=a*b+c, q=c*b+a, n=a*c, d=n/b, e=n%b, m=e*b+d;
    Check(0<e && e<d && d<a && e<c && c<a && a<b);
    Check(Z.GreatestCommonDivisor(n,b)==1 && Z.GreatestCommonDivisor(a,c)==1);
    Check(Z.GreatestCommonDivisor(p,q)==1 && Reverse(p,b)==q && Reverse(n,b)==m);
    Check(m<n && n<q && q<p);
    long K=a*e-c*d;
    Z r=d-e, h=a-c;
    Check(K>0 && ((Z)K*(K+h*r)+r*r*r)%d==0);
    Check((Z)p*m-(Z)q*n==((Z)b*b-1)*K);
    return (p,q,n,m,K);
}

for (long t=1; t<=42_001; t+=42)
{
    var u=Inspect(8*t-1,3*t,12*t-2);
    Check(u.K==t*(2*t-1));
    if (t==1) Check(u==(73,37,21,12,1));
    if (t==589)
    {
        Check(Prime(u.p) && Prime(u.q));
        Console.WriteLine($"t={t} both prime {u}");
    }
}
Console.WriteLine("Algebraic checks passed: 1001");
if (args.Length==0) return;
string pc=Path.GetFullPath(args.Single());
long Count(long x,bool nth=false,bool independent=false)
{
    var info=new ProcessStartInfo(pc)
    {
        UseShellExecute=false, CreateNoWindow=true, RedirectStandardOutput=true
    };
    info.ArgumentList.Add(x.ToString(System.Globalization.CultureInfo.InvariantCulture));
    info.ArgumentList.Add("--threads=1");
    if (nth) info.ArgumentList.Add("--nth-prime");
    if (independent) info.ArgumentList.Add("--deleglise-rivat");
    using var proc=Process.Start(info) ?? throw new Exception("primecount unavailable");
    var result=proc.StandardOutput.ReadToEnd();
    proc.WaitForExit();
    Check(proc.ExitCode==0);
    return long.Parse(result.Trim(),System.Globalization.CultureInfo.InvariantCulture);
}

void Verify(long a,long c,long b)
{
    var (p,q,n,m,k)=Inspect(a,c,b);
    Check(Prime(p) && Prime(q));
    long u=Count(p), w=Count(q);
    Check(u==Count(p,independent:true) && w==Count(q,independent:true));
    Console.WriteLine($"b={b} a={a} c={c} p={p} q={q} K={k} n={n} m={m} pi(p)={u} pi(q)={w} errors=({u-n},{w-m})");
}

Verify(7,3,10);
Verify(8*589-1,3*589,12*589-2);
foreach (long C in new long[]{21,27})
{
    // Keep opposite signs. The function can rise, but drops by at most one.
    long lo=1, hi=C==21 ? 1_000_000_000L : 100_000_000_000L;
    Check(Count(C*lo)>lo && Count(C*hi)<=hi);
    while (lo+1<hi)
    {
        long v0=(hi+lo)/2;
        if (Count(v0*C)>v0) lo=v0;
        else hi=v0;
    }
    long v=hi, Q=C*v, P=Count(2*v,nth:true);
    Check(Count(Q)==v && Count(P)==2*v && Prime(P));
    long D0=Root(2*(Z)v*v/(C*P),2);
    Console.WriteLine($"C={C} v={v} P={P} Q={Q} floor(D0)={D0}");
    // Illustrative neighborhood only. The proof does not assume primality here.
    (long a,long c,long b)? best=null;
    Z score=0;
    for (long D=D0-100; D<=D0+100; D++)
    {
        if (D<1 || D%2==0) continue;
        long c=C*D, center=P*D/v;
        for (long a=center-40*C; a<=center+40*C; a++)
        {
            if (a<=2*c || a%C!=1 || (a-C)%4!=0) continue;
            long b=(a*C-1)/2, p=a*b+c, q=c*b+a;
            if (!Prime(p) || !Prime(q)) continue;
            Z err=Z.Abs(p-P)+2*Z.Abs(q-Q);
            if (best==null || err<score) { best=(a,c,b); score=err; }
        }
    }
    if (best is {} z) Verify(z.a,z.c,z.b);
    else Console.WriteLine("No prime pair in this sample");
}
