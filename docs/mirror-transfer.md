# Přenos po hyperbole a řez podle pořadí

Navazuje [přenos matice číslic a omezení determinantu](mirror-area.md).

**Co lze přenést.** Součin určuje hyperbolu. Zrcadlení ji zachová, ale vymění role obou prvočísel. Přesná pořadí naopak určí jediný bod, který na hyperbole buď leží, nebo ji mine. Obě konstrukce lze využít i tehdy, když známe jen část pořadí.

**Věta o jednoznačnosti.** Pro daný základ $b$, délku prvočísel $k$, součin vnitřních číslic $T$ a prefix $D=\lfloor n/b\rfloor$ existuje **nejvýše jedno orientované řešení**. Ani pořadí vnitřních číslic nemusíme předem znát. Pro dvě číslice je $T=1$, takže stačí zadat základ a první číslici pořadí. Při přístupu k přesné $\pi$ lze obě krajní číslice určit nebo vyloučit v $O(\log b)$ dotazech. Tvrzení se týká jednoho řezu prostoru, nikoli ceny nalezení všech vhodných $b,k,T,D$.

Značení se řídí [definicí cíle](../README.md). Vždy je $p$ prvočíslo se součinem $n$, bez třídění podle velikosti. $P_j$ značí $j$-té prvočíslo. Vyžadujeme čtyři různé hodnoty.

## 1. Dvě cesty do téhož bodu

Pro dvě číslice platí $p=ab+c$, $q=cb+a$. Číslice $a,c$ leží mezi 1 a $b-1$. Pro známé $b,n$ položme $m=R_b(n)$ a přenesme prvočísla zpět do roviny číslic pomocí [inverzní matice zrcadlení](mirror-geometry.md).

$$
Z_b(n)=\frac{1}{b^2-1}
\binom{bP_n-P_m}{bP_m-P_n}.
$$

**Přesné kritérium.** Při různosti $P_n,P_m,n,m$ je řešení právě tehdy, když $Z_b(n)$ je celočíselný bod povoleného čtverce na $H_n=\{(a,c): ac=n\}$. Násobení maticí s řádky $(b,1),(1,b)$ vrátí obě prvočísla. Tím je dokázána i postačitelnost. Bez podmínky $ac=n$ dostáváme test samotného zrcadla v orientaci $n\to m$. V celých číslech má součin tvar

$$
(bP_n-P_m)(bP_m-P_n)=n(b^2-1)^2.
$$

Ještě před výpočtem $P_m$ lze protnout přímku $ba+c=P_n$ s hyperbolou. Rovnice $ba^2-P_n a+n=0$ má v řešení diskriminant $(ab-c)^2$. Menší kořen je $c/b<1$. Větší musí být povolené celé $a$ a $c=P_n-ba$ platná číslice. Teprve pak ověřujeme $cb+a=P_m$. Obráceně lze zvolit dělitele $a\mid n$ a dopočítat $b=(P_n-n/a)/a$.

| $b$ | $n$ | $m$ | $(P_n,P_m)$ | $Z_b(n)$ | Výsledek |
|---:|---:|---:|---|---|---|
| 10 | 21 | 12 | $(73,37)$ | $(7,3)$ | $7\cdot3=21$ |
| 10 | 12 | 21 | $(37,73)$ | $(3,7)$ | Zrcadlo, součin 21 místo 12 |
| 10 | 22 | 22 | $(79,79)$ | $(79/11,79/11)$ | Mimo mřížku, navíc shodná pořadí |

### Přenos zachovávající součin

V kladném kvadrantu mají všechny body téže hyperboly tvar

$$
L_t(a,c)=(ta,c/t),\qquad t>0,\qquad L_s L_t=L_{st}.
$$

Pro celé $a,c$ a zlomek $t=u/v$ v základním tvaru je obraz celočíselný právě pro $v\mid a$ a $u\mid c$. Podmínka je nutná i postačující díky nesoudělnosti. Stačí doplnit hranice číslic. Zrcadlení $J(a,c)=(c,a)$ splňuje $JL_tJ=L_{1/t}$. Na konkrétním bodě ho dosáhneme volbou $t=c/a$. V logaritmických souřadnicích

