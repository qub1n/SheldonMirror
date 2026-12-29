"""Descriptive analysis of the service's screened, rejected pairs only."""
import csv
from pathlib import Path
import subprocess
import sys
import numpy as np
from scipy.stats import rankdata, fisher_exact

root = Path(__file__).resolve().parents[2]
with (root / "data/rank-errors-15.csv").open() as f:
    rows = [list(map(int, row)) for row in list(csv.reader(f))[1:]]
if len(sys.argv) > 1:
    def pi(n):
        return int(subprocess.check_output([sys.argv[1], str(n), "-d", "-t1"]))

    for b, p, q, n, m, u, v in rows:
        for x, rank in ((p, u), (q, v)):
            assert pi(x) == rank and pi(x - 1) == rank - 1
        def digits(x):
            while x:
                x, d = divmod(x, b)
                yield d
        def reverse(x):
            y = 0
            for d in digits(x):
                y = y * b + d
            return y
        assert reverse(p) == q and np.prod(list(digits(p))) == n and reverse(n) == m

base, p, q, n, m, u, v = np.array(rows, dtype=np.int64).T
x, y = u - n, v - m
print("signs (++,+-;-+,--):")
signs = np.array([[sum((x * i > 0) & (y * j > 0)) for j in (1, -1)] for i in (1, -1)])
print(signs, fisher_exact(signs))
# Two-sided Monte Carlo permutation tests. Reuse the same permutations.
B = 200000
rng = np.random.default_rng(20261229)
perm = rng.permuted(np.broadcast_to(np.arange(len(rows)), (B, len(rows))), axis=1)
def unit(z):
    z = z - z.mean()
    return z / np.linalg.norm(z)

def test(a, b):
    a, b = unit(a), unit(b)
    r = np.sum(a * b)
    sim = np.sum(a * b[perm], axis=1)
    return round(r, 4), round((1 + sum(np.abs(sim) >= abs(r) - 1e-12)) / (B + 1), 4)

def width(z):
    # Approximate half-width of the search's analytic screening band.
    t = np.log(z)
    return 1.95 * np.sqrt(z) * (t*t + 2*t + 10) / t**3

for name, a, b in (("signed", x, y), ("absolute", abs(x), abs(y)),
                   ("scaled signed", x / width(p), y / width(q)),
                   ("scaled absolute", abs(x) / width(p), abs(y) / width(q))):
    print(name, "Pearson", test(a, b), "Spearman", test(rankdata(a), rankdata(b)))
    loo = [np.corrcoef(np.delete(a, i), np.delete(b, i))[0, 1] for i in range(len(rows))]
    print("Pearson leave-one-out range", min(loo), max(loo), "without largest q", loo[q.argmax()])

# Omnibus permutation test for dependence (biased distance covariance statistic).
def centered(z):
    d = abs(z[:, None] - z[None, :])
    return d - d.mean(0) - d.mean(1)[:, None] + d.mean()

a, b = centered(x), centered(y)
observed = (a*b).sum()
ge = 0
for batch in np.array_split(perm, 200):
    sim = (a * b[batch[:, :, None], batch[:, None, :]]).sum((1, 2))
    ge += (sim >= observed - 1e-6).sum()
print("distance covariance permutation p", (ge + 1) / (B + 1))
