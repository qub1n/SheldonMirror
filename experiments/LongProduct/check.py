'''Independently verify digits, both primality tests and ranks using primecount.'''
import csv
from functools import lru_cache
import math
from pathlib import Path
import subprocess
import sys

root = Path(__file__).resolve().parents[2]
source, exe, target = sys.argv[1:]
with open(source) as f:
    rows = sorted(tuple(map(int, row[:6])) for row in csv.reader(f) if row[0] != "base")
assert len(rows) == len(set(rows))
with (root / "data/exact-product.csv").open() as f:
    known = {tuple(map(int, row[:6])) for row in list(csv.reader(f))[1:] if int(row[1]) >= 4}
assert known == {row for row in rows if max(row[2:4]) <= 10**9}

def digits(x, b):
    while x:
        x, last = divmod(x, b)
        yield last

def reverse(x, b):
    y = 0
    for d in digits(x, b):
        y = y*b+d
    return y

@lru_cache(None)
def rank(x):
    def count(t):
        return int(subprocess.check_output([exe, str(t), "-t1"]))
    u = count(x)
    assert count(x-1) == u-1
    return u

result = []
for b, k, p, q, n, m in rows:
    assert k >= 4 and b**(k-1) <= p < b**k and len({p, q, n, m}) == 4
    assert q == reverse(p, b) and p == reverse(q, b) and m == reverse(n, b)
    assert rank(p) == math.prod(digits(p, b)) == n
    u = rank(q)
    result.append((b, k, p, q, n, m, u, u-m))
with open(target, "w", newline="") as f:
    writer = csv.writer(f, lineterminator="\n")
    writer.writerow("base,k,p,q,n_product,m_reverse,pi_q,error".split(","))
    writer.writerows(result)
print("verified", len(result), "including", len(known), "original rows")
