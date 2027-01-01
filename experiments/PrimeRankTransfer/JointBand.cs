// Section 41. Compare two independent intervals with the same intervals
// restricted to a common translated rank graph.
static partial class MirrorEnvelope
{
    record Candidate(long B,long A,long C,long D,long E,long P,long Q,long RankP,long RankQ);
    static (long lo,long hi,long r,long start) Interval(Candidate v,bool q)
    {
        long j=q?v.A:v.C,end=q?v.Q:v.P,rank=q?v.RankQ:v.RankP;
        long e=q?v.D:v.E,d=q?v.E:v.D;
        long start=rank-Increment(end-j,end);
        return (e-(j+1)/2,e-1,start-v.B*d,start);
    }
    public static void Joint(int[] pi)
    {
        var sieve=new bool[300100];
        for(int p=2;p*p<sieve.Length;p++)
            if(!sieve[p]) for(int j=p*p;j<sieve.Length;j+=p) sieve[j]=true;
        primes=Enumerable.Range(2,sieve.Length-2).Where(i=>!sieve[i]).ToArray();
        Check(primes.Count(p=>p<pi.Length)==pi[^1]);
        var rows=new List<Candidate>();
        foreach (var line in File.ReadLines("data/rank-windows.csv").Skip(1))
        {
            var z=Array.ConvertAll(line.Split(','),long.Parse);
            long b=z[0],p=z[1],q=z[2],n=z[3],m=z[4],a=p/b,c=p%b,d=n/b,e=n%b;
            if (b<=32768 || a*c!=n || q!=c*b+a || m!=e*b+d || d<=0 || e<=0 ||
                a>=b || d>=b || (a-c)*(d-e)<=0) continue;
            Check(Math.Max(p,q)<(long)primes[^1]*primes[^1]);
            rows.Add(new(b,a,c,d,e,p,q,z[5],z[6]));
        }
        var counts=new int[3,8];
        int[] excluded=new int[3],fine=new int[3];
        foreach (var group in rows.Distinct().GroupBy(x=>x.B))
        {
            var sorted=group.OrderBy(x=>x.A).ToArray();
            if (sorted.Length<2) continue;
            var bounds=sorted.Select(x=>Interval(x,false)).ToArray();
            for (int i=0;i<sorted.Length;i++)
            for (int j=i+1;j<sorted.Length;j++)
            {
                var x=sorted[i];var y=sorted[j];
                if (x.A>=y.A || x.C<=y.C || x.D>=y.D || x.E<=y.E ||
                    Z.GreatestCommonDivisor(x.D,y.D)!=1) continue;
                int type=(x.A>x.C?1:0)+(y.A>y.C?1:0);
                counts[type,0]++;
                var a=bounds[i];var b=bounds[j];
                long delta=b.r-a.r;
                long lo=Math.Max(a.lo,b.lo-delta),hi=Math.Min(a.hi,b.hi-delta);
                if (lo>hi) continue;
                counts[type,1]++;
                Z den=(Z)a.start*b.start;
                Z alpha=(Z)x.D*y.A*a.start,beta=(Z)y.D*x.A*b.start;
                Z old=alpha*(b.hi-b.lo)+beta*(a.hi-a.lo);
                Z width=Z.Abs(alpha-beta)*(hi-lo);
                Check(width<=old);
                if (old<den) counts[type,2]++;
                if (width<den) counts[type,3]++;
                Z J=(Z)x.D*y.A-(Z)y.D*x.A;
                Z center=(Z)x.B*x.D*y.D*(y.A*(Z)a.start-x.A*(Z)b.start);
                Z f(long r)=>center+alpha*(r+delta)-beta*r;
                Check(f(a.r)==den*J);
                Z min=Z.Min(f(lo),f(hi)),max=Z.Max(f(lo),f(hi));
                if (Ceil(min,den)>Floor(max,den)) counts[type,4]++;
                bool accepted=min<=den*J && den*J<=max;
                // All endpoints have denominator den. Compute the distance
                // to the nearest point of the required residue class using
                // twice the midpoint, without rounding half-integers.
                Z twice=Z.Abs(2*den*J-min-max);
                Check(twice==Z.Abs(alpha-beta)*Z.Abs(2*a.r-lo-hi));
                Check((twice>width)==!accepted);
                Z b0=x.B;
                Z cc=(Z)x.C*y.C;
                Z rhs=(Z)x.D*x.C*y.E-(Z)y.D*y.C*x.E;
                Check(Z.GreatestCommonDivisor(cc,b0)==1 && (cc*J-rhs)%b0==0);
                Z gap=2*b0*den;
                Z mod=twice%gap;
                Z distance=Z.Min(mod,gap-mod);
                if(distance>width) excluded[type]++;
                else Console.WriteLine($"alias {x} {y} witness={Ceil(min-J*den,b0*den)} width/1000={width/(1000*den)}");
                if(width<b0*den) fine[type]++;
                if(x.B is 81989 or 51047 or 174999 or 81257)
                    Console.WriteLine($"b={x.B} a={x.A},{y.A} J={J} b-residue={J%b0} midpoint*1000={Floor(500*(min+max),den)} half*1000={Floor(500*width,den)} dist*1000={Floor(500*twice,den)} moddist*1000={Floor(500*distance,den)}");
                bool direct=a.lo<=a.r && a.r<=a.hi && b.lo<=b.r && b.r<=b.hi;
                Check(accepted==(direct || alpha==beta));
                if (accepted) counts[type,5]++;
                var u=Interval(x,true);var v=Interval(y,true);
                long diff=v.r-u.r;
                if (Math.Max(u.lo,v.lo-diff)<=Math.Min(u.hi,v.hi-diff))
                {
                    counts[type,6]++;
                    long qlo=Math.Max(u.lo,v.lo-diff),qhi=Math.Min(u.hi,v.hi-diff);
                    Console.WriteLine($"both differences b={x.B} P=[{lo-a.r},{hi-a.r}] Q=[{qlo-u.r},{qhi-u.r}] width x1000={1000*width/den} old x1000={1000*old/den}");
                    Check(Math.Max(lo-a.r,qlo-u.r)>Math.Min(hi-a.r,qhi-u.r));
                }
                if (alpha==beta) counts[type,7]++;
                if (counts[type,1]<=2 || width<den && old>=den)
                    Console.WriteLine($"type={type} b={x.B} a={x.A},{y.A} d={x.D},{y.D} delta={delta} [{lo},{hi}] R={a.r} widths x1000={1000*old/den},{1000*width/den} integers={Ceil(min,den)}..{Floor(max,den)} J={J}");
            }
        }
        int[][] expected=[[1055,15,0,2,2,0,0,0],[6786,16,0,0,0,0,0,0],[7905,17,0,0,0,0,1,0]];
        for(int i=0;i<3;i++)
        {
            var actual=Enumerable.Range(0,8).Select(j=>counts[i,j]).ToArray();
            Console.WriteLine($"type={i} "+string.Join(" ",actual)+$" narrow={fine[i]} excluded={excluded[i]}");
            Check(actual.SequenceEqual(expected[i]));
            Check(fine[i]==expected[i][1] && excluded[i]==expected[i][1]-(i==2?1:0));
        }
    }
}
