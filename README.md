# SheldonMirror

## Ověřená zrcadla

[Seznam dvojic v CSV](data/mirrors.csv) · [Počty, ověřování a pokusy s permutacemi](docs/mirror-results.md) · [Geometrie a hledání se součinem](docs/mirror-geometry.md)

K 30. prosinci 2026 v 16:39 SEČ jsme ověřili **388 různých dvojic ve 387 základech** včetně kontrolní dvojice 37/73. Z toho 384 pochází z dokončeného průchodu do 10 miliard a čtyři z rozpracovaného pásma nad touto hranicí. Starší datové soubory zůstávají u příslušných experimentů kvůli reprodukovatelnosti.

## Spuštění ve Windows

Vyhledávač v C# pro .NET 10 lze provozovat jako nízkoprioritní službu. [Instalace, ovládání, testy a popis pokrytí](docs/windows.md) · [Export stavu nainstalované služby](windows/Stav.cmd)

```powershell
dotnet build -c Release
dotnet run -c Release --project tests/Tests
powershell.exe -NoProfile -ExecutionPolicy Bypass -File windows\Install.ps1 -Start
```

Příkaz s `-Start` zapne dlouhodobý výpočet včetně automatického startu po restartu. Pravým tlačítkem na ikonu SheldonMirror u hodin lze výpočet vypnout, zapnout nebo změnit počet procesorů. Pro zachování počtu vláken při aktualizaci vynechte `-Threads 1`. Dvojciferná větev využívá [4D mřížku](docs/lattice4.md). Výzkumná verze plánuje celý rozsah do 10¹⁸. Úplné prohledání a nezávislá certifikace zůstávají otevřené.

Výzkumný projekt: hledání dalšího netriviálního Sheldonova zrcadla v jedné poziční číselné soustavě. Chceme překonat dosavadní výpočetní rozsahy **matematickými redukcemi a pravděpodobnostně řízeným numerickým hledáním**, ne pouhým procházením prvočísel.

## Definice cíle

Pro celočíselný základ $b\ge 2$ označme $R_b(x)$ obrácení číslic, $P_b(x)$ jejich součin a $\pi(x)$ počet prvočísel nepřevyšujících $x$.

Hledáme čtveřici navzájem různých kladných celých čísel $(p,q,n,m)$, kde:

- $p,q$ jsou prvočísla;
- $q=R_b(p)$;
- $n=\pi(p)=P_b(p)$;
- $m=\pi(q)=R_b(n)$.

Referenční řešení je $(73,37,21,12)$ při $b=10$. Cílem je **další** řešení, primárně s $\max(p,q)>10^{12}$. Podmínky případné Janečkovy soutěže bude nutné ověřit podle oficiálních pravidel.

## Zadání pro Codex

**Nynější implementační cíl: úplný vyhledávač do 10^18 v C#.** Začni [implementační specifikací](docs/search-application-spec.md) a [novou matematickou teorií](docs/exhaustive-search-theory.md). Dvojciferný prototyp již neiteruje přes číslici e; navržený globální 4D solver a digitové DP mají pokrýt všechny báze, délky a obě orientace. Celý rozsah zatím nebyl prohledán.

## Dokumentace

Živé statistiky otevřete dvojklikem na ikonu u hodin. [Význam pokrytí a odhadu času](docs/windows.md#statistiky-hledání)

| Dokument | Obsah |
|---|---|
| [Přesné meze číslic](docs/rank-digits.md) | Protipříklad k zaokrouhlení, důkaz intervalových filtrů pro každou pozici a měření výkonu |
| [Geometrie Sheldonových zrcadel](docs/mirror-geometry.md) | Komplexní rovina, diskriminant, součin, [interaktivní aplikace ke stažení](docs/mirror-geometry.html) a kontrola 350 dvojic |
| [Znaménko qn − pm](docs/mirror-sign.md) | Důkaz pro oddělené dvojice, kontrola malých prvočísel a filtry podle indexu |
| [Přeskakování skupin pořadí](docs/mirror-bands.md) | Důkaz filtru, vzorek 316 zrcadel a testy výkonu nad 1 a 5 miliardami |
| [Vliv základu](docs/base-patterns.md) | 111 dvojciferných zrcadel do 400 milionů, četnosti podle velikosti a zbytků základu |
| [Vzory v 80 zrcadlových dvojicích](docs/mirror-patterns.md) | Nezávislý výpočet do 100 milionů, předpověď číslice pořadí a kontrolní skupina |
| [Matematická teorie](docs/theory.md) | Nutné podmínky, prvočíselné meze, kongruence, bloková faktorizace a dosavadní výpočty |
| [Pravděpodobnostní a numerický model](docs/probabilistic-model.md) | Model součinu číslic, Monte Carlo, Riemannova R-funkce, nuly zeta funkce, řízení priorit |
| [Známé výsledky a kontrolní případy](docs/known-results.md) | Známá řešení, Janečkův výzkum, palindromy a varianty s různými základy |
| [Rešerše literatury](docs/literature.md) | Nalezená studie AIM271, vědecké práce, přesnější meze a referenční dvojice |
| [Odhad četnosti dalších řešení](docs/chance-estimate.md) | Model podle báze a velikosti čísel; řádový odhad a test na 60 milionech zápisů |
| [Přímé dvojciferné hledání](docs/two-digit-direct-search.md) | Algebraická inverze základu, kongruence a experimenty až do 10^18 |
| [Úplný rozsah do 10^18](docs/exhaustive-search-theory.md) | Eliminace e; celočíselné pásy, 4D mřížka, digitové DP, rigorózní doména |
| [Zadání hledací aplikace](docs/search-application-spec.md) | C# implementace, milníky a akceptační testy, checkpointy a coverage |
| [Plán vývoje](docs/roadmap.md) | Milníky, C# architektura, reprodukovatelnost, ověřování a pokrytí prostoru |

## Strategie

1. Odvodit nutné podmínky a přímo dopočítávat části číslic pomocí kongruencí a rozkladu součinu.
2. Omezovat kandidáty garantovanými mezemi funkce $\pi(x)$ tam, kde jsou dostupné.
3. Heuristicky řadit kandidáty podle přesnějších numerických aproximací a očekávaných nákladů kontroly.
4. Výsledek potvrdit nezávislým exaktním výpočtem prvočíselnosti, pořadí a všech digitových podmínek.
5. Oddělit prokázaně prohledané oblasti od vzorkovaných oblastí.

## Historický stav prototypů před implementací služby

Pracovní matematické poznámky a předběžné experimenty jsou zaznamenány; ještě nebyl nalezen nový netriviální případ. Nový e-free Python prototyp reprodukoval všech 21 dřívějších prvočíselných kandidátů, které byly přesně vyřazeny; testy signed floor-sum, reverse interval DP a malé úplné oracle prošly. Produkční C# implementace ani globální 4D enumerátor dosud nevznikly. Absence nálezu v omezeném experimentu není důkazem neexistence.
