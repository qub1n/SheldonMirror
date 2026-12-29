"""Descriptive statistics over the exact-product domain. Standard library only."""
import csv
from collections import Counter
from pathlib import Path
from statistics import median

with (Path(__file__).resolve().parents[2] / "data/exact-product.csv").open() as f:
    data = [tuple(map(int, row)) for row in list(csv.reader(f))[1:]]
control = (10, 2, 73, 37, 21, 12, 12, 0)
assert data.count(control) == 1
rows = [r for r in data if r != control]
print("Exact matches including control", sum(r[-1] == 0 for r in data), "/", len(data))
print("Distinct bases excluding control", len({r[0] for r in rows}))
print("Digit lengths", Counter(r[1] for r in rows))
print("Smallest absolute error", min(rows, key=lambda r: abs(r[-1])))
print("Smallest relative error", min(rows, key=lambda r: abs(r[-1])/r[-2]))
for name, group in (("all", rows), ("two digits", [r for r in rows if r[1] == 2]),
                    ("longer", [r for r in rows if r[1] > 2])):
    errors = [r[-1] for r in group]
    print(name, len(group), "negative, zero, positive", sum(x<0 for x in errors),
          errors.count(0), sum(x>0 for x in errors))
    print("Medians: signed, absolute, reversed/actual", median(errors),
          median(map(abs, errors)), median(r[5]/r[6] for r in group))
    print("m>=q", sum(r[5]>=r[3] for r in group))
    print("Pass parity-count bound and rank order", sum(
        m <= (q+1)//2 and (m-n)*(q-p) > 0 for b,k,p,q,n,m,rank,error in group))
    for w in [10,100,500,1000,5000,10000,100000,1000000,10000000,100000000,1000000000]:
        ct = sum(abs(x)<=w for x in errors)
        print(w, ct, "uniform local density", ct/(len(group)*(2*w+1)))
    for pct in [1,5,10,25,50,100]:
        print("within", pct, "%", sum(abs(r[-1])*100<=pct*r[-2] for r in group))
for j in range(3,10):
    sample = [r for r in rows if 10**(j-1)<max(r[2:4])<=10**j]
    print("decade ending", 10**j, len(sample), min(abs(r[-1]) for r in sample))
if all(r[-1] != 0 for r in rows):
    print("Hypothetical iid one-sided 95% upper limit", 1-0.05**(1/len(rows)))
