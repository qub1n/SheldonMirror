import csv
from pathlib import Path


def report(checked, end, target):
    with checked.open() as f:
        rows = [tuple(map(int, row)) for row in list(csv.reader(f))[1:]]
    n = len(rows)
    if n < target or len(set(rows)) != n:
        raise ValueError("Invalid sample")
    hits = [r for r in rows if r[-1] == 0]
    lines = [
        "# Zrcadla se součinem od čtyř číslic",
        "",
        f"Pro p < {end:,} je ověřeno **{n} kandidátů** včetně původních 183. "
        "Pro obrácené prvočíslo q nebyla nastavena horní mez.",
        "",
        f"**Přesná shoda {len(hits)} / {n} ({len(hits)/n:.6%})**. "
        "Toto je podíl v prohledané oblasti. Šanci na další nález z něj nelze spolehlivě určit.",
        "",
        "| Skupina | Počet | Δ < 0 | Δ = 0 | Δ > 0 | Do 1 % | Do 10 % | Do 25 % |",
        "|---|---:|---:|---:|---:|---:|---:|---:|",
    ]

    def group(title, sample):
        signs = [sum((d > 0)-(d < 0) == s for *_, d in sample) for s in (-1, 0, 1)]
        near = [sum(100*abs(d) <= pct*u for *_, u, d in sample) for pct in (1, 10, 25)]
        lines.append("| " + " | ".join(map(str, [title, len(sample), *signs, *near])) + " |")

    group("Celkem", rows)
    group("Nové", [r for r in rows if r[2] >= 10**10])
    group("Obě pod mezí", [r for r in rows if r[3] < end])
    for k in sorted({r[1] for r in rows}):
        group(f"k = {k}", [r for r in rows if r[1] == k])
    lines.extend(["", "Δ = π(q) − obrácené π(p). Relativní chyba je |Δ|/π(q).", ""])
    if not hits:
        lines.append(f"Při nezávislých pokusech se stejnou pravděpodobností by jednostranná "
                     f"95% horní mez byla 1 − 0,05^(1/{n}) = {1-0.05**(1/n):.4%}. "
                     "Předpoklady nejsou ověřené. Tato mez není odhad šance na další shodu.")
    for label, row in ([("Přesná shoda", r) for r in hits] or [
            ("Nejblíž absolutně", min(rows, key=lambda r: abs(r[-1]))),
            ("Nejblíž relativně", min(rows, key=lambda r: abs(r[-1])/r[-2]))]):
        b, k, p, q, prod, m, u, d = row
        lines.extend(["", f"**{label}** v základu {b}, p = {p}, q = {q}, "
                      f"π(p) = {prod}, m = {m}, π(q) = {u}, Δ = {d} ({abs(d)/u:.6%})."])
    lines.extend(["", "[Ověřená data](verified.csv)", ""])
    temp = Path(checked).with_name("report.tmp")
    temp.write_text("\n".join(lines), encoding="utf-8")
    temp.replace(temp.with_suffix(".md"))
