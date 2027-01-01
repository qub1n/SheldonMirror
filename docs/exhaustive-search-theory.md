# Jak vyhledávač prochází prostor do $10^{18}$

[Plánovač a řešič v C#](../src/SheldonMirror/Search.cs) vycházejí ze [základních vztahů](theory.md). Každá úloha obsahuje intervaly celých hodnot pro základ a číslice. Takové oblasti zde říkáme box. Filtr ho zúží, bezpečně vyloučí nebo ponechá k dalšímu dělení.

Popis domény určuje, co má plán pokrýt. [Skutečný průběh](windows.md#stav-a-export) se eviduje po úlohách. Celý rozsah dosud nebyl certifikovaně dokončen.

## 1. Doména a hranice základu

Označme $N=10^{18}$ a $M=\max(p,q)$. V [definici](../README.md) určuje součin stranu $p$. Případy $p<17$ se ověřují přímo pro $2\le b<p$, včetně možnosti $q>p$.

Pro $p\ge17$ má každé řešení $k\ge2$ nenulových číslic. První označme $a$, poslední $c$ a součin vnitřních číslic $T$. Z $aTc=\pi(p)>p/\log p$ a $p\ge ab^{k-1}$ plyne pro každou nevedoucí číslici $x$ mez $x>b/\log p$. Speciálně $q\ge cb^{k-1}>b^k/\log p$. Proto

$$
M<b^k<M\log M\le N\log N<42N.
$$

Pro celé intervaly lze bez logaritmů použít $42x>b$ a $42(b-1)^{k-1}>b^{k-1}$. Poslední podmínka vychází z horní meze $Tc\le(b-1)^{k-1}$. Poměr $(b-1)/b$ roste, takže při neúspěchu na horním kraji intervalu základů odpadá celý interval.

Protože $b^{k-1}\le N$, stačí $k\le60$. Pro $X\le M\le U$ určí celočíselné odmocniny rozsah základů ze tří nerovností

$$
X<b^k,\qquad b^k<42U,\qquad b^{k-1}\le U.
$$

Pro dvě číslice je $b\le\lfloor\sqrt{42N-1}\rfloor=6\,480\,740\,698$. Obě krajní číslice jsou nejvýše $\min(b-1,\lfloor(U-1)/b\rfloor,\lfloor\sqrt U\rfloor)$. Menší limity prvních číslic v experimentu níže platí pouze pro uvedené běhy.

## 2. Dvě číslice bez samostatného průchodu přes $e$

[Základní identity](two-digit-direct-search.md) dávají $p=ab+c$, $q=cb+a$, $n=ac=db+e$ a $m=eb+d$. Z $n\ge b$ a nesoudělnosti $ac$ se základem vychází $a,c\ge2$, $1\le d<a$ a $1\le e<c$. Nutně $a\ne c$ a $\gcd(a,c)=1$. Přímým dosazením dostáváme

$$
e=ac-db,\qquad m=b(ac-db)+d=abc-d(b^2-1).
$$

Podle [Bütheho věty 2](https://arxiv.org/pdf/1511.02032#page=2) pro $2\le x\le10^{19}$ platí

$$
0<\operatorname{li}(x)-\pi(x)\le E(x)=
\frac{\sqrt{x}}{\ln x}\left(1.95+\frac{3.9}{\ln x}+\frac{19.5}{\ln^2 x}\right).
$$

Obě orientace splňují následující nerovnosti. Ve druhém řádku dělíme základem, takže se šířka pásu zmenší na $E(q)/b$.

$$
\begin{aligned}
-E(p)&\le F_1=ac-\operatorname{li}(ab+c)\le0,\\
-E(q)/b&\le F_2=ac-db-\frac{\operatorname{li}(cb+a)-d}{b}\le0.
\end{aligned}
$$

## 3. Celočíselný pás pro pevné $a,d$

Z mezí pro $m$, číslice a [hustotu prvočísel](rank-digits.md) získá program uzavřený interval $e_{\min}\le e\le e_{\max}$. Protože $e=ac-db$, musí platit

$$
\frac{db+e_{\min}}a\le c\le\frac{db+e_{\max}}a.
$$

[Strip](../src/SheldonMirror/Numbers.cs) spočítá body v tomto pásu. Při nejvýše 32 bodech je [Search.Step](../src/SheldonMirror/Search.cs) vypíše a otestuje původní omezení. Širší oblast se může dál dělit. [Řezy podle pořadí](rank-cuts.md) používají stejnou rovnici také v opačném směru pro určení $b$.

### 3.1 Přesné počítání bodů pomocí floor-sum

Pro celočíselné $b\in[L,H]$ a afinní hranice $l(b)\le u(b)$ je počet bodů včetně hranic roven

$$
\sum_{b=L}^{H}\left(\lfloor u(b)\rfloor+\lfloor-l(b)\rfloor+1\right).
$$

Pro přímku $(Ab+V)/m$ s $m>0$ tak stačí vyhodnotit součet $\sum_{i=0}^{H-L}\lfloor(Ai+V+AL)/m\rfloor$. [Eukleidovská rekurze](https://atcoder.github.io/ac-library/master/document_en/math.html) vyžaduje $O(\log m)$ kroků. `Numbers.Sum` používá `BigInteger` a i pro záporná čísla normalizuje zbytek do $[0,m-1]$.

Nulový počet vyřadí celý interval. Jinak program půlí interval základů, dokud nezbude jediný základ. Pro něj vypíše všechna celá $c$ od $\lceil l(b)\rceil$ po $\lfloor u(b)\rfloor$. Počítání v pásu ještě nezahrnuje všechny meze číslic, které se proto testují znovu.

### 3.2 Změřený numerický prototyp

[Referenční prototyp](../experiments/two-digit/she_strip.py) používá [první inverzi](two-digit-direct-search.md) a Taylorův pás pro $F_2$. Pro odchylky $w_b,w_c$ od středu obdélníku a horní meze $M_{ij}$ absolutních hodnot druhých derivací na celém obdélníku má lineární aproximace chybu nejvýše

$$
R=M_{bb}w_b^2/2+M_{bc}w_bw_c+M_{cc}w_c^2/2.
$$

Prototyp počítá body pásu přesně, ale k odhadu jeho hranic používá plovoucí řádovou čárku. Obě měření mají $p<q$ a omezenou první číslici. Neposkytují certifikát úplnosti.

| Metrika | 10^12≤q<10^15, a≤4096 | 10^15≤q<10^18, a≤512 |
|---|---:|---:|
| Kombinace celých b v první inverzi (součet přes a,d) | 337599649 | 78861077 |
| Starý počet zkoušených e | 355478 | 64140 |
| Nový počet zkoušených e ve smyčce | 0 | 0 |
| Afinních pásů | 52943 | 1383 |
| Volání count | 159975 | 155847 |
| Body z pásů před dalšími filtry | 4190 | 5729 |
| Po obou analytických mezích a digitových filtrech | 861 | 1091 |
| Obě prvočísla | 8 | 13 |
| Čas numerické části (jeden běh, souběžně obě oblasti) | 24,28 s | 3,30 s |

Identických všech 21 prvočíselných kandidátů potvrzeno porovnáním přesných celočíselných devític s [předchozím CSV](../data/direct-two-digit-candidates.csv); přesné π(p) je v předchozím experimentu vyloučilo. Žádné nové řešení. 10 000 náhodných testů signed floor-sum a 1000 náhodných testů enumerace pásu shodně s přímým výpočtem. Časy odpovídají podmínkám běhů; neprokazují univerzální zrychlení. Druhý běh byl přibližně stejně rychlý jako starý. Počet afinních pásů a floor-sum operací je jiná metrika než počet e.

## 4. Čtyřrozměrná mřížka

Při proměnném $a$ nebo $d$ pracujeme se souřadnicemi $(b,a,c,d)$. Nejprve obě podmínky na $ac$ a $ac-bd$ omezí [lineární nerovnosti](rank-crossings.md). Na malém boxu lze zbylé body vypsat najednou.

### 4.1 Proč lze použít lineární pás

Pro funkci $F$ na boxu zvolme střed $x_0$, poloměry souřadnic $w_j$, aproximaci $f_0$ hodnoty ve středu s chybou nejvýše $r_0$ a sklony $v_j$. Pokud na celém boxu platí $|\partial_j F-v_j|\le r_j$, pak integrace po úsečce z $x_0$ do $x$ dává

$$
L(x)=f_0+\sum_j v_j(x_j-x_{0j}),\qquad |F(x)-L(x)|\le R=r_0+\sum_j r_jw_j.
$$

Z $-\Delta\le F(x)\le0$ tedy plyne $-\Delta-R\le L(x)\le R$. Pro hladká rezidua z oddílu 2 volíme $\Delta$ jako horní mez $E(p)$ nebo $E(q)/b$. Pro diskrétní $\pi$ používá implementace přímé obaly ze síta nebo z mezí pořadí a zvlášť omezuje chyby součinů.

### 4.2 Transformace a výpis

[Čtyřrozměrný výpis](lattice4.md) převádí celočíselné odchylky od středu na $(\delta b,\delta a,F,G)$, kde $F,G$ jsou lineární části obou pásů v celočíselném měřítku. Pro pevné první dvě souřadnice určí první pás interval $\delta c$. Druhý jej zúží a pro každé zbývající $\delta c$ určí interval $\delta d$. Tím zůstává zachována příslušnost k mřížce i při nejednotkovém determinantu.

Pokud výpis překročí rozpočet, program zahodí částečný seznam a rozdělí původní box. Každý vypsaný bod ještě musí projít nelineárními podmínkami a přesným ověřením.

## 5. Delší zápisy a digitové DP

Pro číslice $x_0,\dots,x_{k-1}$ v pořadí zleva platí

$$
p=\sum_i x_i b^{k-1-i},\qquad q=\sum_i x_i b^i,\qquad n=\prod_i x_i.
$$

Hornerovo schéma dá intervaly $[p_0,p_1]$ a $[q_0,q_1]$, které omezíme podle limitu. Součin číslic leží mezi $A_0$ a $A_1$. Označme dolní a horní meze pořadí funkcemi $L,H$. Monotónnost $\pi$ pak pro daný základ vyžaduje

$$
n\in I=[A_0,A_1]\cap[L(p_0),H(p_1)]\cap[b,\infty),\qquad
m\in J=[L(q_0),H(q_1)].
$$

Prázdný interval vyloučí celou oblast. Jinak pro pevný základ rozdělíme $I$ podle délky $r$ pořadí $n$. Pořadí $m$ doplníme zleva nulami na $r$ míst. Krajní číslice prvočísel musejí být nesoudělné se základem, vnitřní číslice takové omezení nemají.

### 5.1 Obrácení celého intervalu

V C# funkce [Ranks.Count](../src/SheldonMirror/Ranks.cs) počítá přípustná pořadí rekurzivně. Pro pevnou první číslici $d$ píšeme $n=db^{r-1}+u$. Potom $m=bR_{r-1}(u)+d$, přičemž zbytek $u$ obracíme na přesně $r-1$ pozicích. Interval $[j,t]$ pro $m$ se změní na $[\lceil(j-d)/b\rceil,\lfloor(t-d)/b\rfloor]$ pro obrácený zbytek. Rekurzi vyžadují jen krajní prefixy. U úplných prostředních bloků stačí spočítat čísla v $[j,t]$ s přípustným zbytkem modulo $b$.

[Referenční digitové DP v Pythonu](../experiments/general/she_rank_dp.py) drží čtyři porovnání s konci intervalů $I,J$. Při čtení $n$ zleva rozhoduje první rozdílná číslice. V obráceném zápisu nová číslice přichází na vyšší pozici, takže její nenulové porovnání přepíše starší výsledek. Každé porovnání má tři stavy. Čtyři hraniční číslice rozdělí hodnoty na nejvýše devět skupin se stejnými přechody. Pro výpočet počtu se přechody násobí velikostmi skupin.

První číslice $n$ musí být kladná, poslední smí být nula. Tak zůstane přípustné i $120\to21$ v základu 10. **Oblast odpadá jen tehdy, když počet vyjde nulový pro každou možnou délku.** Kladný výsledek ještě nezaručuje součin ani skutečná pořadí.

### 5.2 Bloková faktorizace

Nechť $A$ je součin pevných číslic a $U$ součin $s$ neznámých číslic. Pro každý přípustný prefix délky $t$ doplněného zápisu $m$ získáme obrácením jeho $t$ číslic zbytek $R$. Pak

$$
AU\equiv R\pmod{b^t},\qquad g=\gcd(A,b^t).
$$

Jestliže $g\nmid R$, prefix odpadá. Jinak po vydělení $g$ dostaneme jedinou třídu modulo $b^t/g$. Při $g=1$ a $s\le t$ může ležet v této třídě nejvýše jeden součin, protože $U<b^s$. V ostatních případech se procházejí všechny hodnoty s $AU\in I$.

[Ranks.Progression a Ranks.Factors](../src/SheldonMirror/Ranks.cs) najdou příslušnou posloupnost a všechny uspořádané rozklady do povolených číslic. Při překročení rozpočtu se původní oblast dále rozdělí. Pro tři číslice se stejnou délkou pořadí lze použít i [přímou kongruenci](theory.md#6-věta-c-trojciferný-případ-modulární-inverze).

### 5.3 Poslední číslice

Pro pevný prefix pišme $p=P_0+c$ a $n=Ac$. Musí být $A\ge2$, jinak $n<b$. Funkce

$$
f(c)=Ac-\pi(P_0+c)
$$

vzroste mezi sousedními hodnotami o $A$ nebo $A-1$. Má tedy nejvýše jeden celočíselný kořen. V dosahu síta lze použít přesnou bisekci. Pro jiné pozice se uplatňují [meze hustoty](rank-digits.md), pro poslední dvě a tři číslice také [tabulky součinů](rank-tables.md) a [společné meze](rank-crossings.md).

### 5.4 Dělení oblastí

Pokud filtry neurčí malý úplný seznam kandidátů, program rozdělí některý interval $[l,h]$ na $[l,s]$ a $[s+1,h]$, kde $s=\lfloor(l+h)/2\rfloor$. Obě části jsou menší a disjunktní. Konečnost tohoto postupu nezaručuje přijatelný čas pro celý plán. Priorita mění jen pořadí práce.

## 6. Numerické meze a přesné ověření

Pro $t=\log x>0$ použijeme konvergentní řadu

$$
\operatorname{li}(x)=\gamma+\log t+\sum_{j\ge1}u_j,\qquad
u_j=\frac{t^j}{j\,j!}.
$$

Protože $u_{j+1}/u_j=tj/(j+1)^2<t/(j+1)$, je kladný zbytek po $J$ členech nejvýše $u_{J+1}/(1-t/(J+2))$, jakmile $t<J+2$. V intervalové aritmetice dosazujeme do horní meze horní kraj intervalu pro $t$.

[Implementace mezí](../src/SheldonMirror/Numbers.cs) používá pevné měřítko $2^{128}$ a celočíselné zaokrouhlování směrem ven. Využívá $0<\gamma<1$ a pro poměr pod $1/2$ omezí zbytek dvojnásobkem dalšího členu. [Meze hustoty](rank-digits.md) popisují i zaokrouhlení v uložených úsecích.

[Ověření kandidátů](../src/SheldonMirror/Verifier.cs) počítá přesná pořadí malým sítem nebo přes `primecount`. Neověřený kandidát zůstává otevřený. [Specifikace a testy](search-application-spec.md) uvádějí podmínky dokončení.
