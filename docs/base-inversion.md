# Jak získat základ ze součinu a z číslic pořadí

Pro dvojici $73\to37$ lze základ 10 dopočítat z pořadí i ze samotných číslic. [Řezy v C#](rank-cuts.md) využívají intervalovou verzi níže uvedených vztahů. U [oken pořadí](mirror-windows.md) stačí přesné hodnoty ze síta na krajích bloků.

Vždy píšeme $p=P_n$ pro prvočíslo na straně součinu, $q=P_m$ pro jeho obraz, $P_j$ je $j$-té prvočíslo. Čtyři hodnoty mají být navzájem různé. Při dvou číslicích používáme

$$
p=ab+c,\qquad q=cb+a,\qquad n=ac=db+e,\qquad m=eb+d.
$$

Stejně jako v [přenosu po hyperbole](mirror-transfer.md) neřadíme prvočísla podle velikosti. V řešení je $n\ge b$ (jinak $m=n$), tedy $a,c\ge2$ a $1\le d<\min(a,c)$. Obě prvočísla jsou větší než $b$, takže $\gcd(a,b)=\gcd(c,b)=\gcd(a,c)=1$. Odtud $e>0$. Navíc $m=\pi(q)\le(q+1)/2\le cb$, takže $e<c$. Pořadí prvočísel vyžaduje $\operatorname{sgn}(a-c)=\operatorname{sgn}(d-e)$.

| Co známe | Co lze určit | Co ještě chybí |
|---|---|---|
| $n$ a přístup k $P_n$ | Všechny báze s odpovídajícím součinem, i pro delší zápisy | Druhé prvočíslo a jeho pořadí |
| $p,q,n$ | Nejvýše jedna dvojciferná báze, přesné půlení bez rozkladu | Skutečná pořadí, pokud jsou vstupy jen návrhy |
| $d$ a interval $E$ pro $e$ | Pás možných $(a,c,b)$ bez vstupního $n$ | Výběr řezu a kontrola bodů |
| $a,c,d$ a přesná $\pi$ | Nejvýše jedna báze ze strany $q$ i bez výpočtu $P_{ac}$ | Zejména $\pi(p)=ac$ a prvočíselnost |

## 1. Když je dáno pořadí

Pro známé $n$ zjistíme $p=P_n$. Pro každé $c\mid n$ je ve dvou číslicích nutně

$$
a=n/c,\qquad p\equiv c\pmod a,\qquad b=(p-c)/a.
$$

Ponecháme jen celá $\max(a,c)<b\le n$. Podmínky jsou pro zápis $p$ se součinem $n$ a $n\ge b$ i postačující. Pokud chceme navíc obě prvočísla, stačí rozdělovat celé prvočíselné mocniny v $n$ mezi $a$ a $c$ díky $\gcd(a,c)=1$.

Pro **tři a více číslic** totéž $c\mid n$ určuje druhý seznam dělitelů. Stačí vypsat

$$
b\mid (p-c),\quad c<b\le n,\quad b^2\le p,\qquad
P_b^{\rm dig}((p-c)/b)=n/c,
$$

kde $P_b^{\rm dig}$ označuje součin číslic. Důkaz plyne z dělení $p$ se zbytkem $c$. Po odebrání poslední číslice musí zbýt právě požadovaný součin. Naopak připsáním $c$ získáme původní číslo. Tím pokryjeme všechny délky bez předpokladu o délce $m$ nebo o nulách na konci $n$. Poté se přímo ověří $q=R_b(p)$, $m=R_b(n)$, prvočíselnost, obě pořadí, různost a limit.

Pro $n=21,\ P_{21}=73$ přežije **ve všech délkách dohromady** pouze $b=10$. V delší větvi je $b\le8$. Při $c=1$ jsou možné báze $2,3,4,6,8$, ale žádný prefix nemá součin 21. Při $c=3$ jsou možné $5,7$ a prefixy mají součiny 8 a 3. Při $c=7$ nepřipadá v úvahu ani 8 a $c=21$ už je příliš velké. Po obrácení orientace je $P_{12}=37$. Součin 12 s $b\le12$ dá pouze $37=[3,4]_{11}$, ale $12=[1,1]_{11}$ se obrací samo na sebe.

Výčet dělitelů počítá s cenou rozkladu a s dostupností $P_n$. Sám nevybírá nadějná $n$ z celého rozsahu.

## 2. Známá dvojice bez faktorizace

Při známých $p,q,n$ použijeme inverzní matici z [geometrie zrcadel](mirror-geometry.md). Pro reálné $x>1$ definujeme

$$
A(x)=\frac{xp-q}{x^2-1},\qquad C(x)=\frac{xq-p}{x^2-1}.
$$

Položme $M=\max(p,q),\ S=\min(p,q)$. Každá hledaná dvojciferná báze splňuje

$$
\max(\lfloor\sqrt M\rfloor,\lfloor 2M/S\rfloor)+1
\le b\le\min(n,\lfloor(S-2)/2\rfloor).
$$

Skutečně $S\ge2b+2$ a $M<b^2$, odkud $bS>2M$. V celém intervalu jsou $A,C$ kladné a přísně klesají. Například

$$
A'(x)=\frac{2xq-p(x^2+1)}{(x^2-1)^2}<0
$$

díky $xp>2q$. Obdobně pro $C$. Proto součin $A(x)C(x)$ protne $n$ nejvýše jednou. Půlíme podle znaménka

$$
H(x)=(xp-q)(xq-p)-n(x^2-1)^2.
$$

Stačí monotonie podílu, samotný polynom ji pro test znaménka nepotřebuje. Na prvním celém $x$ s $H(x)\le0$ vyžadujeme rovnost a přímo překontrolujeme obě číslice, součin i obrácení. Bez takového $x$ řešení chybí. Pro $73,37,21$ vyjde interval $[9,17]$ a $H(9),H(10),H(11)$ postupně $26800,0,-46556$.

Levná kontrola pro libovolné délky $k$ prvočísel a $r$ pořadí $n$ plyne z dosazení $b\equiv 1,-1$ do zápisu čísla a jeho reverze.

$$
b-1\mid\gcd(|p-q|,|n-m|),\qquad
b+1\mid\gcd(|p-(-1)^{k-1}q|,|n-(-1)^{r-1}m|).
$$

I při zkráceném obrácení počítáme $r$ podle $n$. Pro kontrolní dvojici jsou obě hodnoty gcd rovny 9 a 11. Už $b+1\mid11$ dává $b=10$. Tato zkratka využívá známé $m$, takže při hledání z neúplných údajů obvykle není k dispozici.

## 3. Výběr ze samotných číslic pořadí

Zadáme $d$ a $e\in[E_0,E_1]$ s $E_0\ge1$. Hodnoty $p,q,n,m,b$ jsou neznámé. Inverzi $P_{db+e}$ při každé změně základu lze vynechat.

**Počáteční meze pro $p,q\le N\le10^{18}$.** Použijeme $\pi(x)>x/42$ z [mezí domény](exhaustive-search-theory.md), pro $2\le x<17$ stačí $\pi(x)\ge1$. Z $ab/42<n<(d+1)b$, $cb/42<m<(e+1)b$ a $ac>ab/42$ dostaneme

$$
a<42(d+1),\qquad c<42(E_1+1),\qquad b<42c<1764(E_1+1).
$$

Navíc $a,c\le\lfloor\sqrt N\rfloor$ a $b^2<42N$. Pro $d=2,e=1$ tak už na začátku stačí $b<3528$ i při limitu $10^{18}$.

**Zúžení obou číslic.** Máme-li intervaly $A,C,B,E$ pro $a,c,b,e$, protneme $B$ s

$$
\left[\left\lceil\frac{A_0 C_0-E_1}{d}\right\rceil,
      \left\lfloor\frac{A_1 C_1-E_0}{d}\right\rfloor\right].
$$

Doplníme hranice číslic a omezení $p,q\le N$. Z nových krajů pro $ab+c,cb+a$ získáme obaly hustot $u=\pi(p)/p,\ v=\pi(q)/q$. Použijeme [odvozené identity pro číslice](rank-digits.md)

$$
d=au+\frac q{b^2-1}(u-v),\quad
e=cv+\frac p{b^2-1}(v-u),\quad
\frac cb=\frac{u}{1-u/a}.
$$

Obě váhy u rozdílů leží v $[0,1]$. Například pro $u\in[L,H],v\in[J,K]$ vyžadujeme
$aL+\min(0,L-K)\le d\le aH+\max(0,H-J)$.
Stejně zpětně omezíme $c$ a $E$. Poslední identita zúží $b,c$. Používáme přímo celočíselné funkce Density, Pair a Product z [RankDigits.cs](../src/SheldonMirror/RankDigits.cs). Kroky opakujeme do ustálení nebo vyprázdnění některého intervalu. Každá změna zmenší konečný celočíselný interval. Monotonii $\pi(x)/x$ nepředpokládáme.

**Eliminace $b$.** Pro přesné $e$ zůstává jediná kongruence

$$
ac\equiv e\pmod d,\qquad b=(ac-e)/d.
$$

Pro dané $a$ musí $g=\gcd(a,d)$ dělit $e$. Potom $c\equiv(e/g)(a/g)^{-1}\pmod{d/g}$, při modulu 1 je přípustná každá hodnota. Je také možné zaměnit úlohu obou číslic. V experimentu volíme kratší interval pro $i$ z dvojice $a,c$, druhou číslici označíme $j$. Pro obecné $E$ má stejná podmínka tvar

$$
\frac{ij-E_1}{d}\le b\le\frac{ij-E_0}{d}.
$$

Při $E_1-E_0<d$ připadá na $j$ nejvýše jeden základ. Funkce Strip.Points počítá body přes [celočíselné součty podlah](exhaustive-search-theory.md) a vynechá celé prázdné úseky $j$. Neprochází rozsah $b$ ani číslice $e$. Ověříme průnik s $B$, platnost číslic, limit, orientaci, prvočíselnost a pořadí.

**Příklad s velkými čísly.** Z pouhých $d=1\,000\,000,\ e=2\,000\,000$ vyšlo $a=38\,247\,168$, $c\in\{77\,918\,597,77\,918\,598\}$ a $2\,980\,165\,668\le b\le2\,980\,165\,706$. Zbytky $ac$ modulo milion jsou $783\,296$ a $30\,464$. Potřebujeme nulu. Celý řez odpadá.

Naopak pro $d=2,e=16\,472$ vyjde $a=37$ a $460\,530\le c\le460\,531$. Z kongruence musí být $c$ sudé, čímž dostaneme $b=8\,511\,569$. Dostaneme prvočísla $p=315\,388\,583$ a $q=3\,919\,832\,871\,607$, avšak $\pi(p)=17\,039\,842$ místo $ac=17\,039\,610$ podle [dřívějšího přesného výpočtu](../data/direct-two-digit-candidates.csv).

## 4. Přesná inverze při neznámém $e$

Pro dané $a,c,d$ můžeme úplně vynechat výpočet $P_{ac}$. Podmínka $1\le e=ac-db<c$ omezí základ na

$$
\max\left(a+1,c+1,\left\lceil\frac{ac-c+1}{d}\right\rceil\right)
\le b\le\left\lfloor\frac{ac-1}{d}\right\rfloor.
$$

Případně protneme s pásem pro $E$ a limitem pro obě prvočísla. Na výsledném intervalu definujeme

$$
G(b)=b(ac-db)+d-\pi(cb+a).
$$

**Věta.** V tomto intervalu je nejvýše jeden celočíselný základ s $G(b)=0$, a to i bez podmínky prvočíselnosti a bez $\pi(p)=ac$.

**Důkaz.** Při přechodu z $b$ na $b+1$ je přírůstek první části $e-d(b+1)<0$, protože $e<c<b$ a $d\ge1$. Odečítaná $\pi$ neklesá. Proto $G$ přísně klesá. Na intervalu s $w>0$ celými čísly stačí nejvýše $\lceil\log_2 w\rceil+1$ dotazů na $\pi$ včetně kontroly rovnosti. Přeskočení nuly je běžné. S intervalovým odhadem pořadí smíme odříznout stranu pouze při doloženém znaménku.

Při $a=7,c=3,d=2$ splní interval rovnou jen $b=10$. Máme $G(10)=12-\pi(37)=0$ a $\pi(73)=21$. V opačném směru je příkladem $a=31,c=35,d=30$. Vyjde $b=36,e=5$, $p=1151,q=1291$ a $\pi(q)=210=5\cdot36+30$. Obě čísla jsou prvočísla, ale $\pi(1151)=190\ne1085$. Samotná inverze druhé strany tedy nestačí.

Tento řez zná součin díky $a,c$. Je užitečný zejména při dostupnosti přesné $\pi(q)$ nebo při kontrole mezikandidátů. Počet dotazů nezahrnuje cenu vyhledání vhodných $a,c,d$. Při širokém $E$ má experiment přesnou větev jen do meze síta $10^7$. Požadavek mimo tento rozsah končí výjimkou, nikoli výrokem o neexistenci.

## 5. Co bylo ověřeno

[Samostatný experiment v C#](../experiments/BaseInversion/Program.cs) a [inverze](../experiments/BaseInversion/Inverse.cs) se spouštějí z kořene projektu. Nepoužívají frontu služby a nic nezapisují do evidence pokrytí.

~~~powershell
dotnet run -c Release --project experiments/BaseInversion
python experiments/general/she_full_oracle.py 5000
~~~

Malé orákulum v C# určuje prvočísla zkušebním dělením a porovnává celé množiny s přímým výpočtem přes základy. Pro inverzi používáme existující síto. Větší výpočty používají celočíselné obaly pořadí a násobení s kontrolou přetečení, pro polynom $H$ a součty podlah BigInteger.

## Jak přenést meze do sousedního okna

Pro známé $\pi(L)$ a $\pi(H)$ a $L\le x\le H$ platí

$$
\max(\pi(L),\pi(H)-(H-x))\le\pi(x)\le
\min(\pi(H),\pi(L)+x-L).
$$

Mezi sousedními celými čísly se pořadí zvýší nejvýše o jednu. Pokud máme pro přírůstky přesnější meze, použijeme je z obou stran a výsledky protneme. Obráceně pro indexy $i\le j\le k$ leží $P_j$ mezi $P_i$ a $P_k$. Proto stačí pro prázdné okno přečíst pouze jeho kraje.

[Referenční program](../experiments/BaseInversion) odděluje výběr číslic (`--select`), výběr podle maxima (`--maximum`), přenos mezí mezi okny (`--increments`, `--long-transfer`) a výpočet přes podíly a sdílené součty (`--quotients`, `--shared`). Tyto pokusy nejsou součástí plánovače služby.
