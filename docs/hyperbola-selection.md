# Výběr hyperboly podle pořadí

**Obecný cíl.** Rekonstruovat možné základy ze zadaného pořadí a omezit přípustné rozklady jeho součinu. Vzorce pro analytické obaly jsou podmíněny uvedenými intervaly platnosti. Nevyvozujeme z nich vyloučení celých číselných rozsahů.

**Samostatný analytický výsledek.** Pro zvolený uspořádaný bod $(a,c)$ na $H_n$ v rozsahu §3 s $p\ge10^4$ připouštějí už dvě přesné Bütheho nerovnosti a podmínky číslic nejvýše jeden celočíselný základ. Není třeba znát ani jedno prvočíslo předem. Věta neplatí automaticky pro zaokrouhlené obaly, které nerovnosti rozšiřují.

Vždy píšeme $p=P_n$ pro $n$-té prvočíslo, jehož součin číslic je $n$, dále $q=R_b(p)$ a $m=\pi(q)=R_b(n)$. Požadujeme čtyři různé hodnoty. Nikde dvojici netřídíme. Navazujeme na [přenos po hyperbole](mirror-transfer.md) a [geometrii zrcadel](mirror-geometry.md).

## 1. Kdy rozhodne samotné $n$

Všechny číslice $p$ jsou kladné. Proto je každý prvočíselný faktor $r\mid n$ dělitelem některé číslice a $b>r$. Zvolme libovolnou horní mez $U_n\ge P_n$ pro řešení v doméně.

**Lemma o velkém faktoru.** Jestliže $r^2\ge U_n$, zbývají pouze dvě číslice, $r\mid c$, $a\mid n/r$ a $p<q$.

*Důkaz.* Při třech či více číslicích by $p\ge b^2>r^2$. Ve dvou číslicích je $p=ab+c$, $q=cb+a$, $n=ac$. Kdyby $r\mid a$, opět by $p>r^2$. Tedy $r\mid c$. Dokonce $a^2<p\le r^2$, takže $a<r\le c$. To dává i orientaci. $\square$

Ve dvou číslicích je $\gcd(a,c)=1$, jinak společný dělitel dělí i $p$. Body na $H_n$ tedy vybíráme jako **unitární dělitele** $a\mid n$, $\gcd(a,n/a)=1$. Každá celá prvočíselná mocnina v rozkladu musí jít na jedinou stranu. Navíc $a,c\ge2$, neboť při jedničce by $n<b$ a $m=n$. Pro $\omega(n)$ různých prvočíselných faktorů zbývá nejvýše $2^{\omega(n)}-2$ orientovaných bodů při $n>1$. Zejména prvočíselné mocniny v této větvi odpadají. Pro delší zápisy samotná nesoudělnost všech číslic po dvojicích zaručena není.

Při pevném $t=n/r$ platí $p=P_n\sim n\log n$, takže $r^2/p\sim n/(t^2\log n)\to\infty$. Pro dostatečně velké $n$ použijeme lemma s $U_n=P_n$. Potom $a\le t$ a $p/n=b/c+1/a\le a+1/a$, protože $ac=n\ge b$. To odporuje $p/n\to\infty$. Pro každý pevný strop na $t$ tedy existuje jen konečně mnoho řešení.

## 2. Která pořadí zkusit před výpočtem $P_n$

Ve dvou číslicích platí

$$
n=ac=db+e,\quad m=eb+d,\quad 1\le d<a,\quad 1\le e<c.
$$

Opravdu $n\ge b$, $\gcd(n,b)=1$ díky prvočíselnosti obou čísel a $m\le(q+1)/2\le cb$. Podrobnosti jsou v [teorii vyhledávače](exhaustive-search-theory.md). Pro $z=e/c$ máme [identitu](two-digit-direct-search.md)

$$
T=\frac pn=\frac{a-z}{d}+\frac1a,\qquad
q=(T-1/a)c^2+a,\qquad 0<z<1.
$$

**Ze zadaného pořadí.** Máme-li $T_-\le P_n/n\le T_+$, omezíme pro každý unitární dělitel $a$ při $T_->1/a$ celé $d$ na

$$
\frac{a-1}{T_+-1/a}< d < \frac{a}{T_--1/a}.
$$

Meze pro $P_n$ lze získat půlením. Jestliže horní odhad $\pi(x)$ nedosahuje $n$, je $P_n>x$. Jestliže dolní dosahuje $n$, je $P_n\le x$. Při nerozhodnosti zůstanou obě možnosti. Pro další omezení $d$ stačí dosadit těsnější meze pro $z$ z druhého pořadí.

