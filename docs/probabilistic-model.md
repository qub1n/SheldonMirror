# Projekt Sheldonovo zrcadlo — pravděpodobnostní a numerický přístup v0.1
Datum: 28. prosince 2026

Navazuje na [matematickou teorii](theory.md). Cíl: nové netriviální Sheldonovo zrcadlo v jedné kladné celočíselné soustavě, přednostně mimo oblast do 10^12. Plánovaná implementace v C#. Pravděpodobnosti níže jsou heuristiky pro plánování výpočtů, nikoli odhady metafyzického jevu, důkaz existence/neexistence řešení ani náhrada exaktní verifikace.

## 1. Pravděpodobnostní model součinu číslic

Pro k-ciferné p v bázi b s první číslicí a je p přibližně a b^(k−1), je-li a dostatečně velká. Pro nenulové zbývající číslice x_i používáme normalizaci U_i=x_i/b. Jejich modelové rozdělení aproximujeme nezávislými rovnoměrnými veličinami na (0,1). Pak Z_i=−ln U_i mají exponenciální rozdělení s parametrem 1 a S=∑Z_i gama rozdělení Gamma(k−1,1).

Součin n=a∏x_i je přibližně p·exp(−S); nutnost n≈π(p)≈p/ln p dává S≈ln ln p. Po přepočtu hustoty S na hustotu n v bodě n≈p/ln p je

  f_n(n) ≈ ((ln ln p)^(k−2)/(k−2)!)/p.

Pro srovnatelnou velikost p je relativní váha součinové vlastnosti

  w(k) ∝ (ln ln p)^(k−2)/(k−2)!.

Poměr w(k+1)/w(k)=ln ln p/(k−1), tedy modelové maximum k=5 pro p v rozsahu 10^12 až 10^19. k=6 je blízko, k=4 také. To NEZNAMENÁ, že k=5 maximalizuje pravděpodobnost úplného zrcadla nebo výnos na CPU-sekundu. Rozdělení číslic prvočísel, jejich pořadí a obrácených zápisů nejsou nezávislé; počet různých základen a náklady hledání závisejí na k.

Relativní teoretická váha (maximum v každém sloupci 1):

| k | p~10^12 | p~10^15 | p~10^18 |
|---:|---:|---:|---:|
|2|0,164|0,135|0,116|
|3|0,545|0,478|0,433|
|4|0,904|0,847|0,805|
|5|1,000|1,000|1,000|
|6|0,830|0,886|0,931|
|7|0,551|0,627|0,694|
|8|0,305|0,370|0,431|
|9|0,144|0,187|0,229|
|10|0,060|0,083|0,107|

### První experiment Monte Carlo
Vykresleno 300 000 náhodných nenulových k-ciferných zápisů pro každé k=2,...,10 a každé X=10^12,10^15,10^18, celkem 8,1 milionu. Základ byl b≈(10X)^(1/k), převzaty pouze p v [X,10X). Hodnoceno |ln(n/li(p))|<0,025 (přibližně 2,5 %), n skutečný součin číslic, nikoli skutečné pořadí. Při X=10^15:
| k | b | Podíl blízký součinu |
|---:|---:|---:|
|2|100000000|0,1461 %|
|3|215443|0,5028 %|
|4|10000|0,8955 %|
|5|1585|1,0651 %|
|6|464|0,9369 %|
|7|193|0,6843 %|
|8|100|0,4072 %|
|9|60|0,2075 %|
|10|40|0,0777 %|

Near-miss model potvrzuje pořadí součinové váhy. Nehodnotí zrcadlo ani primalitu.

### Druhý experiment Monte Carlo: společná blízkost obou podmínek

Pro X=10^15, k=2..10 bylo generováno 3 miliony zápisů na každou délku (27 milionů celkem). Vypočtena přesně pomocí UInt64 hodnoty p, q=rev_b(p), n=prod_b(p), m=rev_b(n), v rozsahu 10^15 ≤ p < 10^16. Testy:

1. |ln(n/li(p))| < 0,05,
2. současně |ln(m/li(q))| < 0,05,
3. ani p ani q nemají dělitele z množiny 2,3,5,7,11,13,17,19,23,29,31.

