using System.Numerics;

// Sections 17-22. Standalone finite test, no search-service data.
static partial class BlockRelations
{
    const int Last=32768, Limit=Last*Last;
    static readonly ulong[] bits=new ulong[Limit/128]; // odds only
    static readonly int[] before=new int[bits.Length];

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Block relation failed");
    }

    static bool PrimeAt(int n)=> n==2 || ((n&1)!=0 && (bits[n>>7]&(1UL<<((n>>1)&63)))!=0);
    static int Rank(int n)
    {
        if (n<2) return 0;
        int i=(n-1)>>1;
        return 1+before[i>>6]+BitOperations.PopCount(bits[i>>6]&(ulong.MaxValue>>(63-(i&63))));
    }
    static void Sieve(int[] oracle)
    {
        Array.Fill(bits,ulong.MaxValue);
        bits[0]&=~1UL;
        for (int p=3; p<Last; p+=2)
            if (PrimeAt(p))
                for (int j=p*p; j<Limit; j+=2*p) bits[j>>7]&=~(1UL<<((j>>1)&63));
        for (int i=1; i<bits.Length; i++)
            before[i]=before[i-1]+BitOperations.PopCount(bits[i-1]);
        for (int n=0; n<oracle.Length; n++) Check(Rank(n)==oracle[n]);
    }

    record struct Point(int A,int C,int D,int E,int WantP,int WantQ,int ActualP,int ActualQ);
    // Independent inclusion-exclusion over the same small primes for all blocks.
    static int CheckCarries(int b,int[] pi)
    {
        var terms=new List<(int d,int sign)>{(1,1)};
        for (int p=2; p<=b; p++)
        {
            if (pi[p]==pi[p-1]) continue;
            for (int j=terms.Count-1; j>=0; j--)
            {
                var (d,s)=terms[j];
                if (d*p<b*b) terms.Add((d*p,-s));
            }
        }
        for (int i=1; i<b; i++)
        {
            int start=pi[b]+i-1;
            foreach (var (d,s) in terms) start+=s*(i*(b%d)/d);
            Check(start==pi[i*b]);
            for (int j=1; j<b; j++)
            {
                int local=1;
                foreach (var (d,s) in terms)
                    if (i*b%d+j%d>=d) local+=s;
                Check(start+local==pi[i*b+j]);
                if (pi[i*b+j]>pi[i*b+j-1] && pi[j*b+i]>pi[j*b+i-1])
                {
                    foreach (int sign in new[]{-1,1})
                    {
                        var mask=Mask(b,i,j,sign);
                        int Direct(int t,int len) => Enumerable.Range(1,len)
                            .Count(r=>Gcd(t*b+r,b+sign)==1 || b+sign>b && pi[b+sign]>pi[b]);
                        Check(mask.p==Direct(i,j) && mask.q==Direct(j,i));
                    }
                }
            }
        }
        return (b-1)*(b-1);
    }

    static int Available(int b,int i,int j,int z)
    {
        int count=0;
        for (int r=1; r<=j; r++)
        {
            bool hit=false;
            for (int d=2; d<=z && d<=b; d++)
                if ((i*b+r)%d==0) {hit=true; break;}
            if (!hit) count++;
        }
        return count;
    }

    static void SmallCheck(int b,int[] pi,List<Point> rows)
    {
        int count=0;
        for (int a=2; a<b; a++)
        for (int c=2; c<b; c++)
        {
            int p=a*b+c,q=c*b+a,n=a*c,d=n/b,e=n%b,m=e*b+d;
            if (p==q || d==0 || e==0 || e>=c || d==e || (a<c)!=(d<e)) continue;
            if (pi[p]==pi[p-1] || pi[q]==pi[q-1] || p==n || p==m || q==n || q==m) continue;
            bool exact=pi[p]==n && pi[q]==m;
            bool start=2*Math.Abs(pi[a*b]-b*d)<b && 2*Math.Abs(pi[c*b]-b*e)<b;
            Check(!exact || start);
            if (!start) continue;
            var z=new Point(a,c,d,e,n-pi[a*b],m-pi[c*b],pi[p]-pi[a*b],pi[q]-pi[c*b]);
            Check(rows.Contains(z));
            count++;
        }
        Check(count==rows.Count);
    }

    static int Gcd(int a,int b)
    {
        while (b!=0) (a,b)=(b,a%b);
        return a;
    }

    // M is the squarefree part of b-1 or b+1, excluding factors above b.
    // Check both the single carries and the closed formulas for the whole sum.
    static (int p,int q) Mask(int b,int a,int c,int sign)
    {
        int n=b+sign,m=1;
        var terms=new List<(int d,int mu)>{(1,1)};
        for (int p=2; p<=b && n>1; p++)
        {
            if (n%p!=0) continue;
            m*=p;
            for (int i=terms.Count-1; i>=0; i--)
                terms.Add((terms[i].d*p,-terms[i].mu));
            while (n%p==0) n/=p;
        }
        int f=0,g=0,left=0,right=0;
        foreach (var (d,mu) in terms)
        {
            f+=mu*(c/d); g+=mu*(a/d);
            int l=(a*b%d+c%d>=d ? 1 : 0),r=(c*b%d+a%d>=d ? 1 : 0);
            if (sign<0) Check(l==r);
            else Check(l+r==(a%d!=0 && c%d!=0 ? 1 : 0));
            left+=mu*l;
            right+=mu*r;
        }
        if (sign>0)
            Check(left+right==1+(m==1?1:0)-(Gcd(a,m)==1?1:0)-(Gcd(c,m)==1?1:0));
        return (f+left,g+right);
    }

    // delta P + sign * delta Q with delta taken in order of increasing a.
    // Check the projections alone, without the absolute bounds (23).
    static bool Project(Point x,Point y,(int p,int q) u,(int p,int q) v,int sign)
    {
        int want=y.WantP-x.WantP+sign*(y.WantQ-x.WantQ);
        int actual=y.ActualP-x.ActualP+sign*(y.ActualQ-x.ActualQ);
        int low=2-u.p-(sign==1 ? u.q : v.q);
        int high=v.p+(sign==1 ? v.q : u.q)-2;
        Check(low<=actual && actual<=high);
        return low<=want && want<=high;
    }

    static readonly int[] cutoffs=[2,3,5,7,13,31,59];
    static readonly int[,] passed=new int[3,cutoffs.Length+2];
    static void Couple(int b,Point x,Point y,int type)
    {
        int good=0;
        foreach (int sign in new[]{-1,1})
        {
            var u=Mask(b,x.A,x.C,sign);
            var v=Mask(b,y.A,y.C,sign);
            if (Project(x,y,u,v,sign)) good++;
        }
        if (good==2)
        {
            passed[type,0]++;
            Console.WriteLine($"both special moduli b={b} {x} {y}");
        }
        for (int j=0; j<cutoffs.Length; j++)
        {
            int z=cutoffs[j];
            var u=(Available(b,x.A,x.C,z),Available(b,x.C,x.A,z));
            var v=(Available(b,y.A,y.C,z),Available(b,y.C,y.A,z));
            bool minus=Project(x,y,u,v,-1), plus=Project(x,y,u,v,1);
            if (j>0) Console.WriteLine($"pair b={b} type={type} z={z} {u} {v} minus={minus} plus={plus} {x} {y}");
            if (!minus || !plus) break;
            passed[type,j+1]++;
            if (j==cutoffs.Length-1 && good==2) Console.WriteLine($"projection survivor b={b} {x} {y}");
        }
        if (x.WantP-y.WantP==x.ActualP-y.ActualP && x.WantQ-y.WantQ==x.ActualQ-y.ActualQ)
            passed[type,cutoffs.Length+1]++;
    }

    static IEnumerable<Point> Candidates(int b,int[] f,int[] start)
    {
        for (int t=1; t<b; t++)
        {
            start[t]=Rank(b*t);
            f[t]=(start[t]+b/2)/b;
        }
        for (int a=2; a<b; a++)
        {
            int d=f[a];
            if (d==0 || 2*Math.Abs(start[a]-b*d)>=b) continue;
            int c=Math.Max(2,(b*d+a-1)/a);
            while (c<b && a*c<b*d+f[c]) c=(b*d+f[c]+a-1)/a;
            if (c>=b || a*c!=b*d+f[c]) continue;
            int e=f[c];
            if (a==c || d==e || e==0 || e>=c || (a<c)!=(d<e) || 2*Math.Abs(start[c]-b*e)>=b) continue;
            int p=a*b+c,q=c*b+a,n=a*c,m=e*b+d;
            if (!PrimeAt(p) || !PrimeAt(q) || p==n || p==m || q==n || q==m) continue;
            yield return new Point(a,c,d,e,n-start[a],m-start[c],Rank(p)-start[a],Rank(q)-start[c]);
        }
    }

    public static void Run(int[] oracle)
    {
        Sieve(oracle);
        Console.WriteLine($"Carry identities checked: {Enumerable.Range(2,47).Sum(b=>CheckCarries(b,oracle))}");
        int[] f=new int[Last], start=new int[Last];
        int total=0, duplicates=0, max=0, odd=0, small=0, exact=0;
        int[] orientations=new int[3];
        var rows=new List<Point>();
        for (int b=2; b<=Last; b++)
        {
            rows.Clear();
            int viable=0;
            foreach (var row in Candidates(b,f,start))
            {
                var (a,c,d,e,wp,wq,vp,vq)=row;
                foreach (var old in rows)
                {
                    Check(old.C!=c);
                    if (old.C<=c || old.D>=d || old.E<=e) continue;
                    int type=(old.A>old.C ? 1 : 0)+(a>c ? 1 : 0);
                    orientations[type]++;
                    Couple(b,old,row,type);
                }
                rows.Add(row);
                total++;
                if (b==7904 || b==6431) Console.WriteLine($"start b={b} {row}");
                Check(1<=vp && 2*vp<=c+1 && 1<=vq && 2*vq<=a+1);
                if (wp<1 || 2*wp>c+1 || wq<1 || 2*wq>a+1) continue;
                viable++;
                odd++;
                int z=b switch {215=>59,5059=>5,11113=>3,12164=>47,_=>59};
                int ap=Available(b,a,c,z),aq=Available(b,c,a,z);
                Console.WriteLine($"viable b={b} {row} cutoff={z} upper={ap},{aq}");
                Check(vp<=ap && vq<=aq);
                if (wp<=ap && wq<=aq)
                {
                    small++;
                    Check(b==10 && a==7 && c==3);
                }
                if (wp==vp && wq==vq)
                {
                    exact++;
                    Check(b==10 && a==7 && c==3);
                }
            }
            Check(viable<=1);
            if (b<=511) SmallCheck(b,oracle,rows);
            if (rows.Count>1) duplicates++;
            max=Math.Max(max,rows.Count);
            if (b==16384)
                Check(total==1419 && duplicates==76 && max==3 && odd==5 && small==1 && exact==1);
            if (b==8192 || b==16384 || b==Last)
                Console.WriteLine($"b=2..{b} start={total} duplicate bases={duplicates} max={max} pairs={string.Join(',',orientations)} odd={odd} exact={exact}");
        }
        for (int i=0; i<3; i++)
            Console.WriteLine($"type={i} paired survivors masks, {string.Join(',',cutoffs)}, exact deltas: {string.Join(',',Enumerable.Range(0,cutoffs.Length+2).Select(j=>passed[i,j]))}");
        Check(total==2677 && duplicates==126 && max==3 && odd==5 && small==1 && exact==1);
        Check(orientations.SequenceEqual(new[]{52,47,6}));
        for (int i=0; i<3; i++) Check(passed[i,5]==0 && passed[i,cutoffs.Length+1]==0);
    }
}