**Opačně, bez průchodu všemi $n$.** Zvolme $a,d$ a položme $A=(a-1)/d+1/a$, $B=a/d+1/a$. Pro dostatečně velké $p$ dávají [Dusartovy meze (6.6)](https://arxiv.org/pdf/1002.0442) $\log p-1.1<T<\log p-1$. Proto $A<T<B$ vynutí

$$
\boxed{\quad \frac{\exp(A+1)}{B}< n < \frac{\exp(B+1.1)}{A},\qquad
n\equiv0\pmod a,\quad \gcd(n/a,a)=1.\quad}
$$

To je první analytické okno pořadí. Zužovat je lze dosazením $z=(\pi(q)-d)/(q-a)$. Hrubý střed $n\approx \exp(1+a/d+1/a)/(a/d+1/a)$ ignoruje $z$ i chybu hustoty prvočísel. Je pouze návrhem priority. Následující výpočet se obejde i bez exponenciály a zahrnuje rovněž $p<10^7$.

## 3. Proč pro jeden bod stačí nejvýše jeden základ

Pro $x\le10^{18}$ použijme [Bütheho větu 2, (1.9) a (1.10)](https://arxiv.org/pdf/1511.02032#page=2) ve tvaru

$$
\operatorname{li}(x)-E(x)\le\pi(x)<\operatorname{li}(x),\quad
E(x)=\sqrt{x} F(\log x),\quad
F(t)=1.95/t+3.9/t^2+19.5/t^3.
$$

Předpokládejme dva základy $b_1<b_2$ pro stejná $a,c\ge2$. Označme $p_i=ab_i+c$, $q_i=cb_i+a$, $n=ac=d_i b_i+e_i$, $m_i=e_i b_i+d_i$. Stačí předpokládat platné číslice, $1\le e_i<c$, $d_i\ge1$, $p_i\ge10^4$ a uvedené nerovnosti s $n$ místo $\pi(p_i)$ a $m_i$ místo $\pi(q_i)$. Nepotřebujeme prvočíselnost.

Nejprve $\operatorname{li}(x)<x/6$ pro $x\ge10^4$. V řadě pro $\operatorname{Ei}(\log 2)$ máme $\gamma<1$, $\log\log 2<0$ a $\sum_{j\ge1}(\log2)^j/(j\,j!)\le e^{\log2}-1=1$. Tedy $\operatorname{li}(2)<2$. Integrací $1/\log t$ po částech s dělicími body $10,100,1000$ dostáváme

$$
\operatorname{li}(x)<2+2\cdot8+90/2+900/4+(x-1000)/6.8<x/6 .
$$

Poslední nerovnost platí v levém kraji a rozdíl roste. Tedy $b_1/c=p_1/n-1/a>11/2$. Integrací klesající derivace a použitím společného $n$ dostaneme

$$
\frac{a(b_2-b_1)}{\log p_2}
\le\operatorname{li}(p_2)-\operatorname{li}(p_1)<E(p_2).
$$

Proto $a(b_2-b_1)<3\sqrt{p_2}<3b_2$, neboť $tF(t)<3$ pro $t\ge9$. Odtud

$$
0\le d_1-d_2
=\frac{n(b_2-b_1)}{b_1 b_2}+\frac{e_2}{b_2}-\frac{e_1}{b_1}
<\frac{3c}{b_1}+\frac{c}{b_2}<\frac8{11}.
$$

Obě celá $d_i$ tedy splývají. Pro společné $d$ je $m_i=nb_i-d(b_i^2-1)$ a

$$
m_1-m_2=(d b_2-e_1)(b_2-b_1)> b_2-c>\frac9{11}b_2.
$$

Naopak $q_2>q_1$ dává $m_1-m_2<E(q_2)$. Jelikož $b_2>100$, $200<q_2<b_2^2$ a $F(5)<0.71$, je $E(q_2)<0.71b_2$. Spor dokazuje jednoznačnost. $\square$

Pro přesné $P_n$ je jednoznačnost základu při daném bodu triviální z $b=(P_n-c)/a$. Zde ji dostáváme už ve spojitém obalu obou pořadí. První odhad sám stačí na jediné $d$, druhý oddělí sousední základy. Dva různé body téže hyperboly tím nerozlišujeme. Při širších numerických intervalech je nutné ponechat všechny přeživší.

## Referenční výpočty pásů

Následující oddíly zachovávají čísla použitá v komentářích [experimentu HyperbolaSelection](../experiments/HyperbolaSelection). Popisují samostatné výpočty pro omezené oblasti. Hlavní vyhledávač využívá [řezy podle pořadí](rank-cuts.md).

## 10. Celé intervaly prvočinitelů najednou

Předpokládejme dvě číslice a $n=tr$ pro různá lichá prvočísla $t<r$. Označme horní mez argumentů $Y$ a horní mez pořadí $U$.

### 10.1 Redukce pro dvojciferné zápisy

Protože $a,c\ge2$ a $ac=tr$, obě číslice jsou liché. Lichost obou prvočísel tedy vyžaduje sudý základ.

Zůstávají $(a,c)=(t,r)$ a $(r,t)$, základ je sudý, $n=ac=db+e$ liché a $e$ liché. Zaveďme

$$
H=r-t,\qquad R=|d-e|,\qquad
\sigma=\operatorname{sgn}(a-c),\quad k=\sigma H,\quad s=\sigma R.
$$

Rozdíl $H$ je kladný sudý, $R\ge1$. Pořadí prvočísel rostou, takže $s=d-e$ v obou orientacích. Součin a parita základu dávají přesný test a rekonstrukci

$$
\boxed{n+s=d(b+1),\qquad n+s\equiv d\pmod{2d},\qquad b=(n+s)/d-1.}
$$

Zvláště $d-R$ je liché. Zde i níže jde o nutné podmínky, po rekonstrukci je stále potřeba kontrolovat všechny číslice a pořadí.

### 10.2 První pás vyřazuje rozdíly, bez volby konkrétního $t$

Označme $x=tb+r$, $y=rb+t$. Platí $y-x=H(b-1)$ a $\pi(y)-\pi(x)=R(b-1)$. Integrací $1/\log x$ mezi oběma body a použitím [Bütheho jednostranné meze](https://arxiv.org/pdf/1511.02032#page=2) dostaneme

$$
\frac H{\log y}-\frac{E(y)}{b-1}
\le R\le
\frac H{\log x}+\frac{E(x)}{b-1}.
$$

Každá mez používá chybu pouze z jednoho kraje. Pokud pro celý blok platí $X\le x<y\le Y$ a $E(x),E(y)\le\epsilon(b-1)$, stačí pro každé celé $R$ jediné okno

$$
(R-\epsilon)\log X\le H\le(R+\epsilon)\log Y.
$$

### 10.3 Druhý pás vyřazuje intervaly $t$ i pro zbývající rozdíly

Pro libovolný blok vezměme $P\le p\le Y$, kde $Y$ je společná horní mez nebo užší horní mez pro $p$ samotné. Položme $L=\log Y$, $U\ge\operatorname{li}(Y)$ a $\alpha=U/Y$. Integrál nyní srovnáme s přímkou v $Y$. Platí

$$
p=Y+L(n-U+\delta),\qquad
0\le\delta\le D=U-\operatorname{li}(Y)+E(Y)+
\frac{(Y-P)^2}{2P\log^2 P}.
$$

Vskutku $\delta=U-\operatorname{li}(Y)+\operatorname{li}(p)-\pi(p)+\int_p^Y(1/\log v-1/L)\,dv$. Poslední integrál omezuje uvedený kvadratický člen díky mezi pro absolutní derivaci $1/\log v$. Funkce $E$ je v našem rozsahu rostoucí.

Z $p+k=a(b+1)$ dostaneme přesně

$$
d=\alpha a+G(U-n)+\frac{s-\alpha(k+L\delta)}{b+1},
\qquad G=\frac{\alpha L-1}{b+1}.
$$

Na bloku $|a-a_0|\le w_a$, $|c-c_0|\le w_c$ zvolme $|G-g_*|\le\eta$ a $B_0<b-1$. Pro $n\ge n_0$ dosadíme místo součinu jeho lineární část

$$
n_* = a_0 c+c_0 a-a_0 c_0,\qquad F=\alpha a+g_*(U-n_*).
$$

Chyba prvních dvou členů je nejvýše $J=\eta(U-n_0)+|g_*|w_aw_c$. Pokud $H\le H_0$, máme $R\le H$, protože počet prvočísel v intervalu je nejvýše jeho celočíselná délka. Navíc $s,k$ mají stejné znaménko. Pro $0<\alpha<1$ tedy $|s-\alpha k|\le H$. Výsledkem je druhý pás

$$
\boxed{F-J-\frac{H_0+\alpha LD}{B_0}\le d\le F+J+\frac{H_0}{B_0}.}
$$

Pro zvolené $H,\sigma$ je $F$ afinní funkcí $t$, v níž $a,c$ jsou $t,t+H$ v odpovídajícím pořadí. Přímým dosazením krajů získáme rozsah $d$. Pro každé $d$ správné parity invertujeme pás na interval lichých $t$ a vyžadujeme $t(t+H)+s\equiv d\pmod{2d}$. Prázdný pás vyřadí příslušnou skupinu naráz. Tím lze pracovat i hluboko uvnitř domény. Je-li původní obdélník moc široký, roste chyba a je účelné dělit jej v $t,r$. Není zaručeno, že pro každý blok bude výpočet rychlý.

## 11. Kvadratické pásy pro obě číslice pořadí

### 11.1 Dvě hladké funkce

V oddílu 10.3 vznikala velká rezerva mimo jiné nahrazením $ac$ lineární částí a omezením členu se $s$ přes celý blok. Ponecháme součin v argumentu funkce a aproximujeme rovnou $d$ i $e$. Zásadní pro rychlost je, že při pevném $c$ se $e$ mění s $a$ mnohem pomaleji než $d$. Nejprve tedy najdeme krátká okna pro jednotlivá lichá $e$.

Jako lokální příklad odvození obalu uvažujme $Y=10^{18}$, $U=24\,739\,954\,320\,000\,000$, $T=140\,000\,000$ a dvojice s $a,c\ge T$, $ac\le U$, $a\ne c$. Z $p>15n\ge 2.94\cdot10^{17}$ a [mezí pro $x/\pi(x)$](mirror-geometry.md#3-dva-diskriminanty-a-imaginární-část) plyne $p>39n>0.75Y$. Dalším dosazením dostáváme $b/c=p/n-1/a>40$. Proto $q>40c^2>0.75Y$ a $c<158\,114\,000$. Obě číslice jsou nejvýše $U/T<177\,000\,000$. Kvůli krajním interpolačním uzlům použijeme celý čtverec $T\le a,c\le178\,000\,000$.

Na $J=[0.75Y,1.35Y]$ zaveďme lokální značení

$$
M_0=24\,739\,954\,284\,000\,000,\quad
M(x)=M_0+\int_Y^x\frac{dv}{\log v},\qquad F(x)=\frac{M(x)}x.
$$

Funkce $M$ se od $\operatorname{li}$ liší konstantou. Z intervalu pro $\operatorname{li}(Y)$ získaného [řadou se zbytkem](exhaustive-search-theory.md) a $49\cdot10^6<E(Y)<51\cdot10^6$ dostaneme $25\cdot10^6<\operatorname{li}(Y)-M_0<26\cdot10^6$. Podle [Bütheho věty 2](https://arxiv.org/pdf/1511.02032#page=2) a monotonie $E$ tedy

$$
|\pi(x)-M(x)|\le 26\cdot10^6\qquad(0.75Y\le x\le Y).
$$

Nad $Y$ potřebujeme jen hladkou funkci. Píšeme-li $L=\log x$, na $J$ platí

$$
41.15<L<41.75,\qquad L-1.1<x/M(x)<L-1.
$$

Druhé tvrzení ověříme vlevo pomocí $41.15<\log(0.75Y)<41.16$ a obalu $M$ z oddílu 11.3. Pak stačí porovnat derivace $x/(L-k)$ a $M$, jejichž rozdíl má znaménko $(k-1)L-k^2$ pro $k=1,1.1$. Odtud $0.024<F<0.025$ a $0.024<W=LF-1<0.028$.

Pro $n=ac$ položme

$$
P=M^{-1}(n),\quad f(n)=n/P=F(P),\quad Q=cP/a=c^2/f(n),
\qquad D_*=a f(n),\quad E_*=c F(Q).
$$

Funkce $M$ roste a $40<x/M(x)<41$. Proto $40n<P<41n$ a $40c^2<Q<41c^2$. Všechny tyto meze leží v $J$ i na celém interpolačním čtverci.

**Chyba vůči přesným číslicím.** Pro $\rho_p=n/p,\ \rho_q=m/q$ máme $0.024<\rho_p,\rho_q<0.025$. Přesně platí

$$
d-a\rho_p=(c\rho_p-e)/b,\qquad e-c\rho_q=(a\rho_q-d)/b.
$$

Maximum absolutních hodnot levých stran je nejvýše $0.001\max(a,c)/(b-1)<0.000034$. Dále $|p-P|\le42\cdot26\cdot10^6=1.092\cdot10^9$ z derivace $M$. Z $q-Q=(c/a)(p-P)+a-c^2/a$ vychází $|q-Q|<1.48\cdot10^9$. Protože $|xF'(x)|=W/L<0.0007$, platí

$$
\begin{aligned}
|a\rho_p-D_*|&\le\frac{178\cdot10^6\cdot0.025\cdot1.092\cdot10^9}{0.75Y}<0.00648,\\
|c\rho_q-E_*|&\le\frac{178\cdot10^6(26\cdot10^6+0.0007\cdot1.48\cdot10^9)}{0.75Y}<0.00642.
\end{aligned}
$$

Pro obě číslice tudíž před interpolací stačí poloměr $0.0066$.

### 11.2 Kvadratická interpolace s kubickým zbytkem

Použijeme devět uzlů s posuny $-h,0,h$ v každé souřadnici, $h=2^{17}$. Polynom má stupeň nejvýše dva v každé proměnné zvlášť. Tak zůstávají zachovány také smíšené členy.

Pro kontrolu zbytku pišme $\mathcal D_z=z\partial_z$ a $w=W(P)$. Platí

$$
\mathcal D_n f=-fw,\qquad \mathcal D_n w=(1+w)(f-w).
$$

Postupným derivováním a dosazením mezí z oddílu 11.1 vyjdou pro absolutní hodnoty prvních dvou derivací $w$ meze $(0.0042,0.0052)$ a pro první tři derivace $f$ meze $(0.0007,0.00013,0.00015)$. Podobně pro $F_j=\mathcal D_x^j F$ máme

$$
F_1=-W/L,\quad F_2=-1/L^2-F_1,\quad F_3=2/L^3-F_2,
\qquad |F_j|<(0.0007,0.00012,0.00015)_j.
$$

Pro $z=a,c$ je $u=\mathcal D_z\log Q$ postupně $w,2+w$. První tři derivace $F(Q)$ podle $\mathcal D_z$ jsou

$$
F_1u,\quad F_2u^2+F_1\mathcal D_n w,\quad
F_3u^3+3F_2u\mathcal D_n w+F_1\mathcal D_n^2 w
$$

s $F_j$ vyhodnocenými v $Q$. Absolutní meze pro $a$ jsou $(0.000020,0.000004,0.000004)$, pro $c$ jsou $(0.00142,0.00059,0.00128)$. K návratu k obyčejným derivacím slouží

$$
z^3\partial_z^3 g=(\mathcal D_z^3-3\mathcal D_z^2+2\mathcal D_z)g,\qquad
z^3\partial_z^3(zg)=z(\mathcal D_z^3-\mathcal D_z)g.
$$

Pro oba modely a obě souřadnice tedy $|\partial_z^3|<0.003\cdot178\cdot10^6/T^3<3\cdot10^{-19}$. V jednom směru je chyba nejvýše $h^3\sup|g'''|/(9\sqrt3)$ podle maxima $|v(v^2-h^2)|/6$. Součet absolutních hodnot tří Lagrangeových vah je nejvýše $5/4$. Rozkladem $I-I_a I_c=(I-I_a)+I_a(I-I_c)$ proto pro celý blok vychází chyba

$$
(1+5/4)\frac{h^3\cdot3\cdot10^{-19}}{9\sqrt3}<0.000098.
$$

### 11.3 Celočíselné obaly a průchod

Pro $z=1-x/Y$ lze rozvinout integrál do řady

$$
M(x)=M_0-Y\sum_{i\ge0}\frac{C_i z^{i+1}}{i+1},\qquad
C_0=\frac1{\log Y},\qquad C_i=C_0\sum_{j=1}^i\frac{C_{i-j}}j.
$$

Rekurence plyne z převrácené hodnoty $\log Y+\log(1-z)$. Koeficienty jsou kladné. V $z=0.8$ je $\sum C_i z^i=1/\log(0.2Y)<1/39$, takže zbytek od $i=40$ má pro $|z|\le0.35$ velikost nejvýše $Y(0.35/0.8)^{41}/39<100$. Uložené koeficienty $YC_i/(i+1)$ mají ověřenou chybu do 100 každý, celkový příspěvek je pod $100\cdot0.35/0.65$. Zaokrouhlení $z$ k nule s chybou pod $2^{-61}$ a Hornerovo schéma přidají méně než $Y2^{-61}/39+1/(1-0.35)<3$. Funkce **Smooth** tedy počítá $M$ s chybou menší než 200.

Iterace pro uzel pouze navrhuje celé $\widehat P$. Předpokládejme $|\mathrm{Smooth}(\widehat P)-n|\le1000$ a platnost mezí na celé doméně. Pak $|\widehat P-P|\le42\cdot1200=50\,400$ a $\lfloor c\widehat P/a\rfloor$ se liší od $Q$ o méně než 64 100. Stejným odhadem jako v oddílu 11.1 s těmito chybami a 200 místo $26\cdot10^6$ dostaneme chybu uzlu pod $10^{-6}$ i po zaokrouhlení na škále $S=10^9$. Interpolace ji zvětší nejvýše $(5/4)^2$krát. Zaokrouhlení mezilehlého řádku a hodnoty přidá méně než $3/S$. Součet s $0.0066$ a $0.000098$ je menší než **0.0068**.

Pro pevné $c$ má každý řádek ve škále $S$ tvar

$$
B(v)=B_0+\frac{B_1hv+B_2v^2}{2h^2},\qquad v=a-a_0.
$$

Na vzdálenost $w_0$ od bodu dotyku lze použít tečnu s hodnotou i sklonem zaokrouhlenými dolů. K poloměru $0.0068S$ přidáme

$$
3+w_0+\left\lfloor\frac{|B_2|w_0^2}{2h^2}\right\rfloor.
$$

Tím pokryjeme zaokrouhlení hodnoty, sklonu i kvadratického zbytku. Pro $e$ vezmeme tečnu v nule a $w_0=h$. Pro každé liché $e$ invertujeme klesající přímku s tímto obalem na interval $v$. Pro $d$ použijeme tečnu ve středu už zúženého intervalu, zaokrouhleném dolů. Pro tuto inverzi požadujme kladný sklon větší než dvojnásobek poloměru v téže škále. Pro každé celé $d$ tak existuje nejvýše jeden lichý posun. Při zkoušení dalších $d$ stačí aktualizovat podíl a zbytek po dělení dvojnásobkem sklonu. Nakonec se vyžaduje

$$
ac-e\equiv0\pmod{2d},\quad b=(ac-e)/d,\quad p=ab+c,\quad q=cb+a.
$$

Dělení na bloky začíná v $T$, krok je $2h$, pravý okraj patří dalšímu bloku. Průchod oběma osami omezuje pouze zvolený dolní práh, mez na $c$, součin $ac\le U$, různost číslic a případně Eratosthenovo síto. Pevné $c$ může být menší i větší prvočinitel.

## 12. Lokální chyba přes prvočíselné mocniny

### 12.1 Přechod od váženého počtu k $\pi(x)$

Pro $Y=10^{18}$ a $0.39Y\le x\le Y$ označme $L=\log x$ a $B(x)=\sqrt{x}/L$. [Büthe, tabulka 2 na str. 16](https://arxiv.org/pdf/1511.02032#page=16) udává pro $\pi^*(x)=\sum_{k\ge1}\pi(x^{1/k})/k$ tyto meze pro $(\operatorname{li}(x)-\pi^*(x))/B(x)$.

| Rozsah $x/Y$ | Dolní mez | Horní mez |
|---|---:|---:|
| $[0.32,0.64]$ | $-0.84$ | $0.77$ |
| $[0.64,1.28]$ | $-1$ | $0.88$ |

Pro návrat k $\pi$ je nejdůležitější člen $\pi(\sqrt{x})/2$. Z [mezí pro poměr čísla a jeho pořadí](mirror-geometry.md#3-dva-diskriminanty-a-imaginární-část) při $40.5<L<41.45$ plyne

$$
1.05<\frac{L}{L-2}<\frac{\pi(\sqrt{x})}{2B(x)}<
\frac{L}{L-2.2}<1.058.
$$

Zbývající mocniny přispějí po vydělení $B(x)$ dohromady méně než $0.002$. Skutečně $k\le59$ a pro $k=3,4,\ge5$ stačí hodnoty síta v $10^6,31623,3982$. Horní mez je

$$
\frac{41.45}{\sqrt{0.39Y}}
\left(\frac{78498}{3}+\frac{3500}{4}+560\sum_{k=5}^{59}\frac1k\right)<0.002,
$$

kde součet je menší než 3. Dohromady dostáváme

$$
\boxed{0.05 B(x)<\operatorname{li}(x)-\pi(x)<1.94 B(x).}
$$

Ideální střed $0.995 B(x)$ má tedy poloměr $0.945 B(x)$. Abychom zachovali jednoduché derivace z oddílu 11, v každém bloku použijeme dva konstantní posuny s mírně větší rezervou.

### 12.2 Posuny podle polohy bloku

Meze dále odvodíme až pro $t\ge10^8$. Platí $p>15n\ge0.15Y$, takže $p>38n\ge0.38Y$ a dalším dosazením $p>39.3n\ge0.393Y$. Odtud

$$
39.4<p/n<40.5,\qquad 39.4<b/c=p/n-1/a<40.5.
$$

Ve druhé nerovnosti máme pro dolní mez rezervu $\log(0.393/0.39)>0.007$ díky $\log(0.39Y)>40.5$. Proto $39.4<q/c^2=b/c+a/c^2<40.5$ s rezervou z $\log Y<41.45$, $c<159\,320\,000$ a $a\le U/10^8$. Pro uzly připustíme $a\le248\cdot10^6$, $c\le160\cdot10^6$.

Na bloku se středem $(a_0,c_0)$ a poloviční stranou $h=2^{17}$ použijeme

$$
K_p=\left\lfloor0.153\lfloor\sqrt{a_0c_0}\rfloor\right\rfloor,\quad
K_q=\lfloor0.153c_0\rfloor,\qquad
M_K(x)=A_0-K+\int_Y^x\frac{dv}{\log v}
$$

s $A_0=24\,739\,954\,309\,690\,415$. Platí $|A_0-\operatorname{li}(Y)|<1000$ podle [řady pro $\operatorname{li}$ se zbytkem](exhaustive-search-theory.md) pro $J=150$ a $E(Y)>49\,592\,000$. Poměry $\sqrt{a_0c_0/ac}$ i $c_0/c$ jsou v $[0.99868,1.00132]$. Pro $x=p,q$ tedy

$$
0.972<
\frac{\operatorname{li}(x)-M_{K_x}(x)}{B(x)}
<1.012.
$$

Pro dolní mez stačí $0.153\cdot40.5\cdot0.99868/\sqrt{40.5}$ zmenšené o $1002/B(x)$ a pro horní $0.153\cdot41.45\cdot1.00132/\sqrt{39.4}$ zvětšené o stejnou rezervu. Odtud plyne použitá lokální chyba

$$
\boxed{|\pi(x)-M_{K_x}(x)|\le0.975\,B(x),\qquad x=p,q.}
$$

V $Y$ je pravá strana pod 23.53 milionu, při $0.64Y$ pod 19.03 milionu. V oddílu 11 se používalo 26 milionů na celém jeho intervalu. Kromě zpřesnění meze je důležité přenést závislost na $x$ až do chyby číslic.

### 12.3 Chyba číslic a numerická rezerva

Značení z oddílu 11.1 nyní rozlišíme podle posunu. Na $J=[0.39Y,1.1Y]$ platí $40.5<L<41.55$ a $L-1.1<x/M_K(x)<L-1$ pro $0\le K\le40\cdot10^6$. Kontrola v levém bodě pro oba extrémní posuny a porovnání derivací jsou stejné jako dříve. Označme

$$
F_K(x)=M_K(x)/x,\quad P=M_{K_p}^{-1}(ac),\quad Q=cP/a,\quad
D_*=aF_{K_p}(P),\qquad E_*=cF_{K_q}(Q).
$$

Na používaných blocích $ac$ včetně uzlů nepřesáhne $U+2h(248+160)\cdot10^6$. Tedy $39.4ac<P<40.55ac$ a $39.4c^2<Q<40.55c^2$ zůstávají uvnitř $J$. Z $0.024<\rho_p,\rho_q<0.0254$ a přesných rovnic v oddílu 11.1 je chyba mezi $d,e$ a $a\rho_p,c\rho_q$ nejvýše $0.0014\max(a,c)/(b-1)<0.00009$.

Inverze dává $|P-p|\le41.55\cdot0.975 B(p)$, takže $p/P<1.00001$. Pro první číslici vyjde

$$
|a\rho_p-D_*|=a\rho_p\frac{|P-p|}{P}
\le\frac{1.00001\cdot41.55\cdot0.975}{39.4\cdot40.5\sqrt{39.4}}\sqrt{\frac ac}
<0.00406\sqrt{\frac ac}.
$$

Pro druhou použijeme $|q-Q|\le(c/a)|p-P|+|a-c^2/a|$. Pak

$$
c\,\frac{|q-Q|}{q}
\le\frac{41.55\cdot0.975}{40.5}\sqrt{\frac{1.6}{39.4}}+\frac{2.48}{39.4}<0.267.
$$

Z $|x F_{K_q}'(x)|<0.0007$ a $q/Q<1.00001$ plyne

$$
|c\rho_q-E_*|\le\frac{0.975}{40.5\sqrt{39.4}}+
0.0007\cdot1.00001\cdot0.267<0.00403.
$$

Posuny jsou v bloku konstantní, takže pro derivace z oddílu 11.2 stačí použít $0.024<F_K<0.0254$, $0.024<LF_K-1<0.028$. Pro první tři logaritmické derivace $f$ stačí $(0.00072,0.00013,0.00015)$ a pro $F_K$ stačí $(0.0007,0.00012,0.000151)$. Stejným dosazením jako dříve dostaneme pro čisté třetí derivace obou modelů mez $0.003\cdot248\cdot10^6/(10^8)^3$. Příspěvek interpolace je pod $0.00025$.

Pro $|z|\le0.61$ prodloužíme řadu z oddílu 11.3 na 100 koeficientů. Zbytek je nejvýše $Y(0.61/0.9)^{101}/39<1$ a příspěvek koeficientů nejvýše $100\cdot0.61/0.39$. Včetně zaokrouhlení zůstává chyba výpočtu $M_K$ pod 200. Kontrola rezidua v uzlu dává $|\widehat P-P|\le50\,400$ a chybu argumentu $Q$ pod 80 642. Po dosazení do stejných odhadů podílu jako v oddílu 11.3 je chyba uzlů pod $10^{-6}$ a i se zvětšením vahami a zaokrouhlením pod $10^{-5}$. Proto lze před přechodem k tečnám zvolit poloměry

$$
\boxed{r_d=0.00406\sqrt{\frac{a_0+h}{c_0-h}}+0.00037,\qquad
r_e=0.00445.}
$$

## 13. Jak posunout meze pod 100 milionů

### 13.1 Rozsah a členění podle velikosti argumentu

Zachováme značení oddílů 11 a 12. Pro **odvození pásů** vezměme $T=70\,000\,000$, $a,c\ge T$. Z $p>15ac\ge0.0735Y$ dostáváme $p>37.7ac>0.18Y$, protože $\log(0.073Y)>38.8$. Další dosazení a $\log(0.18Y)>39.73$ dají

$$
38.6<p/(ac)<40.5,\qquad 38.6<b/c<40.5,\qquad 38.6<q/c^2<40.5.
$$

Stejně jako dříve stačí $b/c=p/(ac)-1/a$ a $q/c^2=b/c+a/c^2$, přičemž $\log Y<41.45$. Máme $q>0.18Y$, $c<161\cdot10^6$ a $a\le U/T$. Uzly se vejdou do $a\le354\cdot10^6$, $c\le162\cdot10^6$.

Položme $B(x)=\sqrt{x}/\log x$. K předchozím dvěma řádkům [Bütheho tabulky 2](https://arxiv.org/pdf/1511.02032#page=16) přibude řádek $[0.16Y,0.32Y]$. V celém potřebném rozsahu od $0.18Y$ do $Y$ přispívají druhé mocniny po dělení $B$ mezi $1.05$ a $1.059$. Pro vyšší mocniny stačí mez z oddílu 12.1 s $0.18Y$ ve jmenovateli místo $0.39Y$, tedy méně než $0.003$.

| Rozsah $x/Y$ | $(\operatorname{li}(x)-\pi^*(x))/B(x)$ | Odvozený obal $(\operatorname{li}(x)-\pi(x))/B(x)$ |
|---|---:|---:|
| $[0.18,0.32]$ | $[-0.77,0.98]$ | $[0.28,2.042]$ |
| $[0.32,0.64]$ | $[-0.84,0.77]$ | $[0.21,1.832]$ |
| $[0.64,1]$ | $[-1,0.88]$ | $[0.05,1.942]$ |

Pro $p$ vezmeme $X=ac$, pro $q$ vezmeme $X=c^2$. V každém bloku zvlášť známe minimum $X_-$ a maximum $X_+$ včetně uzlů. Označme $l=38.6X_-$ a $u=40.5X_+$. Použijeme první vyhovující řádek následující tabulky. Posun a rezerva se volí samostatně pro obě číslice.

| Podmínka | $k$ | $\epsilon$ |
|---|---:|---:|
| $u<0.32Y$ | 0.182 | 0.92 |
| $l<0.32Y$ | 0.177 | 0.98 |
| $u<0.64Y$ | 0.159 | 0.86 |
| Jinak | 0.153 | 1.00 |

Místo pevného násobku $0.153$ z oddílu 12.2 tedy dosadíme $k$. Posun je $K=\lfloor k\lfloor\sqrt{X_0}\rfloor\rfloor$ pro hodnotu ve středu bloku. Pro $x=p,q$ platí

$$
\boxed{|\pi(x)-M_K(x)|\le\epsilon B(x).}
$$

Pro důkaz si všimněme, že $0.998<\sqrt{X_0/X}<1.002$. Po započtení chyby kotvy a obou zaokrouhlení je $(\operatorname{li}(x)-M_K(x))/B(x)$ v intervalu

$$
\left[\frac{0.998\,k\cdot39.73}{\sqrt{40.5}}-0.0001,\quad
\frac{1.002\,k\cdot L_+}{\sqrt{38.6}}+0.0001\right].
$$

V prvním řádku stačí $L_+=40.31$, jinde $41.45$. Druhý řádek může zasáhnout jen první dvě pásma, protože $X_+/X_-\le(1+2h/T)^2<1.008$ a $l<0.32Y$ vynutí $u<0.34Y$. Třetí řádek leží celý ve středním pásmu, poslední může zasáhnout obě horní pásma. Odečtením příslušných krajů obou tabulek vyjdou uvedené rezervy. Výběr podle celého bloku chrání i body těsně u hranic.

### 13.2 Chyba číslic, interpolace a posun přímky

Pro $J=[0.18Y,1.1Y]$ a $0\le K\le40\cdot10^6$ zpřesníme srovnání derivací z oddílu 11.1. Na levém kraji ověříme $38.70<x/M_K(x)<38.71$ a $39.73<\log x<39.74$. Při $k=1.02$ má $(k-1)L-k^2$ záporné znaménko a při $k=1.04$ kladné. Proto na $J$

$$
L-1.04<x/M_K(x)<L-1.02.
$$

Stejné definice $P,Q,D_*,E_*$ jako v oddílu 12.3 jsou přípustné i v krajních uzlech. Platí $38.6ac<P<40.55ac$, $38.6c^2<Q<40.55c^2$ a v uzlech $ac\le U+2h(354+162)\cdot10^6$. Skutečné hustoty $\rho_p,\rho_q$ leží mezi $0.024$ a $0.026$, proto je chyba přechodu od číslic k $a\rho_p,c\rho_q$ menší než $0.000263$.

Z $|P-p|\le41.55\epsilon_p B(p)$ máme $p/P<1.00001$. Obdobně jako v oddílu 12.3 dostaneme

$$
\begin{aligned}
|a\rho_p-D_*|&\le
\frac{1.00001\cdot41.55\,\epsilon_p}{38.6\cdot39.73\sqrt{38.6}}\sqrt{a/c}
<0.00437\epsilon_p\sqrt{a/c},\\
c\frac{|q-Q|}{q}
&\le 1.00001\frac{41.55}{39.73}\sqrt{\frac{162}{70\cdot38.6}}
+\frac{354}{70\cdot38.6}<0.388,\\
|c\rho_q-E_*|&\le
\frac{\epsilon_q}{39.73\sqrt{38.6}}+0.0007\cdot1.00001\cdot0.388
<0.00406\epsilon_q+0.00028.
\end{aligned}
$$

Ve druhém řádku stačí dosadit $q-Q=(c/a)(p-P)+a-c^2/a$ a $cp/(aq)<1.00001$ z přesných zápisů. Také $q/Q<1.00001$.

**Proč lze ponechat krok $2h=262\,144$.** Z nových mezí hustoty plyne $0.024<F_K<0.026$ a $1.02 F_K<W_K=LF_K-1<1.04 F_K$. Tedy $|w-f|<0.00104$. Ve vzorcích z oddílu 11.2 dostaneme pro první dvě logaritmické derivace $w$ meze $(0.00107,0.00183)$, pro první tři derivace $f$ meze $(0.000704,0.000047,0.000051)$ a pro $F_K$ meze $(0.0007,0.000102,0.000134)$. Po přepočtu na obyčejné třetí derivace vyjdou tyto horní meze absolutních hodnot.

| Model | $\partial_a^3$ | $\partial_c^3$ |
|---|---:|---:|
| $D_*$ | $0.00078/T^2$ | $0.0017\cdot354\cdot10^6/T^3$ |
| $E_*$ | $0.00006\cdot162\cdot10^6/T^3$ | $0.0028/T^2$ |

Pro každou funkci použijeme rozklad $I-I_cI_a=(I-I_c)+I_c(I-I_a)$. Chyba je omezena součtem pravého sloupce a $5/4$ násobku levého, vynásobeným $h^3/(9\sqrt3)$. Pro $D_*$ je pod $0.000283$ a pro $E_*$ pod $0.000088$.
