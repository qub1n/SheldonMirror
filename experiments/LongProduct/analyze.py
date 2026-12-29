# Run from the repository root.
import csv
from collections import Counter

with open("data/long-product.csv") as f:
    rows = [tuple(map(int, row)) for row in list(csv.reader(f))[1:]]

def report(title, sample):
    print(title, len(sample), "lengths", Counter(r[1] for r in sample))
    if not sample:
        return
    print("negative, zero, positive", *(sum((d > 0)-(d < 0) == sign
          for *_, d in sample) for sign in (-1, 0, 1)))
    print("within 1%, 5%, 10%, 25%", *(sum(100*abs(d) <= pct*u
          for *_, u, d in sample) for pct in (1, 5, 10, 25)))
    print("closest absolute", min(sample, key=lambda r: abs(r[-1])))
    best = min(sample, key=lambda r: abs(r[-1])/r[-2])
    print("closest relative", best, abs(best[-1])/best[-2])
    if all(r[-1] for r in sample):
        print("upper 95% if iid", 1-0.05**(1/len(sample)))

report("all", rows)
report("both <= 10^10", [r for r in rows if max(r[2:4]) <= 10**10])
report("new", [r for r in rows if max(r[2:4]) > 10**9])
report("new, both <= 10^10", [r for r in rows if 10**9 < max(r[2:4]) <= 10**10])
report("q > 10^10", [r for r in rows if r[3] > 10**10])
for h in (100, 1000, 10000, 100000):
    count = sum(abs(r[-1]) <= h for r in rows)
    print("window", h, "count", count, "local uniform estimate", count/len(rows)/(2*h+1))
print("p by decade", sorted(Counter(len(str(r[2])) for r in rows).items()))
