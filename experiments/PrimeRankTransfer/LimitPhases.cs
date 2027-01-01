// Sections 31-32. Check the finite inequality with rational slopes.
// The slopes approximate 1/log(ab), but ANY rational slope is valid.
static class LimitPhases
{
    const long Scale=1_000_000;
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Phase separation check failed");
    }

    static long Distance(long numerator,long modulus)
    {
        long r=Math.Abs(numerator%modulus);
        return Math.Min(r,modulus-r);
    }

    static void Pair(int[] pi,int b,int a,int c,int A,int C,long slope,int lower)
    {
        int F(int t)=>(pi[t*b]+b/2)/b;
        long n=(long)b*b-1;
        long Phase(int t,int j)
        {
            int p=t*b+j,q=j*b+t;
            Check(pi[p]>pi[p-1] && pi[q]>pi[q-1] && F(t)*b+F(j)==t*j);
            Check(F(t)>0 && F(j)>0 && (t-j)*(F(t)-F(j))>0);
            long x=pi[p]-t*j,y=pi[q]-F(j)*b-F(t);
            Check(Math.Abs(x)<b && Math.Abs(y)<b);
            return b*x-y;
        }
        long u=A-a;
        long actual=Distance(Phase(A,C)-Phase(a,c),n);
        long error=0;
        for (int j=0;j<(u+1)*b;j++)
            error=Math.Max(error,Math.Abs((pi[a*b+j]-pi[a*b])*Scale-slope*j));
        long penalty=2*error+slope*Math.Abs(c-C)+Scale*Math.Abs(F(c)-F(C));
        Z den=(Z)b*Scale*(b-1);
        Z num=((Z)b*Distance(u*slope,Scale)-penalty)*(b-1)-2*(Z)b*Scale;
        Check((Z)actual*den>=num*n);
        Check(lower>0 ? 1000*num>lower*den : num<=0);
        Console.WriteLine($"b={b} E*1e6={error} lower*1e6={num*Scale/den} actual={actual}/{n}");
    }

    public static void Run(int[] reference)
    {
        const int cap=5_000_000;
        int[] pi=new int[cap+1];
        for (int p=2;p*p<=cap;p++)
            if (pi[p]==0)
                for (int j=p*p;j<=cap;j+=p) pi[j]=1;
        for (int j=2;j<=cap;j++) pi[j]=pi[j-1]+1-pi[j];
        Check(reference.SequenceEqual(pi.Take(reference.Length)));
        Pair(pi,797,12,67,25,96,109102,236);
        Pair(pi,1327,601,106,632,105,73587,247);
        Pair(pi,3151,41,308,83,266,84969,173);
        Pair(pi,7904,165,623,355,579,71017,0);
    }
}
