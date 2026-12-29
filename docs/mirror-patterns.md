# Zrcadlové dvojice do 100 milionů

**Následné ověření.** Za hranicí tohoto vzorku se našly [protipříklady k zaokrouhlování](rank-digits.md). Služba používá dokázané intervalové meze. [Rozšířený průzkum základů](base-patterns.md) zahrnuje 111 dvojciferných zrcadel.

**Všech 67 dvojciferných případů v tomto výpočtu má stejnou numerickou vlastnost.** Ze tří číslic lze čtvrtou předpovědět bez znalosti základu. Jde o pozorování ve vzorku. Algoritmus služby podle něj nic nevylučuje.

## Co jsme počítali

V [rozhovoru pro CzechCrunch](https://cc.cz/vesmir-stoji-na-vypoctu-ktery-neni-nahodny-rika-matematik-karel-janecek/) uvádí Karel Janeček 384 dvojic. Jejich úplný seznam se nepodařilo dohledat. [Dosavadní rešerše](literature.md) cituje z rukopisu také jiné počty, například 112 případů do 10⁸ pro základy do 73 373. **Tento soubor je vlastní nezávislý výpočet.** Počty 41 do 10⁷ a 80 do 10⁸ se liší od uvedených souhrnů. Bez původních řádků a přesných pravidel pro meze a orientace nelze určit příčinu rozdílu.

[CSV se všemi 80 případy](../data/mirrors-100m.csv) používá pro přehlednost označení p < q, n = π(p) a m = π(q). Obě prvočísla jsou nejvýše 100 000 000. Požadujeme obrácení číslic obou prvočísel a obrácení pořadí alespoň v jednom směru. Součin kontrolujeme až dodatečně. Sloupce s číslicemi obsahují jejich desítkové hodnoty oddělené mezerou. Oproti vyhledávací službě nemá orientace p < q předem určenou součinovou podmínku.

## Tři číslice stačí k odhadu čtvrté

V bázi b pišme pro dvojciferná zrcadla

$$p=ab+c,\quad q=cb+a,\quad n=db+e,\quad m=eb+d.$$

Zápis [a,c] označuje dvě číslice, i když je například c = 350. Ve všech 67 dvojciferných případech byly obě pořadí dvojciferná a d > 0. Z hodnot a, c a d lze odhadnout e pomocí přirozeného logaritmu

$$\widehat e = \frac{c}{a/d+\ln(c/a)}.$$

| Základ | Číslice menšího prvočísla | Číslice menšího pořadí | Odhad e | Skutečné e |
|---:|---|---|---:|---:|
| 10 | [3, 7] | [1, 2] | 1,81946 | 2 |
| 89 | [5, 78] | [1, 10] | 10,06806 | 10 |
| 5 909 | [321, 350] | [24, 26] | 26,00009 | 26 |
| 7 821 | [343, 7 538] | [25, 448] | 448,42404 | 448 |

Zaokrouhlení na nejbližší celé číslo vyšlo v **67 z 67** případů. Medián absolutní chyby byl 0,043 číslice. Nejhorší chyba 0,424 v bázi 7 821 je už blízko hranice 0,5.

| Větší prvočíslo q | Všechna zrcadla | Správně odhadnutá e u dvojciferných | Správně v kontrolní skupině |
|---|---:|---:|---:|
| do 10⁷ | 41 | 30 / 30 | 14 / 28 |
| přes 10⁷ až do 10⁸ | 39 | 37 / 37 | 18 / 37 |
| Dohromady | 80 | 67 / 67 | 32 / 65 |

První část sloužila k hledání vztahu. Druhá část je kontrola v dalším pásmu velikostí. Pro srovnání jsme v téže bázi zachovali a a měnili c o ±1, ±2 atd., nejprve dolů. Vybrali jsme nejbližší jinou dvojici obrácených prvočísel ve vzorkem vymezeném rozsahu, s dvojcifernými pořadími bez jejich zrcadlení. Hodnotou k předpovědi je vždy vedoucí číslice většího pořadí. Ve dvou případech vhodná kontrola chyběla. Srovnání je popisné, bez náhodného výběru a bez tvrzení o statistické významnosti.

### Proč to funguje

Pro větší čísla je užitečné přiblížení $x/\pi(x)\approx\ln x-1$. Odečtením dvou takových výrazů se konstanty zruší. Pro zrcadla je navíc přesně

$$\frac qm-\frac pn=\frac{(b^2-1)(cd-ae)}{(db+e)(eb+d)}.$$

Pokud jsou jednotkové číslice proti vedoucím členům malé, levá strana je přibližně $c/e-a/d$ a $\ln(q/p)$ je přibližně $\ln(c/a)$. Vyřešením pro e dostaneme uvedený vzorec. Vztah není nezávislý zákon o prvočíslech. Využívá to, že pořadí mají navzájem obrácené číslice.

Medián relativní chyby aproximace $\ln(q/p)\approx c/e-a/d$ byl 0,49 %. V 65 případech s vhodnou kontrolou vyšel 0,48 % proti 4,68 % u kontrol. Když místo číslic použijeme celá čísla $q/m-p/n$, rozdíl mediánů téměř zmizí (0,38 % proti 0,39 %). Právě záměna celých poměrů za poměry vedoucích číslic odlišuje skupiny. Pro všech 80 dvojic současně vyšlo $qn>pm$. Pro jiná čísla mohou lokální nepravidelnosti v četnosti prvočísel tyto aproximace narušit.

## Kde se ztrácí součin

- 59 součinů bylo větších než obě pořadí, 12 menších než obě, 8 leželo přísně mezi nimi. Jediná rovnost byla u 37 a 73 v základu 10. Součin 3 × 7 = 21 odpovídá většímu prvočíslu.
- Nejmenší nenulový relativní rozdíl vůči bližšímu pořadí, 4,19 %, patří bázi 635. Číslice [4, 313, 104] dávají 130 208 proti 135 896. Tento případ má ale navíc **jednosměrné obrácení pořadí**. Větší pořadí [6, 214, 0] se obrátí na [214, 6]. Opačným směrem se ztracená nula nevrátí. Pro přísný cíl by součin musel odpovídat většímu pořadí 2 555 240.
- Mezi obousměrnými případy kromě 37/73 je nejblíž báze 4 201. Prvočísla 1 255 567 a 15 413 767 mají pořadí 96 860 a 995 660. Součin 298 × 3 669 = 1 093 362 je o 97 702, tedy o 9,81 %, větší než druhé pořadí.

## Metoda a reprodukce

[Samostatný program v C#](../experiments/MirrorSurvey/Program.cs) vytvoří prvočísla sítem a určí pořadí přímo z indexu. Pro větší prvočíslo q stačí zkoušet m = π(q) a jeho reverzi, protože obrácení čísla končícího nulou pouze zkracuje zápis. Pro alespoň tři číslice q projde program základy do ⌊√q⌋. Vyřazuje pořadí, u kterých by reverze nemohla být menší. Pro dvojciferná q musí být m = eb+d, d < e, tedy b = ⌊m/e⌋. Tím lze v tomto pomocném průzkumu bez součinové podmínky dopočítat b z řádu m. Produkční solver postupuje jinak.

[Nezávislá kontrola v Pythonu](../experiments/MirrorSurvey/analyse.py) ověřuje řádky druhým sítem, porovnává všech 17 referenčních případů repozitáře a pro q do 10 000 zkouší přímo všechny základy. Pro reprodukci z kořene repozitáře v PowerShellu je potřeba .NET 10 a Python s NumPy.

```powershell
dotnet build experiments/MirrorSurvey -c Release
experiments/MirrorSurvey/bin/Release/net10.0/MirrorSurvey.exe 100000000 > build/survey100.csv
python experiments/MirrorSurvey/analyse.py build/survey100.csv
```
