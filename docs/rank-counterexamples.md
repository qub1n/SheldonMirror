# Proč musí souhlasit skutečná pořadí

Pokud bychom připustili vynechání některých prvočísel, prošly by i následující dvojice. Součin číslic $p$ je $n$, obrácením dostaneme $q$ a $m$. Poslední dva sloupce ukazují, kde kontrola selže.

| Základ | $p$ | $q$ | $n$ | $m$ | $\pi(p)$ | $\pi(q)$ |
|---:|---:|---:|---:|---:|---:|---:|
| 10 | 73 | 37 | 21 | 12 | 21 | 12 |
| 10 | 743 | 347 | 84 | 48 | 132 | 69 |
| 32 | 421 | 173 | 65 | 34 | 82 | 40 |

V základu 32 má 421 číslice $[13,5]$. Součin $65=[2,1]_{32}$ se obrátí na $34=[1,2]_{32}$. Před 173 bychom museli vynechat $40-34=6$ prvočísel a mezi 173 a 421 dalších $(82-65)-6=11$. [Minimum vynechání](dmin.md) takové odchylky měří. Skutečnému řešení odpovídá jen nula.

Ani správný rozdíl pořadí nezaručuje jejich správné hodnoty. [Příklad v základu 30](mirror-sieve.md) ukazuje stejnou chybu na obou koncích. [Ověřovací program](../src/SheldonMirror/Verifier.cs) proto porovnává každé pořadí zvlášť.
