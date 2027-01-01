# Dvě číslice a počet vynechání při změně základu

Základ $b$ není předem daný. Výsledky platí pro obě orientace. První tvrzení níže je analytické, druhé používá i konečný výpočet. Ani jedno nevylučuje osamocené další řešení ve všech základech.

Použijeme [definici společného vynechávání](dmin.md). Pišme

$$
p=ab+c,\qquad q=cb+a,\qquad n=ac=db+e,\qquad m=eb+d.
$$

Oba konce jsou prvočísla a $p,q,n,m$ jsou navzájem různé. Z $n\ne m$ plyne $n\ge b$, tedy $a,c\ge2$ a $d\ge1$. Z prvočíselnosti obou konců vyplývá $\gcd(ac,b)=1$, tedy $e>0$. Označme $r=\pi(p)-n$ a $s=\pi(q)-m$. Pro $p<q$ vyžadujeme $n<m$ a $0\le r\le s$. Pro $p>q$ vyžadujeme $n>m$ a $0\le s\le r$. V obou případech $D=\max(r,s)$. Přesné zrcadlo má $D=0$.

Po vydělení první rovnice součinem dostaneme přesnou identitu

$$
F=\frac p{ac}=\frac bc+\frac1a
 =\frac ad+\frac1a-\frac{e}{cd}.
\tag{1}
$$

