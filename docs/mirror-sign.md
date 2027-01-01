# Znaménko qn − pm a filtrace podle indexu

Uvažujeme různá prvočísla p < q, n = π(p), m = π(q), navzájem různé p,q,n,m, R_b(p) = q, R_b(q) = p a R_b(m) = n. Součin nevyžadujeme. Obrácením m se mohou ztratit koncové nuly. Píšeme Δ = qn − pm.

Pro $p=ab+c$, $q=cb+a$, $n=db+e$ a $m=eb+d$ platí $\Delta=(b^2-1)(cd-ae)$. Rovnost $\Delta=0$ by vyžadovala $p\mid n$, přestože $0<n<p$. Znaménko pozorované v [katalogu](mirror-results.md) nelze bez dalšího předpokládat při hledání. Proto se v programu uplatňují [oboustranné meze bloku](mirror-geometry.md).

## Experiment s rychlostí

[RatioTest.cs](../experiments/MirrorBands/RatioTest.cs) testuje p ≤ 10⁹ a dvě pásma X < q ≤ Y. Bere každý 41. základ od ⌊√Y⌋+1 do ⌊3√Y⌋ a přidá známé zásahy v tomto rozsahu. U všech kandidátů je q dvojciferné. Časy jsou dvě měření na jednom vlákně bez přípravy síta. Všechny varianty vrátily přesně stejných šest a dvě dvojice. Výběr je určen pro porovnání výkonu, nikoli odhad pravděpodobnosti nálezu.

    dotnet run -c Release --project experiments/MirrorBands -- --ratio

| Varianta | q nad 1 mld. do 1,1 mld. (ms) | q nad 5 mld. do 5,1 mld. (ms) |
|---|---:|---:|
| 4 – běžné produkční jádro ScanTile | 783, 757 | 162, 163 |
| 0 – přímá kontrola dvou číslic v experimentu | 1222, 1164 | 229, 227 |
| 1 – pouze bezpečně určené znaménko | 1018, 1005 | 177, 174 |
| 2 – minimum a maximum poměru v bloku | 528, 518 | 74, 69 |
| 3 – poměr omezený jen pomocí krajů bloku | 535, 536 | 70, 70 |

Varianta 1 počítá horní mez C poměru P_i/i v menším sítu, kde P_i je i-té prvočíslo. Jestliže q > Cm, pak nutně Δ > 0 a požadujeme cd > ae. Jinak se postupuje bez této podmínky. Čtení p uvnitř smyčky klesla asi na polovinu, ale rychlost nepřekonala produkční kód.

Varianta 3 pro blok indexů [i,j] o nejvýše 1024 prvcích využívá

    P_i/j ≤ P_n/n ≤ P_j/i.

Pro p* = (q mod b)b + ⌊q/b⌋ musí p*/n ležet v tomto intervalu. Stačí levná celočíselná kontrola se škálou 2²⁰ a zaokrouhlením mezí ven. Podmínka je oboustranná a nepotřebuje předpoklad o znaménku. Příprava krajních mezí zabrala 2,31 ms oproti 506 ms u varianty 2. Po předchozím filtru krajních číslic klesl počet jednotlivých čtení p z 53 048 460 na 2124 a ze 4 913 060 na 198. Čtení krajů skupin do těchto počtů nevstupují. Poměr součtů časů variant 4 a 3 je 1,44× a 2,32×.
