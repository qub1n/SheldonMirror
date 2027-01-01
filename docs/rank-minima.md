# Nejmenší chyba obou pořadí podle velikosti

**Pod miliardou má minimum rostoucí trend, ale několikrát se sníží.** Ve 24 z 28 srovnání dvou různých dekád má větší dekáda vyšší minimum. Při srovnání jen sousedních dekád vidíme pět růstů a dva poklesy. Větší čísla zatím poskytují jen horní meze.

![Minima ve všech délkách, přesné hodnoty a horní meze](rank-minima.svg)

## Co měříme

Pro každou orientaci různých prvočísel $p,q=R_b(p)$ položíme $n=P_b(p)$, $m=R_b(n)$ a vyžadujeme čtyři různé kladné hodnoty $p,q,n,m$. Pro $X=\max(p,q)$ měříme

$$
E=\max\{|\pi(p)-n|,\ |\pi(q)-m|\}.
$$

V každém intervalu $10^j\le X<10^{j+1}$ vybíráme nejmenší $E$ přes všechny délky a základy. Z výběru vynecháváme pouze $(b,p,q)=(10,73,37)$, které má $E=0$. Kumulativní minimum do rostoucího limitu by z definice nemohlo růst. Chyby připouštíme v obou znaménkách. [Minimum vynechání](dmin.md) klade na znaménka i vzájemnou velikost chyb další podmínky.

## Výsledky pod miliardou

Poslední dva sloupce ukazují, kolik orientovaných kandidátů dosáhlo dané přesnosti včetně hranic, bez kontroly 73. Chyby mají znaménka skutečné pořadí minus cíl.

| $j$ | Minimum $E$ | Jen dvě číslice | Základ vítěze | $p\to q$ | Chyby | $E\le100$ | $E\le600$ |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 7 | 9 | 5 | 47 → 71 | +7, +4 | 31 | 33 |
| 2 | 8 | 8 | 16 | 179 → 59 | +8, −1 | 220 | 856 |
| 3 | 2 | 2 | 215 | 3 041 → 6 679 | +2, −1 | 149 | 2 961 |
| 4 | 26 | 30 | 7 | 11 927 → 15 383 | −11, −26 | 27 | 1 244 |
| 5 | 31 | 74 | 22 | 15 959 → 106 217 | −31, +22 | 5 | 226 |
| 6 | 24 | 24 | 1 831 | 2 070 997 → 250 147 | +24, +2 | 4 | 49 |
| 7 | 53 | 53 | 16 198 | 179 659 → 23 989 249 | +18, +53 | 2 | 14 |
| 8 | 492 | 492 | 31 097 | 115 371 647 → 55 263 079 | −3, +492 | 0 | 2 |

Nejbližší další dvojice má v základu 215 číslice $(14,31)$. Jejich součin je $434=2\cdot215+4$, obrat $862=4\cdot215+2$. Skutečná pořadí jsou 436 a 861. Vynucení stejného směru $p<q\iff n<m$ nezměnilo žádné minimum.

Spearmanova pořadová korelace mezi $j$ a osmi minimy je **0,857**. Po vynechání poslední dekády je 0,786, při omezení na dvě číslice také 0,786. Jde o popis konečné řady. Dekády mají různé počty kandidátů a netvoří náhodný výběr. Z těchto hodnot neodvozujeme zákon růstu ani pravděpodobnost dalšího řešení.

**Zkouška jiných hranic.** Pro 24 celých intervalů $[2^i,2^{i+1})$, $i=5,\ldots,28$, jsou minima

~~~
9, 7, 8, 13, 21, 4, 21, 2, 14, 47, 53, 31,
74, 84, 101, 24, 65, 185, 197, 53, 311, 492, >600, >600.
~~~

Z 276 porovnání dvojic je 240 růstů, 33 poklesů, dvě shody a jedno nerozhodnuté srovnání. I vysoko se může objevit bližší dvojice. V celém intervalu $[2^{27},2^{29})$ je minimum nad 600, ale při $X=790\,222\,021$ dosahuje kandidát v základu 89 381 chyby 579.

## Co víme od miliardy

[Snímek z 1. ledna 2027 ve 13:25 SEČ](../data/rank-minima-snapshot.csv) obsahuje 159 záznamů s oběma pořadími z tabulky hits v místní databázi služby a devět průběžných vítězů hledání minima vynechání. Shodné záznamy se slučují. Všechny vyšší dekády v přehledu vynechání byly rozpracované. [Přehled vítězů](../data/rank-minima-decades.csv) odlišuje přesné výsledky od horních mezí.

