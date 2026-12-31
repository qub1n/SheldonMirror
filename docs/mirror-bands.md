# Zrcadla bez součinové podmínky – přeskakování skupin pořadí

[Zmrazený vzorek](../data/mirrors-316.csv) obsahuje 315 dvojic ze služby a kontrolu 37/73. Tři nálezy mají q nad dokončenou hranicí 6 miliard. Vzorek není úplným průchodem do svého maxima. Orientace je p < q, n = π(p), m = π(q), n = R_b(m). Součin nerozhoduje. [Experiment](../experiments/MirrorBands/Program.cs) kontroluje číslice všech řádků, pořadí velkých nálezů přebírá z databáze.

## 1. Kdy lze přeskočit čtení p

Pro k číslic položme B = b^(k−1). Krajní číslice q jsou c = ⌊q/B⌋ a a = q mod b. Obrácením dostáváme

    a = ⌊p/B⌋,   c = p mod b,   1 ≤ a ≤ c.

Pro k = 2 je dokonce a < c. Rovnost u delších zápisů nelze zakázat. Vyskytuje se u 67/97 v základu 2 a 3793647323/4766692303 v základu 5. Ani podmínka m mod b ≠ 0 není bezpečná, viz základ 635 a m = 2555240.

Uvažujme skupinu m = hb + d pro pevné h a interval d od i do j. Pak n = dw + v, kde w je nejmenší mocnina b větší než h a v = R_b(h). Obě pořadí rostou, tedy i odpovídající prvočísla p(d), q(d). Při stejné délce všech q v této skupině musí platit

    L = max(1, ⌊p(i)/B⌋)
    U = min(⌊p(j)/B⌋, ⌊q(j)/B⌋ − [k = 2])
    L ≤ q(d) mod b ≤ U.

Stačí dvě čtení z tabulky menších prvočísel. Je-li L > U, odpadá celá skupina. Jinak má smysl hledat jen v intervalech [tb+L, tb+U] pro celá t. V mezerách najdeme první přípustné pořadí binárním hledáním v rostoucí tabulce q. Pokud skok přeskočí celé okno, testujeme další. Na hranicích délek prototyp raději použije přímý průchod. U velkého testu totéž dělá pro méně než 13 kandidátů kvůli režii. Žádné rozhodnutí nezávisí na aproximaci π.

## 2. Odstup poměrů pro dvě číslice

Pro p = ab+c, q = cb+a, n = db+e, m = eb+d přímým roznásobením vychází

    qn − pm = (b² − 1)(cd − ae).

Pořadí m musí mít dvě číslice, protože jednociferné by dalo n = m a m < q. Připouštíme d = 0. Nulový determinant by znamenal p | qn, a tedy p | n, což pro 0 < n < p není možné. Proto

    |q/m − p/n| ≥ (b² − 1) gcd(d,e) / (mn).

Pokud celý interval možných hodnot qn − pm leží mezi zápornou a kladnou mezí ±(b²−1) bez krajů, lze skupinu vyloučit. Pro konkrétní q,n,m lze navíc hledat p jen v třídách pm ≡ qn modulo b²−1. Přínos těchto dodatečných testů nebyl měřen. Ve všech 291 dvojciferných řádcích je cd − ae kladné. Znaménko je pozorování, algoritmus ho nepoužívá.

## 3. Měření

Z kořene projektu spusťte v .NET 10 následující příkaz.

    dotnet run -c Release --project experiments/MirrorBands -- --full --service

Bez přepínačů se používá krok 101 plus základy známých zásahů ve velkém pásmu. Přepínač --full zvolí všechny základy, --service přidá samostatné měření původní třídy MirrorSweep v paměti. Experiment nezapisuje do služby ani do její databáze.

Pro 90 000 000 < q ≤ 100 000 000 a všechna menší p, jedno vlákno, jeden běh obou variant prototypu bez přípravy tabulek, vyšly následující hodnoty. Počítáme přístupy k p včetně krajů skupin, nikoli přístupy k q.

| Základy | Přímá čtení p | S filtrem | Přímý čas | S filtrem |
|---|---:|---:|---:|---:|
| 2 až 9 999 | 1 038 810 159 | 38 310 572 | 9 910 ms | 2 184 ms |
| 10 000 až 99 999 | 268 993 769 | 96 872 407 | 2 237 ms | 975 ms |
| od 100 000 | 29 076 831 | 7 688 133 | 290 ms | 120 ms |
| Celkem | 1 336 880 759 | 142 871 112 | 12 437 ms | 3 279 ms |

Oba průchody našly stejnou množinu čtyř očekávaných dvojic. Do 5 000 se shodly s nezávislým obracením prvočísel ve všech základech na všech pěti řešeních. Samostatný běh původního MirrorSweep ve velkém pásmu spotřeboval 636 ms na přípravu obou sít a první blok a 14 659 ms na zbytek průchodu. Také našel stejné čtyři dvojice.

Poměr 3,79× porovnává pouze dvě varianty experimentu nad společným polem. Produkční služba používá stránkované tabulky, jinou šířku pásem, více vláken a checkpointy. Čas 14 659 ms pochází z verze před nasazením filtru. Přepínač --service vždy měří aktuální kód. Srovnání obou variant produkčního jádra je v oddílu 5.

## 4. Které základy mají přednost

