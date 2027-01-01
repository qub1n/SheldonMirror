# Základní vztahy pro hledání zrcadel

Ve všech vzorcích na této stránce určuje $p$ stranu se součinem. V [katalogu](mirror-results.md) a v [geometrickém diagramu](mirror-geometry.md) se naopak prvočísla řadí vzestupně.

## 1. Přesná definice

Pro celočíselný základ $b\ge2$ značí $R_b(x)$ obrácení číslic, $P_b(x)$ jejich součin a $\pi(x)$ počet prvočísel nejvýše rovných $x$. Hledáme prvočísla $p,q$ a jejich pořadí $n,m$ tak, aby

$$
q=R_b(p),\qquad n=\pi(p)=P_b(p),\qquad m=\pi(q)=R_b(n).
$$

Všechny čtyři hodnoty jsou různé. Při obrácení se vzniklé úvodní nuly zahodí. Kontrolní řešení je $(b,p,q,n,m)=(10,73,37,21,12)$.

## 2. Prvočíselné odhady

Podle [Rossera a Schoenfelda (3.5)](https://denisevellachemla.eu/Rosser-Schoenfeld-1962.pdf#page=6) platí $\pi(x)>x/\ln x$ pro $x\ge17$. Pro $2\le x\le10^{19}$ dává [Bütheho věta 2](https://arxiv.org/pdf/1511.02032#page=2) jednostrannou mez

$$
0<\operatorname{li}(x)-\pi(x)\le E(x)=\frac{\sqrt{x}}{\ln x}
\left(1.95+\frac{3.9}{\ln x}+\frac{19.5}{\ln^2 x}\right).
$$

Skutečné pořadí tedy leží mezi $\operatorname{li}(x)-E(x)$ a $\operatorname{li}(x)$. Výpočet se zaokrouhlením směrem ven popisuje [teorie vyhledávače](exhaustive-search-theory.md). Další zdroje shrnuje [literatura](literature.md).

## 3. Věta A o velikosti číslic

Nechť $p\ge17$ má $k\ge2$ číslic. První je $a$, zbývající označíme $x_1,\ldots,x_{k-1}$. Protože $p\ge ab^{k-1}$ a $n=a\prod_i x_i=\pi(p)$, platí

$$
\prod_i x_i>\frac{b^{k-1}}{\ln p}>\frac{b^{k-1}}{k\ln b}.
$$

Každá z ostatních číslic je menší než $b$. Pro jednotlivé číslice a pro jejich společný součin tedy dostáváme

$$
x_i>\frac b{\ln p}>\frac b{k\ln b},\qquad
\sum_i\ln(b/x_i)<\ln\ln p.
$$

## 4. Věta B o délce pořadí

Označme poslední číslici $c$ a předpokládejme také $q\ge17$. Pak $q\ge cb^{k-1}$, takže

$$
m=\pi(q)>\frac{q}{\ln q}>\frac{b^k}{(k\ln b)^2}.
$$

Pokud $b>(k\ln b)^2$, má $m$ právě $k$ číslic. Obrácením se zápis nemůže prodloužit a $n<b^k$, takže i $n$ má právě $k$ číslic a nekončí nulou.

### Kdy obrácení zkrátí pořadí

Označme $T$ součin vnitřních číslic, pro dvě číslice $T=1$. Krajní číslice $a,c$ jsou nesoudělné se základem, protože každá je poslední číslicí jednoho z prvočísel větších než základ. Platí $n=aTc$.

Z $\gcd(ac,b)=1$ plyne pro každé celé $j\ge1$ ekvivalence $b^j\mid n\iff b^j\mid T$. Počet ztracených nul tedy určují pouze vnitřní číslice. Jedna vnitřní číslice je menší než $b$, prvočíselný základ nemůže dělit součin nenulových číslic. Při zkrácení je $m<n$, a protože $\pi$ je na prvočíslech přísně rostoucí, je $q<p$. Pro $k=2$ máme $b\le ac<b^2$ a $b\nmid ac$.

### Jak silně zkrácení omezuje základ

Při zkrácení pořadí nutně platí

$$
\frac b{\log p}<c<\log q,\qquad
b<\log p\log q<(k\log b)^2 .
$$

Skutečně $b\ge4$ a $k\ge4$, takže oba argumenty přesahují práh [Rosserovy a Schoenfeldovy nerovnosti](https://denisevellachemla.eu/Rosser-Schoenfeld-1962.pdf#page=6) $\pi(x)>x/\log x$ pro $x\ge17$. Proto

$$
a c b^{k-2}\ge n>\frac{a b^{k-1}}{\log p}.
$$

Přitom $n<b^k$ a ztráta alespoň jedné číslice znamená $m<b^{k-1}$. Odtud

$$
b^{k-1}>m=\pi(q)>\frac{c b^{k-1}}{\log q}.
$$

Pro každou pevnou délku tak zbývá jen konečně mnoho základů se zkrácením. Algoritmus připouští koncové nuly pořadí i ve složených základech.

## 5. Dvojciferný případ: přímé vztahy

p=ab+c, q=cb+a, n=ac=db+e, m=eb+d.
Nutně

  ap−π(p)=a²b,
  aq−π(q)=a²+d(b²−1).

Je-li n<b, pak R_b(n)=n a z monotonie pořadí prvočísel p=q. Netriviální dvojice vyžaduje n≥b. Pokud p,q<b², pak m≤π(b²−1), a tudíž e=floor(m/b)≤floor(π(b²−1)/b). Tím se n omezuje na úzký úsek d b ≤ n ≤ d b + floor(π(b²−1)/b) a lze invertovat li pro malé množství možných vedoucích číslic a.

Přesné vztahy umožňují [inverzi základu](base-inversion.md) a [řezy podle pořadí](rank-cuts.md).

## 6. Věta C: trojciferný případ, modulární inverze

Předpokládejme podmínky věty B. Zapišme:

  p = a b² + t b + c
  q = c b² + t b + a
  n = a c t = d b² + u b + f
  m = f b² + u b + d.

Z toho:

  p−q=(a−c)(b²−1),
  π(p)−π(q)=(d−f)(b²−1),
  a c t ≡ f (mod b).

V prvočíselném základu jsou všechny nenulové číslice invertibilní, takže pro zadané c,t,f získáme a jednoznačně:

  a ≡ f (c t)^(-1) (mod b).

Pro zadané a,c,f lze analogicky vypočítat t. Ve složeném základu řešíme lineární kongruenci: g=gcd(ac,b); nutně g | f, jinak řešení není. Pokud dělitelnost platí, kořeny leží v jedné třídě modulo b/g.

Pro každý c můžeme vést přesné intervaly pro f z li(q) a E(q), protože c b² ≤ q < (c+1)b². Šířka intervalu q je <b², takže skutečný prefix f=floor(π(q)/b²) může nabývat nejvýše dvou sousedních hodnot, pokud použijeme přesné π hranic. Numerické odhady s rezervou mohou ponechat více hodnot.

Dolní mez t > b²/(3 c ln b) plyne z věty A. Horní mez lze odvodit z n ≤ li(p) a a ≥ a_min, kde a_min plyne z n≥b². Funkce li((a+1)b²)/a je v této oblasti klesající: derivace má znaménko a b²/ln((a+1)b²) − li((a+1)b²) <0. Tím

  t ≤ li((a_min+1)b²)/(a_min c).

Při vyhodnocení horní a dolní meze používáme bezpečnou numerickou rezervu. Poté zbývá vyčíslit a z kongruence, vypočítat p,q,n,m a porovnat obě hodnoty n,m s intervaly π. Primalitu a přesná pořadí kontrolujeme až u posledních kandidátů.

## 7. Věta D: dopočtení celého bloku číslic

Obecné rozšíření pro k číslic a shodnou délku p,q,n,m:

Zvolíme s = floor((k−1)/2) neznámých číslic p bezprostředně pod první číslicí. První číslice a posledních $k-s-1$ číslic jsou pevné. Označme A jejich součin a U součin s neznámých číslic.

V q tvoří neznámé číslice blok na pozicích 1 až s od pravého okraje. Jejich vliv mění q o méně než b^(s+1). Nechť r=k−s−1. Prefix m délky r tak leží v oblasti od π(q_min) div b^(s+1) do π(q_max) div b^(s+1), která při přesných hodnotách π obsahuje nejvýše dvě sousední možnosti. Odhady mohou ponechat více.

Obrácením každého možného prefixu získáme konec n, tj. reziduum R modulo b^r. Pak:

  A U ≡ R (mod b^r).

Je-li gcd(A,b)=1, získáme U modulo b^r přímo. Protože U≤(b−1)^s<b^s≤b^r, máme nejvýše jednu celočíselnou hodnotu U pro každý prefix. Neznámé číslice získáme enumerací uspořádaných faktorizací této hodnoty U; použijeme dolní mez jednotlivých číslic a jejich součinový logaritmický rozpočet. Pro složené báze musíme řešit kongruenci s gcd(A,b^r), nikoli automaticky odmítat takovou bázi.

Pro $k=5$ je $s=r=2$. Při $\gcd(A,b)=1$ stačí pro každý prefix určit jediný možný součin menší než $b^2$ a projít jeho dělitele.

Pro různé délky pořadí doplníme $m$ zleva nulami na délku $n$. [Obecný algoritmus](exhaustive-search-theory.md) zkouší každou přípustnou délku zvlášť. [Tabulka součinů](rank-tables.md) sdílí rozklady mezi více prefixy.

## 8. Proč nestačí rozdíl pořadí

Obrácení zachovává zbytek modulo $b-1$, protože $b\equiv1\pmod{b-1}$. Nutně tedy $b-1$ dělí $p-q$ i $n-m$. Pokud jsou obě odhadnutá pořadí posunuta o stejné číslo, v rozdílu se chyba ztratí. Závěrečný test proto ověřuje obě absolutní pořadí.

Ponechme jen kandidáty s první přesnou shodou $\pi(p)=n$. Položme $s$ rovno počtu číslic $m=R_b(n)$, $B=b^{s-1}$ a $v=\pi(q)$. Pak pro všechny délky a obě orientace platí

$$
v=m\quad\Longleftrightarrow\quad
\begin{cases}
B\le v<bB,\\
v\equiv m\pmod B,\\
v\equiv n\pmod{b-1}.
\end{cases}
$$

První test určuje délku, druhý všechny číslice kromě první. Třetí říká, že počet prvočísel mezi konci, včetně většího a bez menšího, je násobek $b-1$. Obrácení zachovává zbytek modulo $b-1$, takže $v-m$ je dělitelné oběma nesoudělnými moduly. Obě čísla leží v témže polootevřeném intervalu délky $B(b-1)$. Rozdíl tedy musí být nula. Platí to i pro $s=1$, kdy druhý test nic neomezuje.
