# Geometrie zrcadel a meze pro D − A

[Interaktivní diagram](mirror-geometry.html) otevřete po stažení v prohlížeči. První dvě dvojice v základu 89 ukazují, jak se liší ověřené zrcadlo od kandidáta, který projde analytickým filtrem.

**Hlavní výsledek.** Pro známou dvojici obrácených dvojciferných prvočísel v základu $b\ge14$ s $q\le10^{18}$ určuje analytický odhad nejvýše jeden možný pár obrácených pořadí. Důkaz používá kruh o poloměru menším než ½ v rovině číslic. Zůstává nutné ověřit, že předpovězená pořadí jsou skutečná. Praktické zrychlení průchodu přes indexy využívá opačný směr a přesné meze ze síta.

## 1. Kde leží řešení

Píšeme $p<q$, $n=\pi(p)$, $m=\pi(q)$. Požadujeme čtyři různá čísla, oboustranné obrácení prvočísel a $R_b(m)=n$. Součin nevyžadujeme. Pro dvě číslice

$$
p=ab+c,\quad q=cb+a,\quad n=db+e,\quad m=eb+d.
$$

Platí $1\le a<c<b$ a $0\le d<e<b$. Jednociferné $m$ by dalo $n=m$. Při $d=0$ se nula při reverzi ztratí.

V rovině je použita stejná transformace dvakrát,

$$
B=\begin{pmatrix}b&1\\1&b\end{pmatrix},\qquad
\binom qp=B\binom ca,\qquad
\binom mn=B\binom ed.
$$

Ve směrech $(1,1)$ a $(1,-1)$ zvětšuje délky $b+1$ a $b-1$ krát. V souřadnicích součtu a rozdílu musí mít celočíselné souřadnice $(m+n)/(b+1)$ a $(m-n)/(b-1)$ stejnou paritu. Ta zajišťuje celočíselnost $e,d$ po zpětné transformaci.

Přesné řešení je průnik ve čtyřrozměrném prostoru $(q,p,m,n)$. Mřížka s bází $\operatorname{diag}(B,B)$ má objem základní buňky $(b^2-1)^2$. Druhou množinou je diskrétní graf $(q,p,\pi(q),\pi(p))$ nad dvojicemi prvočísel. Je nutné omezit mřížku na povolené číslice a zkontrolovat různost všech čtyř hodnot. Graf není hladká plocha. Analytické nerovnosti kolem něj vytvářejí oblast, ve které mohou být i falešné zásahy.

## 2. Komplexní rovina a jednoznačnost kandidáta

Pro $V=e+id$ a $W=m+in$ označme komplexně sdružené číslo pruhem. Platí

$$
W=bV+i\overline V,\qquad
V=\frac{bW-i\overline W}{b^2-1}.
$$

