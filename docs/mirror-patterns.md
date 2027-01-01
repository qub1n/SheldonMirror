# Zrcadlové dvojice do 100 milionů

[CSV se všemi 80 případy](../data/mirrors-100m.csv) používá pro přehlednost označení p < q, n = π(p) a m = π(q). Obě prvočísla jsou nejvýše 100 000 000. Požadujeme obrácení číslic obou prvočísel a obrácení pořadí alespoň v jednom směru. Součin kontrolujeme až dodatečně. Sloupce s číslicemi obsahují jejich desítkové hodnoty oddělené mezerou. Oproti vyhledávací službě nemá orientace p < q předem určenou součinovou podmínku.

U všech 67 dvojciferných případů ve vzorku šla poslední číslice menšího pořadí předpovědět ze tří ostatních číslic zaokrouhlením logaritmického odhadu. [Protipříklad ve větším základu](rank-digits.md) vysvětluje, proč služba potřebuje celý interval možných číslic.

## Metoda a reprodukce

[Samostatný program v C#](../experiments/MirrorSurvey/Program.cs) vytvoří prvočísla sítem a určí pořadí přímo z indexu. Pro větší prvočíslo q stačí zkoušet m = π(q) a jeho reverzi, protože obrácení čísla končícího nulou pouze zkracuje zápis. Pro alespoň tři číslice q projde program základy do ⌊√q⌋. Vyřazuje pořadí, u kterých by reverze nemohla být menší. Pro dvojciferná q musí být m = eb+d, d < e, tedy b = ⌊m/e⌋. Tím lze v tomto pomocném průzkumu bez součinové podmínky dopočítat b z řádu m. Produkční solver postupuje jinak.

[Nezávislá kontrola v Pythonu](../experiments/MirrorSurvey/analyse.py) ověřuje řádky druhým sítem, porovnává všech 17 referenčních případů repozitáře a pro q do 10 000 zkouší přímo všechny základy. Pro reprodukci z kořene repozitáře v PowerShellu je potřeba .NET 10 a Python s NumPy.

```powershell
dotnet build experiments/MirrorSurvey -c Release
experiments/MirrorSurvey/bin/Release/net10.0/MirrorSurvey.exe 100000000 > build/survey100.csv
python experiments/MirrorSurvey/analyse.py build/survey100.csv
```
