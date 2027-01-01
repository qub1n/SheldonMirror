static class StepBounds
{
    internal const long Scale = 1L << 48;

    // log(x/y), 1 <= x/y <= 2. Bound the Taylor tail after 20 terms by 1/Scale.
    internal static (long lo, long hi) LogRatio(long x, long y)
    {
        Z a = x-y, b = x+y, power = a, divisor = b;
        long lo = 0;
        for (int j = 1; j < 40; j += 2)
        {
            lo += (long)(2 * Scale * power / (j * divisor));
            power *= a*a;
            divisor *= b*b;
        }
        return (lo,lo+21);
    }
}
