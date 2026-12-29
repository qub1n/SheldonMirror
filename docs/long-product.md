# Přesný součin od čtyř číslic

Pro 0 < p < 10¹⁰ ve všech celočíselných základech od 2 s délkou zápisu alespoň čtyři vyšlo **183 kandidátů, 0 přesných shod**. Obrácené prvočíslo q mohlo být větší než limit. Počty podle délky jsou 159 čtyřciferných, 16 pěticiferných a 8 šesticiferných. Počítáme orientované kandidáty podle základu a p, pro které součin číslic p přesně odpovídá n = π(p). Označme m obrácené n a Δ = π(q) − m.

| Výběr | Počet | Δ < 0 | Δ > 0 | Do 10 % | Do 25 % |
|---|---:|---:|---:|---:|---:|
| Obě prvočísla do miliardy | 48 | 20 | 28 | 0 | 4 |
| Větší nad miliardou až do 10 miliard | 42 | 17 | 25 | 1 | 1 |
| Pouze q nad 10 miliardami | 93 | 13 | 80 | 0 | 1 |
| Celkem | 183 | 50 | 133 | 1 | 6 |

Relativní odchylku měříme jako |Δ|/π(q). Do 5 % se nedostal žádný kandidát. Původní náznak vyšší četnosti blízkých případů se v rozšíření oslabil. Při stejné horní mezi pro obě prvočísla je v novém pásmu do 25 % jen 1 ze 42. Výrazná převaha kladných odchylek v poslední skupině souvisí s asymetrickým výběrem.

Nejbližší relativně i absolutně mezi 135 novými případy je základ 145, délka 5, p = 3 761 937 727 a q = 7 908 059 743. Součin 179 180 544 se obrátí na 394 066 848, skutečné pořadí je 363 750 356. Rozdíl −30 316 492 činí 8,3344 %. Nejmenší absolutní chyba celkem zůstala +13 v základu 4 u 251/239.

## Jak interpretovat nulu

Pro náhodně vybraný řádek uložené tabulky je podíl přesných shod nulový. Jen v modelu nezávislých pokusů se společnou pravděpodobností θ je pravděpodobnost nulového počtu zásahů (1−θ)^183. Jednostranná 95% horní mez by byla 1−0,05^(1/183) ≈ 1,62 %. Model zde nemá ověřené předpoklady. Ani samotná mez není odhadem šance v dalším rozsahu.

V oknech ±100, ±1 000, ±10 000 a ±100 000 jsou 1, 2, 3 a 6 případů. Všechny pocházejí z původního rozsahu. Při předpokladu lokální rovnoměrnosti dává podíl případů dělený šířkou okna od 1 ku 36,8 tisíce až po 1 ku 6,1 milionu. Tak vysoká citlivost na volbu okna nedovoluje věrohodnou extrapolaci na nulu.

Cíl 1 000 nebyl dosažen. V předposlední dekádě p (10⁸ až 10⁹) přibylo 42 kandidátů a v poslední 88 při desetinásobné šířce. Průchod do 10¹⁰ trval 196 sekund při nízké prioritě se šesti pracovníky. I při zachování výtěžnosti poslední dekády by dalších 817 kandidátů vyžadovalo projít přibližně 84 miliard dalších hodnot p. Výtěžnost na miliardu přitom klesla. Na tento experiment navazuje samostatný dlouhodobý běh.

## Metoda a reprodukce

[Program](../experiments/LongProduct/Program.cs) prochází interval prvního prvočísla p po blocích 2²³. Počáteční počty prvočísel pro jednotlivá vlákna dodá primecount. Uvnitř bloku se počítá π pomocí segmentovaného síta a počtů nastavených bitů. Na konci každého vlákna se výsledek síta kontroluje proti primecount.

Pro délku k ≥ 4 musí platit b^(k−1) ≤ p < b^k. Nulové číslice vylučuje kladné pořadí. Větve s nedostatečným maximálním součinem můžeme přeskočit. Pro prefix s hodnotou P po doplnění poslední nuly a součinem A před doplněním je A·c − π(P+c) neklesající v poslední číslici c. Pokud je rozdíl záporný, další možná číslice je nejméně ⌈π(P+c)/A⌉. Výběr nepoužívá druhou odchylku ani její znaménko. Stejně jako v [prvním experimentu](exact-product.md) musí být p, q, n, m vzájemně různé.

[Kontrola](../experiments/LongProduct/check.py) znovu vypočítá všechny číslice a ověří prvočíselnost rozdíly π(x) − π(x−1) = 1 pro p i q přes primecount 9.1. V původním rozsahu do miliardy pro obě prvočísla se množiny všech 48 řádků shodují. Samostatný běh v intervalu 12 345 678 ≤ p < 105 000 000 se shodl ve všech 31 případech. Jde o výpočetní kontroly bez formální certifikace úplnosti.

Z kořene repozitáře s .NET 10, Pythonem a lokální kopií primecount 9.1 lze výsledek zopakovat těmito příkazy.

```powershell
dotnet run -c Release --project experiments/LongProduct -- 0 10000000000 6 build/pc/primecount.exe build/long1.csv
python experiments/LongProduct/check.py build/long1.csv build/pc/primecount.exe data/long-product.csv
python experiments/LongProduct/analyze.py
```

Hranice intervalu jsou včetně dolní a bez horní. Další samostatný blok může začít přesně na 10 000 000 000. Před kontrolou lze spojit nezávislé dokončené bloky bez hlaviček. [Analýza](../experiments/LongProduct/analyze.py) funguje i přímo nad [uloženými výsledky](../data/long-product.csv).

## Navazující běh do alespoň 1 000 kandidátů

Na Windows sestavíme izolovanou kopii příkazem `dotnet build experiments/LongProduct -c Release -o build/long1000/bin`. Spuštění a obnovení z kořene projektu zajišťuje `python -u experiments/LongProduct/campaign.py`. Výpočet má prioritu Idle a šest pracovníků. Zahrnuje výchozích 183 řádků a bloky po dvou miliardách od 10¹⁰. Nedokončený blok se zopakuje. V adresáři build/long1000 se ukládá stav do status.txt, dokončené bloky do samostatných CSV a po kontrole celé dávky výsledek do verified.csv a report.md. Po dosažení cíle se dokončí poslední blok. Aktuální implementace podporuje horní mez p do 10¹³, po jejím vyčerpání by vyžadovala rozšíření.
