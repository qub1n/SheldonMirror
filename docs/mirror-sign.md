# Znaménko qn − pm a filtrace podle indexu

Uvažujeme různá prvočísla p < q, n = π(p), m = π(q), navzájem různé p,q,n,m, R_b(p) = q, R_b(q) = p a R_b(m) = n. Součin nevyžadujeme. Důkaz zahrnuje i ztrátu nul při obrácení m. Píšeme Δ = qn − pm.

**Částečná věta s výpočetní kontrolou.** Pro q ≤ 10¹⁸ je Δ > 0, stačí-li jedna z podmínek

- p < 20 000 000,
- 100q ≥ 101p.

Všechny dvojice ze sledovaného vzorku 318 splňují druhou podmínku. Nejblíže je p = 529305809 a q = 535328399. Obecný důkaz pro zbývající část domény nemáme. Rovnost je vždy nemožná, neboť p by dělilo qn, a tedy n, kde 0 < n < p.

## Analytická část

Podle [Bütheho věty 2, (1.9) a (1.10)](https://arxiv.org/pdf/1511.02032#page=2) pro 2 ≤ x ≤ 10¹⁹ platí

    0 < li(x) − π(x) ≤ E(x)
    E(x) = √x (1.95 + 3.9/log x + 19.5/log² x) / log x.

Logaritmy jsou přirozené. Pro F(x) = li(x) − x/log x máme F'(x) = 1/log² x a F(10) > 0. Například v řadě li(10) = γ + log(t) + Σ t^j/(j j!), kde t = log 10 > 2.3 a j začíná jedničkou, už log(t) a první čtyři členy dávají více než 5 > 10/t. Proto F(p) > (p−10)/log² p pro p ≥ 10. Dále li(q) − li(p) ≤ (q−p)/log p, takže

    Δ > (q−p) F(p) − q E(p)
      > (q−p)(p−10)/log² p − q E(p).

Stačí tedy i následující ostřejší podmínka

    (q−p)/q ≥ T(p) = √p (1.95 log p + 3.9 + 19.5/log p)/(p−10).

Pro p ≥ 20 milionů T klesá. Jde o součet kladných násobků (log p)/√p, 1/√p, 1/(√p log p) vynásobený klesajícím p/(p−10). V počátečním bodě stačí 16 < log p < 17 a √p > 4472, tedy T < 0.0086 < 1/101. Tím je dokázána druhá podmínka pro velká p. Při implementaci musí být případné zaokrouhlení T směrem ven.

## Malá p

[SignProof.cs](../experiments/MirrorBands/SignProof.cs) používá síto do 50 milionů. Případ p = 2 je nemožný, protože zrcadlení různých prvočísel vyžaduje p > b ≥ 2. Pro všechna zbývající p < 20 milionů vyšlo minimum n/p rovné 1270607/19999999. Je větší než 3001558/50000000. Čitatel posledního zlomku je horní mez li(50000000) z intervalového výpočtu Bounds.Analytic s přidanou jednotkou po zaokrouhlení dolů. Funkce li(x)/x má derivaci −F(x)/x², takže pro q nad hranicí síta je m/q menší než toto minimum.

Pro každé q v sítu program projde menší p od největších. Pro každou předponu prvočísel zná index minimalizující n/p. Jakmile už minimum překročí m/q, celou předponu bezpečně vynechá. Záporné znaménko mělo 55 248 204 dvojic. Protože obrácení zachovává hodnotu modulo b−1, stačí zkoušet b−1 mezi děliteli gcd(q−p,m−n). Přímá kontrola 118 908 928 možností s b < p nenašla žádné zrcadlo. Výpočet nepoužívá databázi ani seznam zrcadel.

    dotnet run -c Release --project experiments/MirrorBands -- --proof

## Co přidá společný dělitel

Pro p = ab+c, q = cb+a, n = db+e a m = eb+d platí

    Δ = (b²−1)(cd−ae).
    g = gcd(d,e),   gcd(n,m) = g gcd(n/g,b²−1).

Pro důkaz druhé identity položme N = n/g, M = m/g. Společný dělitel N a M dělí bN−M a bM−N, tedy i b²−1 díky nesoudělnosti d/g a e/g. Naopak společný dělitel N a b²−1 dělí i M. Vzorec je automatický pro každé obrácené pořadí, a proto samotné testování nikdy nic nevyřadí.

Přesto lze zesílit důkaz znaménka. Nenulové Δ je násobek H = g(b²−1). Stačí tedy dolní mez Δ > −H. V testu na 318 dvojicích samotné intervaly q·π_low(p) − p·π_high(q) z Bounds.Analytic prokázaly znaménko u 315, přidání H počet nezvýšilo. U zbylých tří (p = 37, 67, 1163) stačilo přesné malé síto. Pro delší zápisy test používá jen H = 1.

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

Jde o prototyp pro vymezená pásma. Před nasazením by bylo třeba začlenit test přímo do ScanTile, izolovat jeho přínos ve stejném kódu, ověřit posunuté bloky, krajní hodnoty, obnovu a více vláken. Pro rozšíření na 10¹⁸ by škálované součiny vyžadovaly širší typy.
