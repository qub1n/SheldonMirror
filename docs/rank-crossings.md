# Krátká okna prvočísel a společné meze součinu

Porovnání verze `rank-crossings-1` s [rank-tables-1](rank-tables.md) používá stejné intervaly a střídá pořadí obou variant. Kolo 0 slouží k zahřátí. Pro každou sadu se nejprve sečtou časy skupin uvnitř kola a potom se vezme medián. Služba při měření dál počítala. Plán, formát checkpointů a konečné ověření kandidátů zůstaly stejné.

## Bez součinové podmínky

V minulém měření se pro základy 33 001 až 161 246 čas zvýšil z 1 881 na 2 216 ms. Většina tohoto pásma používala v obou tehdejších variantách stejný postup. Z rozdílu časů proto nelze určit příčinu tehdejšího zpomalení.

Pro dvojciferná pořadí $m=eb+d$, $n=db+e$ a tříciferná prvočísla platí

$$q=(ub+v)b+a,\qquad p=ab^2+vb+u.$$

[Nový průchod](../src/SheldonMirror/MirrorWindows.cs) při $b\ge128$ a nejvýše třech přípustných hodnotách a vychází z intervalu pro celý řádek q. Pro každé možné $ub+v$ vyzkouší všechny tyto hodnoty a. V obou směrech kontroluje hranice tabulky a dělitelnost prvočísly do 13 pomocí zbytků modulo 30 030. Obě čísla jsou větší než 13. Teprve poté dovyhledá přesné q v daném řádku, z jeho pořadí získá d a ověří p na pořadí n. Jestliže interval pro řádek přesahuje hranici délky, podmínka $b\le ub+v<b^2$ zachová právě tříciferné možnosti. Při širším okně pokračuje původní algoritmus.

[Čtyři měřená kola](../data/crossings-benchmark.csv) používají p mezi 5 a 6 miliardami a q mezi 25 a 26 miliardami, dolní meze otevřené, pět vláken a připravená síta.

| Základy | Před úpravou (ms) | Po úpravě (ms) | Nálezy |
|---|---:|---:|---:|
| 33 001 až 161 246 | 1 607,97 | 256,99 | 0 |
| 161 247 až 1 000 000 | 577,74 | 578,30 | 2 |
| Oba úseky dohromady | 2 205,73 | 850,68 | 2 |

V prvním úseku vychází poměr 6,26×. V navazujícím úseku našly obě varianty dvojice v základech 190 866 a 318 965. Samostatný test nového postupu přehrál tři skutečné dvojice v základech 170, 1 441 a 7 422. Dalších 63 dvojic skutečných prvočísel dostalo uměle přiřazená pořadí přímo v testovaném pásmu včetně případů s $d=0$. Tyto případy kontrolují průchod a obnovu, nepřidávají se do katalogu.

## Se součinovou podmínkou

Pro dvě číslice se zachovávají celé meze obou řádků pro $ac$ a $ac-bd$. [Polytope.Fixed](../src/SheldonMirror/Search.cs) pracuje s kontrolovanou 128bitovou aritmetikou. Každý člen je součinem dvou hodnot do 6,5 miliardy a i součet všech členů a chyb se do Int128 vejde. Po převodu koeficientu na kladný se dělí pouze v případě, že se hranice skutečně posouvá. Čitatel je pak díky kladným číslicím kladný. Porovnání s BigInteger zahrnulo 20 000 bloků včetně všech upravených hranic.

Pro delší zápisy [tabulka součinů](../src/SheldonMirror/ProductTable.cs) získá před iterací přes třetí číslici od konce společný interval pořadí pro pokračování prefixu. Pro součin prefixu A a zbývající číslice v, x, c musí platit $L\le Avxc\le H$. S minimem U a maximem V hodnoty $xc$ lze proto procházet pouze

$$1+\lfloor (L-1)/(AV)\rfloor\le v\le\lfloor H/(AU)\rfloor.$$

Využívá se celočíselné dělení po jednotlivých faktorech.

| [Šest měřených kol](../data/transfer-benchmark.csv) | Před úpravou (ms) | Po úpravě (ms) |
|---|---:|---:|
| 15 bloků z checkpointu | 73,60 | 60,80 |
| 11 starších bloků | 74,83 | 75,47 |
| Plánovač do milionu pro délky 2 až 4 | 164,05 | 166,26 |

Obě sady uložených bloků byly bez zásahů. Plánovač zachoval kontrolu 73 → 37. Na kopii provozní databáze se obnovilo všech 89 tehdejších kandidátů. Časy nezahrnují zápisy do SQLite ani externí ověření. Z těchto měření nelze odvodit dobu celé kampaně.

~~~powershell
dotnet build -c Release
dotnet run -c Release --no-build --project tests/Tests -- --crossings 4
dotnet run -c Release --no-build --project tests/Tests -- --transfers 6
dotnet run -c Release --no-build --project tests/Tests -- --snapshot "$env:ProgramData\SheldonMirror\search.db"
~~~
