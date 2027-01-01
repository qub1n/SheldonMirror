static class MirrorAudit
{
    // At row ell remove exactly products ell*h with h>=ell and
    // no smaller prime divisor. Maintain only floor quotients of x.
    public static long Rank(long x)
    {
        int u=(int)Math.Sqrt(x);
        while ((long)u*u>x) --u;
        while ((long)(u+1)*(u+1)<=x) ++u;
        var small=new long[u+1];
        var big=new long[u+1];
        for(int i=1;i<=u;i++){ small[i]=i-1; big[i]=x/i-1; }
        for(int l=2;l<=u;l++)
        {
            if(small[l]==small[l-1]) continue;
            long before=small[l-1],sq=(long)l*l;
            int stop=(int)Math.Min(u,x/sq);
            for(int i=1;i<=stop;i++)
            {
                long j=(long)i*l;
                big[i]-=(j<=u ? big[j] : small[x/j])-before;
            }
            for(int i=u;i>=sq;i--) small[i]-=small[i/l]-before;
        }
        return big[1];
    }

    static bool Prime(long x)
    {
        for(long j=2;j<=x/j;j++) if(x%j==0) return false;
        return x>=2;
    }
    static long Reverse(long b,long x)
    {
        long y=0;
        for(;x>0;x/=b)y=b*y+x%b;
        return y;
    }
    static void Check(bool ok)
    {
        if(!ok) throw new Exception("inconsistent mirror audit");
    }
    public static void Run(string archive,string snapshot)
    {
        int count=0;
        for(int x=1;x<=5000;x++)
        {
            if(Prime(x)) count++;
            Check(count==Rank(x));
        }
        var old=File.ReadLines(archive).Skip(1).ToHashSet();
        var seen=new HashSet<(long,long,long)>();
        var bases=new HashSet<long>();
        var newBases=new HashSet<long>();
        var residueStats=new Dictionary<(bool fresh,string test),List<long>>();
        var stats=new SortedDictionary<string,int>();
        var ranks=new Dictionary<long,long>();
        var closest=new List<(long b,long p,long q,long n,long m,long w,long near)>();
        long Verified(long p)
        {
            if(!ranks.TryGetValue(p,out long r))
            {
                Check(Prime(p));
                ranks[p]=r=Rank(p);
            }
            return r;
        }
        foreach(string row in File.ReadLines(snapshot).Skip(1))
        {
            var f=Array.ConvertAll(row.Split(','),long.Parse);
            long b=f[0],p=f[1],q=f[2],n=f[3],m=f[4];
            bool fresh=!old.Remove(row);
            Check(b>=2 && p<q && seen.Add((b,p,q)) && f.Skip(1).Distinct().Count()==4);
            Check(Reverse(b,p)==q && Reverse(b,q)==p && Reverse(b,m)==n);
            Check(Verified(p)==n && Verified(q)==m);
            bases.Add(b);
            long w=1;
            int k=0;
            for(long x=p;x>0;x/=b) { w*=x%b; k++; }
            bool both=Reverse(b,n)==m;
            bool hit=(w==n && both) || w==m;
            if(hit || !both) Console.WriteLine($"hit={hit} both={both} {row}");
            Check((n-m)%(b-1)==0);
            void Match(string test)
            {
                if (!residueStats.TryGetValue((fresh,test),out var values))
                    residueStats[(fresh,test)]=values=[];
                values.Add(b);
            }
            if(w==0) Match("zero");
            else
            {
                bool sum=(w-n)%(b-1)==0;
                bool last=(w-m)%b==0 || (both && (w-n)%b==0);
                if(sum) Match("b-1");
                if(last) Match("b");
                if(k==2) Check(hit==(sum && last));
            }
            if(!fresh) continue;
            newBases.Add(b);
            string key=$"k={k} "+(w==0?"zero":w<n?"below":w>m?"above":w==n||w==m?"equal":"between");
            stats[key]=stats.GetValueOrDefault(key)+1;
            long near=(Int128)Math.Abs(w-n)*m<(Int128)Math.Abs(w-m)*n?n:m;
            closest.Add((b,p,q,n,m,w,near));
        }
        Check(old.Count==0);
        Console.WriteLine($"rows={seen.Count} bases={bases.Count} endpoints={ranks.Count} new={closest.Count} newBases={newBases.Count}");
        foreach(var (key,values) in residueStats) Console.WriteLine($"{key}: {string.Join(',',values)}");
        foreach(var x in stats) Console.WriteLine(x);
        closest.Sort((x,y)=>((Int128)Math.Abs(x.w-x.near)*y.near).CompareTo((Int128)Math.Abs(y.w-y.near)*x.near));
        foreach(var x in closest.Take(3)) Console.WriteLine($"closest {x}");
    }
}
