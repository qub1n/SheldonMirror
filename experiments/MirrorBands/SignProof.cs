// Exhaust the small end of the separation theorem, independent of stored hits.
internal static class SignProof
{
    static long Reverse(long x, int b)
    {
        long y=0;
        while(x>0) { y=checked(y*b+x%b); x/=b; }
        return y;
    }

    public static void Run()
    {
        const int cutoff=20_000_000, limit=50_000_000;
        var composite=new bool[limit+1];
        for(int p=2;p*p<=limit;p++) if(!composite[p])
            for(int j=p*p;j<=limit;j+=p) composite[j]=true;
        var primes=new int[cutoff/2+1];
        var best=new int[primes.Length];
        int m=0, last=0;
        long negative=0, tested=0;
        for(int q=2;q<=limit;q++) {
            if(composite[q]) continue;
            m++;
            // best[n] minimizes i/P_i for 2 <= i <= n. A prime 2
            // cannot be the smaller member of a nontrivial mirror.
            for(int n=last;n>=2;n--) {
                int i=best[n];
                if((long)q*i>(long)primes[i]*m) break;
                int p=primes[n];
                if((long)q*n>(long)p*m) continue;
                negative++;
                int g=q-p,h=m-n;
                while(h>0) (g,h)=(h,g%h);
                void Trial(int b)
                {
                    if(b>=p) return;
                    tested++;
                    if(Reverse(m,b)==n && Reverse(p,b)==q && Reverse(q,b)==p && p!=m)
                        throw new Exception($"counterexample {b} {p} {q} {n} {m}");
                }
                // b-1 divides both differences even if m ends in zero.
                for(int d=1;d<=g/d;d++) if(g%d==0) {
                    Trial(d+1);
                    if(d!=g/d) Trial(g/d+1);
                }
            }
            if(q<cutoff) {
                last=m;
                primes[m]=q;
                int i=best[m-1];
                best[m]=m<=2 || (long)m*primes[i]<(long)i*q ? m : i;
            }
        }
        int k=best[last];
        long upper=Bounds.Analytic(limit).High+1;
        if((long)k*limit<=upper*primes[k]) throw new Exception("tail bound");
        Console.WriteLine($"pi(limit)={m}, min={k}/{primes[k]}, li upper={upper}, negative={negative}, bases={tested}");
    }
}
