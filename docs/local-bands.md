# Rychlejší příprava síta a omezení součinových bloků

Verze `local-bands-1` zachovává plán `box-1`, pořadí polí checkpointu i konečné ověření. Předchozí srovnávací základ zahrnuje [řezy pořadí](rank-cuts.md) a [okna pro zrcadla bez součinu](mirror-windows.md). Časy níže pocházejí z krátkých zkoušek při běžící službě. Žádná z nich nepřidává pokrytí do hlavní databáze.

## Bez součinové podmínky

Pro každé nové pásmo většího prvočísla se znovu připravují tabulky menších prvočísel. [TileSieve](../src/SheldonMirror/TileSieve.cs) rozdělí přípravu na nejvýše šest sousedních úseků délky 524 288 podle přidělených vláken. Pro lichá čísla od 17 přebírá vzor po vyřazení násobků 3, 5, 7, 11 a 13. Vzor má periodu 15 015 lichých pozic. Malá prvočísla včetně 2 přidá samostatně. Pro každé další prvočíslo až po odmocninu horního konce škrtá liché násobky od jeho čtverce nebo od prvního takového násobku v úseku.

Zbylé pozice čte po 32 bajtech, konec jednotlivě. Vlákna zapisují do vlastních polí. Teprve po jejich spojení od nejnižšího úseku k nejvyššímu se hodnotám přiřadí globální pořadí. Přerušení během přípravy tabulky nechává pozici vyhledávání na začátku neprozkoumané práce. Při obnově se tabulka opět sestaví.

| Interval v miliardách | Dříve (ms) | Nově na 1 vlákně (ms) | Nově na 5 vláknech (ms) | Porovnaných prvočísel |
|---|---:|---:|---:|---:|
| (1, 1,1] | 400,58 | 88,75 | 56,61 | 4 814 936 |
| (23, 23,1] | 490,55 | 103,78 | 57,89 | 4 190 714 |

[Samotná příprava tabulek](../data/tile-bands-benchmark.csv) zahrnuje indexy. Hodnota workers=0 označuje původní jednovláknový postup. Test porovnává všechna prvočísla na každém pořadí. [Celý průchod](../data/pass-bands-benchmark.csv) zahrnuje obě síta a průchod všemi základy s přeskoky na pěti vláknech pro $10^9<p\le 1{,}1\cdot10^9$ a $9{,}2\cdot10^9<q\le 9{,}3\cdot10^9$. Medián čtyř kol klesl z 1 156,53 na 379,34 ms (3,05×). Oba postupy našly právě dvojici 1 030 843 991 a 9 267 043 021 v základu 110 171. Dolní pořadí byla připravena před měřením. Služba běžně používá širší pásma a opakovaně využívá hotové síto pro q.

## Se součinovou podmínkou

Pro dvě číslice platí $p=ab+c$, $q=cb+a$, $n=ac=bd+e$ a $m=be+d$. Z [omezení obou číslic pořadí](base-inversion.md) plyne, že při daných mezích hustot lze podmínku pro e vyhodnotit pro každé c jen jednou. [RankCut.Sparse](../src/SheldonMirror/RankCut.cs) zaokrouhlí stejný interval jako původní řez směrem ven a protne ho s přípustným rozmezím e. Od konce uloží pro každé c první přípustnou pozici alespoň c. Prázdný průnik dovoluje přeskok pro všechna a a d. Na zbylých pozicích se dosadí $e=ac-bd$ a ověří se původní podmínky.

Pro delší zápisy [LocalPairs](../src/SheldonMirror/LocalPairs.cs) využívá [meze přímo uvnitř číslicového bloku](prime-rank-transfer.md). Při pevném základu a prefixu označme A součin číslic prefixu a P jeho hodnotu posunutou o dvě místa. Pak $p=P+bx+c$ a $n=Axc$. Na nejmenším a největším možném p získáme z přesného síta nebo z již odvozených mezí hustoty společné hranice L a H pro n. Po průniku s rodičovským intervalem platí

$$
\lceil L/A\rceil \le xc \le \lfloor H/A\rfloor.
$$

Nejdřív se omezí x pomocí krajních c. Potom pro každé x zbývá celočíselný interval pro c. Kontrola obráceného pořadí i ověření kandidáta zůstávají stejné. Obě metody přenechávají příliš drahé bloky dosavadnímu postupu před odesláním prvního bodu.

| [Vzorky z checkpointu](../tests/Tests/local-boxes.csv) | Dříve (ms) | Nově (ms) | Poměr |
|---|---:|---:|---:|
| 2 číslice | 61,09 | 35,77 | 1,71× |
| 3 číslice | 18,70 | 8,31 | 2,25× |
| 5 číslic | 85,85 | 16,74 | 5,13× |
| 6 číslic | 54,25 | 10,25 | 5,30× |
| Součet v každém kole, poté medián | 220,28 | 69,42 | 3,17× |

[Měření součinové větve](../data/local-bands-benchmark.csv) zahrnuje také [11 starších bloků](../tests/Tests/residue-boxes.csv) s poměrem 2,26× a plánovač do milionu pro délky 2 až 4 s poměrem 1,09×. Samotné dvě číslice do milionu vyšly asi o 6 % pomaleji (34,64 proti 36,78 ms). V uložených blocích nebyl žádný kandidát. Malý běh zachoval kontrolu 73 → 37. Testy dále porovnaly 2 301 bodů řídkého řezu s přímým výčtem a ověřily 288 archivovaných součinů a 1 000 syntetických bloků pro delší zápisy. Jde o mezivýsledky před konečnou kontrolou obou pořadí.

## Reprodukce

Vždy se střídá pořadí variant. Kolo 0 slouží k zahřátí, ostatní vstupují do mediánů. Měření nezahrnuje zápis do SQLite ani externí verifikaci. Časy jednotlivých vzorků neudávají zrychlení celé kampaně.

~~~powershell
dotnet build -c Release
dotnet run -c Release --no-build --project tests/Tests -- --tile-sieve 6
dotnet run -c Release --no-build --project tests/Tests -- --tile-pass 4
dotnet run -c Release --no-build --project tests/Tests -- --local-bands 6
dotnet run -c Release --no-build --project tests/Tests -- --snapshot "$env:ProgramData\SheldonMirror\search.db"
~~~
