# Tabulky součinů a obracení pořadí po řádcích

Verze `rank-tables-1` zachovává plán `box-1`, původní checkpointy a konečné ověření kandidátů. Srovnávacím základem je [local-bands-1](local-bands.md). Do filtrů nevstupuje předpoklad RH, odhad počtu řešení ani četnost v katalogu.

## Součin

Stejný součin může vzniknout několika způsoby, například $12=2\cdot6=3\cdot4$. Pro poslední dvě číslice jsou důležité všechny uspořádané dvojice, protože i při shodě součinu se změní p a q. [ProductTable](../src/SheldonMirror/ProductTable.cs) rozdělí hodnoty $xc$ do intervalů šířky mocniny dvou. Pro každý interval uchová seznam trojic $(xc,x,c)$ včetně všech shod. Tabulka se při pevném základu sestaví jednou pro více prefixů. Každé vlákno používá vlastní paměť.

Pro prefix se součinem $A$ a hodnotou posunutou o dvě místa $P$ platí $p=P+bx+c$. Meze $L,H$ pro pořadí získáváme jako v předchozí verzi. Pokud se celý interval pro p vejde do jednoho už známého úseku [afinních mezí](../src/SheldonMirror/Numbers.cs), průnik ještě zúžíme. Dolní přímku vyhodnotíme na levém konci a horní na pravém, obě jsou rostoucí. Uvnitř nalezených seznamů se vždy ověří

$$\lceil L/A\rceil \le xc \le \lfloor H/A\rfloor.$$

Pak se prověří obrácené pořadí. Příliš široká nebo malá tabulka přenechává celý blok předchozí metodě před prvním výstupem.

[Výpočet mezí v 64 bitech](../src/SheldonMirror/NarrowDomain.cs) používá kontrolované operace. Při pevném základu po omezení obou krajních číslic platí $p,q<\mathrm{To}+b^{k-1}\le 2\cdot10^{18}$. Součin kladných číslic nepřekročí hodnotu zápisu. U proměnného základu je rychlý výpočet zapnut pouze pro dvě číslice do $10^9$ a základ nejvýše $6{,}5\cdot10^9$. Zbývající bloky používají BigInteger.

| Součin, mediány ze 6 kol | Dříve (ms) | Nyní (ms) | Poměr |
|---|---:|---:|---:|
| [15 bloků z checkpointu](../tests/Tests/local-boxes.csv), délky 2, 3, 5 a 6 | 97,15 | 67,01 | 1,45× |
| [11 starších bloků](../tests/Tests/residue-boxes.csv), délky 2 až 4 | 104,64 | 83,74 | 1,25× |
| Plánovač do milionu, délky 2 až 4 | 191,09 | 155,59 | 1,23× |

[Naměřené časy](../data/product-tables-benchmark.csv) zahrnují i zahřívací kolo 0. Uložené bloky měly nula kandidátů, plánovač znovu našel kontrolu. Samostatný výčet potvrdil 2 193 uspořádaných bodů před konečnou kontrolou včetně pěti shod součinu s přesným pořadím. Srovnání s BigInteger zahrnulo 3 341 kroků pro délky 2 až 22 a kontrolovalo i výsledné rozdělení bloků.

## Bez součinu

Pro delší pořadí [LongRows](../src/SheldonMirror/LongRows.cs) rozkládá $m=(Hb+i)b+d$. Pro $s=b^{\operatorname{digits}_b(H)}$ dostaneme přesně

$$n=d\,bs+i\,s+R_b(H).$$

V celé skupině řádků se stejným H stačí jednou obrátit H a vydělit krajní pořadí menšího pásma číslem $bs$. Zbytky rozhodují o krajních d podle aktuálního i. Přípustné je i $d=0$. Na každém zbylém řádku se kontroluje $n<m$ a známé okno pro $q\bmod b$. Pro dělení se používá horní polovina součinu s $\lceil 2^{64}/b\rceil$. Protože $b^2\le\pi(10^{12})$ a dělenec je menší než $10^{12}+2b$, chyba před zaokrouhlením dolů je menší než $1/b$. Výsledný podíl je tedy přesný.

Pro velké základy pracujeme s rozdílem hodnoty a násobku pořadí. Meze určí [PrimeTile](../src/SheldonMirror/PrimeTile.cs) přímo z každého okna síta o 128 pořadích. Pro celé kladné k odvozené z krajních bodů platí $L\le kr-P_r\le H$. Na každém okně se pro dolní mez použije první pořadí a horní mez hodnoty, pro horní mez opačné konce. Volba k ovlivní jen šířku.

Pro $B\ge b$ v dvojciferném rozsahu, $P_r=CB+a$ a $r=eB+d$ dostáváme

$$ (ke-C)B = kr-P_r-kd+a.$$

S horním pořadím M a horní hodnotou X protějšího pásma je $0\le d\le\lfloor M/b\rfloor$ a $1\le a\le\lfloor X/b\rfloor$. Pokud je proto dolní mez $D=L-k\lfloor M/b\rfloor+1$ kladná, musí být celé $ke-C$ mezi 1 a $U=\lfloor(H+\lfloor X/b\rfloor)/b\rfloor$. Při $U=0$ už žádný základ nezbývá, jinak $B\ge\lceil D/U\rceil$. Přeskok zachovává krok uložené skupiny základů.

[Průchod všemi základy](../data/rank-rows-benchmark.csv) pro $5\cdot10^9<p\le6\cdot10^9$ a $25\cdot10^9<q\le26\cdot10^9$ na pěti vláknech trval v mediánu tří kol **8 154,18 proti 4 226,45 ms (1,93×)**. Síta byla připravená před měřením. Obě varianty v každém kole našly shodné dvojice v základech 190 866 a 318 965 z [nového snímku](../experiments/UniquenessSynthesis/mirrors-snapshot.csv). V dílčím rozsahu 33 001 až 161 246 čas vzrostl z 1 881 na 2 216 ms. Testy dále obnovily všech 575 záznamů snímku včetně samostatně rozpoznané kontroly 37/73 a prověřily 48 uměle přiřazených dvojic pořadí včetně 16 s koncovou nulou.

## Reprodukce

Varianty se střídají. Nejprve se sečtou časy skupin v každém kole, následně se vezme medián bez kola 0. Výsledky pocházejí z běhu při aktivní službě. Neobsahují databázové zápisy ani externí ověřování a neurčují zbývající dobu kampaně.

~~~powershell
dotnet build -c Release
dotnet run -c Release --no-build --project tests/Tests -- --tables 6
dotnet run -c Release --no-build --project tests/Tests -- --profile-pass 3
dotnet run -c Release --no-build --project tests/Tests -- --snapshot "$env:ProgramData\SheldonMirror\search.db"
~~~
