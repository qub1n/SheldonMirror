"""Cross-check every reported rank and compare a small domain exhaustively."""
import csv
import math
from pathlib import Path
import numpy as np

source = Path(__file__).resolve().parents[2] / "data/exact-product.csv"
with source.open() as f:
    rows = [tuple(map(int, row)) for row in list(csv.reader(f))[1:]]
assert len(set(rows)) == len(rows)

def digits(x, base):
    while x:
        x, last = divmod(x, base)
        yield last

def reverse(x, base):
    y = 0
    for d in digits(x, base):
        y = y*base+d
    return y

targets = set()
for b, k, p, q, n, m, rank, error in rows:
    assert len({p, q, n, m}) == 4 and 2 <= b < min(p, q) and max(p, q) <= 10**9
    assert b**(k-1) <= p < b**k and math.prod(digits(p, b)) == n
    assert reverse(p, b) == q and reverse(q, b) == p
    assert reverse(n, b) == m and rank-m == error
    targets.update(((p, n), (q, rank)))

# Independent segmented odd-only sieve. Count each prime once between queries.
small = np.ones(31624, dtype=bool)
small[:2] = False
for i in range(2, 178):
    if small[i]:
        small[i*i::i] = False
factors = np.flatnonzero(small)[1:].tolist()
queries = iter(sorted(targets))
query = next(queries)
total = 1  # prime 2
for lo in range(1, 10**9, 4000000):
    hi = lo + 4000000
    odd = np.ones((hi-lo)//2, dtype=bool)
    if lo == 1:
        odd[0] = False
    for r in factors:
        if r*r >= hi:
            break
        first = max(r*r, ((lo+r-1)//r)*r)
        if first % 2 == 0:
            first += r
        odd[(first-lo)//2::r] = False
    cursor = 0
    while query is not None and query[0] < hi:
        value, rank = query
        j = (value-lo)//2
        total += np.count_nonzero(odd[cursor:j+1])
        assert value % 2 == 1 and odd[j] and total == rank, query
        cursor = j+1
        query = next(queries, None)
    total += np.count_nonzero(odd[cursor:])
assert query is None and total == 50847534
print("Verified ranks", len(targets), "rows", len(rows))

# No product bounds or digit-length-specific search for this comparison.
limit = 5000
pi = small.cumsum().tolist()
expected = set()
for p in np.flatnonzero(small[:limit+1]).tolist():
    for b in range(2, p):
        n = pi[p]
        if math.prod(digits(p, b)) != n:
            continue
        q, m = reverse(p,b), reverse(n,b)
        if q <= limit and small[q] and len({p, q, n, m}) == 4:
            expected.add((b, len(list(digits(p,b))), p, q, n, m, pi[q], pi[q]-m))
assert expected == {r for r in rows if max(r[2:4]) <= limit}
print("Exhaustive agreement through", limit, len(expected), "rows")
