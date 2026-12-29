# Když součin přesně odpovídá pořadí

Pro obě prvočísla nejvýše 10⁹ a celočíselný základ b ≥ 2 vyšlo **7 516 orientovaných kandidátů**, z nichž jedinou přesnou shodou je 73/37 v desítkové soustavě. Mimo tuto kontrolu zbývá 7 515 kandidátů v 7 210 základech. Jde o výpočet v omezeném prostoru. Nebyla provedena formální certifikace jeho úplnosti.

## Definice a metoda

Pro každou dvojici vyžadujeme, aby p a q byla různá prvočísla, q bylo obrácením číslic p, n = π(p) bylo přesně rovno součinu číslic p a p, q, n, m byly vzájemně různé. Položili jsme m = R_b(n). Před výběrem jsme nepoužili žádnou toleranci pro Δ = π(q) − m. Záporná chyba znamená, že požadované pořadí je příliš vysoké. Orientace je určena součinem, takže p může být i menší než q. Nula na konci n se při obracení ztratí.

[Program](../experiments/ExactProduct/Program.cs) vytvoří segmentovaným sítem tabulku všech 50 847 534 prvočísel do miliardy. Pro dvě číslice a,c musí platit p = P(ac), kde P je tabulka prvočísel číslovaná od jedničky. Proto musí b = (p−c)/a být celé a převyšovat obě číslice. Jelikož p > a² a q > c², stačí zkoušet číslice do 31 622. Omezujeme ac počtem prvočísel do miliardy. Zápis délky jedna nemůže dát p různé od q.

Pro delší zápis délky k je b^(k−1) menší než mez obou prvočísel. Zkoušíme nenulové číslice, protože nulový součin nemůže být pořadím prvočísla. Obě krajní číslice násobené b^(k−1) musí být pod horní mezí. Rozpracovaný prefix s nejvyšším dosažitelným součinem pod π(dosavadní hodnoty) se může vyřadit. Pro poslední číslici c, příspěvek prefixu p₀ a jeho součin A je funkce A c − π(p₀+c) neklesající, při A > 1 přísně rostoucí. Je-li záporná, další možná číslice je nejméně zaokrouhlení π(p₀+c)/A nahoru. Při A = 1 se kontroluje i pokračování rovnosti. U každé shody ověřujeme prvočíselnost obou hodnot.

[Nezávislé síto](../experiments/ExactProduct/check.py) zkontrolovalo každé číslo a jeho pořadí, celkem 14 985 různých prvočísel. Do 5 000 jsme porovnali i úplnost s přímým průchodem každého prvočísla a všech menších základů. Obě metody daly stejných 31 řádků včetně kontroly.

## Rozdělení odchylky bez známé kontroly

| Délka | Počet | Δ < 0 | Δ = 0 | Δ > 0 | Medián absolutní chyby |
|---|---:|---:|---:|---:|---:|
| Dvě číslice | 7 227 | 7 198 | 0 | 29 | 877 585 900 |
| Tři a více | 288 | 119 | 0 | 169 | 10 355 372 |
| Celkem | 7 515 | 7 317 | 0 | 198 | 798 723 553 |

Delší zápisy zahrnují 240 trojciferných, 40 čtyřciferných, 5 pěticiferných a 3 šesticiferné případy. Velká asymetrie souhrnu pochází hlavně z dvouciferné skupiny. U 6 775 dvojic platí m ≥ q, což samo vylučuje rovnost s π(q). Ještě silnější nutné podmínky π(q) ≤ (q+1)/2 pro liché prvočíslo q a shoda znamének m−n a q−p splňuje společně jen 373 případů. Tyto testy jsme aplikovali až při rozboru.

| Největší povolená absolutní chyba | Kumulativní počet |
|---:|---:|
| 0 | 0 |
| 10 | 0 |
| 100 | 3 |
| 1 000 | 20 |
| 10 000 | 48 |
| 100 000 | 109 |
| 1 000 000 | 273 |
| 10 000 000 | 693 |
| 100 000 000 | 1 733 |
| 1 000 000 000 | 4 034 |

Nejmenší absolutní chybu +13 má základ 4. Čísla 251 a 239 mají zápisy 3323 a 3233. Pořadí 54 má zápis 312, jeho obrácení 213 je desítkově 39. Skutečné pořadí 239 je 52. Nejnižší relativní chyba je 10 893 / 1 529 584 ≈ 0,712 % pro p = 181 123 a q = 24 380 701 v základu 16 330. V rozmezí 1 % je jedna dvojice, do 5 % dvě a do 10 % devět.

## Co lze říct o přesné shodě

Při rovnoměrném výběru řádku ze získané tabulky je podíl přesných shod 1/7 516 včetně známé kontroly, jinak 0/7 515. To není pravděpodobnost objevu v dosud neprohledané oblasti. Známou kontrolu jsme oddělili před vyhodnocením.

