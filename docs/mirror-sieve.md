# Od definice zrcadla k úplnému sítu v jedné mřížce

## Součin a pořadí

Hledáme netriviální dvojciferné zrcadlo v libovolném celočíselném základu. Pro číslice $1\le a,c<b$ požadujeme

$$
p=ab+c,\qquad q=cb+a,\qquad n=ac,\qquad m=R_b(n),
\qquad p=P_n,\qquad q=P_m,
$$

kde $P_j$ je $j$-té prvočíslo. Čtyři hodnoty $p,q,n,m$ musí být různé. Orientaci určuje součin. Vždy $a\ne c$ a $b\le ac$, jinak $p=q$ nebo $m=n$. Proto $n=db+e$ má dvě číslice. Jsou-li oba konce prvočísla, pak $\gcd(b,ac)=1$ a $e>0$, takže $m=eb+d$.

Tento [referenční experiment](../experiments/MirrorSieve.cs) určuje pořadí prvočísel počítáním mřížových bodů pod dvěma hyperbolami. Ukazuje také, proč se při závěrečné kontrole musí ověřit obě pořadí.

## Proč stačí činitelé menší než základ

Položme

$$
A=\min(a,c),\quad C=\max(a,c),\quad
Y=Ab+C,\quad X=Cb+A.
$$

Z pouhého $b\le AC$ a $A\le C-1$ dostaneme

$$
b<C^2,\qquad X\le A(C^2+1)\le(C-1)(C^2+1)<C^3,
\qquad X<(C+1)b.
$$

To jsou společné meze pro oba konce. Nevyžadují znalost pořadí ani prvočíselnost konců.

Pro $C<t\le X$ ponechme $t$, pokud je nedělí žádné prvočíslo do $C$ včetně. Označme množinu ponechaných hodnot $V$ a vezměme z ní pouze část $U=\{t\in V:t<b\}$. Pro $C\le x\le X$ definujme

$$
S(x)=\#\{t\in V:t\le x\},\qquad
T(x)=\#\{(r,s)\in U^2:r\le s,\ rs\le x\}.
$$

**Věta.** Mezi složenými čísly ve $V$ a body $r\le s$, $rs\le X$ v této mřížce je vzájemně jednoznačné přiřazení přes součin. Pro celý úsek současně platí

$$
\boxed{\pi(x)=\pi(C)+S(x)-T(x).}
$$

**Důkaz.** Každé číslo z $U$ je prvočíslo, protože má všechny prvočinitele větší než $C$ a je menší než $C^2$. Složené číslo ve $V$ má přesně dva prvočinitele s násobností. Tři by daly součin větší než $C^3$. Označme je $r\le s$. Potom $r\ge C+1$ a $s\le X/(C+1)<b$, takže oba leží v $U$. Obráceně každý takový součin zůstane po sítu a je složený. Jednoznačnost rozkladu a podmínka $r\le s$ vylučují duplicity, čtverce počítáme jednou. Všechny prvočíselné hodnoty nad $C$ zůstaly ve $V$ a žádná neleží mezi součiny. Tím je dokázán vzorec i test prvočíselnosti jednotlivé hodnoty.

## Oba testy v jedné mřížce

Označme $I(p)=n,\ I(q)=m$. Po kontrole různosti a prvočíselnosti je původní úloha přesně soustavou

$$
\begin{aligned}
T(Y)&=\pi(C)+S(Y)-I(Y),\\
T(X)-T(Y)&= S(X)-S(Y)-\big(I(X)-I(Y)\big).
\end{aligned}
$$

První řádek předepisuje počet bodů pod první hyperbolou, druhý počet bodů mezi oběma hyperbolami. Důkaz obou směrů plyne dosazením vzorce pro $\pi$ a sečtením řádků. Na pravé straně druhého řádku je $I(X)-I(Y)=|d-e|(b-1)$ při správné orientaci.

## Může vyjít samotný počet mezi hyperbolami?

U každé dvojice prvočísel s uvedenými číslicemi a správnou orientací je druhý řádek soustavy ekvivalentní rovnosti

$$
\pi(p)-n=\pi(q)-m=k
$$

pro nějaké celé $k$. Skutečně, odečtením vzorců pro $\pi(X)$ a $\pi(Y)$ dostaneme přesně $\pi(X)-\pi(Y)=I(X)-I(Y)$. Tento krok lze obrátit. První řádek navíc požaduje $k=0$.

### Dva body v základu 30

Zvolme $a=11$, $c=17$, $b=30$. Obě čísla $p=347$ a $q=521$ jsou prvočísla. Cíle jsou

$$
n=187=6\cdot30+7,\qquad m=216=7\cdot30+6.
$$

Po vyškrtnutí násobků $2,3,5,7,11,13,17$ zbude v $(347,521]$ celkem 31 čísel. Množina $U$ je $\{19,23,29\}$. Pod první hyperbolou neleží žádný bod. Mezi hyperbolami leží právě $(19,19)$ a $(19,23)$ se součiny 361 a 437, protože už $23^2=529$ a $19\cdot29=551$. Požadavek je $31-(216-187)=2$, tedy přesná shoda. Přesto $\pi(347)=69$ a $\pi(521)=98$, takže $k=-118$.

## Kontrola

| Základ | $(Y,X)$ | $\pi(C)$ | $S(Y),S(X)$ | $T(Y),T(X)$ | Skutečná pořadí | Cílová pořadí |
|---:|---|---:|---|---|---|---|
| 10 | 37, 73 | 4 | 8, 17 | 0, 0 | 12, 21 | 12, 21 |
| 25 | 107, 179 | 4 | 24, 40 | 0, 3 | 28, 41 | 28, 76 |
| 32 | 173, 421 | 6 | 34, 80 | 0, 4 | 40, 82 | 34, 65 |

Pro $b=32$ je $U=\{17,19,23,29,31\}$. Mezi konci jsou součiny $289,323,361,391$. První řádek by vyžadoval 6 bodů místo 0 a druhý 15 místo 4. Rozdíly jsou právě 6 vynechávek před menším koncem a 11 mezi konci.

[Kontrolní program](../experiments/MirrorSieve.cs) prochází všechny základy do 100, dvojice $2\le A<C<b$ s $AC\ge b$ a obě orientace. Na 151 347 dvojicích číslic souhlasilo všech 302 694 kontrol pořadí i prvočíselnosti s přímým zkoušením dělitelů. V 6 327 případech byly oba konce prvočísly. Vyšla jen orientace $73\to37$ v základu 10. Samostatná část programu kontroluje pět shod v pásu. Každý mřížkový součin započte jednou, pak ověří každý příznak složenosti do $X$ nezávislým Eratosthenovým sítem.

~~~powershell
dotnet run --file experiments/MirrorSieve.cs
~~~

**Rozsah závěru.** Vzorec je přesný pro každý základ. Výpočet do 100 slouží ke kontrole vzorce. Důkaz jedinečnosti by vyžadoval vyloučit současnou shodu obou počtů mimo známou pětici. Samotné převedení na počty bodů tuto nerovnost nedokazuje.
