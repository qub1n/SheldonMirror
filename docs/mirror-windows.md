# Hledání zrcadel podle obou pořadí

Verze `mirror-windows-1` využívá [meze krajních číslic](mirror-bands.md), [geometrii obrácení](mirror-geometry.md) a práci s [přesnými pořadími na krajích intervalu](base-inversion.md). V těchto vztazích se nevyžaduje rovnost součinu číslic s pořadím. Odhady hustoty prvočísel, znaménko determinantu ani četnosti známých nálezů neurčují, co se smí přeskočit.

Zachováváme $p<q$, $n=\pi(p)<m=\pi(q)$ a $n=R_b(m)$. Pro samostatnou tabulku zrcadel se až při závěrečné kontrole oddělují případy se součinem, včetně 37/73. [Program](../src/SheldonMirror/MirrorWindows.cs) pracuje s tabulkami prvočísel vytvořenými sítem.

## Společná délka prvočísel

Označme $B=b^{k-1}$ nejvyšší poziční váhu aktuálního $q$. Zápisy $p$ a $q$ musí mít stejnou délku, jinak by obousměrné obrácení nebylo možné. Pokud i horní mez $p$ leží pod $B$, lze přeskočit zbytek základu pro danou dvojici sít. Přesahuje-li pásmo hodnot $q$ hranici $Bb$, lze přesným půlením v tabulce najít první pořadí další délky. Výpočet s konstantním $B$ skončí před ním a další krok začne právě tímto pořadím.

Z $q=cb+a$ plyne $p=aB+R_b(c)$. Hodnota $c$ může obsahovat více číslic. Z intervalu hodnot $p$ dostáváme

$$L=\max(1,\lfloor p_{min}/B\rfloor),\qquad U=\min(b-1,\lfloor p_{max}/B\rfloor).$$

Proto musí $q$ ležet v některém intervalu $[cb+L,cb+U]$. Pro dvě číslice navíc $a<c$. V obou případech zůstává původní test konkrétního $p$ podle jeho bloku 1 024 pořadí i přesné porovnání s $P_n$.

## Dvojciferná pořadí

Píšeme $m=eb+d$, $n=db+e$, $0\le d<e$. Povolujeme i $d=0$. Dolní a horní mez $n$ ze síta mají tvar $D_0 b+E_0$ a $D_1 b+E_1$. Pro pevné $e$ tedy stačí protnout

$$D_0+[e<E_0]\le d\le D_1-[e>E_1]$$

s intervalem $0\ldots e-1$, zbývajícími pořadími $m$ a hranicí délky. Podíly $D_i$ a zbytky $E_i$ počítáme jednou pro daný základ v jednom kroku.

[Pomocný index](../src/SheldonMirror/PrimeTile.cs) ukládá hodnotu každého 128. prvočísla jako 32bitový posun od začátku síta. Koncová zarážka je o jedna větší než poslední prvočíslo. Hodnoty na krajích bloků vymezují interval $[X,Y]$ obsahující všechna $q$ příslušného řádku $e$. Nejmenší možný prefix je $c=\lceil(X-U)/b\rceil$. Když $cb+L>Y$, odpadne celý řádek bez čtení jednotlivých prvočísel. Jinak půlení v tabulce přeskočí mezery mezi přípustnými intervaly. Volnější obal může přidat práci, nemůže vyřadit vyhovující bod.

## Delší pořadí

Pro $s=b^t$, $m=hs+z$ a $w=b^{\operatorname{digits}_b(h)}$ položme $v=R_b(h)$. Označme $R_{b,t}$ obrácení přesně $t$ číslic včetně doplněných nul. Platí

$$n=uw+v,\qquad u=R_{b,t}(z),\qquad z=R_{b,t}(u).$$

Pro každé $h$ projdeme pouze celá $u$ v průniku $N_0\le uw+v\le\min(N_1,m_{end}-1)$, kde $[N_0,N_1]$ je interval menších pořadí a $m_{end}$ poslední pořadí skupiny. Zpětně získáme konkrétní $m$, zkontrolujeme hranice skupiny, pozici při obnově a $n<m$. Každé $z$ má jediný obraz $u$ včetně případů s koncovými nulami. Při $t>1$ tabulka permutace obsahuje nejvýše 4 096 položek. Stejná tabulka obrátí také posledních $t$ číslic $q$.

Pořadí uvnitř skupiny se může změnit, proto se skupina před uložením pozice vždy dokončí. Ostatní bloky může převzít původní průchod. Při restartu se zachovává uložená délka pole Lanes, která určuje krok mezi základy. Nové pásmo dostane jednu skupinu na přidělené vlákno, nejvýše šest. Do miliardy se obě pořadí hledají v dosavadní společné tabulce a z předchozího pásma se omezí pouze $m$.

## Měření 30. prosince 2026

[Testy](../tests/Tests/MirrorTests.cs) porovnávají oba způsoby průchodu nad stejnými tabulkami v jednom vlákně. Kolo 0 slouží k zahřátí, dalších šest střídá pořadí běhů. Tabulka uvádí mediány v ms, [CSV](../data/mirror-windows-benchmark.csv) obsahuje jednotlivá měření. Měřený čas zahrnuje volání ScanTile, bez vytváření sít, skoků mezi základy, paralelního plánování a ukládání checkpointů. Na počítači souběžně běžela služba.

| Vzorek | Základy od–do | Krok | Počet základů | Dříve (ms) | Nyní (ms) | Zrychlení | Nálezy |
|---|---|---:|---:|---:|---:|---:|---:|
| suffix | 2–128 | 3 | 43 | 195,08 | 6,31 | 30,93× | 0 |
| middle | 129–20 500 | 13 | 1 568 | 34,75 | 12,42 | 2,80× | 0 |
| mixed | 20 501–96 436 | 67 | 1 134 | 31,49 | 8,36 | 3,77× | 0 |
| two | 96 437–1 000 000 | 73 | 12 379 | 63,95 | 7,57 | 8,45× | 1 |
| wide | 1 000 001–50 000 000 | 97 | 505 155 | 46,89 | 20,02 | 2,34× | 0 |
| same | 10 000–300 000 | 173 | 1 680 | 68,53 | 51,54 | 1,33× | 3 |
| billion | 1 500–5 000 000 | 307 | 16 284 | 270,03 | 143,43 | 1,88× | 2 |

Prvních pět řádků má $1<p\le1{,}1$ miliardy, první dva $9<q\le9{,}03$ miliardy a další tři $9<q\le9{,}3$ miliardy. Vzorek same sdílí tabulku $(1,1{,}3]$ miliardy. Vzorek billion má $1<p\le2$ miliardy a $9<q\le10$ miliard. V každém pásmu jsou k pravidelnému kroku přidané základy známých zásahů. Řádky se mohou překrývat. Zrychlení těchto vzorků nelze přenést na celou kampaň.

Navíc přímé obracení ve 5 000 náhodných případech se seedem 13635 potvrdilo shodu 169 331 dvojic pořadí, z toho 24 350 s koncovou nulou. Krátká síta kolem [388 archivovaných dvojic](../data/mirrors.csv) obnovila všech 387 zrcadel bez součinu právě jednou a správně oddělila kontrolu. Tato zkouška přebírá absolutní pořadí z archivu. Nezávislé malé orákulum prochází přímo prvočísla i základy do 10 000.

~~~powershell
dotnet build -c Release
dotnet run -c Release --no-build --project tests/Tests
dotnet run -c Release --no-build --project tests/Tests -- --mirror-windows 6
~~~
