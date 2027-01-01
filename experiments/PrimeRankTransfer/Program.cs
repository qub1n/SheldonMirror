const int limit = 512 * 512;
var composite = new bool[limit + 1];
composite[0] = composite[1] = true;
for (int f = 2; f * f <= limit; f++)
    if (!composite[f])
        for (int j = f * f; j <= limit; j += f) composite[j] = true;
var pi = new int[limit + 1];
var primes = new List<int> { 0 }; // one-based
for (int x = 1; x <= limit; x++)
{
    pi[x] = pi[x - 1] + (composite[x] ? 0 : 1);
    if (TrialPrime(x)) primes.Add(x);
    Check(pi[x] == primes.Count - 1, $"rank at {x}");
}

if (args.Contains("--residue-band"))
{
    BlockRelations.ResidueBand(pi);
    return;
}

if (args.Contains("--subdivide"))
{
    MirrorEnvelope.Subdivide(pi);
    return;
}

if (args.Contains("--joint-band"))
{
    MirrorEnvelope.Joint(pi);
    return;
}

if (args.Contains("--envelope"))
{
    MirrorEnvelope.Run(pi,args.Contains("--verify-ranks"),args.Contains("--plot"));
    return;
}

if (args.Contains("--geometry"))
{
    RankGeometry.Run(pi);
    return;
}

if (args.Contains("--limits"))
{
    LimitPhases.Run(pi);
    return;
}

if (args.Contains("--fourier"))
{
    BlockRelations.Fourier(pi);
    return;
}

if (args.Contains("--thresholds"))
{
    ProductCells.RunThresholds(pi);
    return;
}

if (args.Contains("--products"))
{
    ProductCells.Run(pi);
    return;
}

if (args.Contains("--residuals"))
{
    CarryResiduals.Run(pi);
    return;
}

if (args.Contains("--blocks"))
{
    BlockRelations.Run(pi);
    return;
}

if (args.Length != 0) throw new ArgumentException("Unknown experiment.");
IntegralPairs.Run(pi);

static bool TrialPrime(int n)
{
    for (int i = 2; i * i <= n; i++)
        if (n % i == 0) return false;
    return n >= 2;
}

static void Check(bool ok, string detail)
{
    if (!ok) throw new InvalidOperationException(detail);
}