$$
r=\tfrac12\log(ac),\qquad z=\tfrac12\log(a/c)
$$

je $H_n$ přímka $r=\tfrac12\log n$, přenos je posun $z\mapsto z+\log t$ a zrcadlení je $z\mapsto-z$. Mřížka se v těchto souřadnicích rozestoupí nerovnoměrně. K přechodu na jiné pořadí $n'$ přidejme stejnolehlost $\sqrt{n'/n}\,L_t$. Ta přenese $H_n$ přesně na $H_{n'}$, ale celočíselnost a obě prvočíselné podmínky se musí ověřit znovu.

Dokonce pro pevnou orientovanou dvojici $p,q$ a součin $n$ nemohou fungovat dva různé dvojciferné základy. Kdyby $b'>b$ a $a'\ge a$, pak

$$
p'-p=(b'-b)a'+(a'-a)\left(b-\frac{n}{aa'}\right)>0,
$$

protože $n/(aa')=c/a'<b$. Muselo by tedy platit $a'<a$ a stejným argumentem z $q'=q$ také $c'<c$, což odporuje $a'c'=ac$.

## 2. Když poslední číslici pořadí neznáme

Nechť $B=b^{k-1}$. Označme $U,V$ příspěvky vnitřních číslic k hodnotě $p,q$ včetně pozičních vah. Při $k=2$ jsou nulové. Pak

$$
p=aB+U+c,\quad q=cB+V+a,\qquad n=Tac=Db+e.
$$

Pro netriviální řešení je $D\ge1$. Je-li $D$ dlouhé $\ell$ číslic, položme $W=b^\ell$, $v=R_b(D)$. Přesně platí

$$
m=We+v,\quad W\pi(p)-\pi(q)=K,\qquad K=WDb-v.
$$

Toto je **přímka v rovině pořadí**. I při $e=0$ je výpočet správný. Pro samotná zrcadla lze její celočíselné body přenést na dvojice $(P_n,P_m)$. Obě souřadnice rostou s $e$, takže i obě vedoucí číslice $a=\lfloor P_n/B\rfloor,c=\lfloor P_m/B\rfloor$ neklesají. Zbývá ověřit obrácení celých zápisů. Pro součin lze proti této rostoucí posloupnosti postavit klesající hranici.

**Lemma.** V řešení vždy platí $0\le e<Tc$.

- Pro $k=2$ platí $m=\pi(q)\le(q+1)/2\le(c+1)b/2\le cb$. Protože $m=eb+D$ a $D>0$, máme $e<c$.
- Pro $k\ge3$ při $a=1$ máme $Tc=n\ge b$. Při $a>1$ je $b\ge3$ a $ab^2\ge18$. Podle [Rosserovy a Schoenfeldovy meze (3.5)](https://denisevellachemla.eu/Rosser-Schoenfeld-1962.pdf#page=6) platí

$$
Tc=\frac{\pi(p)}a\ge\frac{\pi(ab^2)}a>
\frac{b^2}{\log(ab^2)}>\frac{b^2}{b+1}>b-1.
$$

Zde $\log(ab^2)<3\log b<b+1$, protože $x+1-3\log x$ má kladné minimum v $x=3$.

Z lemmatu dostaneme přesně ohraničený pás

$$
(a-1)Tc<Db\le aTc,\qquad aTc\le Db+b-1.
$$

Pro každé $c$ leží v prvních dvou nerovnostech jediná možná hodnota $a=\lceil Db/(Tc)\rceil$. Tato schodovitá hranice s rostoucím $c$ neroste. Rovnost na pravé straně první dvojice musí zůstat povolena kvůli $e=0$.

## 3. Jeden řez vyloučí nejméně jednu stranu

Pro $1\le h<b-1$ položme

$$
j=\left\lceil\frac{Db}{hT}\right\rceil,\quad
P=(h+1)B,\quad Q=jB,\quad F(h)=W\pi(P)-\pi(Q)-K.
$$

Z pásu plyne, že $a\le h$ vyžaduje $c\ge j$, zatímco $a>h$ vyžaduje $c<j$. Je-li $j\ge b$, první strana odpadá ihned, při $j\le1$ odpadá druhá. Jinak platí

| Kde leží řešení | Poloha prvočísel | Nutná hodnota |
|---|---|---|
| $a\le h$ | $p<P,\ q>Q$ | $F(h)\ge1$ |
| $a>h$ | $p>P,\ q<Q$ | $F(h)\le-W$ |

Důkaz vychází z $F(h)=W(\pi(P)-\pi(p))+\pi(q)-\pi(Q)$. V prvním řádku je poslední rozdíl alespoň jedna díky prvočíslu $q$. Ve druhém je první rozdíl nejvýše $-1$ díky prvočíslu $p$. Při známém vnitřku lze použít i $P=(h+1)B+U$, $Q=jB+V$.

**Mezera $-W<F(h)<1$ vylučuje celý řez $(b,k,T,D)$.** Jinak hledání půlíme. $F(h)$ neklesá, protože $P$ roste a $Q$ neroste. Dvě různá $a$ by oddělil řez s neslučitelnými znaménky. Tím je dokázána jednoznačnost $a$.

## 4. Určení druhého konce bez permutací

Při $k=2,3$ určuje $T$ všechny vnitřní číslice. Funkce $aTc-\pi(aB+U+c)$ při zvýšení $c$ o 1 vzroste nejméně o $aT-1\ge1$, neboť při $aT=1$ by $n=c<b$. Nanejvýš jeden kořen získáme bisekcí jako v [inverzi poslední číslice](exhaustive-search-theory.md).

Pro $k\ge4$ není třeba rozlišovat vnitřní zápisy se stejným součinem. Základ $b=2$ dává při nenulových číslicích $p=q$. Pro $b\ge3$ je $p\ge b^3$ a stejná dolní mez pro $\pi$ dává

$$
n\ge\pi(b^3)>\frac{b^3}{3\log b}>(b-1)^2 .
$$

Poslední krok plyne z $3\log b<b+1$ a $(b+1)(b-1)^2<b^3$. Proto $aT=n/c>b-1$, tedy $aT\ge b$. Po určení $a$ už je $c$ jediný možný násobitel v intervalu

$$
Db\le (aT)c<Db+b,\qquad c=\left\lceil\frac{Db}{aT}\right\rceil .
$$

Dva různé násobky $aT$ by od sebe byly vzdálené alespoň o šířku tohoto polootevřeného intervalu. Pokud navržené $c$ nevyhoví, řez je prázdný. Jinak $n=aTc$ určuje $p=P_n$ včetně všech vnitřních číslic. To dokazuje jednoznačnost pro každou délku. Existence v daném řezu ani počet neprázdných řezů z toho neplyne.

### Co když známe jen interval součinů

Při pevném $b,k,D$ se s rostoucím $T$ nemůže první číslice řešení zvětšit. V opačném případě by vzrostlo $p$, tudíž i $n,e,m,q$ a platilo by $c_2\ge c_1$. Pak $(a_2-1)T_2c_2\ge a_1T_1c_1\ge Db$ poruší pás. To dává řazení i mezi různými rozklady.

Přímo pro $T\in[T_0,T_1]$ použijeme v levé větvi řezu $j=\lceil Db/(hT_1)\rceil$ a v pravé $j=\lceil Db/(hT_0)\rceil$. První je nejnižší možná hranice, druhá nejvyšší. Při intervalových mezích pořadí $[L,H]$ počítáme pro každou takto zvolenou hranici vlastní obal

$$
F_{\min}=WL(P)-H(Q)-K,\qquad F_{\max}=WH(P)-L(Q)-K.
$$

Levá strana odpadá pouze při $F_{\max}<1$, pravá při $F_{\min}>-W$, případně čistě z mezí číslic. Při nejistotě zachováme všechny nevyloučené možnosti. Pro přesné dotazy může být cena jediné $\pi$ značná. Samotné logaritmické množství dotazů nezaručuje zrychlení služby.
