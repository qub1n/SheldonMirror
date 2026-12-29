# Od předpovědi číslic k bezpečnému zúžení hledání

Původní [logaritmický odhad](mirror-patterns.md) je pro obecná dvojciferná zrcadla vyvrácený. Pro přísný cíl se součinem z toho neplyne ani protipříklad, ani důkaz. [Produkční filtr](../src/SheldonMirror/RankDigits.cs) používá přesné identity a intervaly. Obě orientace p,q zůstávají přípustné.

## Protipříklad a kontrola zaokrouhlení

V základu 30 378 vezměme

| Hodnota | Desítkově | Číslice |
|---|---:|---|
| p | 47 443 093 | [1561, 23035] |
| q | 699 758 791 | [23035, 1561] |
| n = π(p) | 2 856 725 | [94, 1193] |
| m = π(q) | 36 241 048 | [1193, 94] |

[Průzkum větších zrcadel](../experiments/RankPrediction/Program.cs) počítá prvočísla segmentovaným sítem. Oba ranky i pokles o jednu při zmenšení argumentu o jedna ověřil primecount algoritmy Gourdon a Deleglise–Rivat. Součin 35 957 635 neodpovídá ani jednomu pořadí.

Položme $z=(c-a)/(c+a)$, $S=2\sum_{j=0}^{31}z^{2j+1}/(2j+1)$. Z geometrické majoranty zbytku řady pro artanh plyne

$$S < \log(c/a) < S+\frac{2z^{65}}{65(1-z^2)}.$$

Dosazení těchto racionálních mezí dává $1193.6425 < c/(a/d+\log(c/a)) < 1193.6437$. [Test](../tests/Tests/RankDigitTests.cs) bez plovoucí čárky ověřuje hranice zaokrouhlení 1193,5 a 1194,5. Výsledkem zaokrouhlení je 1194, ale správně je 1193. Nový intervalový filtr pro dané p,q,c ponechá samotné 1193.

## Jak odvodit ostatní číslice

Pro empirické srovnání v této části řadíme p < q. Z aproximace $c/e-a/d\approx\log(c/a)$ dostaneme

$$d\approx\frac{a}{c/e-\log(c/a)},\qquad e\approx\frac{c}{a/d+\log(c/a)}.$$

Pro a a c řešíme $f_d(a)\approx f_e(c)$ s $f_r(x)=x/r-\log x$. Na větvi $x>r$ je derivace $1/r-1/x>0$, takže při existenci kořene stačí bisekce. Přesnost zaokrouhlení viz [skript](../experiments/RankPrediction/inverse.py).

| Chybějící číslice | Zásahy v původních 67 | Zásahy v rozšířených 111 |
|---|---:|---:|
| a | 51 | 60 |
| c | 30 | 37 |
| d | 67 | 111 |
| e | 67 | 109 |

Jde o predikce ze tří ostatních číslic. V rozšířeném vzorku selhalo e v základech 17 366 a 23 479. Protipříklad v základu 30 378 má q nad limitem 400 milionů, takže v tabulce není. Ani bezchybný výsledek d v konečném vzorku neopravňuje k vyřazování.

### Přesný vztah pro čtyři číslice

Nyní připouštíme obě orientace. Pišme $p=ab+c$, $q=cb+a$, $n=db+e$, $m=eb+d$, $u=\pi(p)/p$, $v=\pi(q)/q$. Řešením soustavy pro d a e dostáváme

$$d=\frac{bn-m}{b^2-1}=au+\frac{q}{b^2-1}(u-v),$$
$$e=\frac{bm-n}{b^2-1}=cv+\frac{p}{b^2-1}(v-u).$$

Obě váhy u rozdílů jsou v [0,1], protože obě prvočísla mají dvě číslice. Je-li $u\in[L,H]$ a $v\in[J,K]$, potom vždy

$$aL+\min(0,L-K)\le d\le aH+\max(0,H-J).$$

Stejné meze pro e vzniknou záměnou a s c a u s v. Pro interval a použijeme vlevo minimum a vpravo maximum. Průnik s celými čísly dává všechny možné číslice pořadí. Nerovnosti zároveň řešíme pro a,c. Například $a\ge(d_{\min}-\max(0,H-J))/H$. Při nulové dolní mezi se horní odhad dělením nepoužije. Pokud po průniku zůstane jediná číslice, je pro daný box vynucená. Prázdný průnik vylučuje celý box.

