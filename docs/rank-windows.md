# Souvislost odchylek při rozšířených tolerancích

K 29. prosinci 2026 jsme získali **23 104 orientovaných kandidátů** ze 4 405 základů. Po sloučení opačných orientací v témže základu zbývá 23 021 dvojic. Přesná shoda obou pořadí nenastala. Experiment běžel odděleně od služby. Výsledky nejsou součástí jejího pokrytí ani databáze nálezů.

## Výběr

V každém z pásem 16 000–29 999, 50 000–89 999 a 170 000–299 999 jsme náhodně bez opakování vybrali 1 536 základů. Jde o výběr základů, nikoli náhodný výběr všech kandidátů do 100 miliard. V souhrnu vážíme každý přijatý řádek stejně. Dvojciferná prvočísla p = ab+c a q = cb+a musí být obě větší než 10⁷. Požadujeme n = ac ≥ b, m = obrácení n v základu b a čtyři různé hodnoty. Kandidáty v obou směrech uchováváme, pokud oba projdou. Kritérium se týká konkrétní orientace.

Pro násobek W požadujeme |n − li(p)| ≤ W E(p) a |m − li(q)| ≤ W E(q), kde li(x) = Ei(ln x) a E(x) = 1,95 √x (1 + 2/ln x + 10/ln² x) / ln x. Jde o hladkou aproximaci analytického filtru služby. Při W = 1 se mohou projevit rozdíly v zaokrouhlení či v ostatních filtrech. V tomto experimentu širší okno nevyužíváme k žádnému certifikovanému vyloučení.

[Generátor](../experiments/RankWindows/Program.cs) použil interpolaci s rezervou a kontrolu prvočíselnosti ze služby. Z 23 332 předběžných dvojic po přepočtu přes SciPy při W = 192 zůstalo [23 104 řádků](../data/rank-windows.csv). Obě pořadí počítá [Lehmerův algoritmus](../experiments/RankWindows/RankCount.cs). Pro 64 náhodných a šest dalších vybraných řádků jsme ověřili shodu π(x) i π(x−1) pro obě čísla přes primecount s Gourdonovým algoritmem.

## Korelace

X = π(p) − n a Y = π(q) − m. V přepočtených hodnotách dělíme každou chybu odpovídajícím E. To koriguje nestejné šířky přijatých pásem. Hodnoty r jsou Pearsonovy korelace, intervaly jsou orientační 95% normální aproximace se směrodatnou chybou seskupenou podle základu.

| Měřené hodnoty | r | Interval | p-hodnota |
|---|---:|---:|---:|
| Se znaménky | −0,00145 | −0,02549 až 0,02258 | 0,906 |
| Absolutní | 0,43668 | 0,42079 až 0,45257 | < 0,001 |
| Se znaménky po přepočtu | 0,00066 | −0,01249 až 0,01380 | 0,922 |
| Absolutní po přepočtu | 0,00361 | −0,00942 až 0,01663 | 0,587 |

V jednotlivých pásmech základů vyšlo r pro nepřepočtené absolutní chyby 0,005, 0,016 a 0,027. Velká souhrnná korelace tedy vzniká hlavně při kombinování různých měřítek. Po odstranění druhých orientací je r pro přepočtené velikosti 0,00337. Po výběru jedné náhodné dvojice za každý základ má test nezávislosti v tabulce 8 × 8 kvantilových skupin p-hodnotu 0,761 se znaménky a 0,973 pro velikosti po přepočtu. Hrubé skupiny nemusejí odhalit závislost na úrovni jednotlivých celých čísel. Opakování týchž prvočísel mezi různými základy navíc může porušit předpoklad nezávislosti skupin.

| Násobek W | Kandidáti | r se znaménky po přepočtu | r absolutní po přepočtu |
|---:|---:|---:|---:|
| 192 | 23 104 | 0,0007 | 0,0036 |
| 96 | 5 806 | −0,0001 | −0,0185 |
| 48 | 1 451 | 0,0032 | 0,0137 |
| 24 | 370 | −0,0269 | 0,0612 |

Vzorky jsou vnořené. Při W = 1 prošel pouze jeden řádek, takže tímto způsobem nelze korelaci v běžícím hledání přímo odhadnout.

## Přesná shoda

Jediná nulová první chyba nastala v základu 50 185 pro p = 1 882 793 117 a q = 124 094 837. Součin 37 517 × 2 472 je 92 742 024, což odpovídá π(p). Očekávané m = 7 228 488 a skutečné π(q) = 7 061 534 se liší o 166 954. Druhá chyba nebyla nulová u žádného kandidáta. Nejmenší součet absolutních chyb byl 2 314 v základu 19 075.

Pro popis nového výběru stejného typu můžeme zkusit model lokálně rovnoměrné hustoty. Pokud se obě pořadí v okolí cíle chovají jako nezávislá rovnoměrná celá čísla v příslušných pásmech, odhad na jednu dvojici je přibližně 1 / (4 W² E(p) E(q)). Průměr pro W = 192 je 4,85 × 10⁻¹². Při zúžení na W = 48 vychází 7,75 × 10⁻¹¹. Výsledek závisí na výběru a šířce filtru.

| Maximální absolutní chyba na každé ose | Skutečně | Očekává model při W = 192 |
|---:|---:|---:|
| 50 000 | 1 107 | 1 119,82 |
| 25 000 | 277 | 279,96 |
| 10 000 | 37 | 44,80 |
| 5 000 | 9 | 11,20 |
| 2 000 | 1 | 1,79 |
| 1 000 | 0 | 0,45 |
| 0 | 0 | 0,000000112 |

Shoda přibližných počtů ve velkých oknech nedokazuje, že model funguje v jediném bodě. Přesnou četnost nelze z nulového počtu zásahů spolehlivě změřit. Toto není odhad pravděpodobnosti existence dalšího řešení ani šance na úspěch zbývajícího výpočtu. Vzorek obsahuje pouze dvě číslice, zatímco pod 100 miliardami zbývají delší zápisy.

## Reprodukce

Z kořene projektu s .NET 10 a Pythonem s NumPy a SciPy. Pro analýzu uložených dat stačí poslední příkaz bez argumentů za názvem skriptu. Při výpočtu od začátku vytvořte pracovní složku build, pokud ještě neexistuje.

```powershell
dotnet run -c Release --project experiments/RankWindows -- 1536 192 build/screened.csv
dotnet run -c Release --project experiments/RankWindows -- --count build/screened.csv build/window-ranks.csv
python experiments/RankWindows/analyze.py build/window-ranks.csv tests/Tests/bin/Release/net10.0/primecount.exe
```

Poslední argument pro nezávislou kontrolu je volitelný a musí ukazovat na nainstalovaný primecount. [Analýza](../experiments/RankWindows/analyze.py) používá pro test v kvantilových skupinách seed 42.
