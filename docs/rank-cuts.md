# Řezy podle pořadí v hledání se součinem

Verze `rank-cuts-1` přidává dva způsoby zpracování dvojciferných bloků a omezení koncových číslic delších zápisů. Zachovává plán `box-1`, původní osy a oba směry. Při obnově Ledger kontroluje manifest a kontrolní součty a zaznamená výchozí stav v tabulce upgrades. Průchod bez součinové podmínky se nemění.

## Jak získat základ nebo první číslici

Pro $p=ab+c$, $q=cb+a$ platí $n=ac=db+e$, $m=eb+d$. [Výběr hyperboly](hyperbola-selection.md) dává součin, [řez podle prefixu](mirror-transfer.md) omezuje $0<e<c$ a [inverze základu](base-inversion.md) dovoluje přímo omezit $b$. [Rozdíl pořadí](mirror-sieve.md) může skrýt společnou chybu. Ani jednoznačnost přesného řešení nedovoluje vybrat jen jeden bod z širšího analytického pásu. Proto zůstává kontrola obou absolutních pořadí.

[RankCut](../src/SheldonMirror/RankCut.cs) používá intervaly hustot $R_p,R_q$ z [mezí číslic](rank-digits.md). Pro konkrétní $c$ musí platit

$$cR_q^- - \max(0,R_p^+-R_q^-)\le e\le cR_q^+ + \max(0,R_q^+-R_p^-).$$

1. **Pevný základ.** Pokud je celé rozpětí vpravo a vlevo už při největším $c$ kratší než jedna, je pro každé $c$ možné nejvýše jedno celé $e$. Stačí také, když už předchozí průnik ponechal jedinou hodnotu. Z prvočíselnosti $p>b$ plyne $\gcd(c,b)=1$, takže $a=e c^{-1}\bmod b$. To platí i pro složené základy. Zbývá zkontrolovat rozsahy, $d$, obě pořadí a původní podmínky.
2. **Pás přes více základů.** Pro každé $d$ zúžíme interval $a$ stejnou nerovností se záměnou stran. Z $b_0 d+e_{min}\le ac\le b_1 d+e_{max}$ a mezí $n$ získáme interval $c$. Po dosazení konkrétního $c$ zpřesníme $e$ na $[u,v]$ včetně průniku s $[1,c-1]$. Zbývají přesně základy v pásu

$$\left\lceil(ac-v)/d\right\rceil \le b\le \left\lfloor(ac-u)/d\right\rfloor.$$

V obou případech odpadá smyčka přes $e$. Každý bod má jednoznačné $d=\lfloor ac/b\rfloor$. Pro volbu krátkých bloků slouží rozpočet 2 048. Je-li odhad větší, [řešič](../src/SheldonMirror/Search.cs) pokračuje původními metodami včetně mřížky a dělení. Pro plán do $10^{18}$ jsou $a,c,d,e\le10^9$ a $b\le6\,480\,740\,698$, takže i součin modulární inverze a $e$ se vejde do Int64. Aritmetika v projektu kontroluje přetečení.

## Delší zápisy

Pro pevný prefix se součinem $A$ máme $p=p_0+c$ a $n=Ac$. [LastDigit](../src/SheldonMirror/LastDigit.cs) nejprve zúží předposlední číslici pomocí intervalu součinu obou posledních číslic. Poté protne interval $n$ s přesnými hodnotami síta na krajích, případně s intervalem $[(p_0+c_{min})R_p^-,(p_0+c_{max})R_p^+]$. Po vydělení $A$ se testují jen celá $c$ v průniku. Vážené součiny hustot používají Int128. Pro pevný základ je $b^{k-1}\le M_{max}$ a první číslice nepřekračuje $M_{max}/b^{k-1}$, takže $p_0+c<2M_{max}$. Při obracení zůstává přípustná koncová nula. Při změně délky pořadí nebo překročení rozpočtu zůstává původní postup s reverzním DP a blokovou faktorizací.

## Měření 30. prosince 2026

Jeden pracovní proces, jedno vlákno, .NET 10 v Release, souběžně běžela služba. [Surová data](../data/rank-cut-benchmark.csv) zahrnují zahřívací kolo 0. Tabulka používá medián dalších šesti kol se střídáním pořadí. Porovnává stejnou sestavu s vypnutými a zapnutými řezy, v obou případech se stávajícími filtry zbytků. Každý běh porovnává počet i množinu odevzdaných kandidátů.

| Úlohy | Bloky bez řezů | Bloky s řezy | Bez řezů (ms) | S řezy (ms) | Poměr |
|---|---:|---:|---:|---:|---:|
| 2 číslice do 10⁸, bez priorit | 132 298 | 23 258 | 367,71 | 101,53 | 3,62× |
| 2 číslice do 10⁶, plánovač | 20 261 | 14 533 | 50,86 | 41,50 | 1,23× |
| 2 číslice do 10⁶, plánovač s ProductBand | 19 269 | 14 373 | 51,14 | 42,35 | 1,21× |
| 3 číslice do 10⁶, plánovač | 27 380 | 19 432 | 135,06 | 108,72 | 1,24× |
| 4 číslice do 10⁶, plánovač | 13 531 | 9 537 | 150,14 | 70,04 | 2,14× |
| Uložené, 2 číslice | 402 | 16 | 7,56 | 1,50 | 5,04× |
| Uložené, 3 číslice | 36 616 | 29 094 | 278,98 | 247,87 | 1,13× |
| Uložené, 4 číslice | 4 017 | 4 017 | 37,63 | 37,81 | 1,00× |

Pro délky 2 až 4 dohromady vychází medián součtu časů v každém kole plánovače 339,01 proti 220,96 ms (1,53×). Na [11 uložených blocích](../tests/Tests/residue-boxes.csv) je to 326,67 proti 286,03 ms (1,14×). U malých běhů od tří číslic do 10⁵ se řezy neaktivovaly a mediány byly o 1 až 6 % pomalejší. Měření nezahrnuje zápisy do SQLite ani externí verifikaci. Z těchto vzorků nelze určit čas celé kampaně.

## Reprodukce

~~~powershell
dotnet build -c Release
dotnet run -c Release --no-build --project tests/Tests
dotnet run -c Release --no-build --project tests/Tests -- --cuts 6
dotnet run -c Release --no-build --project tests/Tests -- --snapshot "$env:ProgramData\SheldonMirror\search.db"
~~~

[Malé orákulum](../tests/Tests/RankCutTests.cs) porovnalo přímým výčtem 5 704 bodů pásu a 3 594 bodů modulární větve. Obě větve zachovaly všech 21 velkých referenčních kandidátů. Test prefixu kontroluje shody se sítem pro trojciferné zápisy do základu 60 a dalších 5 000 syntetických svědků. Volitelný test snapshotu používá kopii databáze. V měřeném snímku obnovil každého ze 44 uložených kandidátů právě jednou a v krátkém běhu pokračoval z checkpointu. Šlo o kontrolu a 43 již zamítnutých kandidátů.