Pro přísný cíl $ac=db+e$ lze při znalosti b a tří ze čtyř číslic dopočítat zbývající pouhou lineární rovnicí. Pokud neznáme b, pro d > 0 platí $b=(ac-e)/d$. Další přesné omezení vyplývá z $ac=u(ab+c)$,

$$\frac cb=\frac{u}{1-u/a}.$$

Pravá strana roste s u a klesá s a. Jmenovatel je kladný pro a ≥ 2. Tak získáme meze c z b i opačně. Filtr Pair používá první dvě identity a Product poslední. Pak pokračuje dosavadní [4D výčet](lattice4.md) nebo další dělení.

### Libovolná pozice v delším zápisu

Vyberme číslici x s vahou $w=b^j$. Při ostatních číslicích pevných je $p=P_0+wx$ a součin $Ax$. Z nutné podmínky $Ax=\pi(p)=up$ plyne

$$x=\frac{uP_0}{A-uw}.$$

V řešení je jmenovatel kladný, neboť $(A-uw)x=uP_0>0$. Pro neznámé okolní číslice používáme monotónnost. Poměr $Ax/(P_0+wx)$ má derivaci podle x rovnou $AP_0/(P_0+wx)^2>0$. To platí pro každou číslici. Poměr klesá s rostoucí bází, protože součin se nemění a p roste.

Proto pro každé zkoušené x stačí poměr ve dvou rozích. Minimum je při ostatních číslicích minimálních a základu maximálním, maximum při opačné volbě. I při dočasně neplatných číslicích v rohu platí stejná algebra pro kladné hodnoty. Minimum musí být ≤ H a maximum ≥ L. Po vynásobení kladnými jmenovateli jsou obě podmínky lineární v x. Metoda Digits je řeší od krajů intervalu celočíselným dělením. Dělí jen při kladném sklonu příslušného lineárního výrazu a skutečné potřebě ořezu. Žádné rozhodnutí nezávisí na odhadu logaritmu v double.

## Důkaz mezí hustoty

