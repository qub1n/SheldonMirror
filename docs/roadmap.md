# Plán vývoje

**Aktualizace 29. 12. 2026:** [Zadání pro Codex](search-application-spec.md) konkretizuje současný cíl úplné domény max(p,q)≤10^18, C# a milníky. [Nová teorie](exhaustive-search-theory.md) eliminuje průchod e a rozšiřuje metody na všechny délky a báze. V případě rozdílů v prioritách platí aktuální specifikace; následující text zachovává dřívější roadmap.

## 1. Referenční implementace (C#)

- Přesný převod číslic, obrácení, součin; testy s různými délkami zápisu, nulami, velkými základy a přetečením.
- Exaktní kontrola malých případů pomocí síta a jednoduché enumerace (referenční oracle).
- Regression testy podle [známých výsledků](known-results.md).
- Pro větší hodnoty oddělené rozhraní pro primalitu a přesné počítání prvočísel; vhodný algoritmus i dostupný rozsah ověřit benchmarkem.

## 2. Matematické zrychlení

- Implementovat a nezávisle zkontrolovat věty A–D z [teorie](theory.md); tvrdé filtry nesmí vyřadit pravé řešení.
- Používat přesnou digitovou a modulární aritmetiku, UInt128 nebo BigInteger podle rozsahu.
- Odvodit celočíselné hranice pro prefixy pořadí a rozdíly pořadí.
- Implementovat efektivní faktorizaci určeného součinu bloku a řešení kongruencí i v kompozitních bázích.
- Vést zvláštní větev tam, kde se délky čísel liší nebo mohou nastat koncové nuly.
- Zajistit rigorózní intervaly pro π v podporovaných rozsazích nebo je používat pouze jako heuristiku, dokud není jejich rigoróznost doložena.

## 3. Numerická a statistická vrstva

- Zreprodukovat a rozšířit [předběžné benchmarky](probabilistic-model.md).
- Kalibrovat rezidua Riemannovy R-funkce a aproximace s nulami zeta na dosud nepoužitých vzorcích.
- Srovnat deterministickou a cíleně vzorkovanou strategii, včetně délek 4–9 a složených základů.
- Měřit počet přeživších na CPU-sekundu i náklad přesné kontroly. Adaptivní priorita nesmí být zaměněna s úplností.

## 4. První velká kampaň

Priorita: max(p,q)>10^12. Experimentální rozsahy 10^15, 10^18 a do 10^19 jsou pracovní návrh, ne slíbená hranice úplné kontroly. Přínos každého rozsahu ověřit mikroměřením.

Každá pracovní jednotka zaznamená:

- algoritmus, commit, interval základu a hodnot p/q, konfiguraci prefixů a délku zápisu;
- úplný nebo vzorkovaný charakter hledání, seed, počet kandidátů v jednotlivých fázích a čas;
- případné uzavřené oblasti, čekající úlohy a kandidáty k nezávislé kontrole.

Checkpointy umožní pokračovat na notebooku po přerušení. Přesná verifikace nalezeného kandidáta bude zahrnovat prvočíselnost obou prvočísel, přesné pořadí, seznamy číslic, součin a obrácení v témže základu. Uchováme nezávisle reprodukovatelný certifikát výpočtu.

## Navržené členění budoucího řešení

| Část | Odpovědnost |
|---|---|
| Core | Digitová aritmetika, definice, matematické filtry |
| PrimeCounting | Garantované intervaly, heuristické aproximace, exaktní funkce π |
| Search | Generátory kandidátů, kongruence, faktorizace, skóre a plánování |
| Runner | CLI, paralelizace, checkpointy a výsledky |
| Tests | Malé úplné oracle, jednotkové a nezávislé regresní testy |
| Experiments | Konfigurace, výstupy a reprodukovatelné benchmarky |

Jde o návrh architektury; zatím není vytvořen kód ani zvolená konkrétní verze .NET.
