# Přenos od 73 a 37 přes skutečná pořadí prvočísel

Použijeme [matici zrcadlení](mirror-geometry.md) a [přenos po hyperbole](mirror-transfer.md). Orientaci určuje součin. Píšeme

$$
p=ab+c,\qquad q=cb+a,\qquad n=ac=db+e,\qquad m=eb+d.
$$

Pro řešení jsou $p,q$ prvočísla, $\pi(p)=n,\ \pi(q)=m$ a všechny čtyři hodnoty jsou různé. Nemůže být $n<b$, jinak $m=n$. Proto $a,c\ge2$, $d\ge1$. Obě prvočísla jsou větší než $b$, tedy $\gcd(b,a)=\gcd(b,c)=1$ a $e\ne0$. Pro pořadí platí $p<q\iff n<m$, součin se při výměně $p,q$ nemění. Žádné tvrzení níže nepředpokládá, která orientace vyhoví.

## 1. Spojitá cesta přes prvočíselné mezery

Označme $P_j$ prvočíslo na místě $j$. Místo aproximace pořadí pomocí logaritmu spojme sousední body $(j,P_j)$ úsečkami,

$$
H(j+t)=P_j+t(P_{j+1}-P_j),\qquad 0\le t\le1.
$$

Pro pevnou první číslici pořadí $d$ a reálné $b,e$ vezměme

$$
n=db+e,\quad m=be+d,\quad p=H(n),\quad q=H(m),
$$

$$
a=\frac{bp-q}{b^2-1},\qquad c=\frac{bq-p}{b^2-1},\qquad
F(b,e)=ac-n.
$$

V celočíselných uzlech pořadí jsou obě prvočísla přesná. Mezi uzly má význam jen interpolace. Pro platné celé číslice a základ je nula $F$ při splnění různosti ekvivalentní řešení. Východisko dává $H(21)=73,\ H(12)=37,\ (a,c)=(7,3)$.

Uvažujme interval s $2\le a,c\le b-1$.

Při pevném $b$ porovnejme dva body $e_2>e_1$ a pišme $\Delta x=x_2-x_1$. Rozklad $\Delta(ac)=c_1\Delta a+a_2\Delta c$ dává

$$
(b^2-1)\Delta(ac)=(bc_1-a_2)\Delta p+(ba_2-c_1)\Delta q.
$$

Při $2\le a_i,c_i\le b-1$ jsou oba koeficienty alespoň $b+1$. Sklony $H$ jsou aspoň $1$, a tak $\Delta q\ge b\Delta e$. Odtud $\Delta(ac)>\Delta e=\Delta n$. Na každém intervalu s $2\le a,c\le b-1$ je tedy $F$ přísně rostoucí. Existence kořene ani jeho celočíselnost z toho neplyne.

## 2. Pořadí uvnitř bloku

Pro $tb\ge 2$ při známém pořadí na začátku bloku zbývá spočítat přírůstek do $tb+j$. V tomto úseku je nejvýše $\lceil j/2\rceil$ možných prvočísel. Je-li poslední bod prvočíslem, je přírůstek alespoň jedna. Pro konkrétní dvojici lze z přírůstků určit obě pořadí. Jejich rozdíl by sám ponechal společný posun, jak ukazuje [příklad v základu 30](mirror-sieve.md).

Pro pevné $b$ a $1\le t,j<b$ označme
$$
A_t=\pi(tb),\qquad F_t=\left\lfloor\frac{A_t}{b}+\frac12\right\rfloor,\qquad
R_t=A_t-bF_t,\qquad U_t(j)=\pi(tb+j)-A_t.
$$
Zde $R_t$ znamená zbytek po zaokrouhlení. Pro obrácení číslic dále používáme zápis $R_b(n)$ s argumentem.

**Věta bez horní hranice na bázi.** Pro každé dvojciferné řešení platí
$$
\boxed{d=F_a,\qquad e=F_c,\qquad ac=bF_a+F_c.}
\tag{19}
$$
K tomu je nutné a při splnění (19) pro shodu pořadí stačí
$$
\boxed{U_a(c)=F_c-R_a,\qquad U_c(a)=F_a-R_c.}
\tag{20}
$$

Opravdu, $d,e\ge1$ a obě pořadí jsou nejvýše $b^2/2$, protože prvočísla jsou menší než $b^2$ a kromě 2 lichá. Proto $d,e\le b/2$. Oba konce jsou prvočísla větší než $b$, tedy $1\le U_t(j)\le\lceil j/2\rceil\le b/2$ pro $(t,j)=(a,c),(c,a)$. Z rovností $A_a-bd=e-U_a(c)$ a $A_c-be=d-U_c(a)$ jsou oba rozdíly v otevřeném intervalu $(-b/2,b/2)$. Zaokrouhlení je jednoznačné i v sudé bázi. Obrácený směr (20) plyne sečtením.

### Co z toho plyne pro různé bloky

* **Při pevném $a$** připouští už (19) nejvýše jedno $c$. Funkce $F$ je neklesající a v jednom kroku se zvýší nejvýše o 1, neboť $A_{t+1}-A_t\le b$. Proto $ac-F_c$ roste s $c$ přísně pro $a\ge2$.
* **Při pevném $c$** je přípustné nejvýše jedno $a$, dokonce přímo $a\equiv c^{-1}F_c\pmod b$. Inverze existuje díky prvočíselnosti $p=ab+c$. Nutně také $\gcd(F_c,b)=1$, protože $\gcd(a,b)=1$ plyne z prvočíselnosti $q$.

## 3. Kandidáti podle začátků bloků

Kandidáty jsou zde body splňující (19), prvočíselnost obou konců, číslicové podmínky a obě nutné meze pro počet lichých míst v bloku
$$
1\le F_c-R_a\le\lceil c/2\rceil,\qquad
1\le F_a-R_c\le\lceil a/2\rceil
\tag{23}
$$
Meze vyjadřují nutné podmínky na oba přírůstky. Mohou ponechat více bodů.

[Referenční výpočet](../experiments/PrimeRankTransfer/README.md) zkouší podmínky na začátcích bloků. [LocalPairs](../src/SheldonMirror/LocalPairs.cs) u delších zápisů zužuje součin pomocí společných mezí pro celý blok. Podrobnosti a měření uvádí [popis lokálních mezí](local-bands.md).
