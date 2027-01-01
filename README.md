# SheldonMirror

Proč právě **73**? Je to 21. prvočíslo a $7\cdot3=21$. Obrácením číslic dostaneme 37, což je 12. prvočíslo. Obrátily se tedy i číslice pořadí.

SheldonMirror je vyhledávač v C# pro .NET 10. Hledá další takovou dvojici ve všech celočíselných základech od 2. V desítkové soustavě [Pomerance a Spicer dokázali jedinečnost 73](docs/literature.md). **Přes všechny základy zůstává otázka otevřená.**

**[Sheldonovo zrcadlo – matematika a program (PDF, 12 stran)](docs/Sheldonovo-zrcadlo-matematicka-teorie.pdf)** ukazuje, jak se vzorce používají při hledání se součinem i bez něj. Obsahuje nákresy, naměřená zrychlení a odkazy na konkrétní řádky zdrojového kódu.

## Co hledáme

V základu $b$ značí $R_b(x)$ obrácení číslic a $P_b(x)$ jejich součin. Funkce $\pi(x)$ počítá prvočísla nejvýše rovná $x$. Hledáme dvě prvočísla $p,q$ a jejich pořadí $n,m$ tak, aby

$$
q=R_b(p),\qquad n=\pi(p)=P_b(p),\qquad m=\pi(q)=R_b(n).
$$

Všechny čtyři hodnoty musí být různé. Součin se vztahuje k prvnímu prvočíslu, proto záleží na směru. V základu 10 vyhovuje $73\to37$. Opačně by muselo platit $3\cdot7=12$.

## Výsledky a rozsah hledání

| Výpočet | Co ukazují uložená data |
|---|---|
| [Hledání se součinem](docs/exact-product.md) | V referenčním výpočtu s oběma prvočísly do miliardy splnilo součin 7 516 kandidátů. Po kontrole druhého pořadí zůstalo jen $73\to37$. |
| [Katalog zrcadel](docs/mirror-results.md) | V [katalogu do 100 miliard](data/mirrors-100b.csv) je 1 007 dvojic v 1 003 základech. Z nich 1 006 splňuje pouze zrcadlení a jedna i součin. |

Plán vyhledávače pokrývá $\max(p,q)\le10^{18}$, všechny délky a obě orientace. Celý rozsah dosud nebyl prohledán. Samostatný průchod bez součinové podmínky má limit $10^{12}$. [Jak číst záznamy o pokrytí](docs/windows.md#stav-a-export)

## Rychlé ověření

V kořeni repozitáře se sadou .NET 10 SDK spusťte kontrolu známé dvojice a poté přímé hledání do 5 000. První příkaz používá malé síto, druhý nezávislé zkoušení dělitelů. Instalace služby není potřeba.

```powershell
dotnet run -c Release --project src/SheldonMirror -- verify --base 10 --p 73 --q 37
dotnet run -c Release --project src/SheldonMirror -- oracle --max 5000
```

První příkaz vrátí `State = control`. Druhý najde právě jednu pětici $(b,p,q,n,m)=(10,73,37,21,12)$.

[Instalace a provoz ve Windows](docs/windows.md) · [Testy a požadavky na úplnost](docs/search-application-spec.md) · [Licence MIT](LICENSE)

## Jak vyhledávač zmenšuje prostor

Pro dvě číslice platí $p=ab+c$ a $q=cb+a$. Matice s řádky $(b,1)$ a $(1,b)$ převádí bod $(a,c)$ na $(p,q)$. Součin $ac=n$ vymezuje v rovině číslic hyperbolu. [Geometrická transformace](docs/mirror-geometry.md) a [přenos po hyperbole](docs/mirror-transfer.md) ukazují, které celočíselné body připadají v úvahu. [Interaktivní diagram](docs/mirror-geometry.html) si stáhněte a otevřete v prohlížeči.

- [Základní vztahy](docs/theory.md) vysvětlují meze číslic, délky pořadí a kongruence ve složených základech.
- [Algoritmus hledání](docs/exhaustive-search-theory.md) odvozuje celočíselné pásy, [4D mřížku](docs/lattice4.md), obracení intervalů a rozklad součinu na číslice.
- [Přesné meze číslic](docs/rank-digits.md) ukazují, proč zaokrouhlení nestačí a jak [řezy podle pořadí](docs/rank-cuts.md) zúží interval základů.
- [Průchod bez součinové podmínky](docs/mirror-bands.md) přeskakuje celé skupiny pořadí. [Skóre základů](docs/base-patterns.md) v hlavním hledání ovlivňuje pouze pořadí práce.
- [Minimum vynechaných prvočísel](docs/dmin.md) měří, kolik prvočísel by bylo třeba vynechat, aby obě pořadí souhlasila. Řešení odpovídá jen nule.

[Kontrolní případy](docs/known-results.md) · [Referenční výpočty a data](docs/experiments.md) · [Literatura](docs/literature.md)
