# Proč omezení míst přírůstků nestačí k důkazu jedinečnosti

**Tvrzení.** Z níže uvedených vlastností funkce pořadí neplyne, že jediným řešením je $73\to37$ v základu 10. Uvedeme dvě různé funkce. Obě zachovají původní řešení. První připustí i $743\to347$ v témže základu, druhá připustí i dvojciferné řešení $421\to173$ v základu 32.

## Přesné znění předpokladů

Nechť $\pi(x)$ je počet prvočísel nejvýše $x$. Uvažujme funkci $F$ na nezáporných celých číslech s těmito vlastnostmi.

1. $F(0)=0$, hodnoty jsou nezáporné, celočíselné a neklesající.
2. Pro $x\ge1$ je $\Delta F(x)=F(x)-F(x-1)$ rovno 0 nebo 1.
3. Pokud $\Delta F(x)=1$, pak je $x$ prvočíslo. Tím jsou splněny i všechny zákazy přírůstků na složených číslech odvozené z dělitelnosti.
4. Platí $F(x)\sim x/\log x$ pro $x\to\infty$.

Přidáme ještě dvě silnější podmínky. Pro všechna $x$ požadujeme $0\le\pi(x)-F(x)\le48$ a pro $0\le x\le73$ dokonce $F(x)=\pi(x)$.

Označme $R_b$ obrácení číslic v základu $b$ a $D_b$ jejich součin. V [definici úlohy](../README.md) nahradíme pouze pořadí $\pi$ funkcí $F$. Hledáme čtyři navzájem různé kladné hodnoty $p,q,n,m$ splňující

$$
q=R_b(p),\qquad n=D_b(p)=F(p),\qquad m=R_b(n)=F(q).
$$

Navíc vyžadujeme $\Delta F(p)=\Delta F(q)=1$. Obě prvočísla tedy musí v upravené posloupnosti skutečně zůstat.

## Důkaz společnou konstrukcí

Nechť $P_j$ značí $j$-té skutečné prvočíslo, počínaje $P_1=2$. Pro konečnou množinu **původních pořadí** $S$ vynecháme právě členy $P_j$ s $j\in S$. Zbylé členy počítá funkce

$$
F_S(x)=\pi(x)-\#\{j\in S:j\le\pi(x)\}.
$$

Její přírůstek je 1 právě v bodech $P_j$ s $j\notin S$. Odtud plynou první tři vlastnosti. Rozdíl $\pi(x)-F_S(x)$ je mezi 0 a $|S|$, od posledního vynechaného prvočísla včetně je roven $|S|$. Z prvočíselné věty a $F_S(x)/\pi(x)\to1$ plyne čtvrtá vlastnost.

V obou příkladech je $|S|\le48$ a $\min S>21$. Protože $\pi(73)=21$, nemění se žádný přírůstek až po 73. Zejména $F_S(73)=21=7\cdot3$ a $F_S(37)=12=R_{10}(21)$. Zbývá ověřit další řešení.

## 1. Ještě jedno řešení v desítkové soustavě

Položme

$$
S_1=\{22+7k+d:0\le k\le15,\ k\in\mathbb Z,\ d\in\{0,2,4\}\}.
$$

Jde o 16 trojic, celkem 48 pořadí. Do pořadí 69 zasáhne přesně prvních sedm trojic. Poslední z nich končí na 68, další začíná na 71. Celá množina končí na 131.

| Prvočíslo $x$ | $\pi(x)$ | Vynecháno do $x$ | $F_{S_1}(x)$ |
|---:|---:|---:|---:|
| 347 | 69 | 21 | 48 |
| 743 | 132 | 48 | 84 |

Protože $69,132\notin S_1$, v obou bodech 347 a 743 nastává přírůstek. Dostáváme

$$
R_{10}(743)=347,\qquad 7\cdot4\cdot3=84=F_{S_1}(743),\qquad
R_{10}(84)=48=F_{S_1}(347).
$$

Čtveřice $(743,347,84,48)$ splňuje všechny podmínky modelu.

## 2. Dvě číslice v základu 32

Tentokrát vezměme jinou množinu

$$
S_2=\{24+3k:0\le k\le16,\ k\in\mathbb Z\}.
$$

Do pořadí 40 vynecháme šest členů od 24 po 39, do pořadí 82 všech 17 členů od 24 po 72. Ani 40, ani 82 v množině neleží.

| Prvočíslo $x$ | Číslice $x$ v základu 32 | $\pi(x)$ | Vynecháno do $x$ | $F_{S_2}(x)$ | Číslice nového pořadí |
|---:|:---:|---:|---:|---:|:---:|
| 173 | $(5,13)$ | 40 | 6 | 34 | $(1,2)$ |
| 421 | $(13,5)$ | 82 | 17 | 65 | $(2,1)$ |

