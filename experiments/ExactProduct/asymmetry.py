"""Compare rank lengths and signed errors in the exact-product experiment."""
import csv
from pathlib import Path
from statistics import median


def width(x, b):
    count = 0
    while x:
        x //= b
        count += 1
    return count


with (Path(__file__).resolve().parents[2] / "data/exact-product.csv").open() as f:
    reader = csv.reader(f)
    next(reader)
    rows = [tuple(map(int, row)) for row in reader]

rows.remove((10, 2, 73, 37, 21, 12, 12, 0))
for group in (2, 3, 4):
    print("k =", group if group < 4 else "4+")
    counts = [[0] * 3 for _ in range(3)]
    high = []
    full = []
    for b, k, p, q, n, m, u, delta in rows:
        if min(k, 4) != group:
            continue
        r = width(n, b)
        w = b ** (r - 1)
        e, h = n % b, u // w
        assert m // w == e and delta == u - m
        assert h == e or (delta > 0) == (h > e)
        if k <= 3:
            assert e != 0
        diff = width(m, b) - width(u, b)
        counts[1 + (diff > 0) - (diff < 0)][1 + (delta > 0) - (delta < 0)] += 1
        if r == k:
            full.append((e / b, u / b**k))
        if max(p, q) >= 10**7:
            high.append((abs(delta), u))
    print("rows len(m) vs len(u) <,=,> / columns delta -,0,+", counts)
    print("full length n, count and medians e/b, u/b^k", len(full),
          *map(median, zip(*full)))
    print("max >= 10^7, count, min relative error, within 10%, within 25%",
          len(high), min(d / u for d, u in high),
          sum(10*d <= u for d, u in high), sum(4*d <= u for d, u in high))
