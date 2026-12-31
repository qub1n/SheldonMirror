# Kolik prvočísel může překřížit zrcadlení

Při pohybu po hyperbole $ac=n$ sledujeme hodnotu $x=ba+c$. Pro $1\le a,c<b$ roste s $a$, protože derivace $ba+n/a$ je $b-c/a>0$. Od menší hodnoty $A$ k větší $B$ tak jednou překřížíme každou hladinu $ba+c=k$ pro $A<k\le B$. Počet prvočíselných hladin je $D=\pi(B)-\pi(A)$. Výchozí bod nezapočítáváme.

Jak daleko je třeba pokračovat v sítu, abychom vyloučili obrácená pořadí? Následující lemma omezuje chybu částečného síta počtem bodů mezi dvěma rovnoběžkami v **rovině činitelů**. Po výpočtu částečného síta už k této mezi nepotřebujeme seznam dalších prvočísel.

## Lemma o mezích pro počet překřížení

Nechť $2\le z\le A<B$ jsou celá čísla. Označme $S_z$ počet čísel v $(A,B]$, která nemají prvočinitele do $z$ včetně. Zvolme celé $W\ge 1$ se všemi prvočiniteli nejvýše $z$. Položme

$$
h=z+1,\qquad L=\lfloor\sqrt{4A}\rfloor,\qquad H=h+\lfloor B/h\rfloor.
$$

Pro celé $t$ definujme počet mřížových bodů

$$
F(t)=\#\{(r,s)\in\mathbb Z^2:h\le r\le s,\ r+s\le t,\ \gcd(rs,W)=1\}.
$$

Potom pro $E=F(H)-F(L)$ platí

$$
\boxed{\max(0,S_z-E)\le D\le S_z.}
$$

**Důkaz.** Každé prvočíslo v intervalu je větší než $z$ a přežije. Každému přeživšímu složenému číslu přiřaďme jeho nejmenší prvočinitel $r$ a podíl $s$. Platí $h\le r\le s$ a $\gcd(rs,W)=1$. Různá čísla dostanou různé dvojice, protože součin dvojici zpětně přiřadí původní číslo.

Dolní přímku určuje $(r+s)^2\ge 4rs>4A$, tedy $r+s>L$. Pro horní přímku využijeme

$$
0\le(r-h)(s-h)=rs-h(r+s)+h^2\le B-h(r+s)+h^2.
$$

Odtud $r+s\le H$. Protože $H=\lfloor h+B/h\rfloor\ge\lfloor2\sqrt B\rfloor\ge L$, rozdíl $F(H)-F(L)$ počítá právě body v pásu. Složených čísel přežije nejvýše tolik. Důkaz zahrnuje čtverce i součiny více než dvou prvočísel. $\square$

## Důsledek pro zrcadlení pořadí

Obrácení číslic v základu $b\ge2$ zachovává zbytek modulo $b-1$, protože $b\equiv1\pmod{b-1}$. Platí to pro všechny délky i při ztrátě nul. Jsou-li $A<B$ prvočísla a jejich pořadí se obracejí, pak $D=j(b-1)$ s kladným celým $j$. Nutně

$$
\max\left(1,\left\lceil\frac{S_z-E}{b-1}\right\rceil\right)
\le j\le\left\lfloor\frac{S_z}{b-1}\right\rfloor.
$$

Prázdný interval vyloučí zrcadlení. Pro $E<b-1$ zbývá nejvýše jeden kandidát. V tom případě musí být počet přeživších složených čísel přesně $S_z\bmod(b-1)$, pokud se pořadí opravdu obracejí. Jediný kandidát sám o sobě nepotvrzuje ani dělitelnost skutečného rozdílu, ani obě absolutní pořadí, ani součin číslic.

## Výpočet bez průchodu pásu

Vezmeme $U=\{u\in[h,h+W-1]:\gcd(u,W)=1\}$. Každý přípustný činitel má jediný zápis $u+iW$ s $u\in U$ a celým $i\ge0$. Pro každou **uspořádanou** dvojici $u,v\in U$ položíme $k=\lfloor(t-u-v)/W\rfloor$. Pro $k\ge0$ přičteme $(k+1)(k+2)/2$ možností pro $i+j\le k$, jinak nulu. Tím získáme počet $P$ bez podmínky $r\le s$.

Na diagonále je $Q=\sum_{u\in U}\max(0,1+\lfloor(t-2u)/(2W)\rfloor)$ bodů. Proto $F(t)=(P+Q)/2$. Při pevném $W$ je počet členů nezávislý na délce intervalu. Samotné $S_z$ musíme stále získat. Zrychlení proti úplnému sítu zde netvrdíme.

## Příklady

Poslední sloupec je samostatná kontrola dokončeným sítem. V mezích pro $j$ se nepoužívá.