| k | b | V rozsahu a p≠q | Blízký součin | Blízké obě podmínky | Navíc filtr malých prvočísel |
|---:|---:|---:|---:|---:|---:|
|2|100000000|2700430|7773|0|0|
|3|215443|2700548|27596|23|1|
|4|10000|2699341|49069|50|3|
|5|1585|2701795|57591|62|11|
|6|464|2704200|51643|33|2|
|7|193|2713624|37060|55|6|
|8|100|2726744|22026|61|0|
|9|60|2724518|11026|63|0|
|10|40|2639413|4370|40|3|

Tento dodatečný test je důležitý: model pouhého součinu není modelem úplného zrcadla. I délky 8–9 měly srovnatelné počty dvojitých near-miss. Filtr malých prvočísel je velmi hrubý (nepotvrzuje primalitu); počty jsou nízké, báze nejsou všechny vyzkoušeny a mají různou dělitelnost, takže nelze tvrdit statisticky spolehlivou dominanci k=5. Rozumnou prioritou k=5 je kombinace součinové hustoty, blokové matematické redukce a experimentu, nikoli vyloučení ostatních délek.

## 2. Cílené vzorkování číslic (importance sampling)

Jestliže Z_i jsou nezávisle exponenciální a podmíníme jejich součet S=s, potom proporce (Z_i/S) mají Dirichletovo rozdělení Dir(1,...,1). Tím lze generovat číslice poblíž součinové podmínky:

1. zvolit oblast velikosti p, délku k a základ b;
2. nastavit s≈ln ln p (lépe z přesnějšího odhadu π);
3. vylosovat v z Dir(1,...,1) se součtem 1;
4. navrhnout x_i≈b exp(−s v_i), respektovat celočíselné číslice a nutné matematické meze;
5. místo zaokrouhlení všech nebo náhodného hádání posledního bloku dopočítat neznámý součin z modulární kongruence (věta D dřívějšího dokumentu).

Při už známém bloku digitů se od celkového logaritmického rozpočtu odečte známý příspěvek. Tento přístup vybírá reprezentativní vzorky blízko matematické plochy součinové podmínky, ale vyžaduje zohlednění výběrových vah, pokud by z něj měly vznikat odhady četnosti. Pro úplné pokrytí prostoru jej nesmíme zaměnit s exaktním deterministickým prohledáváním.

## 3. Zpřesnění π(x) matematickými vlnami Riemannovy zeta funkce

Namísto samotného li(x) použijeme Riemannovu R-funkci (Gramova řada)

  R(x)=1+∑_{j≥1} (ln x)^j/(j j! ζ(j+1)).

Rozdíl mezi π a R dále aproximujeme oscilacemi spojenými s nulami ζ. Pro první N známých nul ρ=1/2+iγ použijeme přibližný člen (z asymptotického rozvoje komplexního logaritmického integrálu):

  R_N(x) = R(x) − 2√x/ln x · Re ∑_{γ≤γ_N} exp(iγ ln x)/ρ · (1+1/(ρ ln x)).

Toto není přesná explicitní formule; jde o zjednodušenou aproximaci dominantních členů. Zanedbává zbývající nuly, korekce prvočíselných mocnin a další části explicitní formule. Při výpočtu velkých hodnot je potřeba adekvátní přesnost a při exaktní verifikaci přesná funkce π. Známé první nuly na kritické přímce lze používat bez tvrzení, že Riemannova hypotéza byla dokázána.

### Numerický benchmark

Metoda ověřena na 105 číslech od 10^8 do 10^12 (100 náhodných logaritmicky rozložených bodů a pět mocnin 10). Referenční počty prvočísel byly spočteny Lehmerovým algoritmem (kontrola na π(10^12)=37607912018). Normalizace chyby pomocí s(x)=√x/ln x. Čísla níže jsou empirická RMSE = odmocnina průměrných čtverců normalizovaných chyb.

| Odhad | Normalizovaná RMSE |
|---|---:|
| li(x) | 1,17321 |
| R(x) | 0,20454 |
| R + 1 nula | 0,18124 |
| R + 5 nul | 0,14695 |
| R + 10 nul | 0,12884 |
| R + 20 nul | 0,11355 |
| R + 50 nul | 0,09636 |
| R + 100 nul | 0,07600 |

Prvních 100 nul na tomto vzorku snížilo RMSE zhruba 15,4krát oproti li a 2,7krát oproti R. V tomto benchmarku nebyla ověřena extrapolace za 10^12. Odhad není interval s garantovanou chybou a nikdy nesmí být jediným tvrdým vylučovacím filtrem. Pro tvrdé filtry použít explicitní rigorózní meze, u konečných kandidátů přesné π.