V desítkových hodnotách platí

$$
421=13\cdot32+5,\qquad 173=5\cdot32+13,
$$

$$
13\cdot5=65=2\cdot32+1,\qquad 34=1\cdot32+2.
$$

Čtveřice $(421,173,65,34)$ tedy také splňuje všechny podmínky modelu. Tím je tvrzení dokázáno. $\square$

## Co přesně důkaz vylučuje

Oba příklady splňují dokonce $F_S(B)-F_S(A)\le\pi(B)-\pi(A)$ pro každý interval $(A,B]$. Platí pro ně tedy i [horní meze počtu překřížení ze síta](crossing-sieve-bound.md). Dolní meze pro skutečný počet prvočísel se na vybranou podposloupnost automaticky nepřenášejí.

Předpoklad „přírůstek nastává pouze na prvočísle“ připouští vynechání prvočísla. Přidáme-li opačnou implikaci „na každém prvočísle nastává přírůstek“, pak z $F(0)=0$ ihned plyne $F=\pi$. Konstrukce ukazují, že uvedené předpoklady samy nestačí. Nevylučují možnost doplnit je o jinou, slabší informaci, která by k důkazu jedinečnosti stačila.

**Pro skutečnou funkci $\pi$ není ani jedna nová čtveřice řešením.** Například $\pi(743)=132\ne84$ a $\pi(421)=82\ne65$. Příklady nepatří do katalogu řešení.

## Použití při hledání

Obě konstrukce lze použít jako záporné testy. Vyhledávač má přijmout původní řešení a při kontrole skutečných pořadí zamítnout obě napodobeniny. Výpočet $F_S$ z původních pořadí sám o sobě žádnou práci nešetří.

Pro levnější filtr lze použít jinou funkci $G$, která počítá libovolnou množinu **prokázaných** prvočísel, třeba již známých z předchozího výpočtu. Nechť $A<B$ jsou kandidátní prvočísla, $u<v$ jejich požadovaná pořadí a $U(A,B)$ prokázaná horní mez počtu prvočísel v $(A,B]$. Nutně

$$
G(B)-G(A)\le v-u\le U(A,B).
$$

První nerovnost platí, protože každé prvočíslo započtené v rozdílu $G$ leží v daném intervalu. Nestačilo by vědět pouze $G(x)\le\pi(x)$ pro jednotlivé konce. Obdobně je nutné $G(A)\le u$ a $G(B)\le v$.

Například pro $347<743$ by muselo přibýt $84-48=36$ prvočísel. Funkce $F_{S_1}$ už jich v intervalu počítá 36. Jediné další ověřené prvočíslo mimo tuto podposloupnost stačí k zamítnutí. Takovým svědkem je $P_{71}=353$, protože $71=22+7\cdot7$ patří do $S_1$. Tento příklad ukazuje logiku filtru. O rychlosti rozhoduje cena získání obou mezí.

## Reprodukce konečných kontrol

Následující kód pro Python 3 ověřuje prvočíselnost zkoušením dělitelů a sestavuje obě podposloupnosti přímo. Pořadí čísluje od jedné.

~~~python
from math import isqrt, prod

primes = [x for x in range(2, 744)
          if all(x % d for d in range(2, isqrt(x) + 1))]
S1 = {22 + 7*k + d for k in range(16) for d in (0, 2, 4)}
S2 = {24 + 3*k for k in range(17)}
assert primes[70] == 353 and 71 in S1

def digits(x, b):
    result = []
    while x:
        x, d = divmod(x, b)
        result.append(d)
    return result[::-1]

original = (10, 73, 37, 21, 12, 21, 12)
for S, size, extra in [
    (S1, 48, (10, 743, 347, 132, 69, 84, 48)),
    (S2, 17, (32, 421, 173, 82, 40, 65, 34)),
]:
    assert len(S) == size and 21 < min(S) <= max(S) <= len(primes)
    kept = [p for j, p in enumerate(primes, 1) if j not in S]
    assert kept[:21] == primes[:21]
    for b, p, q, i, j, n, m in (original, extra):
        assert primes[i-1] == kept[n-1] == p
        assert primes[j-1] == kept[m-1] == q
        assert len({p, q, n, m}) == 4
        assert digits(q, b) == digits(p, b)[::-1]
        assert prod(digits(p, b)) == n
        assert digits(m, b) == digits(n, b)[::-1]
        print(b, p, q, n, m)
~~~
