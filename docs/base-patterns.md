# V jakých základech se objevuje více zrcadel?

V [nezávislém výpočtu](../data/mirror-k2-400m.csv) bylo **76 lichých a 35 sudých základů**. Každý obsahoval po jedné dvojici. V obou skupinách bylo skoro přesně stejně možných dvojic pořadí. Po přepočtu na jednu možnost připadá na liché základy 2,17krát více nálezů.

Jde o dvojciferné zápisy obou prvočísel i obou pořadí, p < q ≤ 400 000 000, základy 2 až 40 000. Požadujeme zrcadlení prvočísel i pořadí. **Navíc součin splnilo pouze 37/73 v sudé soustavě 10.** Nelze tvrdit, že pro plné řešení platí stejný poměr. Služba nadále zkoumá všechny základy.

## Počty a kontrola na větších číslech

| Skupina základů | q do 100 mil. | q nad 100 až 400 mil. | Celkem | Dvojic pořadí | Nálezů na miliardu dvojic |
|---|---:|---:|---:|---:|---:|
| Liché | 49 | 27 | 76 | 4 881 137 702 | 15,57 |
| Sudé | 18 | 17 | 35 | 4 881 202 814 | 7,17 |
| Nedělitelné třemi | 51 | 31 | 82 | 6 508 238 355 | 12,60 |
| Dělitelné třemi | 16 | 13 | 29 | 3 254 102 161 | 8,91 |
| Prvočíselné | 25 | 6 | 31 | 981 148 831 | 31,60 |
| Liché složené | 24 | 21 | 45 | 3 899 988 871 | 11,54 |

Skupiny se překrývají. Převaha lichých základů přetrvala ve druhé části s menším poměrem 1,59 oproti původním 2,72. Efekt prvočíselného základu výrazně zeslábl. Ve druhém pásmu mají prvočíselné základy 7,62 zásahu na miliardu pokusů oproti 6,61 u lichých složených. Velikost základu výrazně ovlivňuje šanci na zásah, takže samotná agregovaná čísla nevypovídají o příčinnosti.

### Proč přibližně dvojnásobek?

Pro $p=ab+c$ a $q=cb+a$ a sudý základ musí být a i c liché. Ze čtyř kombinací parit projde jedna. Pro lichý základ mají obě prvočísla paritu a+c, takže vyhoví dvě kombinace. To je přesný výrok o zbytcích. Předpoklad rovnoměrného rozdělení zbytků v prohledávaném vzorku je heuristika.

Obecně má převod $(a,c)\mapsto(p,q)$ determinant $b^2-1$. Pro malé prvočíslo r, které nedělí determinant, je převod modulo r bijekce. Z $r^2$ dvojic zbytků je v obou souřadnicích nenulových $(r-1)^2$. Jestliže $r\mid b^2-1$, pak $b\equiv\pm1\pmod r$ a $q\equiv\pm p\pmod r$. Stačí jedna podmínka nenulovosti a vyhoví $r(r-1)$ možností. Lokální zvýhodnění má tedy faktor $r/(r-1)$. Výjimkou při posuzování prvočíselnosti je samotné p nebo q rovné r.

To dává přednost například základům $b\equiv\pm1\pmod 6$. Při téměř stejném počtu možných dvojic pořadí v každé třídě modulo 6 se naměřilo

| Zbytek b po dělení 6 | 0 | 1 | 2 | 3 | 4 | 5 |
|---|---:|---:|---:|---:|---:|---:|
| Nálezy | 9 | 26 | 11 | 20 | 15 | 30 |
| Lokální váha pro 2 a 3 | 1 | 3 | 1,5 | 2 | 1,5 | 3 |

U plné součinové podmínky musí být pro sudé b pořadí součinového prvočísla liché, takže jeho poslední číslice e je lichá. Pro liché b je součin dvou číslic různé parity sudý, d a e mají stejnou paritu a oba ranky jsou sudé. Platí pro dvojciferná netriviální řešení. Žádné tvrzení nevylučuje celý lichý či sudý základ.

## Malé a velké základy

| b | Nálezy | Nálezy na 1 000 základů | Model po normalizaci na 111 |
|---|---:|---:|---:|
| 2–999 | 11 | 11,02 | 10,24 |
| 1 000–4 999 | 22 | 5,50 | 22,17 |
| 5 000–9 999 | 23 | 4,60 | 21,51 |
| 10 000–14 999 | 14 | 2,80 | 19,12 |
| 15 000–19 999 | 17 | 3,40 | 17,74 |
| 20 000–29 999 | 19 | 1,90 | 16,16 |
| 30 000–40 000 | 5 | 0,50 | 3,93 |

Výrazný pokles za 20 000 souvisí s limitem 400 milionů, jehož odmocnina je právě 20 000. Vyšší základ už nezvětšuje horní mez prvočísel v průzkumu. Tyto intervaly proto nejsou univerzálním pořadím vhodnosti pro hledání do 10¹⁸.

Pro b a limit N vezměme $R=\pi(\min(N,b^2-1))$, $s=\lfloor R/b\rfloor$, $t=R\bmod b$. Pro pořadí $n=db+e$, $m=eb+d$ potřebujeme $1\le d<e<b$ a $m\le R$. Každé e menší než s dává e−1 možností a e = s nejvýše min(t,s−1). Pro s ≥ 1 tedy přesný počet příležitostí je

$$T_b=(s-1)(s-2)/2+\min(t,s-1).$$

Pro s = 0 je počet nulový. Všechny tyto ranky ukazují na dvojciferná prvočísla, protože i menší pořadí je větší než b. Celkem bylo vyzkoušeno 9 762 340 516 dvojic. Pro další pásmo se odečtou příležitosti pro původní menší limit.

Hrubý model předpokládá, že dvě zbývající podmínky na číslice stojí přibližně faktor $1/b^2$. Násobíme jej výše odvozenými lokálními vahami pro prvočísla do 31,

$$W_b=\frac{T_b}{b^2}\prod_{\substack{r\le31,\ r\ \mathrm{prvočíslo}\\r\mid b^2-1}}\frac r{r-1}.$$

Po normalizaci na pozorovaných 111 případů model rozděluje 74 na liché a 37 na sudé základy. Odhaduje relativní rozdělení, nikoli absolutní počet řešení. Příklad slabiny modelu je 19,86 očekávaných prvočíselných základů oproti 31 skutečným. Větší vzorek je potřeba i kvůli současnému zkoumání více vzorů. Žádná z těchto vah neslouží k uzavírání oblastí.

## Reprodukce

[Program](../experiments/RankPrediction/Program.cs) prochází přesně všechny přípustné dvojice pořadí. Test dělitelnosti p+q číslem b+1 je nutný, protože p+q = (a+c)(b+1). Po něm se kontrolují přesné číslice. [Druhý skript](../experiments/RankPrediction/bases.py) ověřuje každé prvočíslo a jeho pořadí nezávislým sítem, shodu všech 67 předchozích dvojciferných případů i počty příležitostí.

```powershell
dotnet build experiments/RankPrediction -c Release
experiments/RankPrediction/bin/Release/net10.0/RankPrediction.exe --bases | Set-Content -Encoding ascii data/mirror-k2-400m.csv
python experiments/RankPrediction/bases.py
python experiments/RankPrediction/inverse.py
```