V celém vzorku je 315 různých základů. Dvakrát se objevuje jen 89. Pro porovnání bereme pouze 288 dvojciferných dvojic do 6 miliard. Poslední sloupec omezuje větší prvočíslo navíc zdola, aby se dal porovnat s [dřívějším průzkumem](base-patterns.md).

| b mod 6 | Váha | Odhad z 288 | Pozorováno | Z toho q > 400 milionů |
|---|---:|---:|---:|---:|
| 0 | 1 | 24 | 27 | 17 |
| 1 | 3 | 72 | 74 | 47 |
| 2 | 1,5 | 36 | 30 | 19 |
| 3 | 2 | 48 | 44 | 24 |
| 4 | 1,5 | 36 | 31 | 16 |
| 5 | 3 | 72 | 82 | 52 |

Váha je součin lokálních faktorů 2 pro liché b a 3/2 pro b nedělitelné třemi, jinak je příslušný faktor 1. Důvodem je determinant b²−1 převodu číslic na prvočísla. Pokud jej dělí r z množiny {2,3}, obě podmínky nedělitelnosti prvočísel r splývají. Při rovnoměrných zbytcích číslic tak podíl přípustných dvojic vzroste z (1−1/r)² na 1−1/r. Model předpokládá srovnatelnou expozici tříd a ignoruje další korelace s pořadími. Odhad je normalizován na pozorovaný počet, není to předpověď absolutního počtu.

Pro 259 z 288 případů platí b² < 4q, pro 283 dokonce stačí b² < 9q. V novější části to je 158 a 172 ze 175. Pro plánování v pásmu (X,Y] proto stojí za test přednostní průchod √X < b < 2√Y s b ≡ ±1 modulo 6. Zbývající oblasti je nutné zachovat. Četnosti samy neříkají, kolik nálezů dostaneme za sekundu.

## 5. Blokové síto nad miliardou

[ScanTile](../src/SheldonMirror/PrimeTile.cs) používá filtr pro skupiny od 13 kandidátů. Mocninu B odvodí z horní meze pásma. Pokud první q skupiny nedosahuje B, následuje přímá kontrola. Před čtením mezních hodnot p se vyloučí případná rovnost či překročení n ≥ m na poslední pozici. Pro menší d než první číslice m totiž platí n < m. Skok spotřebuje jednotku rozpočtu stejně jako běžný pokus. Při přerušení se ukládá nejbližší neprověřené pořadí. Při obnovení se interval spočítá znovu pro zbývající část. Formát checkpointů se nemění.

[Testy](../tests/Tests/MirrorTests.cs) zahrnují nezávislou enumeraci pořadí do milionu pro základy 2 až 1500, opakované přerušování po 31 jednotkách práce, koncovou nulu pořadí v bázi 635 i malý nezávislý průchod přes prvočísla.

[Benchmark](../experiments/MirrorBands/BillionBands.cs) používá jedno vlákno, p ≤ 10⁹ a dvě pásma X < q ≤ Y. Čas přípravy sdílených sít je mimo měření. Na počítači souběžně běžela služba. Měření nejsou odhadem času celé kampaně.

    dotnet run -c Release --project experiments/MirrorBands -- --billions --filter

Vzorek obsahuje každý 101. základ od 2 do ⌊3√Y⌋ a navíc známé zásahy ze zkoumaného intervalu základů v oddílu 6. Slouží ke kontrole správnosti a nákladů, nikoli k odhadu četnosti. Pořadí běhů bylo bez filtru, s filtrem, s filtrem, bez filtru. Poměr je vypočten ze součtů obou časů.

| q v miliardách | Základů | Bez filtru (ms) | S filtrem (ms) | Zrychlení | Stejných nálezů |
|---|---:|---:|---:|---:|---:|
| (1, 1,1] | 993 | 4977, 4933 | 2037, 2102 | 2,39× | 7 |
| (5, 5,1] | 2124 | 2171, 2105 | 770, 800 | 2,72× | 2 |

## 6. Mění priorita základů rychlost hledání?

    dotnet run -c Release --project experiments/MirrorBands -- --billions

Obě varianty používají přesný filtr. První jde vzestupně přes všechny základy √X < b ≤ 3√Y. Druhá nejprve projde b ≤ 2√Y, potom zbytek. Uvnitř každé skupiny seřadí základy sestupně podle součinu r/(r−1) přes různá prvočísla r dělící b²−1. Čas zahrnuje řazení. Ve druhém pásmu jsme obrátili pořadí variant. Jde o jeden běh každé varianty na známých datech. Časy nálezů jsou měřeny po dokončení příslušného základu.

| Základy | Pořadí | Postupné nálezy od startu (ms) | Celkem (ms) |
|---|---|---|---:|
| 31 623 až 99 498 | vzestupné | 1523, 4014, 15288, 17867, 18767, 21151, 27538 | 32411 |
| stejné | podle skóre | 1300, 3893, 6323, 7322, 8936, 12651, 21652 | 33217 |
| 70 711 až 214 242 | podle skóre | 1703, 1863 | 6750 |
| stejné | vzestupné | 1087, 4017 | 6164 |

V obou pásmech byly množiny nálezů shodné. Skóre zkrátilo dobu do posledního známého nálezu, první nález ve druhém pásmu ale přišel později. Celkový čas byl vyšší o 2,5 % a 9,5 %. Tento test nepotvrdil zrychlení průchodu, proto řazení zůstává v experimentu. Plánování úloh se součinovou podmínkou je samostatné a zůstává beze změny.
