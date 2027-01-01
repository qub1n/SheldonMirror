# Horní mez a znaménko determinantu se součinem

Píšeme $p=ab+c,\ q=cb+a,\ n=ac=\pi(p)=db+e,\ m=\pi(q)=eb+d$, $K=ae-cd$. Oddíl 1 dává obecnou identitu. Pro analytické meze v §2 předpokládáme $60\,184\le x=\min(p,q)\le y=\max(p,q)\le10^{18}$. Oddíl 3 udává obecnou podmínku pro znaménko bez horní hranice.

## 1. Přesná velikost plochy

Označme $\rho(t)=\pi(t)/t$. Roznásobením vyjdou dvě identity

$$
K=\frac{pm-qn}{b^2-1}
  =\frac{pq}{b^2-1}\big(\rho(q)-\rho(p)\big),\qquad
\frac{pq}{b^2-1}=n+\frac{ap+cq}{b^2-1}.
$$

Součin tedy určuje i měřítko plochy. Odchylka od $n$ je nanejvýš $a+c$ díky $p,q\le b^2-1$. Navíc $a<\sqrt p,\ c<\sqrt q$ a **$q>ac=n$**. Máme tak první horní mez bez pevného stropu na velikost prvočísel. Pro $x=\min(p,q)\ge60\,184$ a $y=\max(p,q)$ plyne z [Dusarta (6.6)](https://arxiv.org/pdf/1002.0442#page=9)

$$
\boxed{|K|\le(n+a+c)\left(\frac1{\log x-1.1}-\frac1{\log y-1}\right).}
$$

Stačí obě hustoty uzavřít do stejného intervalu. Tato mez závisí na velikosti čísel. Nezískáváme absolutní konstantu pro neomezené základy.

## 2. Místní meze podle číslic pořadí a důkaz znaménka

Dále platí $y\le10^{18}$. Jako v [odvození pro malý determinant](mirror-area.md) zaveďme

$$
x=sb+l,\quad y=lb+s,\quad u=\pi(x)=ib+j,\quad w=\pi(y)=jb+i,\quad
H=l-s,\quad R=j-i,\quad k=l\cdot i-sj.
$$

Platí $i\ge1,\ R\ge1$, neboť obě pořadí mají dvě číslice a jejich velikost je ve stejném pořadí jako u prvočísel. Skutečně $n\ge b$ a $\gcd(ac,b)=1$, proto $e\ne0$. Dále $K=\operatorname{sgn}(p-q)k$ a

$$
Hu-Rx=Hw-Ry=(b+1)k.
$$

Pro $x\ge60\,184$ dokážeme užitečný oboustranný odhad

$$
\boxed{i(R-0.83)<k<j(1.1R+2.5).}
$$

**Odhad sečny.** Položme $L=\log x,\ M=\log y$. Podle [Bütheho věty 2, (1.9) až (1.10)](https://arxiv.org/pdf/1511.02032#page=2) platí

$$
0<\operatorname{li}(t)-\pi(t)\le E(t)
=\frac{\sqrt t}{\log t}\left(1.95+\frac{3.9}{\log t}+\frac{19.5}{\log^2t}\right)
$$

v celém používaném rozsahu. Integrací klesající funkce $1/\log t$ od $x$ do $y$ a dosazením rozdílů $y-x=H(b-1)$ a $w-u=R(b-1)$ vyjde

$$
\frac H M-\frac{E(y)}{b-1}<R<\frac H L+\frac{E(x)}{b-1}.
$$

Po dosazení obou identit pro $k$ a Dusartových mezí $L-x/u\ge1$ a $M-y/w\le1.1$ dostaneme

$$
\frac u{b+1}\left(R-\frac{L E(x)}{b-1}\right)
<k<
\frac w{b+1}\left(1.1 R+\frac{M E(y)}{b-1}\right).
$$

**Proč dolní mez vyjde kladná.** Z $L>11,\ b\ge246$ a $y<b^2$ ihned plyne $ME(y)/(b-1)<2.47\cdot246/245<2.5$. U $x$ potřebujeme silnější informaci. Jelikož $a\ge2$ (jinak $ac<b$), dostáváme

$$
\frac bc=\frac p{\pi(p)}-\frac1a\ge\log p-1.1-\frac1a>9.4,\qquad
\frac{x}{b^2}\le\frac{q}{b^2}=\frac cb+\frac a{b^2}<\frac1{9.4}+\frac1{246}.
$$

Proto $LE(x)/(b-1)<2.47(246/245)\sqrt{1/9.4+1/246}<0.83$. Zbývá $u/(b+1)>i$ a $w/(b+1)<j$. To dokazuje obě nerovnosti a $k>0$.

### Důsledky pro výčet

Z $i\ge1$ a celočíselnosti plyne $R\le k$. Dále $iR<100k/17$ a $j=i+R\le iR+1$. V kombinaci s $y/w<42$, $w<(j+1)b$, $b<42c\le42l$ proto pro $x\ge60\,184$ dostáváme

$$
l<42(100k/17+2),\qquad
y<43\cdot42^2(100k/17+2)^2 .
$$

Například při $10^{12}\le y\le10^{18}$ musí být $k\ge617$, neboť $43\cdot42^2(100\cdot616+34)^2<17^2\cdot10^{12}$. Podmínka $x\ge60\,184$ zde platí automaticky díky $x>b>\sqrt y$. Pro pevné $i,j$ přímo platí celočíselné meze
$\lfloor i(100R-83)/100\rfloor+1\le k\le\lceil j(11R+25)/10\rceil-1$.
Znaménko $K$ je dáno orientací, záporná větev pro **seřazené** $k$ odpadá.

## 3. Obecný tvar odhadu

Meze v §2 lze oddělit od konkrétního rozsahu. Nechť $L=\log x$, $M=\log y$, $\epsilon(t)=\pi(t)-\operatorname{li}(t)$ a $D=(\epsilon(y)-\epsilon(x))/(b-1)$. Integrace $1/\log t$ dává $H/M<R-D<H/L$. Dosazením do obou identit pro $k$ dostáváme bez stropu na $y$

$$
\frac{u}{b+1}\left[R\left(L-\frac{x}{u}\right)-LD\right]
<k<
\frac{w}{b+1}\left[R\left(M-\frac{y}{w}\right)-MD\right].
$$

K důkazu $k>0$ tak stačí $LD\le R(L-x/u)$. Přesnou identitou se pouze mění tvar problému. Pro libovolně velká čísla by bylo třeba nezávisle omezit rozdíl obou chyb nebo použít jiný argument.
