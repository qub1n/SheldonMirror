# Literatura a zdroje

## Definice a známé výsledky

- Byrnes, Spicer a Turnquist (2015), [The Sheldon Conjecture](https://doi.org/10.4169/mathhorizons.23.2.12). Původní formulace v desítkové soustavě.
- Pomerance a Spicer (2019), [Proof of the Sheldon Conjecture](https://doi.org/10.1080/00029890.2019.1626672) · [PDF](https://math.dartmouth.edu/~carlp/sheldon02132019.pdf). Důkaz jedinečnosti 73 v základu 10. Součin desítkových číslic může mít jen prvočinitele 2, 3, 5 a 7. Autoři proto procházejí přípustná pořadí a omezují číslice pomocí mezí pro prvočíslo na dané pozici.
- Karel Janeček (2026), *Art in Mathematics: Divine Signature in Numbers*, verze AIM271 v2, oddíl 3.3.1. [Odkaz na rukopis v komentářích](https://runarov.cz/teletnik/2026/11/25/karel-janecek-a-bozsky-podpis-v-desitkove-soustave/). Rozlišení zrcadlení, součinu a palindromů. Palindrom 103 353 707 v základu 877 je mezi [kontrolními případy](known-results.md).
- Luca a Sibiya (2026), [Variations on Sheldon Primes](https://math.colgate.edu/~integers/aap16/aap16.pdf). Připouštějí dva různé základy. Pro dvě číslice využívají vztah $b=(P_{ac}-c)/a$, kde $P_j$ značí $j$-té prvočíslo. [Inverze v jednom základu](base-inversion.md) vyžaduje týž základ i pro obě pořadí.

## Odhady a výpočet pořadí

| Zdroj | Kde se používá |
|---|---|
| [Rosser a Schoenfeld (1962), nerovnost 3.5](https://denisevellachemla.eu/Rosser-Schoenfeld-1962.pdf#page=6) | Z $\pi(x)>x/\ln x$ pro $x\ge17$ plynou [meze základu a číslic](theory.md). |
| [Büthe, věta 2](https://arxiv.org/pdf/1511.02032#page=2) | Jednostranný odhad chyby $\operatorname{li}(x)-\pi(x)$ do $10^{19}$ pro [intervalové filtry](rank-digits.md). |
| [Dusart, vztah 6.6](https://arxiv.org/pdf/1002.0442#page=9) | Odhady poměru $x/\pi(x)$ v [geometrickém rozboru](mirror-geometry.md). |
| [AtCoder Library, floor_sum](https://atcoder.github.io/ac-library/master/document_en/math.html) | Součty dolních celých částí pro [výpis bodů v pásu](exhaustive-search-theory.md). |
| [primecount](https://github.com/kimwalisch/primecount) | Přesná pořadí nad hranicí síta a druhé ověření nových řešení. |

[Referenční výpočty a data](experiments.md) uvádějí rozsah jednotlivých experimentů. Výsledky v repozitáři vycházejí z vlastních výpočtů.