Použité odhady pocházejí z [P. Dusart, Theorem 6.9, (6.6) a (6.7)](https://arxiv.org/pdf/1002.0442#page=9). Logaritmy jsou přirozené.

## 1. Zúžení přes všechny základy pro rostoucí počet vynechání

**Tvrzení.** Zvolme $X\ge 3\cdot 10^9$ a celé $1\le d\le (\log X)/2$. U všech přípustných dvojic splňujících

$$
X\le p\le X\exp(1/(6d)),\qquad D\le \frac{p}{200(\log p)^3}
$$

se dohromady vyskytne **nejvýše jedna hodnota první číslice $a$**. Základy i druhé číslice se mohou lišit. Omezení na $p$ se týká strany součinu i tehdy, když $q>p$.

**Důkaz.** Pišme $L=\log p$. Z $n\le\pi(p)$ a (6.7) máme

$$
F\ge\frac{L}{1+1/L+2.334/L^2}> L-1-\frac{1.34}{L}.
$$

Poslední nerovnost dostaneme roznásobením kladného jmenovatele. Na druhé straně z (6.6) a $n\ge\pi(p)-D$ plyne

$$
F\le\frac{L-1}{1-D(L-1)/p}< L-1+\frac{0.01}{L}.
$$

Přírůstek nad $L-1$ je nejvýše $1/(200L(1-1/(200L^2)))$. Z (1) a $L>21$ vychází $a/d>17$, neboť $1/a\le1/2$. Dále $b>\sqrt p$, takže $c>b/L>\sqrt p/L>2000$. Protože $q>ac=n=p/F>p/L>10^8$, odhad (6.6) dává

$$
\frac ec<\frac{\pi(q)}{cb}\le\frac{1+a/(cb)}{\log q-1.1}
<\frac{1+1/2000}{17}<\frac1{16}.
$$

Zde funkce $\sqrt p/\log p$ a $p/\log p$ v daném rozsahu rostou. Dosazením do (1) získáme pás platný i bez omezení na $d$,

$$
\boxed{d(L-1)-\frac{1.34d}{L}-\frac1{17}
< a < d(L-1)+\frac{0.01d}{L}+\frac1{16}.}
\tag{2}
$$

Pro celé zvolené okno všechna $a$ leží v jednom intervalu šířky nejvýše

$$
\frac16+\frac{1.35d}{\log X}+\frac1{17}+\frac1{16}
\le \frac16+\frac{1.35}{2}+\frac1{17}+\frac1{16}<1.
$$

Tím je tvrzení dokázáno. Pro libovolné pevné $d$ tedy od $X\ge\max(3\cdot10^9,\exp(2d))$ dvě různé první číslice v témže okně vyžadují u alespoň jedné dvojice více než $X/(200(\log X)^3)$ vynechání. Použili jsme růst funkce $p/(\log p)^3$. Dvě dvojice s týmž $a$ tím nejsou vyloučeny.

## 2. Ostrá mez pro oblast $a\le17d$

**Výsledek s výpočetní částí.** V této oblasti a při $D\le17$ jsou přesně dvě přípustné dvojice.

| $b$ | $p$ | $q$ | $n$ | $m$ | $r$ | $s$ | $D$ |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 10 | 73 | 37 | 21 | 12 | 0 | 0 | 0 |
| 32 | 421 | 173 | 65 | 34 | 17 | 6 | 17 |

Tedy po vyjmutí známého řešení je v této oblasti minimum přesně 17. Realizuje se vynecháním šesti prvočísel před 173 a jedenácti mezi 173 a 421. Lze přitom zachovat všechna pořadí do 73.

**Analytická část.** Pro $a\le17d$ je z (1) $F<17+1/17$. Pro $a\ge17$ to plyne přímo, pro $a\le16$ stačí $F<a+1/a\le16+1/16$. Pokud $p\ge80\,000\,000$, pak (6.6) dává

$$
F\ge p/\pi(p)\ge \log p-1.1>17.09>17+1/17.
$$

To je spor pro libovolné množství vynechání. Zbývá menší $p$, bez předepsaného limitu na $q$.

**Konečný výpočet.** [Samostatný program v C#](../experiments/SkipGap/Program.cs) ověřuje dokonce všechny poměry $a/d$ při $p\le U=80\,000\,000$ a $D\le K=17$. Označme $P_j$ prvočíslo na místě $j$. Procházíme $a,c\ge2$ s $a^2<U$ a $ac\le\pi(U)$. Z $0\le r\le K$ a prvočíselnosti $p$ plyne přesný interval základů

$$
\max\left(a+1,c+1,\left\lceil\frac{P_{ac}-c}{a}\right\rceil\right)
\le b\le
\min\left(ac,\left\lfloor\frac{P_{\min(ac+K,\pi(U))}-c}{a}\right\rfloor\right).
$$

Po kontrole prvočíselnosti $p$ se dopočítají $d,e,q,m$. Platí $n<\min(p,q)$, ostatní různosti a orientace kontroluje program. Při $q>U$ se nejdřív použije (6.6) pro průnik s $[m,m+K]$. Meze logaritmu jsou racionální. Pro $j=\lfloor\log_2(q^h)\rfloor$ leží $\log q$ mezi $j\log(2)/h$ a $(j+1)\log(2)/h$. Používáme $h=1,128$ a vnější meze pro $\log 2$. Stačí 8 členů řady $2\sum_{i\ge0}3^{-(2i+1)}/(2i+1)$ s geometrickým odhadem zbytku. Prvočíselnost velkého $q$ se ověřuje dělením, protože $\sqrt q<b<U$.

Zbývající velká pořadí se počítají sítem na podílech $\lfloor q/i\rfloor$ a celých číslech do $\lfloor\sqrt q\rfloor$. Z počátečního $S(t)=t-1$ pro každé prvočíslo $z$ odečteme pro klesající $t\ge z^2$ počet $S(\lfloor t/z\rfloor)-S(z-1)$. Tím odstraníme právě složená čísla s nejmenším prvočinitelem $z$. Po skončení je $S(q)=\pi(q)$.

Spuštění z kořene repozitáře vyžaduje .NET 10.

~~~powershell
dotnet run -c Release --project experiments/SkipGap
~~~

Při kontrolním běhu se pro $p\le2000$, $K=100$ shodovalo všech 11 šestic s přímým průchodem přes základy a prvočísla. Pro hlavní mez prošlo prvním pásem a testem prvočíselnosti $p$ celkem 5 274 297 trojic. Po předběžných filtrech a ověření obou prvočísel zbylo 28 765 trojic, z nich 97 s $q>U$. Zpřesnění intervalu ponechalo osm velkých pořadí k přesnému výpočtu. Všech osm výsledků se shodovalo s nezávislým výpočtem primecount v režimu Deleglise–Rivat.

## 3. Přesná shoda v oblasti $a\le20d$

**Výsledek s výpočetní částí.** V libovolném základu je jediným dvojciferným řešením s $a\le20d$ dvojice $73\to37$ v základu 10. Zde vyžadujeme $D=0$.

Z (1) při $a\le20d$ máme $F<20+1/20$. Pro $a\ge20$ stačí $1/a\le1/20$, pro $a\le19$ použijeme $a+1/a\le19+1/19$. Při $p\ge1\,600\,000\,000$ však z Dusartovy nerovnosti (6.6) vychází

$$
F=p/\pi(p)\ge\log p-1.1>20.09.
$$

Do 80 milionů platí kontrola z §2. Zbytek kontroluje [ExactStrip.cs](../experiments/SkipGap/ExactStrip.cs) bez omezení $a/d$ a bez dalšího omezení na $q$.

~~~powershell
dotnet run -c Release --project experiments/SkipGap -- --exact-strip
~~~

Segmentované síto vytváří po blocích prvočísla $p=P_n$ včetně přesných pořadí. V bloku pořadí $N_0<n\le N_1$ s horní mezí hodnot $H$ stačí projít $2\le a<\sqrt H$ a všechna $c\ge2$ s $N_0<ac\le N_1$, neboť $p>a^2$. První rovnost je už započtena. Základ musí být přesně $b=(P_{ac}-c)/a$. Po kontrole celočíselnosti, mezí číslic, různosti, správné orientace a $m<q$ zbylo 321 941 případů. Malá kontrola do $p=5000$ se shodla s přímým průchodem přes všechny základy ve všech 16 případech před analytickými filtry.

Podmínka (6.6) pro $m=\pi(q)$ při $h=1$ a $h=128$ z §2 ponechala postupně 401 a 57 případů. Po zkoušce prvočíselnosti $q$ dělením zůstaly tři. Všechny vylučuje (6.7), protože pro $q>2\,953\,652\,287$ a $L=\log q$ by muselo platit

$$
2\le L^2\left(\frac{mL}{q}-1-\frac1L\right)\le 2.334.
$$

Program používá celočíselné porovnání mezí pro $q(1/L+1/L^2+k/L^3)$ se $k=2,2.334$, tentokrát s $h=4096$. Nezávisle byla přesná pořadí obou konců zkontrolována pomocí primecount, u $q$ režimy Gourdon a Deleglise–Rivat.

| $b$ | $a/d$ | $p$ | $q$ | $m$ | $\pi(q)-m$ |
|---:|---:|---:|---:|---:|---:|
| 27 526 550 | 19 | 524 455 741 | 39 949 034 276 069 | 1 320 696 342 451 | −1 511 662 513 |
| 27 528 965 | 19 | 524 501 749 | 39 955 925 206 529 | 1 318 664 952 466 | 739 758 359 |
| 21 882 475 | 39/2 | 854 539 669 | 24 577 170 501 439 | 824 225 303 352 | 602 963 663 |

První dvě dvojice ukazují, že ani pro pevná $a=19,d=1$ neurčují přesná první rovnost, prvočíselnost obou konců a správná orientace znaménko druhé odchylky. Změna znaménka na diskrétní množině nezaručuje nulu.

## 4. Vztahy mezi prvními číslicemi a prvočíslem na straně součinu

Zde předpokládáme přesné dvojciferné řešení. Píšeme $n=\pi(p)$, $F=p/n$, $L=\log p$ a $z=e/c$.

**Rekonstrukce.** Nutně $1\le d<\min(a,c)$, $2\le a<\sqrt p$, $a\mid n$ a $a^2\mid ap-n$. Zbývající údaje určuje dvojice $p,a$,

$$
c=\frac na,\quad b=\frac{ap-n}{a^2},\quad
d=\left\lfloor\frac{a^2 n}{ap-n}\right\rfloor,\quad
e=n-db,\quad q=cb+a.
$$

Protože $p$ je prvočíslo, $\gcd(a,c)=\gcd(a,b)=\gcd(c,b)=1$ (u $a,b$ použijeme také prvočíselnost $q$). Dále $\gcd(a,d)=\gcd(a,e)$, neboť $e=ac-db$ a $\gcd(a,b)=1$. Po rekonstrukci je stále potřeba ověřit rozsahy číslic, různost čtyř hodnot, prvočíselnost $q$ a $\pi(q)=eb+d$.

**Determinant.** Z (1) dostaneme přesně

$$
K=ae-cd=an-dp,\qquad
\frac Kn=a-dF=z-\frac da,\qquad
z=\frac{\pi(q)-d}{q-a}.
$$

Zde $K$ značí [determinant](determinant-bound.md), nikoli rozpočet vynechání z §2. Je nenulový, protože $p\nmid an$. Platí $\gcd(K,p)=1$ a $\gcd(K,a)=\gcd(d,a)$. Nerovnost $0<z<1$ dává $(a-1)/d+1/a<F<a/d+1/a$.

**Zpřesnění pro $p>1\,600\,000\,000$.** Následující odhady jsou analytické. Podle §3 do tohoto rozsahu spadá každé případné další řešení. Platí

$$
-\frac{0.57}{L}<a-dF<\frac{0.25}{L}.
\tag{3}
$$

Skutečně $L>21$ a (6.6) dává $L-1.1\le F\le L-1$. Z (1) plyne $a/d<L$ a nejprve $a/d>L-1.6$, tedy $a\ge20$. Novým dosazením $1/a\le1/20$ dostaneme $a/d>L-1.15$ a $1/L<d/a<1.06/L$. Dále $c>b/L>\sqrt p/L>1700$ a $p/L<n<q<p^2$. Horní mez pro $q$ plyne z $q<b^2$ a $b<p$. Obě strany (6.6) pro $q$ nyní dávají

$$
\frac{0.49}{L}<\frac1{2L}-\frac1{\sqrt p}
<z<
\frac{1+1/1700}{L-\log L-1.1}<\frac{1.25}{L}.
$$

Vlevo jsme použili $d/(q-a)=d/(cb)<1/b$, vpravo $q/(q-a)<1+1/c$. Krajní odhady stačí ověřit při $L=21$, neboť $L\exp(-L/2)$ a $(\log L+1.1)/L$ pak klesají. Odečtení mezí pro $d/a$ dává (3).

**Přesné zaokrouhlení.** Z (3) a přímé kontroly pro 73 plyne u všech řešení z rozsahů §§2–4

$$
\boxed{a=\operatorname{round}\left(\frac{dp}{\pi(p)}\right),\qquad
d=\operatorname{round}\left(\frac{a\pi(p)}p\right).}
$$

Pro $p>1\,600\,000\,000$ lze vynechat i přesnou $\pi(p)$ za cenu širšího pásu. Z dolní meze (6.7) máme $F\le L-1-(L-2)/(L^2+L+2)<L-1-0.85/L$ pro $L>21$. Spolu s (3) a (6.6) to dává

$$
\boxed{L-1.13<\frac ad<L-1-\frac{0.60}{L}.}
\tag{4}
$$

Tedy $\exp(a/d+1)<p<\exp(a/d+1.13)$ a při $d\le7$ nutně $a=\lfloor d(L-1)\rfloor$. Pro $p>2\,953\,652\,287$ můžeme užít také horní mez (6.7). Stejně jako v §1 pak $F>L-1-1.34/L$, takže

$$
L-1-\frac{1.91}{L}<\frac ad<L-1-\frac{0.60}{L}.
$$

Pravidlo s dolní celou částí tedy v tomto větším rozsahu funguje také pro každé $d\le L/1.91$. Pro rostoucí $p$ dostáváme $a/d=L-1+O(1/L)$, čili $p/\exp(1+a/d)\to1$ podél jakékoli neomezené posloupnosti řešení. Její existenci tím nepředpokládáme.

## 5. Tři podmínky na $a,d,p$ připouštějí i $a>20d$

Položme $n=\pi(p)$. Z podmínek

$$
a=\operatorname{round}(dp/n),\qquad a\mid n,\qquad a^2\mid ap-n
$$

nelze odvodit $a\le20d$. Druhá podmínka už plyne ze třetí, protože $a\mid ap$. Po dosazení $c=n/a$ je třetí podmínka ekvivalentní $p\equiv c\pmod a$. Určuje celočíselnost $b=(p-c)/a$.

Oba následující příklady mají $a=21$, $d=1$, dvě prvočísla a správnou orientaci $p<q$, $n<m$. První pořadí je přesné. V obou případech $41n<2p<43n$, takže zaokrouhlení $p/n$ dává 21 bez numerické aproximace.

| Veličina | První příklad | Druhý příklad |
|---|---:|---:|
| $p$ | 3 849 012 463 | 3 848 699 177 |
| $n=\pi(p)=21c$ | 183 127 350 | 183 113 070 |
| $c$ | 8 720 350 | 8 719 670 |
| $b=(21p-n)/441$ | 182 871 053 | 182 856 167 |
| $e=n-b$ | 256 297 | 256 903 |
| $q=cb+21$ | 1 594 699 587 028 571 | 1 594 445 433 704 911 |
| $m=eb+1$ | 46 869 302 270 742 | 46 976 297 870 802 |
| $\pi(q)$ | 46 938 704 743 079 | 46 931 444 408 304 |
| $\pi(q)-m$ | +69 402 472 337 | −44 853 462 498 |

Prvočíselnost byla ověřena zkouškou dělitelů do odmocniny. Obě pořadí v každém příkladu byla ověřena pomocí primecount v režimech Gourdon a Deleglise–Rivat. V prvním příkladu by stačilo vynechat přesně 69 402 472 337 prvočísel mezi $p$ a $q$. V druhém příkladu nelze druhé pořadí získat vynecháním. Ani jeden příklad není přesným zrcadlem.

## 6. Čtvrtá podmínka a pás $20<a/d\le21$

Položme $v=\pi(q)$. Máme $bn-v=d(b^2-1)+(m-v)$. Protože $0<m,v<b^2$, platí

$$
b^2-1\mid bn-v\quad\Longleftrightarrow\quad m=v.
$$

Je přitom užitečné počítat se znaménkem rozdílu $m-v$. Například při $b=25$, $p=107$, $q=179$, $n=28$ je $v=41$, zatímco $m=76$. Pak $bn-v=659=624+35$. Už modulo $b-1=24$ nesouhlasí $v$ a $n$. Také oba příklady v §5 neprojdou tímto menším modulem. Obecně musí platit $v\equiv n\bmod (b-1)$ a $v\equiv -n\bmod(b+1)$. Při lichém $b$ mají moduly společný faktor 2, takže je pro plnou dělitelnost potřeba ještě stejná parita obou podílů $(v-n)/(b-1)$ a $(v+n)/(b+1)$.

**Rozšíření výpočetní části.** Pro $p\ge4\,100\,000\,000$ ze (4) vychází $a/d>\log(4\,100\,000\,000)-1.13>21$. Pro $1\,600\,000\,000<p\le4\,100\,000\,000$ se zopakoval průchod z §3 bez omezení na $a/d$ a bez dalšího omezení na $q$.

~~~powershell
dotnet run -c Release --project experiments/SkipGap -- --strip-21
~~~

V tomto pásu vyšlo 431 003 kandidátů před analytickými filtry. Po obou krocích (6.6) jich postupně zbylo 422 a 62, z toho dva s prvočíselným $q$. Oba vylučuje nerovnost (6.7). Nezávislé výpočty primecount pro $q$ v režimech Gourdon a Deleglise–Rivat daly následující nenulové zbytky.

| $p$ | $a/d$ | $q$ | $(bn-v)\bmod (b^2-1)$ |
|---:|---:|---:|---:|
| 2 315 463 467 | 41/2 | 155 330 161 094 201 | 3 206 440 230 |
| 3 848 699 177 | 21 | 1 594 445 433 704 911 | 44 853 462 498 |

Tím je spolu s §§2–3 vyloučen celý pás $20<a/d\le21$.

## 7. Užší interval pro $a$ z druhého pořadí bez výpočtu $\pi(q)$

Pro přesné řešení s $p>4\,100\,000\,000$ pišme opět $F=p/n$, $L=\log p$ a definujme

$$
U=\log\frac{n^3}{pd^2},\qquad f(t)=1/t+1/t^2+2/t^3,\qquad
T=dF-1/F+f(U).
$$

Pak nutně

$$
\boxed{T-1/L^3<a<T+3.5/L^3.}
$$

**Důkaz.** Položme $H=a-dF$, $s=1/(aF)$, $t=a/q$, $M=\log q$. Přesné identity z §4 a druhé pořadí dávají

$$
H(1-s-t)=\pi(q)/q-1/F,\qquad
\frac{q}{\exp U}=(1-H/a)^2\,\frac{1-s}{1-t}.
$$

První vztah plyne z $\pi(q)/q=d/a+(1-t)H$ a $d/a=1/F-sH$. Druhý používá $q-a=bc=(pn/a^2)(1-s)$. Máme $L>22$, $a>0.94L$, $F>0.95L$, $|H|<0.57/L$ podle §4. Proto $s<1.13/L^2$, $t<1/c<L/\sqrt p<0.18/L^2$ a $|H/a|<0.61/L^2$. Poslední odhad pro $t$ plyne z klesání $L^3\exp(-L/2)$ od 22. Z $|\log(1-u)|\le |u|/(1-|u|)$ vyjde $|M-U|<2.6/L^2$. Protože $q>p/L$, máme $M,U>0.85L$. Na tomto intervalu $|f'|<2/L^2$, tedy $|f(M)-f(U)|<5.2/L^4$.

Z (6.7) máme $0\le\pi(q)/q-f(M)\le0.334/M^3$ při $q>2\,953\,652\,287$. Pro zbylá $q$ máme $18<M<22$ a stejnou dolní mez. Horní mez z (6.6) po odečtení $f(M)$ a vynásobení $M^3$ dává $0.1M-0.79+1.331/(M-1.1)<1.5$. V obou případech tedy stačí horní mez $1.5/M^3$.

Nyní $a-T=H(s+t)+\pi(q)/q-f(M)+f(M)-f(U)$. První a poslední člen mají v součtu absolutních hodnot nejvýše $(0.57\cdot1.31+5.2/22)/L^3<1/L^3$, prostřední člen je nezáporný a menší než $2.5/L^3$. To dokazuje obě meze. Jestliže v intervalu není celé číslo, nastává spor pro dané $p,d$. Samotná šířka intervalu nevylučuje jednotlivé zásahy.

## 8. Dva dělitelé vzdálení o dvě a pás $21d<a\le22d$

Předpokládáme dvě různá dvojciferná prvočísla $p=ab+c$, $q=cb+a$ a $n=\pi(p)=ac=db+e$, $d\ge1$, $a>21d$. Značme $w=\pi(q)$ a $m=eb+d$. Testujeme konkrétní dvojici $b-1,b+1$ pro **tentýž základ**, v němž platí součin. Nesouvisející dělitele libovolné velikosti tím nevylučujeme. Pišme

$$
G_-=\gcd(p-q,n-w),\qquad G_+=\gcd(p+q,n+w).
$$

### Obě možnosti při průchodu testem

Protože $p\pm q=(a\pm c)(b\pm1)$ a $n\pm m=(d\pm e)(b\pm1)$,

$$
b-1\mid G_-,\quad b+1\mid G_+
\quad\Longleftrightarrow\quad
\frac{b^2-1}{\gcd(b-1,2)}\mid w-m.
$$

Platí $0<m<b^2$ a $0<w\le(q+1)/2\le b^2/2$. Pro sudé $b$ zbývá jedině $w=m$. Pro liché $b$ může navíc být $w=m-(b^2-1)/2$. Kladný posun je příliš velký, protože $w$ je celé a $m>0$.

V první možnosti položme $(D,E)=(d,e)$, ve druhé $(D,E)=(d+1/2,e-b/2)$. V obou případech $n=Db+E$, $w=Eb+D$. Platí $0<E<c$. V první větvi je $e>0$ z nesoudělnosti. Ve druhé by $E\le-1/2$ dalo $w\le D-b/2<0$, neboť $d<a/21<b/21$. Horní mez plyne z $w\le(q+1)/2\le cb$.

**Zaokrouhlení vylučuje druhou možnost.** Pro $F=p/n$ máme

$$
a-DF=E/c-D/a.
$$

Pokud $D=d+1/2$, je $a-dF>F/2-D/a>1/2$, jelikož $F\ge2p/(p+1)$, $p>22$ a $D/a\le1.5d/a<1/14$. Při $a=\operatorname{round}(dF)$ tak dvojice dělitelů vynucuje přesné zrcadlo i pro lichý základ. Samotné dvě dělitelnosti bez zaokrouhlení testujeme dále v obou větvích.

### Co přidá součin

V obou případech jsou $D(b+1)$ a $D(b-1)$ celá čísla. Platí

$$
\boxed{\begin{aligned}
G_-&=(b-1)\gcd(a-c,\,D(b+1)-a^2),\\
G_+&=(b+1)\gcd(a+c,\,a^2+D(b-1)).
\end{aligned}}
$$

Po vydělení $b-1$ zbývá $\gcd(a-c,D-E)$. Druhý argument je $D(b+1)-ac$, kde $ac\equiv a^2\bmod |a-c|$. Analogicky $D+E=ac-D(b-1)$ a $ac\equiv-a^2\bmod (a+c)$. Tím dostáváme nutné hodnoty obou celých podílů, i když ještě neznáme přesné $w$. Pro $D=d$ jsou oba podíly nesoudělné s $d$, protože $\gcd(a,c)=1$.

### Výpočet se dvěma větvemi

Pro $21d<a\le22d$ máme $a\ge22$ a z první rovnosti bez použití $w$ vychází

$$
F=\frac ad+\frac1a-\frac{e}{cd}<22+\frac1{22}.
$$

Při $p\ge11\,500\,000\,000$ by (6.6) dalo $F\ge\log p-1.1>22.06$, což je spor. Zbývající konečný interval kontroluje [GcdStrip.cs](../experiments/SkipGap/GcdStrip.cs). Spuštění z kořene repozitáře vyžaduje .NET 10 a místní build/pc/primecount.exe.

~~~powershell
dotnet run -c Release --project experiments/SkipGap -- --gcd-22
~~~

Segmentované síto znovu prochází $p=P_{ac}$ od začátku. Pro obě větve volí $s=2D$, takže $d=\lfloor s/2\rfloor$. Pro bloky s dolní mezí alespoň $80\,000\,000$ stačí vybrat číslice splňující

$$
|2a-sF|<1/4.
$$

Opravdu $q>n\ge4\,669\,382$ a (6.6) dává $E/c<w/(cb)\le(1+1/c)/(\log q-1.1)<1.5/14$. Současně $D/a<1/14$, takže stačí použít identitu pro $a-DF$. Pro blok $P_0\le p\le P_1$ s pořadími $N_0\le n\le N_1$ program použije vnější meze $P_0/N_1\le F\le P_1/N_0$. Potom projde všechna $c$ s $N_0\le ac\le N_1$, rekonstruuje základ, kontroluje číslice, orientaci skutečných pořadí a $0<w\le(q+1)/2$. Testy pro $w$ dále používají tytéž racionální odhady jako §3.

| Větev | Před odhady pro $w$ | Po (6.6) | Prvočíselné $q$ | Po (6.7) | Po přesné kontrole |
|---|---:|---:|---:|---:|---:|
| $D=d$ | 249 278 | 130 | 6 | 1 | 0 |
| $D=d+1/2$ | 13 806 | 1 | 0 | 0 | 0 |

Přímá kontrola pro $p\le10\,000$ a $d<a\le22d$ prošla všechny základy a přímo testovala kongruence pro možné hodnoty $w$ ještě před zkouškou prvočíselnosti $q$ a před odhady pro $w$. Shodlo se všech 20 pětic, včetně dvou s polovičním posunem. Celkové pořadí konce síta 519 991 125 odpovídalo výpočtu primecount.

Poslední kandidát měl $b=473\,004\,967$, $p=10\,427\,636\,809$, $q=10\,182\,630\,982\,266\,367$, $n=473\,605\,770$. Gourdon i Deleglise–Rivat daly $w=284\,194\,347\,322\,142$. Skutečné hodnoty $G_-=2$, $G_+=8$ požadované dělitele nepřipouštějí. Tím je vyloučen pás $21d<a\le22d$ i bez požadavku na zaokrouhlení.

## Co zbývá

Další přesné dvojciferné řešení by muselo mít $p>4\,100\,000\,000$ a $a>22d$. Průchod v §8 omezoval poměr, takže samotný výsledek neznamená úplné pokrytí všech poměrů do 11,5 miliardy. Po započtení výpočtu jsou tvrzení „všechna přesná dvojciferná řešení mají $a\le22d$“ a „jediným přesným dvojciferným řešením je 73 v základu 10“ ekvivalentní. Známé řešení má $a/d=7/2$. Obecná horní mez zůstává nedokázaná.