Citlivost jednoduchého modelu lze ukázat vydělením podílu případů v okně ±h počtem celých hodnot 2h+1. Model předpokládá přibližně rovnoměrné rozdělení v okolí nuly. Pro h = 100 vychází asi 1 ku 504 tisícům, pro 1 000 asi 1 ku 752 tisícům a pro 5 000 asi 1 ku 1,93 milionu. Pro h = 10 je odhad nula. Tyto hodnoty ukazují nestabilitu extrapolace. Všech 20 chyb do 1 000 pochází z dvojic s větším prvočíslem pod 100 000. U větších hodnot od 100 milionů do miliardy byla nejmenší absolutní chyba 425 948. Pro budoucí velká čísla nelze tento lokální model spolehlivě použít.

Pouze za předpokladu nezávislých pokusů se stejnou pravděpodobností by z nuly zásahů v 7 515 pokusech vyšla jednostranná 95% horní mez 1 − 0,05^(1/7515) ≈ 0,0399 %. Tento předpoklad tu není doložen. Jde o systematický průchod, jehož skupiny se liší základnou i délkou zápisu. U předchozího [experimentu s tolerancemi](rank-windows.md) byly obě odchylky předem omezené a zkoumaly se jen dvě číslice nad mezí síta. Výsledky nelze přenášet mezi oběma výběry.

## Reprodukce

Z kořene repozitáře s .NET 10 a Pythonem s NumPy. [Tabulka](../data/exact-product.csv) zahrnuje i kontrolu a obsahuje postupně základ, délku, obě prvočísla, součin rovný π(p), požadované pořadí, skutečné π(q) a rozdíl.

```powershell
dotnet run -c Release --project experiments/ExactProduct -- 1000000000 data/exact-product.csv
python experiments/ExactProduct/check.py
python experiments/ExactProduct/analyze.py
```

## Proč se znaménka liší podle délky

Označme u = π(q), r délku n v základu b a w = b^(r−1). Jestliže e je poslední číslice n, potom m = ew + D, kde 0 ≤ D < w. Rozklad u = hw + H se stejnou vahou dává

    Δ = (h−e)w + H−D,    0 ≤ H < w.

Pokud h ≠ e, znaménko je přesně znaménkem h−e. Je-li h = e, zbývá porovnat H a D. Rozklad funguje i pro e = 0 nebo h ≥ b.

### Dvě číslice

Píšeme p = ab+c, q = cb+a. Číslice a,c jsou nesoudělné s b, protože obě prvočísla převyšují b. Proto n = ac = db+e nekončí nulou. Musí mít dvě číslice, protože jednociferné n by mělo m = n. Platí m = eb+d. Pro přesnou shodu musí e = ⌊u/b⌋ a d = u mod b.

Položme ρ(x) = π(x)/x. Z ac = ρ(p)(ab+c) dostáváme přesně

    c/b = ρ(p)/(1−ρ(p)/a),
    u/b² = ρ(q)(c/b + a/b²),
    m/b² = e/b + d/b².

Hodnota u/b² je tedy pro velká čísla a velké b přibližně součinem dvou malých hustot prvočísel. U m/b² má hlavní vliv zbytek ac modulo b. V datech je medián e/b roven 0,485 a medián u/b² jen 0,00366. Nevyžaduje to předpoklad rovnoměrného rozdělení zbytků. Samotné rovnice nedokazují četnost záporných odchylek mimo vzorek.

### Tři a více číslic

Pro p = ab²+xb+c je n = axc. Protože ac je nesoudělné s b a 0 < x < b, ani zde n nekončí nulou. Délka m je tedy délkou n. Přesná hranice mezi dvěma a třemi číslicemi pořadí je axc ≥ b². U delších zápisů už může být součin vnitřních číslic násobkem b, proto porovnáváme přímo délky m a u.

| Délka p | m kratší než u | Stejná délka, Δ < 0 | Stejná délka, Δ > 0 | m delší než u |
|---|---:|---:|---:|---:|
| 2 | 0 | 7 198 | 29 | 0 |
| 3 | 141 | 99 | 0 | 0 |
| 4 a více | 24 | 17 | 4 | 3 |

U všech 240 trojciferných případů má u tři číslice. Ve 141 případech tedy platí m < b² ≤ u. U 99 případů s trojciferným n je medián e/b roven 0,518 a medián u/b³ jen 0,00974. Znaménko je u všech 99 záporné. To je pozorování v tomto souboru, nikoli obecná věta.

### Srovnání v pásmu 10⁷ ≤ max(p,q) ≤ 10⁹

Relativní chyba je |Δ|/u. Uvedené prahy jsou popisné a v rámci pásma se velikosti mohou stále lišit.

| Délka p | Počet | Minimum | Do 10 % | Do 25 % |
|---|---:|---:|---:|---:|
| 2 | 6 419 | 0,712 % | 8 | 16 |
| 3 | 185 | 69,36 % | 0 | 0 |
| 4 a více | 36 | 13,15 % | 0 | 3 |

Blízkost v širokém okně ani vyváženost znamének neurčuje četnost přesných shod. Po odebrání kontroly není žádná nová shoda. Délky proto nelze spolehlivě seřadit podle šance na kandidáta ani podle výtěžnosti za hodinu. Výpočty reprodukuje [asymmetry.py](../experiments/ExactProduct/asymmetry.py) příkazem `python experiments/ExactProduct/asymmetry.py`.
