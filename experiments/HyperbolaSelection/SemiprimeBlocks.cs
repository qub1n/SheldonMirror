using static System.Math;

// A simultaneous projection near the upper end of the semiprime domain.
// The constants and inequalities are derived in docs/hyperbola-selection.md, section 10.
static class SemiprimeBlocks
{
    const long Y = Numbers.Max, U = 24_739_954_320_000_000;
    const long T = 157_200_000, A = 157_289_396, HMax = U/T-T;
    const long S = 1_000_000_000_000_000, alpha = U/1000, g = 3993;
    const long d0 = 3_891_332, slope = alpha-2*A*g;
    const long low = -206_000_000_000_000, high = 118_000_000_000_000;
    const long b0 = 6_353_800_000, b1 = 6_362_000_000;
    const long L0 = 4_144_500, L1 = 4_144_654, L2 = 4_144_653, D = 100_000;
    const long err = 803, E = 51_000_000, debt = 530_000_000;
    const long minX = 998_800_000_000_000_000;
    static readonly long offset = (long)((Z)alpha*A-d0*(Z)S)+g*(U-A*A);

    static void Check(bool ok)
    {
        if (!ok) throw new Exception("Block certificate failed");
    }

    // exp(x/D) times S, then bound the remaining series by twice the last term.
    static (Z lo,Z hi) Exp(long x)
    {
        Z u = S, v = S, a = S, b = S;
        for (long j = 1; j <= 180; j++)
        {
            u = u*x/(j*D);
            v = Ceil(v*x,j*D);
            a += u; b += v;
        }
        Check(2*x < 181*D);
        return (a,b+2*v);
    }

    static void Constants()
    {
        var bottom = Bounds.Analytic(900_000);
        Check(bottom.High+1 < 72_000 && Exp(13*D).hi < (Z)12*211*211*S);
        Check(264L*264*212*2533*2533 < 77L*77*211*12*2532*2532);
        Check(Exp(30*D).hi < (Z)12*1_000_000*1_000_000*S);
        Check(Exp(33*D).lo > ((Z)42*2_000_200*2_000_200+2_000_200)*S);
        Console.WriteLine($"upper bound at 900000 before undoing rounding: {bottom.High}");
        var anchor = Bounds.Analytic(Y);
        Console.WriteLine($"rank window at Y {anchor}");
        Check(anchor.High+1 <= U && U-anchor.Low+1 <= 100_000_000);
        Check(Exp(L0).hi < (Z)minX*S && Exp(L2).hi < (Z)Y*S && Exp(L1).lo > (Z)Y*S);
        Check(1_000_000_000L*(Z)195*(41*41+2*41+10) < E*(Z)100*41*41*41);
        Check(U/1000*1000 == U && A*A <= U && (A+1)*(A+1)>U);
        Check(HMax == 178844 && A-T < 90000 && U/T-A < 90000);
        Z pFloor = (Z)Y*D - (Z)L1*(U-T*T);
        Check(pFloor > (Z)(b0+3)*T*D && (Z)T*b0 > minX);
        Check((Z)(Y-minX)*(Y-minX) < (debt-100_000_000)*(Z)2*minX*41*41);
        Check((U/T)*((Z)Y*D + L1*debt) < (b1-1)*(Z)D*U);
        Check((Z)E*D < (Z)err*b0);
        Check(((Z)U*L2-(Z)Y*D)*S > (g-3)*(Z)b1*Y*D);
        Check(((Z)U*L1-(Z)Y*D)*S < (g+3)*(Z)b0*Y*D);
        Z linearError = 3*(U-T*T)+g*90000*90000;
        Z correction = Ceil((Z)alpha*(L1*debt+D*HMax)+(Z)S*D*HMax,D*b0);
        Check(linearError + correction <= -low && linearError + Ceil((Z)S*HMax,b0) <= high);
        Check(slope > 0 && high-low < S);
        for (long R=1; R<=3; R++)
        {
            var (l,u)=Gaps(R);
            Check(l+(l&1)>u);
        }
        Check(Gaps(4).l>165 && U/157_289_314-157_289_314==165);
    }

    // H = r-t even, R = |d-e|. sigma=+1 means a=r, c=t.
    static (long l,long u) Gaps(long R)
        => ((L0*(R*D-err)+D*D-1)/(D*D),L1*(R*D+err)/(D*D));

