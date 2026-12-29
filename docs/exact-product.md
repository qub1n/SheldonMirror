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
