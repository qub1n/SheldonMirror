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

## Kolik dvojic pořadí lze vyzkoušet

Pro b a limit N vezměme $R=\pi(\min(N,b^2-1))$, $s=\lfloor R/b\rfloor$, $t=R\bmod b$. Pro pořadí $n=db+e$, $m=eb+d$ potřebujeme $1\le d<e<b$ a $m\le R$. Každé e menší než s dává e−1 možností a e = s nejvýše min(t,s−1). Pro s ≥ 1 tedy přesný počet příležitostí je

$$T_b=(s-1)(s-2)/2+\min(t,s-1).$$

Pro s = 0 je počet nulový. Všechny tyto ranky ukazují na dvojciferná prvočísla, protože i menší pořadí je větší než b. Celkem bylo vyzkoušeno 9 762 340 516 dvojic. Pro další pásmo se odečtou příležitosti pro původní menší limit.

## Skóre základu v programu

[BasePriority](../src/SheldonMirror/BasePriority.cs) přiřazuje každému základu součin přes různé prvočíselné dělitele $b^2-1$,

$$
S(b)=\prod_{\substack{r\mid b^2-1\\r\ \text{prvočíslo}}}\frac{r}{r-1}.
$$

Například pro $b=10$ je $b^2-1=3^2\cdot11$, takže $S(10)=(3/2)(11/10)=1{,}65$. Trojka přispívá jen jednou. [Plánovač](windows.md#přednost-základů-s-vysokým-skóre) používá skóre pro pořadí úloh. Každý základ zůstává v plánu.

[Experiment s četnostmi](mirror-frequency-100b.md) používá pro srovnání různě širokých intervalů váhu $(T_b/b^2)\prod_{r\mid b^2-1,\ r\le31}r/(r-1)$, kde $r$ probíhá pouze prvočísla. Omezení $r\le31$ patří jen k tomuto experimentu.

## Reprodukce

[Program](../experiments/RankPrediction/Program.cs) prochází přesně všechny přípustné dvojice pořadí. Test dělitelnosti p+q číslem b+1 je nutný, protože p+q = (a+c)(b+1). Po něm se kontrolují přesné číslice. [Druhý skript](../experiments/RankPrediction/bases.py) ověřuje každé prvočíslo a jeho pořadí nezávislým sítem, shodu všech 67 předchozích dvojciferných případů i počty příležitostí.

```powershell
dotnet build experiments/RankPrediction -c Release
experiments/RankPrediction/bin/Release/net10.0/RankPrediction.exe --bases | Set-Content -Encoding ascii data/mirror-k2-400m.csv
python experiments/RankPrediction/bases.py
```
