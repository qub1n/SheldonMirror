// Numbers.cs references this pair in Bounds.CachedBand. This standalone
// experiment links Numbers.cs without the search implementation in Search.cs.
internal readonly record struct Range64(long L, long H);
