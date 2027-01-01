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

K 1. lednu 2027 jsme našli **1 098 zrcadlových dvojic v 1 094 základech**. Součinovou podmínku splňuje jediná z nich, **$73\to37$ v základu 10**.

**[Všechna nalezená zrcadla (CSV)](data/mirrors-all.csv)** · **[Prohledané oblasti a stav výpočtu (CSV)](data/searched-spaces.csv)**

Katalog řadí prvočísla vzestupně ($p<q$). Sloupce $n$ a $m$ uvádějí jejich skutečná pořadí. Proto je známé řešení v CSV zapsané jako `10,37,73,12,21`, i když se součin počítá z číslic 73.

| Výpočet | Stav podle uložených výsledků |
|---|---|
| [Zrcadla bez požadavku na součin](docs/mirror-bands.md) | Průchod je dokončen do **124 miliard** včetně. Oproti [katalogu do 100 miliard](docs/mirror-results.md) přibylo 91 dvojic. Cílem je $10^{12}$. |
| [Hlavní hledání se součinem](docs/exhaustive-search-theory.md) | Program dokončil 129 úloh, dalších 27 rozpracoval a 95 dosud nezahájil. Dokončil všechny úlohy pro $\max(p,q)<10^{11}$. Plán sahá do $10^{18}$ včetně a zahrnuje všechny délky i obě orientace. |
| [Referenční výpočet se součinem](docs/exact-product.md) | S oběma prvočísly do miliardy splnilo součin 7 516 kandidátů. Po kontrole druhého pořadí zůstalo jen $73\to37$. |

V CSV s pokrytím označuje `completed` dokončenou úlohu, `pending` rozpracovanou oblast a `experimental` samostatný experiment. Nezahájené úlohy v souboru nejsou. Rozsahy různých výpočtů se překrývají, proto se jejich pokrytí nesčítá. Úplnost celého hledání zatím nebyla nezávisle ověřena. [Jak číst záznamy o pokrytí](docs/windows.md#stav-a-export)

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