    // S*d lies between S*d0 + center + slope*(t-A) + [low,high].
    static long Center(long H,long sigma) => offset+((sigma>0 ? alpha : 0)-g*A)*H;
    static long Down(long x,long y) => x/y-(x%y < 0 ? 1 : 0);
    static long Up(long x,long y) => -Down(-x,y);
    static long Last(long H) => (Root(4*(Z)U+H*H,2)-H)/2;

    static void Sweep(long first,Action<long,long,long,long> visit)
    {
        long hMax = U/first-first;
        long gaps = 0, strips = 0;
        for (long R=1; ; R++)
        {
            var (l,u) = Gaps(R);
            if (l > hMax) break;
            for (long H=l+(l&1); H <= Min(hMax,u); H+=2)
            {
                gaps++;
                long end = Last(H);
                for (long sigma=-1; sigma<=1; sigma+=2)
                {
                    long center = Center(H,sigma);
                    long dl = d0+Up(center+slope*(first-A)+low,S);
                    long dh = d0+Down(center+slope*(end-A)+high,S);
                    if (((dl-R)&1)==0) dl++; // e=d-sigma*R odd
                    for (long d=dl; d<=dh; d+=2)
                    {
                        strips++;
                        long v = S*(d-d0)-center;
                        long start = Max(first,A+Up(v-high,slope));
                        long last = Min(end,A+Down(v-low,slope));
                        for (long t=start|1; t<=last; t+=2)
                            visit(t,H,sigma*R,d);
                    }
                }
            }
        }
        Console.WriteLine($"first={first} Hmax={hMax} gaps={gaps} strips={strips}");
    }

    // Evaluate the two inequalities directly on every odd pair in a small triangle.
    static void Oracle()
    {
        const long first = A-2000;
        var expected = new HashSet<(long,long,long,long)>();
        for (long t=first|1; t<=A; t+=2)
        for (long r=t+2; r<=U/t; r+=2)
        {
            long H=r-t, R=(H*D+L0/2)/L0;
            // In this triangle |R-H/(L0/D)| < 0.012, so only the nearest R can work.
            if (H*D*D < L0*(R*D-err) || H*D*D > L1*(R*D+err)) continue;
            foreach (long a in new[] {t,r})
            {
                long signed = a==t ? -R : R;
                Z mid = (Z)alpha*a+g*(U-A*A-A*(t+r-2*A));
                for (long d=(long)Ceil(mid+low,S); d*(Z)S <= mid+high; d++)
                    if ((d-signed)%2!=0) expected.Add((t,H,signed,d));
            }
        }
        var actual = new HashSet<(long,long,long,long)>();
        Sweep(first,(t,h,s,d) => Check(actual.Add((t,h,s,d))));
        Check(expected.Count>0 && expected.SetEquals(actual));
        Console.WriteLine($"oracle tuples={expected.Count}");
    }

    public static void Run()
    {
        Constants();
        Oracle();
        long tested=0, divisible=0, legal=0, semiprime=0;
        Sweep(T,(t,h,s,d) =>
        {
            tested++;
            long r=t+h, n=t*r;
            if ((n+s)%(2*d)!=d) return;
            divisible++;
            long b=(n+s)/d-1, a=s>0?r:t, c=s>0?t:r;
            long p=a*b+c, q=c*b+a;
            if (b<=Max(a,c) || p>Y || q>Y || n/b!=d || n%b!=d-s) return;
            legal++;
            int f=SmallestFactor(t), j=SmallestFactor(r);
            Console.WriteLine($"integer t={t} r={r} H={h} s={s} d={d} b={b} factors={f},{j}");
            if (f!=t || j!=r) return;
            semiprime++;
            Console.WriteLine($"candidate t={t} r={r} d={d} e={d-s} b={b} p={p} q={q}");
            if (!Prime(p) || !Prime(q)) return;
            var x=Bounds.Analytic(p);
            var y=Bounds.Analytic(q);
            long m=(d-s)*b+d;
            if (x.Low<=n && n<=x.High && y.Low<=m && m<=y.High)
                throw new Exception($"Verify survivor p={p} q={q} n={n} m={m}");
        });
        Console.WriteLine($"tested={tested} divisible={divisible} legal={legal} semiprime={semiprime}");
    }

    static int SmallestFactor(long x)
    {
        for (int p=2; p<=x/p; p++) if (x%p==0) return p;
        return checked((int)x);
    }
}
