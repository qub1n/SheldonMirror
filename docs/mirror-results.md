# Ověřená Sheldonova zrcadla

## Stav k 30. prosinci 2026 v 16:39 SEČ

[Seznam](../data/mirrors.csv) obsahuje **388 různých dvojic prvočísel ve 387 základech**. Součin požadujeme jen při samostatném vyhodnocení posledního řádku tabulky.

| Podmínka | Do 10 miliard | Celý snímek |
|---|---:|---:|
| Zrcadlová prvočísla a $R_b(m)=n$, včetně 37/73 | 384 | 388 |
| Totéž bez 37/73 | 383 | 387 |
| Oba směry obrácení indexů, včetně 37/73 | 383 | 387 |
| Oba směry obrácení indexů, bez 37/73 | 382 | 386 |
| Zrcadlení se součinem v příslušné orientaci | 1 | 1 |

Sloupce CSV jsou základ $b$, prvočísla $p<q$ a jejich pořadí $n=\pi(p)$, $m=\pi(q)$. Všechny čtyři hodnoty jsou různé. Ověřujeme $R_b(p)=q$, $R_b(q)=p$ a $R_b(m)=n$. Ve všech řádcích počítáme dvojici jen jednou. Dvě různé dvojice má základ 89, nejvyšší zastoupený základ je 392 527.

Výjimečný je základ 635. Prvočíslům 1 811 759 a 42 134 159 odpovídají pořadí $n=135\,896$ a $m=2\,555\,240$. V zápisu po číslicích je $m=[6,214,0]_{635}$ a $n=[214,6]_{635}$. Při obrácení většího indexu se nula ztratí. Zpět ji standardním obrácením nezískáme.

U jediného součinového případu platí $7\cdot3=21=\pi(73)$, $\pi(37)=12$. Orientace pro součin je proto $73\to37$, zatímco CSV řadí prvočísla vzestupně.

### Rozsah

Služba dokončila průchod pro běžná zrcadla do 10 miliard a uložila poslední pořadí 455 052 511. V seznamu je 363 dvojic do 9 miliard a dalších 21 v posledním miliardovém pásmu. Ověření jednotlivých dvojic a uložená pozice služby jsou dva různé údaje. Nezávislá certifikace úplnosti průchodu i dokončení plánu se součinem do $10^{18}$ zůstávají otevřené.

V [samostatném snímku do 10 miliard](https://github.com/qub1n/SheldonMirror/blob/b09e42f5c567143e28e692545b0838d1393d431c/data/mirrors.csv) má největší $q$ dvojice v základu 121 696. V tomto základu je obrácení číslic vidět u prvočísel i u jejich pořadí.

| | Menší | Větší |
|---|---|---|
| Prvočíslo | 9 786 509 237 | 9 979 760 897 |
| Číslice prvočísla | $[80\,417,82\,005]$ | $[82\,005,80\,417]$ |
| Pořadí | 445 776 180 | 454 173 135 |
| Číslice pořadí | $[3\,663,3\,732]$ | $[3\,732,3\,663]$ |

### První čtyři dvojice nad 10 miliard

Tato část průchodu je rozpracovaná. Tabulku řadíme podle většího prvočísla.

| Základ | $p$ | $q$ | $n$ | $m$ |
|---:|---:|---:|---:|---:|
| 168 570 | 893 314 369 | 10 441 062 529 | 45 685 283 | 474 187 681 |
| 179 146 | 521 194 021 | 10 445 468 731 | 27 411 986 | 474 378 761 |
| 119 158 | 634 128 323 | 10 557 999 911 | 33 010 788 | 479 253 753 |
| 116 073 | 28 066 333 | 10 764 610 261 | 1 745 301 | 488 203 053 |

[Janečkův rozhovor v CzechCrunch](https://cc.cz/vesmir-stoji-na-vypoctu-ktery-neni-nahodny-rika-matematik-karel-janecek/) uvádí 384 dvojic. Tohoto počtu jsme dosáhli do 10 miliard. První čtyři ověřené dvojice nad touto mezí zvýšily součet na 388. Pro porovnání po řádcích by byl potřeba jeho seznam a způsob zacházení s koncovými nulami indexů. Samotné porovnání počtů neurčuje, které dvojice jsou nové.

## Co mají dvojice společného

V tomto vzorku vždy platí $qn>pm$. Pro 273 dvojic mají indexy společného dělitele většího než 1. [Důkaz znaménka za dodatečných podmínek a vztah pro společné dělitele](mirror-sign.md) vysvětlují, co z toho lze využít při hledání.

U 361 dvojciferných případů píšeme $p=ab+c$, $q=cb+a$, $n=db+e$, $m=eb+d$. Ve 347 případech platí $d<e<a<c$ a ve 14 vyjde $d<a<e<c$. Četnosti jsou pozorováním. Vynechání druhého pořadí by odstranilo skutečné dvojice.

### Permutace číslic

[Experiment](../experiments/DigitPermutations/Program.cs) má pevný vstup 318 dvojic, aby se dal původní pokus opakovat. Z toho 293 dvojciferných připouští pouze původní dvojici a její obrácení. U zbývajících 25 jsme permutovali stejnou sadu číslic se zachováním násobností a základu, bez krajních nul. Každou dvojici s různými hodnotami počítáme v pořadí $p<q$. Původní řešení sloužila ke kontrole.

| Délka | Jiné dvojice | Obě čísla prvočíselná |
|---:|---:|---:|
| 3 | 24 | 2 |
| 4 | 66 | 2 |
| 5 | 152 | 10 |
| 6 | 29 | 1 |
| 7 | 1 | 0 |
| 14 | 914 759 | 17 411 |
| **Celkem** | **915 031** | **17 426** |

Ani u jedné z těchto 17 426 alternativ se nezrcadlila i pořadí. Většinu pokusu tvoří jediný čtrnácticiferný případ v základu 5. Z výsledku nelze odvodit zákaz dalších permutací v jiných základech.

## Jak výsledky zkontrolovat

[Kontrola CSV](../experiments/MirrorBands/Catalogue.cs) používá vlastní obrácení číslic, zkoušku prvočíselnosti dělením a samostatné volání primecount pro každé pořadí. Kontroluje také duplicity a zahrnutí všech dvojic z pěti starších souborů včetně snímků [316](../data/mirrors-316.csv) a [350](../data/mirror-gap.csv). Při chybě se zastaví. Výpočet nečte živou databázi.

Příkazy z kořene repozitáře ve Windows používají primecount z instalace služby. Cestu lze nahradit umístěním vlastní kopie programu.

    $pc = Join-Path $env:ProgramFiles 'SheldonMirror\primecount.exe'
    dotnet run -c Release --project experiments/MirrorBands -- --catalogue $pc
    dotnet run -c Release --project experiments/DigitPermutations -- $pc

Další výsledky mají vlastní postupy reprodukce v kapitolách o [vlivu základu](base-patterns.md), [přeskakování pořadí](mirror-bands.md) a [geometrii, mezích pro D−A a součinové podmínce](mirror-geometry.md).