Zdroje:
- J. Büthe, Analytic Computation of the Prime-counting Function: https://www.math.uni-bonn.de/people/jbuethe/topics/AnalyticPiX.html
- J. Baez, Riemann’s Explicit Formulas: https://math.ucr.edu/home/baez/mathematical/riemann_explicit_formula/explicit_formulas.html
- J. Büthe, An analytic method for bounding ψ(x): https://arxiv.org/abs/1511.02032
- Explicitní formule s Möbiovou inverzí: https://www.math.gordon.edu/ntic/ntic2021-7/section-riemann-formula.html

## 4. Společný model chyb p a q

Kandidát má celočíselné očekávané pořadí n=prod_b(p) a m=rev_b(n). Standardizované reziduum:

  z_p=(n−R_N(p))/(√p/ln p)
  z_q=(m−R_N(q))/(√q/ln q).

Obě chyby mohou být silně statisticky korelované, především při blízkých p,q; fáze explicitní formule souvisí přes ln(q/p). Pod zjednodušeným modelem náhodných fází je korelační struktura zbytkových nul přibližně

  Cov(Z(x),Z(y)) ≈ 2 ∑_{γ>γ_N} cos(γ ln(y/x))/(1/4+γ²).

Toto je heuristika (ne rigorózní odhad pro konkrétní kandidát). Parametry lze empiricky kalibrovat proti přesným počtům a testovat zvlášť podle logaritmické velikosti p i q. Při hodnocení nenásobit automaticky nezávislé pravděpodobnosti. Pro blízká p,q je možné namísto samostatných chyb využít rozdělení chyby rozdílu π(p)−π(q), což navazuje na algebraické rozdíly předchozího dokumentu.

Skóre může vycházet z hustoty dvojrozměrného empirického rezidua v bodě (z_p,z_q) a z očekávaných nákladů přesné kontroly. Nepovažovat jej za absolutní pravděpodobnost objevu bez kalibrace podmíněných distribucí.

## 5. Adaptivní řízení výpočtů

Úloha/cell = (interval log p, interval log q, k, rozsah b, typ báze, algebraická větev, rozsah digitových prefixů). Měříme:
- počet kandidátů po každém exaktním a heuristickém filtru,
- počet přeživších na jednotku výpočetního času,
- empirické rozdělení reziduí a účinnost skóre,
- skutečnou prohledanou oblast a zda jde o úplné či vzorkované pokrytí.

Zpočátku přidělit prioritu k=5, poté srovnat k=4,6 a delší zápisy; systematicky ponechat kvótu odlišným oblastem, včetně složených základů. Podle provedených mikrobenchmarků upravovat plánování. Například průběžně odhadovat očekávaný počet velmi silných kandidátů na sekundu pro každou oblast a část rozpočtu používat k objevování dosud neprověřených oblastí. Nulový počet přesných řešení sám o sobě neposkytuje dost dat pro učení, proto používat více stupňů filtrace.

Potenciální model konečné vzácnosti: pokud by kalibrovaná očekávaná četnost hitů v daném experimentu byla λ a události přibližně nezávislé, pravděpodobnost ≥1 hitu by byla ≈1−exp(−λ). Zatím nemáme kalibraci λ ani oprávnění k předpokladu nezávislosti. Nelze vydávat konkrétní pravděpodobnost nového Sheldonova zrcadla.

GitHub implementace: samostatné moduly pro tvrdé matematické filtry, aproximační funkce, skórování, sledování pokrytí, prioritní frontu pracovních jednotek, exaktní verifikaci. Dlouhodobé výsledky musí být reprodukovatelné (seed, verze algoritmu, parametry, rozsah, měření, přesnost).


## Aktualizace: odhad absolutní modelové četnosti (29. 12. 2026)

Viz [Odhad četnosti dalších Sheldonových čtveřic](chance-estimate.md). Nová numerická integrace kombinuje hustotu součinu, heuristiku zrcadlení, prvočíselnost a počet základen. Při velkých hodnotách dominuje souhrnně k=2, nikoli k=5. Model byl částečně otestován na širokých přibližných pásmech a ukazuje velmi nízké očekávání za 10^12. To nenahrazuje nezávislou kalibraci přesné rovnosti ani nedává rigorózní pravděpodobnost existence či výhry.
