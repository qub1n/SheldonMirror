using System.Numerics;

// Reference ranks for the joint error and fixed endpoint experiments.
static class IntegralPairs
{
    const int Last = 8192;
    const int LimitX = Last * Last;
    static readonly ulong[] bits = new ulong[LimitX / 64];
    static readonly int[] before = new int[bits.Length];

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Integral pair check failed");
    }

    static bool IsPrime(int x) => (bits[x>>6] & (1UL << (x&63))) != 0;
    static int Rank(int x) => before[x>>6] +
        BitOperations.PopCount(bits[x>>6] & (ulong.MaxValue >> (63-(x&63))));

    static void Sieve(int[] reference)
    {
        Array.Fill(bits,ulong.MaxValue);
        bits[0] &= ~3UL;
        for (int i=2; i*i<LimitX; i++)
            if (IsPrime(i))
                for (int j=i*i; j<LimitX; j+=i) bits[j>>6] &= ~(1UL<<(j&63));
        for (int i=1; i<bits.Length; i++)
            before[i]=before[i-1]+BitOperations.PopCount(bits[i-1]);
        for (int i=0; i<reference.Length; i++) Check(Rank(i)==reference[i]);
    }

    public static void Run(int[] reference)
    {
        Sieve(reference);
        JointErrors.Run(Rank);
    }
}