| $j$ | 9 | 10 | 11 | 12 | 13 | 14 | 15 | 16 | 17 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Horní mez | 1 520 | 933 | 1 578 | 4 011 | 19 269 | 24 477 | 254 183 | 404 822 | 2 714 848 |

Z poklesu horní meze z 1 520 na 933 nelze vyvodit pokles skutečného minima. V první z těchto dekád může být dosud nenalezený kandidát s chybou menší než 933. Výběr ze služby je ovlivněn pořadím zpracování úloh i použitými filtry. Tyto hodnoty proto do korelace nevstupují.

## Jak jsme ověřili minima

[Průchod v C#](../experiments/RankMinima.cs) vychází z [výpočtu minima vynechání](../src/SheldonMirror/MinimumSkips.cs). Pro $N=999\,999\,999$ vypíše všechny kandidáty s $E\le K=600$. V každé dekádě je aspoň jeden, takže žádný bod mimo limit chyby nemůže minimum zlepšit.

* Pořadí i prvočíselnost poskytuje celočíselné Eratosthenovo síto. Jednociferný zápis má $p=q$, nulová číslice dává $n=0$ a při $n<b$ platí $m=n$. Proto stačí kladné číslice a $n\ge b$. Krajní číslice jsou nesoudělné se základem, protože obě prvočísla jsou větší než základ.
* Pro délku $k$ a $B=b^{k-1}$ jsou krajní číslice nejvýše $h=\min(b-1,\lfloor N/B\rfloor)$. Je-li $a$ první číslice, musí $n\ge\max(b,\pi(aB)-K)$. Při známém součinu prefixu $F$ a $s$ zbývajících vnitřních pozicích platí $n\le F b^s h$. Tato podmínka omezuje další číslici zdola.
* Pro poslední číslici $c$ a pevný prefix píšeme $p=P+c$, $n=Fc$. Z $\pi(P)\le\pi(p)\le\pi(P)+c$ plyne $\max(b,\pi(P)-K)\le Fc$ a $(F-1)c\le\pi(P)+K$. Pro $F=1$ nelze splnit $n\ge b$. V pásu dopočteme $m$ přímo obrácením $n$ a testujeme přesně obě absolutní chyby. Zkrácené obraty jsou povolené.
* Pro dvě číslice musí $a,c\ge2$. Síto určí horní mez $J$ poměru $t/\pi(t)$ z pravého konce každého bloku a počtu prvočísel před blokem. První blok se kontroluje jednotlivě. Z $ab\le J\pi(p)\le J(ah+K)$ lze pro $b>Jh$ omezit $a$ shora. Nad $\sqrt N$ zbývají jen dvě číslice. Jakmile $\pi(2b)-K>\lfloor N/b\rfloor^2$, nevyhoví ani větší základy.

[Výpis](../data/rank-minima-points.csv) má 5 386 řádků včetně známého řešení. Do 5 000 se shodla všechna 2 918 pozorování s přímým průchodem prvočísel a základů se zkušebním dělením. Samostatný běh do 9 999 999 se shodl na všech 5 370 řádcích společného rozsahu. Po omezení na přesnou první shodu se shodlo všech 19 řádků s [archivem přesných součinů](../data/exact-product.csv) pro stejný rozpočet. Podmínkám vynechávání vyhovělo stejných 885 řádků jako v místním dokončeném reportu pro $D\le600$. U vítězů všech délek i zvlášť dvou číslic jsme nezávisle ověřili $\pi(t)$ metodou Deleglise–Rivat a $\pi(t-1)=\pi(t)-1$ Gourdonovou metodou.

### Reprodukce

[Vyhodnocení](../experiments/RankTrend.cs) pracuje přímo s uloženými CSV a přegeneruje graf a přehled dekád. Volitelná kontrola pořadí vyžaduje místní primecount 9.1 v build/pc.

~~~powershell
dotnet run -c Release --file experiments/RankTrend.cs -- --verify
~~~

Pro nový průchod spusťte následující příkaz z kořene projektu. Při hlášení Pending ho zopakujte. Po zhruba 75 sekundách program uloží další základ a přeruší se. Průběžná data má v build/rank-minima. Po dokončení lze porovnat výstup points-999999999.csv s uloženým výpisem. Výpočet nijak nemění stav služby ani certifikaci jejího pokrytí.

~~~powershell
dotnet run -c Release --file experiments/RankMinima.cs
~~~