Zpětný převod násobí chybu nejvýše $1/(b-1)$, jak plyne z trojúhelníkové nerovnosti. Pro $x=p,q$ použijeme [Bütheho větu 2, (1.9) a (1.10)](https://arxiv.org/pdf/1511.02032#page=2) v její ověřené oblasti $2\le x\le10^{19}$,

$$
0<\operatorname{li}(x)-\pi(x)\le E(x)=\sqrt{x}\,F(\ln x),\qquad
F(t)=\frac{1.95}{t}+\frac{3.9}{t^2}+\frac{19.5}{t^3}.
$$

Střed odhadu je $s(x)=\operatorname{li}(x)-E(x)/2$. Do inverze dosadíme $W_0=s(q)+i s(p)$. Obraz $V_0$ má od hledaného bodu vzdálenost nejvýše

$$
\rho=\frac{\sqrt{E(p)^2+E(q)^2}}{2(b-1)}.
$$

**Důkaz hranice 14.** Položme $L=\ln b$. Pro $b<x<b^2$ je $t=\ln x$ mezi $L$ a $2L$. Funkce $e^{t/2}F(t)$ je konvexní, protože každý její sčítanec tvaru $e^{t/2}t^{-j}$ má kladnou druhou derivaci (jeho logaritmus má druhou derivaci $j/t^2$). Maximum tedy leží na kraji. Pro $b\ge14$ je $L>2.63$ a $\sqrt b>3.74$, takže

$$
\frac{E(x)}b\le\max\left(\frac{F(L)}{\sqrt b},F(2L)\right)
<\max\left(\frac{F(2.63)}{3.74},F(5.26)\right)<0.65.
$$

Tedy $\rho<0.65\sqrt2\cdot14/26<1/2$. Dva různé body $\mathbb Z[i]$ mají vzdálenost alespoň 1. Pokud řešení existuje, nejbližší celočíselný bod je jednoznačný. Hodnota 14 je postačující hranice, nikoli tvrzení o její optimálnosti.

**Celočíselná realizace.** [GaussianRanks.cs](../experiments/MirrorBands/GaussianRanks.cs) se vyhne zaokrouhlování komplexních čísel. Pro bezpečné meze $l\le n\le h$ a $j\le m\le k$ z [Bounds.Analytic](../src/SheldonMirror/Numbers.cs) vymezí

$$
\frac{bj-h}{b^2-1}\le e\le\frac{bk-l}{b^2-1},\qquad
\frac{bl-k}{b^2-1}\le d\le\frac{bh-j}{b^2-1}.
$$

Projde všechny celočíselné body v tomto obalu, ověří přímý obraz a omezení číslic. Funguje i pro malé základy a širší numerické intervaly. V diagramu se pro kruh používají skutečné šířky celočíselných intervalů místo $E(p),E(q)$.

### Pokus pouze ze základu

Každý průchod začal všemi dvojicemi $1\le a<c<b$. Po testu prvočíselnosti přišel na řadu geometrický filtr. Teprve pak jsme kandidáty zkontrolovali přesnými pořadími. Základy byly vybrány pro známé kladné případy.

| b | Obrácené dvojice prvočísel | Kandidáti na pořadí | Potvrzená dvojice |
|---:|---:|---:|---|
| 10 | 4 | 3 | 37 a 73 |
| 89 | 258 | 6 | 523 a 6 947 |
| 454 | 1 913 | 37 | 175 211 a 191 519 |
| 477 | 2 209 | 45 | 12 011 a 41 047 |
| 509 | 3 977 | 94 | 13 163 a 222 967 |

V soustavě 89 pro $p=2447,q=3943$ dostaneme jedinou možnost $n=362,m=538$. Skutečná pořadí jsou 363 a 547. To je konkrétní překážka čistě analytického potvrzení zrcadla pomocí těchto mezí.

## 3. Dva diskriminanty a imaginární část

Matice číslic $X=\begin{pmatrix} c&a\\ e&d\end{pmatrix}$ má determinant $K=cd-ae$ a diskriminant charakteristického polynomu $(c-d)^2+4ae>0$. V našem dvojciferném vzorku nebyl nikdy úplným čtvercem. Nepoužíváme to jako podmínku. Kvadratická forma $(cx+ay)(ex+dy)$ má naopak diskriminant vždy $K^2$, což je identita.

Skutečně záporný diskriminant získáme z geometrické otázky, jak dobře lze vektory prvočísel a indexů ztotožnit jediným násobkem. Kvadratický polynom

$$
f(z)=(q-zm)^2+(p-zn)^2
$$

pro reálné $z$ měří druhou mocninu vzdálenosti. Pro komplexní $z$ pokračujeme stejným polynomem bez absolutních hodnot. Diskriminant je $-4(qn-pm)^2$. Nula je vyloučena, protože $p\mid qn$ by znamenalo $p\mid n$ při $0<n<p$. Jeden z kořenů je

$$
z=\frac{q-ip}{m-in}=\frac{qm+pn}{m^2+n^2}+i\frac{qn-pm}{m^2+n^2}.
$$

Reálná část je nejlepší násobek ve smyslu nejmenších čtverců. Imaginární část $Y$ je orientovaná plocha rovnoběžníku dělená čtvercem délky vektoru indexů. Pro všechna zrcadla včetně delších zápisů platí

$$
D=\frac{q-p}{m-n},\quad A=\frac{q+p}{m+n},\qquad
D-A=\frac{2(qn-pm)}{m^2-n^2}=2\frac{m^2+n^2}{m^2-n^2}Y.
$$

Pro dvě číslice je navíc $qn-pm=(b^2-1)K$ a $D-A=2K/(e^2-d^2)$. Znaménko je rozebráno [samostatně](mirror-sign.md). Filtr připouští obě znaménka.

### Jednotná mez pro imaginární část

Pro $10^7\le p<q\le10^{18}$ platí $|Y|<2/5$ i bez požadavku zrcadlení. Důkaz používá jen rozložení prvočísel. Pro $x\ge10^7$ v této doméně a $L=\ln x$ nejprve platí

$$
L-1.1 < x/\pi(x) < L-1.
$$

V počátečním bodě [CheckAnchor](../experiments/MirrorBands/GapStudy.cs) ověří $16.118<L<16.119$ a $664473\le\operatorname{li}(10^7)<664919$ pomocí racionálních mezí. Odtud plyne $x/(L-1)+x/L^3<\operatorname{li}(x)<x/(L-1.1)$ v tomto bodě. Levá rezerva roste, neboť její derivace je $1/[L(L-1)^2]-1/L^3+3/L^4>0$. Pravá rezerva má derivaci $(0.1L-1.21)/[L(L-1.1)^2]>0$. Konečně $E(x)<x/L^3$, neboť $(1.95L^2+3.9L+19.5)e^{-L/2}$ od počátečního bodu klesá a je tam menší než 1. Nyní stačí dosadit Bütheho meze.

Označme $t=m/n$, $u=\ln t$, $w=p/n>15$ a $\delta=q/m-w$. Pak $Y=\delta/(2\cosh u)$. Při $\delta<0$ máme $\delta>\ln(q/p)-0.1>-0.1$. V opačném případě

$$
\delta<\ln(q/p)+0.1=u+\ln(1+\delta/w)+0.1\le u+\delta/15+0.1.
$$

Proto $Y<15(u+0.1)/(28\cosh u)<2/5$. Poslední krok plyne z $\cosh u\ge(23+14u^2)/24$ (Taylorova řada a $u^4\ge2u^2-1$). Kvadratický polynom $56(23+14u^2)/24-75(u+0.1)$ je kladný, má záporný diskriminant a kladný vedoucí koeficient.

### Co to mění na odhadu D − A

Platí přesně $D-A=\delta/\sinh(\ln t)$. Pro $r=q/p$ tak máme v téže doméně další meze

$$
\frac{\ln r-0.1}{\sinh(\ln t)}<D-A<
\frac{\ln r+0.1}{\sinh(\ln t)}.
$$

Při náhradě $\delta$ hodnotou $\ln r$ získáme odhad. U 350 případů klesl medián absolutní chyby z 0,06170 při použití $\ln r/\sinh(\ln r)$ na 0,00270 při použití $\ln r/\sinh(\ln t)$. Druhý odhad vyžaduje poměr indexů. Největší chyba dosáhla 0,4865. Proto tento vztah nelze používat jako přesnou rovnici.

## 4. Soustava rovnic a výjimečnost 37 ↔ 73

Při známých $b,c,d$ hledáme $a,e$. Jedna komplexní rovnice zachycuje obě reálné podmínky,

$$
[\pi(cb+a)-eb-d]+i[\pi(ab+c)-db-e]=0.
$$

Pro součin stačí doplnit jednu reálnou rovnici

$$
(ac-eb-d)(ac-db-e)=0.
$$

U menšího prvočísla navíc vyžadujeme, aby se jeho pořadí obrátilo zpět na větší. Pro součinová řešení je $d>0$. Větší prvočíslo má při $d=0$ pořadí dělitelné základem, zatímco $\gcd(ac,b)=1$ díky prvočíselnosti obou čísel. Menší má v takovém případě jednociferný index, který se nemůže obrátit na větší.

V rovině $(m,n)$ jde o sjednocení přímek $m=ac$ a $n=ac$. Ve čtyřech souřadnicích číslic jde o dvě kvadratické nadplochy. Pro $b=10,c=7,d=1$ dostaneme nejvýše dvě možnosti.

- **Součin patří většímu prvočíslu.** Z $ac=eb+d$ plyne $a\equiv d c^{-1}\pmod b$. Inverze existuje, protože $p=ab+c$ je prvočíslo větší než základ. Vezmeme nejmenší nezáporný zbytek a dopočítáme $e=(ac-d)/b$. Pro 7 je inverze 3. Vyjde $a=3,e=2$, tedy $p=37,q=73,n=12,m=21$. Právě $73$ je 21. prvočíslo, proto je součinová orientace **73 → 37**.
- **Součin patří menšímu prvočíslu.** Platí $0<e<c$, protože $\pi(q)\le(q+1)/2<cb$. Z $ac=db+e$ proto vychází $a=\lfloor db/c\rfloor+1$ a $e=ac-db$. Vyjde $a=2,e=4$, tedy 27 a 72. Tato čísla nejsou prvočísla.

V obou směrech ještě ověřujeme meze číslic, různost čtyř hodnot, prvočíselnost a přesné indexy. V diagramu se oba směry počítají zvlášť. Pro zadané $q\le2\,000\,000$ provede prohlížeč přesný test sítem, větší příklady zůstanou v kalkulátoru kandidáty. To je jiná úloha než hledání všech zrcadel bez součinu.

### Stačí zvolit základ a větší číslici

Zvolme $b,c$ a označme $u=\pi(cb)$. Protože $q=cb+a$ je prvočíslo a $1\le a<c$, platí

$$
u+1\le m\le u+a\le u+c-1.
$$

Mezi $cb$ a $q$ přibylo alespoň jedno prvočíslo a nejvýše tolik, o kolik se obě čísla liší. Interval je kratší než $c$ i než $b$. Z toho pro **přesné** $u$ plynou nejvýše tři návrhy na $a$.

1. Je-li $ac=m$, jediným možným násobkem $c$ je první násobek nad $u$. Dosadíme $a=\lfloor u/c\rfloor+1$ a ověříme horní mez. Pro $b=10,c=7$ je $\pi(70)=19$, tedy $a=3$. Vyjde $m=21$ a $n=12$.
2. Je-li $ac=n$, je $ac\bmod b=e=\lfloor m/b\rfloor$. Interval pro $m$ protne nejvýše dva po sobě jdoucí podíly při dělení základem. Každý určuje nanejvýš jedno $a=e c^{-1}\bmod b$. Pokud $\gcd(c,b)>1$, číslo $p=ab+c>b$ nemůže být prvočíslem. Jinak inverze existuje. Pro stejný příklad je jediný podíl 2, tedy $a=6$. Součin 42 by po obrácení dal 24, ale $67$ je 19. prvočíslo, takže tato orientace nevyhovuje.

[ProductBand](../src/SheldonMirror/ProductBand.cs) používá obě orientace ve společném stromu úloh. Jeho první číslice v uloženém pořadí patří vždy prvočíslu, jehož index má být součin. Při výpočtu přejde k uspořádání $p<q$. Levnější [výpočet ze zbytků](../src/SheldonMirror/LastDigit.cs) dostává přednost. Nová větev zpracuje nejvýše 48 dvojic $(b,c)$ na oblast. Zkusí nejprve dosavadní meze, při potřebě zpřesnění použije síto do $10^7$ nebo celočíselný obal $\pi(q)/q$. S obalem připustí až dvě hodnoty v každé orientaci. Je-li možností víc, předá celou oblast původnímu algoritmu ještě před odesláním prvního kandidáta. Meze 48 a dvě hodnoty řídí cenu výpočtu. Nemění pokrytí.

Všechny návrhy podléhají stejnému ověření prvočísel a pořadí. Dokončení oblasti se řídí stavem společné fronty. Přesné $\pi(cb)$ ve velkých základech algoritmus pro každou číslici nepočítá. Otevřená ověření zůstávají evidována zvlášť.

### Spojitá relaxace bez součinu

Po nahrazení $\pi$ funkcí $R$ eliminujeme $e$,

$$
G(a)=bR(ba+c)-R(bc+a)-(b^2-1)d=0,\qquad
e=\frac{R(bc+a)-d}{b}.
$$

Pro $R=\operatorname{li}$ má $G$ na $[1,c-1]$ kladnou derivaci $b^2/\ln(ba+c)-1/\ln(bc+a)$. Existuje tedy nejvýše jeden reálný kořen v rozsahu. Pro pravé zrcadlo platí bezpečně $-E(q)<G(a)<bE(p)$. Odtud při existenci kořene $a_0$ dostáváme

$$
a_0-\frac{E(q)\ln q}{b^2-1}< a <
a_0+\frac{bE(p)\ln p}{b^2-1}.
$$

Na úseku od $a$ ke kořeni totiž $G'(x)>(b^2-1)/\ln(bx+c)$. Pro $a<a_0$ je $bx+c<q$, pro $a>a_0$ je $bx+c\le p$. Meze vyjadřují asymetrii chyby. Pro skutečný výběr používá experiment přímou intervalovou inverzi níže.

Čistě numerické srovnání na 325 dvojciferných případech se známými $b,c,d$ dalo tyto počty správně předpovězených dvojic $(a,e)$.

| Metoda | Úspěch |
|---|---:|
| $R(x)=\operatorname{li}(x)$, obě číslice zaokrouhlené na nejbližší celé | 134 |
| Totéž, $a$ zaokrouhleno nahoru | 297 |
| $R(x)=\operatorname{li}(x)-\operatorname{li}(\sqrt{x})/2$, nejbližší celé | 324 |
| Poslední odhad, $a$ zaokrouhleno na nejbližší celé s lichým $cb+a$ | 325 |

Korekce zachycuje hlavní příspěvek druhých mocnin prvočísel. U základu 454 a $c=421,d=35$ vyjde $a\approx384.4125$ a $e\approx38.0157$. Podmínka lichosti $q$ vybírá $385$ místo $384$. Všechny výsledky jsou měření na známých nálezech, nikoli předpověď na nezávislé populaci. K odmítnutí kandidáta numerický odhad nepoužíváme.

### Proč někdy zbývá více kandidátů

[Recover](../experiments/MirrorBands/GapStudy.cs) začne intervalem $cb+1\le q\le cb+c-1$ a mezemi pro $\pi(q)$ získá všechna přípustná $e$. Pro každé z nich zná $n=db+e$. Binárním dělením vyloučí levé části, kde horní mez $\pi(ab+c)$ nedosahuje $n$, a pravé části, kde je dolní mez větší než $n$. Stačí monotónnost samotné $\pi$. U zbytku zpětně překontroluje obě meze. Pokud je dvojice skutečná, při daném $d$ je $e$ jednoznačné už proto, že rozdíl možných hodnot $q$ je menší než $b$, zatímco různé hodnoty $eb+d$ se liší nejméně o $b$.

Z 325 známých zrcadel mělo 286 jediného kandidáta, 37 dva, jedno tři a jedno čtyři. Všech 42 přebytečných možností se lišilo jen v $a$. U 41 vyšlo sudé prvočíslo větší než 2. Zbyla dvojice 57 a 75 dělitelná třemi. Platí to pro tento vzorek. Přesné ověření pořadí zůstává nezbytné.

## 5. Bezpečné meze pro algoritmus

Pro libovolnou délku položme $g_-=\max(1,j-h)$, $g_+=k-l$, $s_-=l+j$, $s_+=h+k$. Monotónnost dělení kladnými hodnotami zaručuje

$$
\frac{q-p}{g_+}-\frac{q+p}{s_-}
\le D-A\le
\frac{q-p}{g_-}-\frac{q+p}{s_+}.
$$

Tyto analytické meze slouží ke kontrole nálezů. Při vyhledávání známe naopak $m,n,q$. Pro blok 1024 pořadí menšího prvočísla známe ze síta $L\le P_n\le H$. Pravým krajem je hodnota těsně před prvním prvočíslem dalšího bloku, v posledním bloku poslední prvočíslo. Pak bez jakéhokoli předpokladu o znaménku

$$
\frac{2(qn-Hm)}{m^2-n^2}\le D-A\le\frac{2(qn-Lm)}{m^2-n^2}.
$$

Kandidát $p^*=R_b(q)$ do těchto mezí padne právě když $L\le p^*\le H$. Tato ekvivalence odstraňuje násobení velkých čísel i dělení. Pro dvě číslice je $p^*=(q\bmod b)b+\lfloor q/b\rfloor$. [ScanTwoDigits](../src/SheldonMirror/PrimeTile.cs) tak nejprve čte malou tabulku hranic a teprve při shodě náhodnou položku velkého pole. Pro interval přípustných koncových číslic $q$ používá také [skupinové přeskakování](mirror-bands.md) s bezpečně rozšířenými kraji.

Tato větev platí v blokovém průchodu, pokud $b^2$ převyšuje horní hranici aktuálního pásma. Protože $m\ge2b$ a $m<q<b^2$, jsou obě větší hodnoty dvojciferné. Platí $m=eb+d$, $n=db+e$ a $d<e$. Případ $d=0$ se zachovává. Části pokrývající hranici délek zpracuje původní algoritmus. Každý blok má jeden 32bitový posun a celá tabulka jednu koncovou zarážku. Po restartu se tabulka znovu vytvoří. Checkpoint nadále ukládá skutečný základ a další globální pořadí.

### Přeskakování celých intervalů základů bez součinu

Pro dvojici sít označme rozsahy globálních indexů $[N_0,N_1]$ a $[M_0,M_1]$. Jestliže aktuální základ $b$ splňuje $b^2>M_1$, pak pro každé budoucí $B\ge b$ s řešením platí $m=eB+d$, $n=dB+e$, $0\le d<e$ a $e\ge2$. Při $e=1$ by totiž $d=0$ a $p=2\le B$. Stačí podmínka na délku indexů, prvočísla mohou mít i více číslic.

$$
E=\lfloor M_1/b\rfloor,\quad
D=\min(E-1,\lfloor(N_1-2)/b\rfloor).
$$

Odtud $e\le E$ a $d\le D$. Z $M_0\le E(B+1)-1$ plyne $B\ge\lfloor M_0/E\rfloor$. Pro $D>0$ máme také $B\ge\lceil(N_0-E)/D\rceil$. Pokud $D=0$, musíme připustit zkrácené obrácení $n=e$. Potom $r=\min(N_1,E)$ musí splňovat $r\ge N_0$ a $P_r>b$, kde $P_r$ je prvočíslo na pozici $r$. Konečně $m-n=(e-d)(B-1)\ge B-1$, takže $B\le M_1-N_0+1$.

[BaseFloor](../src/SheldonMirror/PrimeTile.cs) zaokrouhluje skok na nejbližší přípustný základ ve stejné skupině. Při setrvání na původním základu zachová začaté pořadí. [Test](../tests/Tests/MirrorTests.cs) pro malé intervaly ověřuje přeskočené základy jak výčtem přípustných indexů, tak starým průchodem.

## 6. Kontrola a měření

[Zmrazená data](../data/mirror-gap.csv) obsahují 349 zrcadel ze služby a kontrolu 37/73. Z toho 348 má $q\le8\cdot10^9$ a další dvě byla při exportu v rozpracovaném pásmu. Snímek neprokazuje úplnost. Program ověřil všech 700 pořadí opětovným průchodem síta, prvočíselnost, obrácení a obě meze pomocí celočíselných součinů. U všech 350 vyšlo $D-A$ uvnitř mezí, ve 346 případech byla už analytická dolní mez kladná. Rozsah hodnot byl 0,02056 až 1,27273, medián 0,97943. Imaginární část ležela mezi 0,00562 a 0,36574.

U 324 z 325 dvojciferných zrcadel stačil kruh poloměru menšího než ½, medián poloměru byl 0,05033. U 37/73 v základu 10 vyšel poloměr 0,669. Přesnější rovnoběžník přesto obsahoval jediný vyhovující bod. Při zadání obou prvočísel a základu se tedy podařilo u všech 325 případů určit právě jeden pár kandidátních indexů.

### Srovnání dvou režimů produkčního jádra

Starý režim volá stejný ScanTile s vypnutou specializací. Časy v ms zahrnují průchod vybraných základů nad již vytvořenými síty. Měřilo se v pořadí starý, nový, nový, starý. V každém běhu se porovnává přesná množina i počet výsledků. Základy jdou od $\lfloor\sqrt Y\rfloor+1$ do $\lfloor3\sqrt Y\rfloor$, kde $Y$ je horní mez $q$. Krok je 61, v posledním řádku 601. Doplněny jsou všechny známé zásahy těchto pásem a základů. Ve čtvrtém řádku obě čísla sdílejí totéž síto.

| p, q v miliardách | Základů | Zásahů | 1 vlákno starý → nový | 5 vláken starý → nový |
|---|---:|---:|---|---|
| (0, 1], (1, 1.1] | 1 094 | 6 | 507, 487 → 292, 258 | 108, 103 → 54, 54 |
| (0, 1], (5, 5.1] | 2 344 | 2 | 102, 99 → 40, 33 | 20, 24 → 6, 6 |
| (2, 3], (7, 7.1] | 2 765 | 2 | 58, 63 → 31, 25 | 13, 12 → 5, 4 |
| (1, 2], (1, 2] | 150 | 1 | 93, 91 → 43, 44 | 24, 19 → 9, 9 |

Poměry součtů jednovláknových časů jsou 1,81×, 2,75×, 2,16× a 2,11×. Krátká měření na zatíženém počítači obsahují šum. Jde o čas vybrané části dvojciferného průchodu bez vytvoření sít, nikoli o odhad celkové doby hledání do $10^{11}$. Zvlášť jsou [testovány](../tests/Tests/MirrorTests.cs) posunuté indexy, konce bloků, navázání od starého checkpointu a malá nezávislá orákula.

### Měření skoků a součinové větve

V následujícím měření je $q$ v intervalu $(9,9{,}3]$ miliardy, základy od 110 171 po $\lfloor M_1/2\rfloor$ s krokem 53. Časy jsou v ms na jednom vlákně bez sestavení sít. Oba průchody používají stejný filtr bloků pořadí. Kontroluje se celé pořadí výsledků včetně dvojice 1 030 843 991 a 9 267 043 021 v prvním řádku.

| Interval pro p v miliardách | Volání bez skoků → se skoky | Bez skoků | Se skoky | Poměr součtů |
|---|---:|---|---|---:|
| (1, 1.1] | 4 003 614 → 267 881 | 265,22 a 162,86 | 242,29 a 131,38 | 1,15× |
| (9, 9.3] | 4 003 614 → 244 719 | 151,11 a 149,51 | 112,21 a 112,95 | 1,34× |

Samostatný součinový test používá čtyři pevné základy pro $10^{12}\le\max(p,q)<10^{13}$ a okolí 21 dřívějších analytických kandidátů. Po zahřátí byl medián čtyř běhů 41,61 ms původně a 42,21 ms s novou větví. Počet zpracovaných oblastí klesl z 9 309 na 8 681. Obě varianty vrátily shodně všech 21 kandidátů, které přesné ověření vyřazuje. Tento vzorek **neprokazuje časové zrychlení součinového hledání**. Zrychlení průchodu bez součinu se týká měřených výřezů.

### Reprodukce z kořene projektu

    dotnet run -c Release --project tests/Tests
    dotnet run -c Release --project experiments/MirrorBands -- --gap
    dotnet run -c Release --project experiments/MirrorBands -- --gaussian
    dotnet run -c Release --project experiments/MirrorBands -- --gap-bench
    dotnet run -c Release --project experiments/MirrorBands -- --jump-bench
    dotnet run -c Release --project experiments/MirrorBands -- --product-bench

První experiment obnoví síta až do konce posledního zastoupeného miliardového pásma. Pro rychlou kontrolu bez obnovy sít lze použít volby --gap --analytic-only. Původní pokusy jsou popsány v [teorii znaménka](mirror-sign.md).
