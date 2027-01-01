# Katalog zrcadel do 100 miliard

[Soubor se všemi dvojicemi](../data/mirrors-100b.csv) zachycuje stav samostatného průchodu k 1. lednu 2027. Obsahuje **1 007 dvojic v 1 003 základech**. Ve statistikách služby je 1 006 zrcadel bez součinu. Kontrolní řešení eviduje služba zvlášť.

## Jak číst CSV

Sloupce `b,p,q,n,m` uvádějí základ, prvočísla **seřazená vzestupně** $p<q$ a skutečná pořadí $n=\pi(p)$, $m=\pi(q)$. Všechny čtyři hodnoty jsou různé. Každá dvojice splňuje $R_b(p)=q$, $R_b(q)=p$ a $R_b(m)=n$. Obrácení pořadí funguje i v opačném směru u 1 005 dvojic.

Jednosměrné případy mají základy 635 a 9. V základu 635 prvočíslům 1 811 759 a 42 134 159 odpovídají pořadí $n=135\,896$ a $m=2\,555\,240$. V zápisu po číslicích je $m=[6,214,0]_{635}$ a $n=[214,6]_{635}$. Při obrácení většího indexu se nula ztratí. Zpět ji standardním obrácením nezískáme.

U jediného součinového případu platí $7\cdot3=21=\pi(73)$, $\pi(37)=12$. Orientace pro součin je proto $73\to37$, zatímco CSV řadí prvočísla vzestupně.

## Rozsah a starší snímky

Služba uložila dokončenou hranici $10^{11}$ a pořadí 4 118 054 813. Tato pozice patří průchodu přes pořadí bez požadavku na součin. Ověření jednotlivých řádků nepotvrzuje nezávisle úplnost průchodu. Novější plán umožňuje pokračovat do $10^{12}$.

| Snímek | Dvojic včetně kontroly | Použití |
|---|---:|---|
| [30. prosince 2026](../data/mirrors.csv) | 388 | 384 do 10 miliard a čtyři z následujícího pásma. Vstup testů [oken pořadí](mirror-windows.md). |
| [Mezilehlý katalog](../experiments/UniquenessSynthesis/mirrors-snapshot.csv) | 575 | Vstup testů [obracení po řádcích](rank-tables.md). |
| [Do 100 miliard](../data/mirrors-100b.csv) | 1 007 | Zahrnuje všechny řádky obou starších snímků. |

## Příklad mimo desítkovou soustavu

Ve výběru do 10 miliard má největší $q$ dvojice v základu 121 696. V tomto základu je obrácení číslic vidět u prvočísel i u jejich pořadí.

| | Menší | Větší |
|---|---|---|
| Prvočíslo | 9 786 509 237 | 9 979 760 897 |
| Číslice prvočísla | $[80\,417,82\,005]$ | $[82\,005,80\,417]$ |
| Pořadí | 445 776 180 | 454 173 135 |
| Číslice pořadí | $[3\,663,3\,732]$ | $[3\,732,3\,663]$ |

## Jak výsledky zkontrolovat

[Nezávislá kontrola katalogu](../experiments/MirrorBands/Catalogue.cs) ověřuje prvočíselnost dělením, obě pořadí přes `primecount`, obrácení číslic, různost čtyř hodnot a duplicity. Kontroluje i přítomnost pěti menších referenčních souborů. Nepotřebuje databázi služby.

Program používá pevné jméno `data/mirrors.csv`. Následující příkazy připraví zvláštní pracovní adresář a původní katalog zachovají. Cestu k `primecount.exe` upravte podle jeho umístění.

```powershell
dotnet build experiments/MirrorBands -c Release
$exe = (Resolve-Path experiments/MirrorBands/bin/Release/net10.0/MirrorBands.exe).Path
$pc = (Resolve-Path build/pc/primecount.exe).Path
$work = Join-Path (Get-Location) ("build/catalogue-" + [guid]::NewGuid())
New-Item -ItemType Directory -Path "$work/data" | Out-Null
Copy-Item data/mirrors-100b.csv "$work/data/mirrors.csv"
foreach ($ref in "mirror-reference-1e8","mirrors-100m","mirror-k2-400m","mirrors-316","mirror-gap") {
    Copy-Item "data/$ref.csv" "$work/data"
}
Push-Location $work
try { & $exe --catalogue $pc } finally { Pop-Location }
```
