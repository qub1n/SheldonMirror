#:property CheckForOverflowUnderflow=true
#:property PublishAot=false
// dotnet run --file experiments/MirrorJoint.cs
// Add --exact for a certificate based on integer products and partial sieve counts.
// Reproduce a joint boundary calculation for one fixed pair. All tests are integral.
using System.Diagnostics;

static void Require(bool ok)
{
    if (!ok) throw new InvalidDataException("Joint check failed");
}

static long Count(long x,int? sieveDepth=null)
{
    var psi = new ProcessStartInfo(Path.GetFullPath("build/pc/primecount.exe"))
    {
        UseShellExecute=false, RedirectStandardOutput=true, CreateNoWindow=true,
        ArgumentList={x.ToString(System.Globalization.CultureInfo.InvariantCulture),"-t1"}
    };
    if (sieveDepth is int depth)
    {
        psi.ArgumentList.Add("--phi");
        psi.ArgumentList.Add(depth.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }
    using var proc = Process.Start(psi) ?? throw new InvalidOperationException();
    var result=proc.StandardOutput.ReadToEnd();
    proc.WaitForExit();
    Require(proc.ExitCode==0);
    return long.Parse(result.Trim(),System.Globalization.CultureInfo.InvariantCulture);
}

const int b=10_406_916, a=629_887, c=365_497;
const long X=(long)a*b+c, Y=(long)c*b+a, n=(long)a*c, m=n%b*b+n/b;
var composite=new bool[b];
for (int i=2;i<=b/i;i++)
    if (!composite[i])
        for (int j=i*i;j<b;j+=i) composite[j]=true;
int[] u=Enumerable.Range(a+1,b-a-1).Where(i=>!composite[i]).ToArray();

if (args is ["--exact"])
{
    int depth=Enumerable.Range(2,a-1).Count(i=>!composite[i]);
    Require(a==Math.Max(a,c) && X>Y && b<n && b<(long)a*a);
    // Both endpoints are below b^2. The small sieve is sufficient for primality.
    for (int i=2;i<b;i++)
        if (!composite[i]) Require(X%i!=0 && Y%i!=0);

    // Distinct products at or below z. Decreasing j avoids storing the triangle.
    long GridCount(long z)
    {
        long count=0;
        int j=u.Length-1;
        for (int i=0;i<=j;i++)
        {
            while (j>=i && (long)u[i]*u[j]>z) j--;
            if (j<i) break;
            count+=j-i+1;
        }
        return count;
    }
    long SelectProduct(long index)
    {
        long lo=0, hi=(long)u[^1]*u[^1];
        Require(index>=1 && index<=GridCount(hi));
        while (lo+1<hi)
        {
            long mid=lo+(hi-lo)/2;
            if (GridCount(mid)<index) lo=mid;
            else hi=mid;
        }
        Require(GridCount(hi-1)==index-1 && GridCount(hi)==index);
        return hi;
    }
    void CheckInterval(long z,long target,int leading,int last)
    {
        long s=Count(z,depth)-1; // phi also contains 1
        long h=depth+s-target;
        long below=SelectProduct(h), above=SelectProduct(h+1);
        long minBase=(below+2-last+leading-1)/leading;
        long maxBase=(above-2-last)/leading;
        Require((long)leading*b+last==z && below>last);
        Require(minBase==b+1 && maxBase==b && GridCount(z)<h);
        Console.WriteLine($"Z={z} S={s} actual={GridCount(z)} target={h} products={below},{above} bases=[{minBase},{maxBase}]");
    }
    CheckInterval(Y,m,c,a);
    CheckInterval(X,n,a,c);
    return;
}

long px=Count(X), py=Count(Y);
Require(px==Count(X-1)+1 && py==Count(Y-1)+1);
Require(px-n==4011 && py-m==1154);

// End of the prefix with (r-num/den)*s <= z. For a strict comparison
// the integral numerator decreases by one. Use the same rule for X and Y.
int End(int r,long z,long num=0,long den=1,bool strict=false)
{
    Int128 top=(Int128)z*den-(strict?1:0);
    long bottom=(long)r*den-num;
    long limit=(long)(top/bottom);
    int lo=0,hi=u.Length;
    while(lo<hi)
    {
        int mid=(lo+hi)/2;
        if (u[mid]<=limit) lo=mid+1; else hi=mid;
    }
    return lo;
}

// The fraction is the distance of (656519,9984757) from rs=X along r.
const long den=9_984_757, num=656_519L*den-X;
Require(num>0 && 8*num<den);
long tx=0,ty=0;
int common=0,onlyX=0,onlyY=0,both=0,strictX=0;
var move=new HashSet<int>();
var optional=new List<int>();
for (int i=0;i<u.Length;i++)
{
    int r=u[i];
    if ((long)r*r>X) break;
    int ex=End(r,X);
    tx+=ex-i;
    if ((long)r*r>Y) continue;
    common++;
    int ey=End(r,Y);
    ty+=ey-i;
    int dx=End(r,X,num,den)-ex, dy=End(r,Y,num,den)-ey;
    Require(dx is 0 or 1 && dy is 0 or 1);
    strictX+=End(r,X,num,den,true)-ex;
    if (dx==1)
    {
        move.Add(r);
        if (dy==1) both++; else onlyX++;
    }
    else if (dy==1) { onlyY++; optional.Add(r); }
}
long targetY=ty+py-m, targetX=tx+px-n;
Require(strictX<px-n && both+onlyX==px-n);
Require(both<=py-m && py-m<=both+onlyY);
foreach (int r in optional.Take((int)(py-m)-both)) move.Add(r);

// Recount both regions by two descending pointers with one shared row choice.
int jx=u.Length-1,jy=u.Length-1;
long testX=0,testY=0;
for (int i=0;i<u.Length;i++)
{
    long row=(long)u[i]*den-(move.Contains(u[i])?num:0);
    while (jx>=i && (Int128)row*u[jx]>(Int128)X*den) jx--;
    while (jy>=i && (Int128)row*u[jy]>(Int128)Y*den) jy--;
    if (jx<i) break;
    testX+=jx-i+1;
    testY+=Math.Max(0,jy-i+1);
}
Require(testX==targetX && testY==targetY);
Console.WriteLine($"pi(Y)={py}, pi(X)={px}, targets {m},{n}");
Console.WriteLine($"below={ty} strip={tx-ty}, targets {targetY},{targetX-targetY}");
Console.WriteLine($"common={common} onlyY={onlyY} onlyX={onlyX} both={both} strictX={strictX}");
Console.WriteLine($"row tolerance={num}/{den}, moved={move.Count}, adjusted={testY},{testX-testY}");
