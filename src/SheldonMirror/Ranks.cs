public static class Ranks
{
    // At each level only the two boundary prefixes need recursion.
    // Complete prefixes with next digit in [a,z] have reversed last digit in [a,z].
    public static Z Count(long b, int r, Z l, Z h, Z j, Z k, Z suffix = default, int digits = 0)
    {
        if (digits > r) return 0;
        Z power = Z.Pow(b, r - 1);
        l = Z.Max(l, power); h = Z.Min(h, power * b - 1);
        Z width = Z.Pow(b, r - digits), start = Reverse(suffix, b, digits) * width;
        return Visit(power, l, h, Z.Max(start, j), Z.Min(start + width - 1, k));
        Z Visit(Z w, Z lo, Z hi, Z min, Z max)
        {
            if (lo > hi || min > max) return 0;
            if (lo == 0 && hi == w * b - 1) return max - min + 1; if (w == 1) return Z.Max(0, Z.Min(hi, max) - Z.Max(lo, min) + 1);
            Z a = lo / w, z = hi / w;
            Z Edge(Z d) => Visit(w / b, Z.Max(0, lo - d * w), Z.Min(w - 1, hi - d * w), Ceil(min - d, b), Floor(max - d, b));
            Z Total(Z len) => len / b * Z.Max(0, z - a - 1) + Z.Max(0, Z.Min(len % b, z) - a - 1);
            return Edge(a) + (a == z ? 0 : Edge(z) + Total(max + 1) - Total(min));
        }
    }

    public static (Z First, Z Step)? Progression(Z a, Z residue, Z mod, Z low)
    {
        Z g = Z.GreatestCommonDivisor(a, mod);
        if (residue % g != 0) return null;
        Z step = mod / g, x = a / g, y = step, u = 1, v = 0;
        while (y != 0) { Z q = x / y; (x, y) = (y, x % y); (u, v) = (v, u - q * v); }
        Z f = u * (residue / g) % step;
        return (f + Ceil(low - f, step) * step, step);
    }

    public static IEnumerable<long[]> Factors(Z target, Range64[] ranges, int i = 0)
    {
        if (i == ranges.Length)
        {
            if (target == 1) yield return [];
            yield break;
        }
        var r = ranges[i];
        if (i == ranges.Length - 1)
        {
            if (target >= r.L && target <= r.H) yield return [(long)target];
            yield break;
        }
        for (long d = r.L; d <= r.H && d <= target; d++)
        {
            if (target % d != 0) continue;
            foreach (var tail in Factors(target / d, ranges, i + 1)) yield return [d, .. tail];
        }
    }
}
