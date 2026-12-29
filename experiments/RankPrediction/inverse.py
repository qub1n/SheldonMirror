"""Inverse estimates only. No rejection decisions in the search depend on these floats."""
import csv
from math import log
from statistics import median


def invert(rank_digit, value):
    # x/r - log(x) is strictly increasing on (r, infinity).
    def f(x):
        return x/rank_digit - log(x)
    lo = hi = rank_digit
    if value < f(lo):
        return None
    while f(hi) < value:
        hi *= 2
    for _ in range(80):
        mid = (lo + hi) / 2
        if f(mid) < value:
            lo = mid
        else:
            hi = mid
    return (lo + hi) / 2


def predictions(a, c, d, e):
    yield invert(d, c/e - log(c))
    yield invert(e, a/d - log(a))
    yield a/(c/e - log(c/a))
    yield c/(a/d + log(c/a))


with open("data/mirrors-100m.csv", encoding="utf-8-sig") as file:
    cases = []
    for row in csv.DictReader(file):
        if row["k"] == "2":
            cases.append(tuple(map(int, (row["p_digits"]+" "+row["n_digits"]).split())))

with open("data/mirror-k2-400m.csv", encoding="utf-8-sig") as file:
    extended = []
    for row in csv.DictReader(file):
        b,p,n = map(int,(row["base"],row["p"],row["n"]))
        extended.append((*divmod(p,b),*divmod(n,b)))

for sample in (cases,extended,[(1561,23035,94,1193)]):
    for i, name in enumerate("acde"):
        answers = [(list(predictions(*digits))[i], digits[i]) for digits in sample]
        errors = [abs(x-y) for x,y in answers if x is not None]
        print(name, sum(e < .5 for e in errors), "/", len(sample),
              "median", median(errors), "max", max(errors))
print("73/37:",list(predictions(3,7,1,2)))
print("base 30378:",list(predictions(1561,23035,94,1193)))