Nelze předpokládat, že samotná $\pi(x)/x$ klesá. Do $10^7$ používáme přesné síto, minima a maxima po 256 hodnotách a sjednocení pokrývajících bloků. Nad touto hranicí používáme [Bütheho větu 2, (1.9) a (1.10)](https://arxiv.org/pdf/1511.02032) a funkci E z [teorie §2](exhaustive-search-theory.md).

Pro $x\ge10^7$ klesají obě funkce $\mathrm{li}(x)/x$ i $(\mathrm{li}(x)-E(x))/x$. Skutečně, pro $F(x)=\mathrm{li}(x)-x/\log x$ platí $F'(x)=1/\log^2 x$ a $F(2)>-3$. Proto

$$F(x)> -3 + \frac{x-2}{\log^2 x} > 2.3\frac{\sqrt{x}}{\log x} > E(x).$$

Pro druhou nerovnost stačí $\sqrt{x}/\log x>180$ (od $10^7$ roste a $\log(10^7)<17$). Pro poslední použijeme $\log x>16$. Navíc $E'(x)>0$, protože každý člen $\sqrt{x}/\log^j x$ pro j = 1,2,3 v této oblasti roste. Derivace po vynásobení $x^2$ jsou tedy $-F$ a $-F+E-xE'$, obě záporné.

Pro interval [l,h] se proto použije dolní obal v h a horní v l. Implementace Bounds.Rank má celočíselné meze. Na levém kraji segmentu zaokrouhluje dolní výraz nahoru a horní dolů. Přičtený přírůstek li je zdola zaokrouhlen dolů a shora nahoru, chyba E je omezena na celém segmentu pomocí největší odmocniny a nejmenšího logaritmu. Odečtení jedničky dole a přičtení jedničky nahoře tedy pokryje i zaokrouhlení původních obalů. Pro interval přes hranici síta se obě části sjednotí.

Používá se měřítko $2^{32}$ a zaokrouhlení ven. Obecné součiny v Int128 mají rezervu, protože plán vynucuje $b_{\max}^k<42\cdot10^{18}$ a všechny číslice jsou menší než maximální základ. I součin této meze se škálou je pod $2^{98}$. Dvojciferné a,c,d,e nepřesáhnou $10^9$. Přetečení je v projektu kontrolované a výjimka nevede k označení úlohy za hotovou.

## Měření

Dva samostatně spuštěné procesy Release na stejném počítači, po jednom vlákně, bez checkpointů, K=2 do 100 milionů včetně, na pozadí běžela služba.

| Metoda | Čas | Boxy | Po analytických filtrech | Obě prvočísla |
|---|---:|---:|---:|---:|
| Původní 4D | 35,451 s | 8 253 912 | 76 | 1 |
| Hustota + 4D | 2,157 s | 152 976 | 76 | 1 |

Samostatný test obou větví ve stejném procesu porovnal i množiny výsledků. Zahřátá cache má velký vliv, proto je pro poměr časů použito měření s novými procesy. Do milionu u K=3 ubylo boxů z 793 058 na 419 762, u K=4 z 387 398 na 269 860. U některých vyšších délek stála dodatečná aritmetika více času než ušetřené dělení. Tato čísla nelze extrapolovat na celý plán.

Přepínače testovacího programu jsou `--rank-original`, `--rank-cold`, `--rank-benchmark`, `--rank-general` a `--primecount`. Změna metody na `rank-density-1` zachovává formát plánu `box-1` a jeho zásobníky.

## Jak určit základ přímo ze součinu

Označme P(t) t-té prvočíslo. Pro kladné číslice a,c a prvočíslo p = ab+c je π(p) = ac ekvivalentní rovnosti p = P(ac). Jediný možný základ je tedy

$$b = \frac{P(ac)-c}{a}.$$

Výsledek musí být celé číslo větší než obě číslice. Tím je splněna součinová podmínka pro p, avšak prvočíselnost q a zrcadlení pořadí vyžadují zvláštní ověření. Například P(21) = 73 dává pro číslice 7 a 3 základ 10. U libovolné pevné posloupnosti kladných číslic délky alespoň dvě je hodnota zápisu přísně rostoucím polynomem v b. Proto i tam existuje nejvýše jeden základ pro daný součin a uspořádání číslic. Výpočet P(t) může být sám nákladný.

Je-li známo pořadí n, musí navíc n mod b = ac mod b. Když také |n−ac| < b, jde společně o postačující test rovnosti, protože jediný násobek b v otevřeném intervalu (−b,b) je nula. Ve [111 dvojciferných případech](../data/mirror-k2-400m.csv) splnila kongruenci z 222 orientací pouze 73 v základu 10. Ve víceciferných případech se objevují i falešné shody.

Ve sjednocení obou průzkumů po odstranění duplicit a plného řešení je 123 dvojic. Nejmenší relativní odchylka součinu od skutečného pořadí je 450 964 / 16 063 609, tedy přibližně 2,81 % pro 296 316 973 v základu 17 366. Pouze tři ze 246 orientací mají odchylku do 10 %. Jde o popis omezeného vzorku, nikoli odhad pravděpodobnosti dalšího řešení.

## Poslední číslice součinu

U dvojciferného případu měla poslední číslice e už dříve meze z odhadu π(q) a z intervalů hustoty. [Nová větev](../src/SheldonMirror/LastDigit.cs) použije tyto meze ještě před mnohostěnem a mřížkou. Pro každou trojici b,c,d platí

$$ac=bd+e, \quad 1\le e<c, \quad m=be+d.$$

Používáme stejné meze jako původní 4D větev. Z horní meze e < c plyne, že v otevřeném intervalu (bd,bd+c) může ležet jediný násobek c. Nutně tedy

$$a=\lfloor bd/c\rfloor + 1.$$

Pokud c dělí bd, dostaneme e = c a trojice nevyhovuje. Jinak prověříme rozsahy číslic, součinu a obráceného pořadí a předáme kandidáta standardní kontrole. Mez pro e z intervalu j ≤ m ≤ t se počítá pro každé b,d zvlášť. Počítáme nejvýše 256 trojic v jednom bloku a nejvýše 16 základů. Ve větších blocích pokračuje původní algoritmus. V plánu do 10¹⁸ je b ≤ 6 480 740 698, číslice a,c,d ≤ 10⁹ a hodnoty bd, ab+c, cb+a se vejdou do znaménkového 64bitového typu.

U delších zápisů označme n součin všech číslic a w největší mocninu b nepřevyšující n. Při obrácení n je koeficient u w roven n mod b. Proto z j ≤ R_b(n) ≤ t vyplývá

$$\lfloor j/w\rfloor \le n\bmod b \le \lfloor t/w\rfloor.$$

To platí také pro n končící nulou. Výpočet přímo prochází nejvýše 1 024 kombinací v bloku s jediným základem a společnou délkou pořadí. Součin kladných číslic roste neklesajícím způsobem, proto lze před násobením další číslici shora omezit podílem horní meze pořadí a dosavadního součinu. Po levném testu poslední číslice se dopočítá celé obrácené pořadí v Int128. Pokud se v intervalu mění délka pořadí nebo je blok větší, zůstává původní postup. Ani jedna zkratka neomezuje průchod bez součinové podmínky.

### Porovnání s předchozí verzí

[Benchmark](../tests/Tests/ResidueTests.cs) je spustitelný z kořene repozitáře příkazem `dotnet run -c Release --project tests/Tests -- --residues 6`. Přepínač residues mění pouze dvě výše uvedené větve. Referenční postup zachovává mřížku, hustotu a blokovou faktorizaci. Běžel jeden pracovní proces s jedním vláknem při běžící službě. První dvojice běhů zahřála cache, dalších šest střídalo pořadí obou variant. [Naměřené hodnoty](../data/residue-benchmark.csv) uvádějí i zahřátí pod číslem 0.

| Rozsah a délka | Původní medián (ms) | Nový medián (ms) | Zrychlení | Boxy před | Boxy po |
|---|---:|---:|---:|---:|---:|
| Uložené, 2 číslice | 88,78 | 9,96 | 8,91× | 2 040 | 402 |
| Uložené, 3 číslice | 1 063,01 | 352,15 | 3,02× | 106 158 | 36 616 |
| Uložené, 4 číslice | 944,83 | 47,80 | 19,77× | 68 539 | 4 017 |
| Plánovač do 10⁶, 2 číslice | 124,55 | 61,21 | 2,03× | 34 669 | 20 261 |
| Plánovač do 10⁶, 3 číslice | 546,80 | 186,25 | 2,94× | 76 350 | 27 380 |
| Plánovač do 10⁶, 4 číslice | 661,48 | 184,07 | 3,59× | 73 351 | 13 531 |
| Bez priorit do 10⁸, 2 číslice | 545,58 | 465,53 | 1,17× | 152 976 | 132 298 |
| Bez priorit do 10⁵, 3 číslice | 104,94 | 98,54 | 1,06× | 47 727 | 47 727 |
| Bez priorit do 10⁵, 4 číslice | 91,21 | 75,59 | 1,21× | 28 329 | 27 761 |
| Bez priorit do 10⁵, 5 a více číslic | 56,81 | 44,60 | 1,27× | 16 685 | 15 987 |

Pro součet délek 2 až 4 používáme medián šesti součtů za jednotlivá kola. Na [11 uložených blocích](../tests/Tests/residue-boxes.csv) z rozpracovaného plánu s pevným základem byly časy 2 119,45 a 412,54 ms (5,14×). Při vyhodnocení všech kořenů těchto délek do 10⁶ se ScoredWork vyšly časy 1 331,37 a 432,76 ms (3,08×). Vzorek uložených bloků je účelově omezený velikostí a délkou. Měření nezahrnuje zápisy do SQLite, externí ověření prvočíselných pořadí ani nezávislý průchod bez součinu. Nelze z něj určit zrychlení celého plánu.

Všechny běhy porovnaly počet a množinu odevzdaných kandidátů. Samotné uložené bloky neměly žádný zásah. Neprázdnou kontrolu poskytly 73 v základu 10 a samostatný test 21 dřívějších kandidátů. Testy dále porovnaly 50 000 náhodných případů s přímým obrácením číslic včetně koncových nul.
