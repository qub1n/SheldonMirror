# Zrcadla do 100 miliard

[Počty, příklady a kontrola katalogu](mirror-results.md) vycházejí ze [snímku z 1. ledna 2027](../data/mirrors-100b.csv). Záznam průchodu v té době uváděl `Done = Target = 100000000000` a `DoneRank = 4118054813`. Pořadí hranice lze ověřit příkazem `primecount 100000000000 -t1`.

Z 1 006 dvojic bez součinu má 961 dvě číslice v obou prvočíslech i pořadích. U základu $b\le316\,227$ se do limitu $10^{11}$ vejdou všechna dvojciferná čísla. Pro vyšší základy je třeba [počet přípustných dvojic pořadí](base-patterns.md) omezit podle limitu. Proto nelze prosté počty nálezů ve stejně širokých intervalech základů srovnávat bez této opravy.

[Výpočet četností](../experiments/MirrorFrequency.cs) lze spustit příkazem `dotnet run --file experiments/MirrorFrequency.cs`. Pracuje pouze se snímkem a do základu 30 porovnává výpočet počtu dvojic s přímým výčtem. Četnosti nemění pokrytí vyhledávače.
