// Subintervals of one prime-counting graph, sections 43-44.
static partial class MirrorEnvelope
{
    static void CutExample(int b,int a,int c,int A,int C,Func<long,long> rank)
    {
        long left=(long)b*a,right=(long)b*A;
        long d=(long)a*c/b,D=(long)A*C/b;
        long g=(long)Z.GreatestCommonDivisor(d,D),s=d/g,t=D/g;
        long first=rank(left),last=rank(right);
        long F(long p)=>(p+b/2)/b;
        Check(F(first)==d && F(last)==D && d<D);
        Z den=(Z)first*last,coeff=Z.Abs(s*(Z)A*first-t*(Z)a*last);
        Check(coeff<den);
        long l=long.MinValue,h=long.MaxValue,prev=first,steps=0;
        long ql=l,qh=h;
        Z Inc(Z rankDelta)=>coeff*rankDelta;
        Z total=0;
        var samples=new List<string>();
        var cuts=new SortedSet<long>{left,right};
        foreach(int parts in new[]{1,4,16,64})
        {
            for(int j=1;j<parts;j++)cuts.Add(left+(right-left)*j/parts);
            foreach(long x in cuts)
            {
                long p=rank(x);
                var (low,high)=Bounds.Analytic(x);
                l=Math.Max(l,low-p); h=Math.Min(h,high-p);
                ql=Math.Max(ql,F(p)*b-b/2-p);
                qh=Math.Min(qh,(F(p)+1)*b-b/2-1-p);
                Check(l<=0 && h>=0 && ql<=0 && qh>=0);
                if(parts==64)
                {
                    total+=Inc(p-prev);
                    steps+=p-prev;
                    prev=p;
                }
            }
            samples.Add($"{l}..{h}");
        }
        Check(steps==last-first && total==Inc(steps));
        // Locate a jump of the rounded rank by querying just its label.
        long x0=left,x1=right;
        while(x1-x0>4)
        {
            long mid=(x0+x1)/2;
            if(F(rank(mid))==d)x0=mid;
            else x1=mid;
        }
        long p0=rank(x0),p1=rank(x1);
        Check(F(p0)==d && F(p1)==d+1 && p1-p0<=2);
        long bound=(d+1)*b-b/2;
        long lo=bound-p1,hi=bound-p0-1;
        Check(lo<=0 && hi>=0 && hi-lo<=1 && coeff*(hi-lo)<den);
        Console.WriteLine($"b={b} a={a} d={d},{D} steps={steps} analytic={string.Join(" / ",samples)} labels={ql}..{qh} cross={x0},{x1} pi={p0},{p1} offset={lo}..{hi} coeff*1e6={coeff*1000000/den}");
    }

    public static void Subdivide(int[] oracle)
    {
        // Exhaust the small partitions, including ties in even bases.
        for(int b=5;b<=80;b++)
        for(int l=b;l<b*b;l++)
        for(int r=l+1;r<=Math.Min(l+4,b*b);r++)
        {
            int m=(oracle[l]+b/2)/b;
            if((oracle[r]+b/2)/b==m)continue;
            int k=(m+1)*b-b/2;
            for(int h=-b;h<=b;h++)
                Check((oracle[l]+h>=m*b-b/2 && oracle[l]+h<k &&
                    oracle[r]+h>=k && oracle[r]+h<k+b)==(k-oracle[r]<=h && h<k-oracle[l]));
        }
        var cache=new Dictionary<long,long>();
        long Rank(long x)
        {
            if(!cache.TryGetValue(x,out long p))cache[x]=p=Count(x);
            return p;
        }
        CutExample(7149,35,614,398,521,Rank);
        CutExample(5705,1276,389,5543,352,Rank);
        CutExample(7904,355,579,1523,519,Rank);
    }
}
