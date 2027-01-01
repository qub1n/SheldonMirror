// Section 47. Sieve counts reduced modulo 2^bits at every stage.
static partial class BlockRelations
{
    static int LowRank(int n,int bits)
    {
        int mask=(1<<bits)-1;
        var counts=new Dictionary<int,int>();
        var keys=new List<int>();
        for(int i=1;i<=n;)
        {
            int v=n/i;
            keys.Add(v);
            counts[v]=(v-1)&mask;
            i=n/v+1;
        }
        for(int p=2;p*p<=n;p++)
        {
            int prev=counts[p-1];
            if(counts[p]==prev)continue;
            foreach(int v in keys)
            {
                if(v<p*p)break;
                counts[v]=(counts[v]-counts[v/p]+prev)&mask;
            }
        }
        return counts[n];
    }

    public static void ResidueBand(int[] oracle)
    {
        for(int n=1;n<=4096;n++)
        for(int k=1;k<=5;k++) Check(LowRank(n,k)==oracle[n]%(1<<k));
        Sieve(oracle);
        int[] f=new int[Last],start=new int[Last];
        int[,] hist=new int[3,17];
        int[] open=new int[3],both=new int[3];
        int worst=0;
        for(int b=2;b<=Last;b++)
        {
            var rows=Candidates(b,f,start).ToArray();
            foreach(var x in rows)
            foreach(var y in rows)
            {
                if(x.A>=y.A || x.C<=y.C || x.D>=y.D || x.E<=y.E)continue;
                int type=(x.A>x.C?1:0)+(y.A>y.C?1:0);
                int Side(int a,int c,int d,int e,int A,int C,int D,int E)
                {
                    int P=start[a],Q=start[A],delta=Q-P-b*(D-d);
                    int l=Math.Max(e-(c+1)/2,E-(C+1)/2-delta);
                    int h=Math.Min(e-1,E-1-delta);
                    int g=Gcd(d,D);
                    long num=Math.Abs((long)(d/g)*A*P-(long)(D/g)*a*Q);
                    long den=(long)P*Q;
                    if(l<=h)
                    {
                        open[type]++;
                        Check(num>0 && num<den);
                    }
                    int Row(int i,int j,int target)
                    {
                        for(int k=1;k<=16;k++)
                        {
                            int m=1<<k;
                            if(m<=(j+1)/2)continue;
                            int r=LowRank(i*b,k);
                            Check(r==start[i]%m);
                            int gap=(target-1-r)&(m-1);
                            if(gap>=(j+1)/2)return k;
                        }
                        return 17;
                    }
                    int k=Math.Min(Row(a,c,b*d+e),Row(A,C,b*D+E));
                    if(l<=h)
                    {
                        Check(k<=16 && (P-b*d<l || P-b*d>h));
                        int m=1<<k;
                        int first=l+((LowRank(a*b,k)-b*d-l)&(m-1));
                        int gap=Math.Min(first-h,l+m-first);
                        Check(gap>0 && gap<=Math.Max(l-(P-b*d),P-b*d-h));
                        Console.WriteLine($"open b={b} type={type} a={a},{A} I={l},{h} R={P-b*d} k={k} gap={gap} B={num}/{den}");
                    }
                    return k;
                }
                int p=Side(x.A,x.C,x.D,x.E,y.A,y.C,y.D,y.E);
                int q=Side(y.C,y.A,y.E,y.D,x.C,x.A,x.E,x.D);
                if(Math.Max(p,q)<=16)both[type]++;
                int best=Math.Min(p,q);
                Check(best<=16);
                hist[type,best]++;
                if(best>worst)
                {
                    worst=best;
                    Console.WriteLine($"worst b={b} k={best} p={p} q={q} {x} {y}");
                }
            }
        }
        for(int t=0;t<3;t++)
        {
            Check(open[t]==new[]{6,9,2}[t] && both[t]==new[]{52,47,6}[t]);
            Check(Enumerable.Range(1,12).Sum(k=>hist[t,k])==both[t]);
            Console.WriteLine($"type={t} open={open[t]} both={both[t]} k=1..16 {string.Join(',',Enumerable.Range(1,16).Select(k=>hist[t,k]))}");
        }
    }
}
