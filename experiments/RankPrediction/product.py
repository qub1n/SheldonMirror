"""Evaluate the product against both actual prime ranks of each mirror."""
import csv
from fractions import Fraction
from pathlib import Path


def load(name):
    with (Path(__file__).resolve().parents[2] / "data" / name).open() as f:
        rows = csv.reader(f)
        next(rows)
        return {tuple(map(int, row[:5])) for row in rows}


def orientations(rows):
    for base, p, q, n, m in sorted(rows):
        value, product = p, 1
        while value:
            value, digit = divmod(value, base)
            product *= digit
        for prime, rank in ((p, n), (q, m)):
            yield base, prime, rank, product


pairs = load("mirror-k2-400m.csv")
matches = [row for row in orientations(pairs) if (row[2] - row[3]) % row[0] == 0]
print("Two digits, same last digit:", matches)
all_pairs = pairs | load("mirrors-100m.csv")
errors = []
for row in all_pairs:
    options = list(orientations([row]))
    if any(rank == product for _, _, rank, product in options):
        continue
    for b, p, rank, product in options:
        errors.append((Fraction(abs(rank - product), rank), b, p, rank, product))
print("Mirrors without product:", len(errors) // 2)
print("Orientations within 10%:", sum(err <= Fraction(1, 10) for err, *_ in errors))
for err, *row in sorted(errors)[:5]:
    print(f"{float(err):.6%}", *row)
