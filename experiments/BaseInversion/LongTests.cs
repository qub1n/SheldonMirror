using static System.Math;

static class LongTests
{
    static void Check(bool ok,string reason)
    {
        if (!ok) throw new Exception(reason);
    }
    public static void Run(int[] pi,bool sample)
    {
        var random=new Random(731012);
        int positive=0,partial=0,squares=0;
        for (int i=0;i<600;i++)
        {
            int b=random.Next(400,pi.Length);
            if (i%5==0) b=(int)Root(b,2)*(int)Root(b,2);
            int limit=(int)Root(b,2);
            int z=i%7==0 ? limit : random.Next(17,limit);
            int a=i%5==0 ? b-1 : random.Next(z,b+1);
            if (i%5==0 && pi[b]==pi[b-1] && pi[limit]>pi[limit-1]) squares++;
            var d=PartialCount.Delta(a,b,z);
            Check(d.Has(pi[b]-pi[a]),"Bad increment");
            int step=1+(b-a)/13;
            var sub=PartialCount.Blocks(a,b,z,step,43,521);
            Check(sub[0].L>=d.L && sub[0].H==d.H,"Bad partition");
            for (int j=0;j<sub.Length;j++)
            {
                int left=Min(b,a+j*step);
                Check(sub[j].Has(pi[b]-pi[left]) && sub[j].Width<=sub[0].Width,"Bad suffix");
                if (j+1==sub.Length) break;
                int exact=pi[Min(b,left+step)]-pi[left];
                Check(new Range64(sub[j].L-sub[j+1].L,sub[j].H-sub[j+1].H).Has(exact),"Bad block");
            }
            int survivors=0;
            for (int x=a+1;x<=b;x++)
            {
                int j=2;
                while (j<=z && x%j!=0) j++;
                if (j>z) survivors++;
            }
            Check(survivors==d.H && (z<limit || d.Width==0),"Bad partial sieve");
            if (d.L>0) positive++;
            if (d.Width>0) partial++;
            int l=random.Next(2,b+1),h=random.Next(l,b+1);
            var profile=new LongTransfer(new(b,pi[b]),a,d).For(new(l,h))!.Value;
            Check(PowerRank.At(l).Has(pi[l]) && PowerRank.At(h).Has(pi[h]),"Bad power rank");
            for (int j=l;j<=h;j++)
                Check(profile.N.Has(pi[j]) && !new Fraction(pi[j],j).Below(profile.Low) &&
                    !profile.High.Below(new(pi[j],j)),"Bad profile");
        }
        Check(positive>0 && partial>0 && squares>0,"Trivial oracle");
        Console.WriteLine($"oracle=600 positive={positive} partial={partial} primeSquares={squares}");
        var test=new LongTransfer(new(6000,pi[6000]),3000,PartialCount.Delta(3000,6000,37));
        foreach (bool inc in new[]{true,false})
            MaximumTests.Small(pi,inc,500,test.For);

        const long b0=Numbers.Max,k=24739954287740860;
        RankPin pin=new(b0,k);
        var analytic=new LongTransfer(pin,b0,new(0,0));
        var old=new RankTransfer(null,pin);
        const long a0=b0-1_500_000_000;
        Func<Range64,RankProfile?>? combined=null;
        if (sample)
        {
            var timer=Stopwatch.StartNew();
            const int step=1_000_000;
            var table=PartialCount.Blocks(a0,b0,500_000_000,step);
            var d=table[0];
            Console.WriteLine($"sample={d} elapsed={timer.Elapsed}");
            combined=m=>{
                int index=(int)((Max(0,m.H-a0)+step-1)/step);
                return new LongTransfer(pin,a0+(long)index*step,table[index]).For(m);
            };
            const long h1=1_000_000_000,w=9999;
            foreach (int den in new[]{100,50,25})
            {
                bool Fits(long offset,long extra)
                {
                    long end=b0-offset,start=end-w;
                    return (Z)(h1+1)*den*((Z)(d.Width+extra)*end+(Z)k*w)<=(Z)start*end;
                }
                bool Beyond(long offset) => Fits(offset,JumpSites.Count(a0)-JumpSites.Count(b0-offset-w));
                long l=b0-a0,r=b0-w-2;
                Check(Fits(l,(step+w)/2) && Beyond(l) && !Beyond(r),"Budget bracket");
                while (r-l>1)
                {
                    long mid=l+(r-l)/2;
                    if (Beyond(mid)) l=mid; else r=mid;
                }
                Check(Beyond(l) && !Beyond(l+1),"Budget cutoff");
                Console.WriteLine($"tolerance=1/{den} maxOffset={l} original={old.FarthestOffset(w+1,h1,new(1,den))}");
            }
        }
        foreach (long j in new long[]{1_000_000_000,1_450_000_000,1_500_000_000,1_550_000_000,1_600_000_000,10_000_000_000})
        {
            Range64 m=new(b0-j-9999,b0-j);
            var rank=PowerRank.At(m.H);
            var before=Bounds.Analytic(m.H);
            var both=combined?.Invoke(new(m.H,m.H))?.N;
            string extra=both is Range64 n ? $" combined=[{k-n.H},{k-n.L}]" : "";
            Console.WriteLine($"offset={j} old=[{k-before.High},{k-before.Low}] power=[{k-rank.H},{k-rank.L}]"+extra);
            foreach (bool inc in new[]{true,false})
            {
                Z Size(Func<Range64,RankProfile?> f) => MaximumStrip.Cover(m,inc,16,transfer:f)
                    .Aggregate(Z.Zero,(s,t)=>s+t.Count(t.Leading.L,t.Leading.H));
                Z v=Size(old.For),w=Size(analytic.For),u=combined==null ? w : Size(combined);
                Check(u<=w && w<v,"No improvement");
                Console.WriteLine($"inc={inc} before={v} power={w} combined={(combined==null ? "-" : u.ToString())}");
            }
        }
    }
}