| Základ | Interval $(A,B]$ | $z$ | $W$ | $S_z$ | $E$ | Přípustná $j$ | Skutečné $D$ |
|---:|:---|---:|---:|---:|---:|:---:|---:|
| 10 | (37, 73] | 3 | 6 | 12 | 7 | 1 | 9 |
| 89 | (2447, 3943] | 53 | 30 | 187 | 4 | žádné | 184 |
| 5909 | (1897139, 2068471] | 1300 | 30 | 12046 | 1108 | 2 | 11816 |
| 103354 | (10419734971, 10486501009] | 100000 | 210 | 2904713 | 83791 | 28 | 2893884 |
| 103354 | (10408159211, 10474925249] | 102300 | 30 | 2893496 | 166 | žádné | 2893481 |

V bázi 89 leží $D$ mezi 183 a 187. Žádný násobek 88 tam není. Ve čtvrtém řádku máme $L=204154$, $H=204864$, $F(L)=225824$ a $F(H)=309615$. Zůstává jediný možný násobek $28\cdot103353=2893884$. Poslední dva řádky mají stejnou délku intervalu i stejný základ. Přesto se skutečné počty liší o 403. V posledním řádku už horní mez leží pod $28\cdot103353$ a dolní nad $27\cdot103353$.

### Kontrola poslední přímky

Ve čtvrtém řádku je posledním prvočíslem do $\sqrt B$ číslo $r=102397$. Jeho násobky v číslicové mřížce splňují $c\equiv-957a\pmod r$, protože $103354=r+957$. Po menších dělitelích zbývá na této přímce vyškrtnout tři body.

| Druhý činitel $s$ | $rs$ | Číslice $(a,c)$ |
|---:|---:|---:|
| 102397 | 10485145609 | (101448, 89017) |
| 102407 | 10486169579 | (101458, 79447) |
| 102409 | 10486374373 | (101460, 77533) |

Stačí vzít $r\le s\le\lfloor B/r\rfloor=102410$. Menší $s$ už mělo menší prvočinitel. V uvedeném rozsahu přežijí právě prvočíselná $s$, protože $s<r^2$. Tyto tři zásahy ilustrují dokončení síta. Lemma je nepotřebuje.

## Reprodukce tabulky

Referenční výpočet v Pythonu 3 používá pouze celá čísla. Pro kontrolu malých případů lze porovnat funkci F s přímým výčtem dvojic. Největší interval má 66 766 038 míst.

~~~python
from math import gcd, isqrt

def F(t, z, w):
    U = [u for u in range(z+1, z+w+1) if gcd(u, w) == 1]
    P = Q = 0
    for u in U:
        Q += max(0, 1 + (t-2*u)//(2*w))
        for v in U:
            k = (t-u-v)//w
            if k >= 0:
                P += (k+1)*(k+2)//2
    return (P+Q)//2

def sieve(A, B, z):
    small = bytearray([1])*(z+1)
    live = bytearray([1])*(B-A)
    for r in range(2, z+1):
        if not small[r]:
            continue
        if r*r <= z:
            small[r*r::r] = bytes(1 + (z-r*r)//r)
        i = (-A-1) % r
        live[i::r] = bytes(1 + (B-A-1-i)//r)
    return live.count(1)

cases = [
    (10, 37, 73, 3, 6),
    (89, 2447, 3943, 53, 30),
    (5909, 1897139, 2068471, 1300, 30),
    (103354, 10419734971, 10486501009, 100000, 210),
    (103354, 10408159211, 10474925249, 102300, 30),
]
for b,A,B,z,w in cases:
    assert B == (A % b)*b + A//b and A < B < b*b
    assert isqrt(B) <= A
    S = sieve(A, B, z)
    E = F(z+1+B//(z+1), z, w) - F(isqrt(4*A), z, w)
    lo, hi = max(1, (S-E+b-2)//(b-1)), S//(b-1)
    D = sieve(A, B, isqrt(B))
    assert S-E <= D <= S
    print(b, S, E, list(range(lo, hi+1)), D)
~~~

### Rozsah výsledku

[Dva protipříklady pro umělá pořadí](rank-counterexamples.md) ukazují, proč samotné horní meze počtu překřížení a zákaz přírůstků na složených číslech nestačí k důkazu jedinečnosti.

Jde o pomocné lemma pro [geometrii zrcadel](mirror-geometry.md). Rozklad podle nejmenšího prvočinitele je běžná součást [teorie sít](https://warwick.ac.uk/fac/sci/maths/people/staff/harper/elementarymethodsnotes1.pdf). Zde využíváme dvě lineární meze pro součet činitelů a následné omezení rozdílu pořadí. Netvrdíme prvenství v literatuře. Výpočet pěti intervalů nemění evidenci dokončených oblastí vyhledávače.
