# Dvojciferná větev s 4D mřížkou

[Implementace](../src/SheldonMirror/Lattice4.cs) používá přímo trojúhelníkovou strukturu H z [teorie §4.2](exhaustive-search-theory.md). Jde o variantu přesného výpisu celočíselných bodů polyedru. Vynechává obalovou kouli i LLL. Široké intervaly řeší předchozí kontrakce a půlení. Na uzlu s nejvýše 64 dvojicemi (b,a) a volným a nebo d se zkusí výpis.

## Bezpečnost pásů

Všechny souřadnice jsou odchylky δ od celočíselného středu boxu. Velké písmeno označuje střed, w největší odchylku příslušné souřadnice. U = 2²⁰. Pro v = p nebo q odhadujeme Uπ(v) − s(v−v₀). Na jednom segmentu cache se s volí zaokrouhlením dolů ze spodní meze směrnice v měřítku U. Obě nezahlazené přímky po odečtení s mají nezápornou směrnici. Pro dolní mez se proto použije levý konec, pro horní pravý a na obou koncích je rezerva U pro celočíselné zaokrouhlení. Přes více segmentů nebo v sítu použijeme s = 0 a monotonii π.

První pás vzniká dosazením n = ac a p = ab+c. Po odečtení konstanty UAC má lineární část F a chyba je nejvýše

    U wa wc + sp wa wb.

Druhý využívá přesnou identitu m = B(ac−bd) + E δb + d + (e−E)δb, kde e = ac−bd a E je střed zaručeného intervalu e. Po dosazení q = bc+a a odečtení konstanty U(B(AC−BD)+D) má lineární část G a chybu nejvýše

    U (B(wa wc + wb wd) + we wb) + sq wb wc.

Každý člen odhadu je součin horních mezí absolutních odchylek. Výpočet pásů používá kontrolované Int128. Enumerátor použije Int64 jen při ověřené mezi všech částečných součtů, součinů a rozdílů.

## Úplnost výpisu

Transformace z = (δb, δa, F, G) má determinant (UA−sp) U(1−B²), který je pro uvažované báze a číslice nenulový. Pro každou přípustnou dvojici prvních souřadnic platí následující.

1. Předobraz uzavřeného pásu F je jediný interval δc. Jeho celočíselné konce určí matematické ceil a floor.
2. Z G se odečte rozsah příspěvků δd. Průnik s intervalem δc zachová všechny přípustné body.
3. Pro každé zbývající δc se vypočte přesný celočíselný interval δd z G. Tak se vypíší právě body Hℤ⁴ uvnitř obou pásů a původního boxu. Nevzniká předpoklad jednotkového determinantu.
4. Výstup se ověří v původních nelineárních podmínkách. Po vyčerpání 192 dílčích kroků nebo překročení kapacity 64 bodů se celý dočasný výsledek zahodí a solver rozdělí box. Částečný výpis nikdy neuzavře úlohu.

V coverage.json odpovídají výpisu čítače lattice empty, lattice solved, lattice points a lattice split.

## Reprodukce

Z kořene repozitáře spusťte `dotnet run -c Release --project tests/Tests -- --benchmark`. Testuje se i 4 000 náhodných boxů proti přímému výčtu všech bodů, 2 000 vzorků pro meze pásů, nulové šířky, záporné koeficienty a vyčerpání rozpočtu. Přepínač --primecount navíc ověří přesné ranky historických kandidátů podle [návodu](windows.md).

Jedno měření na tomto počítači, pouze K=2 na jednom vlákně bez zápisů checkpointů, vždy nejdřív původní větev. Na pozadí běžela služba. Měřené časy zahrnují rozdíly v zahřátí cache.

| Horní mez | Původní čas | S mřížkou | Původní počet boxů | S mřížkou |
|---:|---:|---:|---:|---:|
| 10⁶ | 471 ms | 396 ms | 239 670 | 99 056 |
| 10⁷ | 3 773 ms | 2 546 ms | 1 967 901 | 846 783 |
| 10⁸ | 36 040 ms | 23 576 ms | 17 749 324 | 8 253 912 |

V obou režimech se shodují množiny dvojic prvočísel před přesným ověřením. Počet mezilehlých bodů před testem prvočíselnosti se může lišit kvůli odlišnému pořadí filtrů. Měření neposkytuje odhad výkonu pro větší báze ani jiné délky.
