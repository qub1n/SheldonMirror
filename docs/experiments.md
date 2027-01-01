# Referenční výpočty a data

[Vyhledávač](../src/SheldonMirror) a [experimenty](../experiments) používají několik různých podmínek výběru. Pro porovnání počtů je důležité, zda limit platí pro obě prvočísla, kterou orientaci součinu požadujeme a zda se smí zkrátit pořadí.

## Co představuje jeden řádek

| Data | Výběr | Metoda a reprodukce |
|---|---|---|
| [1 007 zrcadel](../data/mirrors-100b.csv) | Obě prvočísla do $10^{11}$. Součin se posuzuje dodatečně. | [Katalog a kontrola pořadí](mirror-results.md) · [Četnosti](mirror-frequency-100b.md) |
| [80 zrcadel](../data/mirrors-100m.csv) | Nezávislý průchod do $10^8$ včetně jednosměrných reverzí. | [Průzkum a kontrolní síto](mirror-patterns.md) |
| [111 dvojciferných zrcadel](../data/mirror-k2-400m.csv) | Základy do 40 000, obě prvočísla do 400 milionů. | [Vliv dělitelů základu na prioritu](base-patterns.md) |
| [7 516 kandidátů](../data/exact-product.csv) | Obě prvočísla do miliardy, první pořadí odpovídá součinu. | [Přesný součin](exact-product.md) |
| [183 delších zápisů](../data/long-product.csv) | Alespoň čtyři číslice, $p<10^{10}$, $q$ může být větší. | [Přesný součin od čtyř číslic](long-product.md) |
| [21 dvojic prvočísel](../data/direct-two-digit-candidates.csv) | Dva omezené dvojciferné běhy. U všech nesouhlasí přesné první pořadí. | [Přímá inverze a ověření](two-digit-direct-search.md) |
| [Minima vynechání](../data/dmin-decades.csv) | Obě požadovaná pořadí musí vzniknout ve stejné podposloupnosti prvočísel. | [Definice minima](dmin.md) · [Záporné kontrolní případy](rank-counterexamples.md) |
| [Odchylky pořadí](../data/rank-minima-decades.csv) | Nejmenší maximum absolutních chyb mimo známou kontrolu. Nad miliardou jde o horní meze. | [Graf, výpočet a rozsah](rank-minima.md) |

## Od geometrie k programu

- [Matice zrcadlení](mirror-geometry.md) převádí číslice na dvojice hodnot. [Přenos po hyperbole](mirror-transfer.md) zachovává součin. [Matice číslic](mirror-area.md) ukazuje transformaci známé dvojice a [determinant](determinant-bound.md) měří orientovanou plochu.
- [Výběr hyperboly](hyperbola-selection.md), [inverze základu](base-inversion.md) a [pořadí uvnitř bloku](prime-rank-transfer.md) vysvětlují, jak získat intervaly kandidátů. [Pásy podle poměru číslic](two-digit-skip-gap.md) popisují samostatný omezený výpočet.
- [Počet bodů mezi hyperbolami](mirror-sieve.md) ukazuje, co lze zjistit z rozdílu pořadí. [Částečné síto](crossing-sieve-bound.md) a [filtr podle poměru](mirror-sign.md) uvádějí měření a důvody pro volbu metody.

## Měření vyhledávače

| Metoda | Co se porovnávalo |
|---|---|
| [Mřížka](lattice4.md) a [meze číslic](rank-digits.md) | Počet zpracovaných oblastí a shoda kandidátů před přesným ověřením. |
| [Řezy podle pořadí](rank-cuts.md) | Přímé určení první číslice nebo intervalu základů. |
| [Skupiny pořadí](mirror-bands.md) a [okna prvočísel](mirror-windows.md) | Počet čtení ze síta a čas průchodu bez součinu. |
| [Lokální meze a příprava síta](local-bands.md) | Výpočet součinů v jednom bloku a paralelní tvorba tabulek prvočísel. |
| [Tabulky součinů](rank-tables.md) a [krátká okna](rank-crossings.md) | Sdílení rozkladů, obracení po řádcích a společná omezení více číslic. |

[Krátké testy](search-application-spec.md) nevyžadují instalaci služby. Některé samostatné experimenty vytvářejí velká síta nebo přepisují výstupní CSV. Jejich výsledky se nezapočítávají do [pokrytí hlavní úlohy](windows.md#stav-a-export).
