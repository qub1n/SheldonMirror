# Zadání pro Codex: SheldonMirror — úplný vyhledávač do 10^18

Datum: 29. 12. 2026. **Implementační zadání, nikoli zpráva o již hotové aplikaci.** Rozhodující je [nová matematická teorie](exhaustive-search-theory.md), doplňkově [předchozí dvojciferná teorie](two-digit-direct-search.md) a [roadmap](roadmap.md). Prototypy v experiments zachovat jako nezávislé referenční výpočty a benchmarky. Implementuj v C#; Python/C++ prototypy nejsou aplikační architekturou.

## 1. Cíl a priority

1. Vyvinout reprodukovatelný vyhledávač všech orientovaných netriviálních Sheldonových čtveřic (b,p,q,n,m) s max(p,q) ≤ 10^18 včetně, přes všechny celočíselné báze a délky, bez předpokladu p<q nebo stejné délky indexů. Známou (10,73,37,21,12) evidovat jako kontrolní. Kompletní definice v teorii. První vědecká priorita je k=2, pak délky ≥3, ale výchozí plán úplného běhu nesmí vynechat žádnou oblast.
2. **Nepoužívat hlavní dvojcifernou smyčku přes e**, ani naivní vnořený průchod všemi a,d,b,c. Implementovat přesný 2D afinní pás + signed BigInteger floor-sum, navázat obecnou 4D box/lattice metodu. U krátkých listů je výpis skutečných celočíselných kandidátů žádoucí. U delších délek využívat reverse interval DP a modulární faktorizaci.
3. Prokazatelná úplnost filtrů je důležitější než rychlost. Přesná celočíselná/intervalová aritmetika, přísný ledger dokončených úloh, žádná skrytá heuristická vyloučení. Heuristiky mohou plánovat priority a navrhovat zpřesnění, ne měnit deklarované pokrytí.
4. Výpočetní cíl 10^18 může být i s uvedenými metodami příliš náročný. **Nezavazuj se k dokončení celého limitu v jednom běhu.** Nejprve implementuj a testuj, odhadni náklady na vzorku pracovních úloh, pak uživatel rozhodne o dlouhém běhu. Nikdy nezaměňuj implementovanou doménu s prohledanou doménou.

## 2. Doporučená struktura a závislosti

C# command-line aplikace pro běžný Windows/Linux notebook, .NET 10 (net10.0, případný kompatibilní SDK zdokumentovat). Bez nutnosti GPU, bez placených služeb. Uchovat referenční experimenty mimo produkční src.

    SheldonMirror.sln
    src/SheldonMirror.Core/          digitové operace, integer arithmetic, gcd, prime test
    src/SheldonMirror.Numerics/      intervaly, li/E, prime rank bounds, floor-sum, lattice
    src/SheldonMirror.Search/        plán, work items, K2 a general K, scheduler, statistiky
    src/SheldonMirror.Cli/           CLI, checkpoint DB, exporty, zrušení
    tests/SheldonMirror.Tests/       unit/property/integration/reference
    experiments/                    stávající prototypy (neměnit jejich výsledky)
    docs/                           rozhodnutí, benchmarky, coverage formát

Není nutné přesně takto rozdělit assemblies, pokud stejná separace a testovatelnost zůstane. Odůvodnit případnou změnu. Používej ulong/long pro hodnoty ≤10^18, UInt128 pro kontrolované součiny/pozicové mezivýrazy, BigInteger pro obecné mocniny, signed floor sum, racionalitu, matice, počty. Žádné tiché overflow. Převody z double nesmějí ovlivnit správnost celých hranic nad 2^53. Čísla do CSV/JSON serializuj invariantně jako přesné celé hodnoty (pro JSON čtenáře JavaScriptu velké hodnoty ukládat jako decimal strings). Jasný signed floor/ceil při BigInteger dělení se záporným čitatelem.

Certifikovaná vysoká přesnost: doporučený knihovní backend MPFR nebo Arb/FLINT s explicitní podporou Windows/Linux, ověřeným směrovaným zaokrouhlením a zdokumentovanou licencí/instalací; volitelně vlastní intervalový backend se stejnou matematickou certifikací. li přes konvergentní řadu a ohraničený zbytek viz teorie §6; E se stejnou řízenou přesností. Nelze použít System.Math.Log + odhadnuté epsilon jako důkaz. Fast path může mít double pro návrh kontrakce/order, ale odmítnutí musí mít certifikovanou oporu. V režimu bez nativní numeriky buď bezpečně hrubší fallback, nebo explicitní chyba; neprezentovat heuristické výsledky jako complete.

Prvočíselnost pro uint64: deterministický Miller–Rabin se zdokumentovanou sadou svědků platnou pro celý uint64 (např. 2,325,9375,28178,450775,9780504,1795265022), s UInt128 modular multiplication a testy pseudoprvočísel; malá síta jako předfiltr. Přesné π a případně nth prime: rozhraní IPrimeCounter s nezávislým malým sítem + externí [primecount](https://github.com/kimwalisch/primecount) (CLI subprocess nebo stabilní native API, pin/record verze). Pro velké p,q default použij Gourdon, případný nález ověř jiným přesným algoritmem (např. Deleglise–Rivat), rozdíly hlásit a nezavírat úlohu. Drahé π volání až po všech levných filtrech a skutečné primalitě. Cache přesných ranků podle x a verze backendu. U nového nálezu nezávislý verifier musí přepočítat i digitové podmínky, ne věřit uloženému n,m. Nedostupný primecount znamená unresolved/pending verification, nikoli no solutions. Zadání nevyžaduje instalaci nástrojů či spuštění dlouhého běhu bez uživatele.

## 3. Funkční implementační milníky a akceptace

### M0 — společná definice, orákulum, plán domény

- N parametr, default 1000000000000000000, limit inclusive max(p,q). Referenční [she_full_oracle.py](../experiments/general/she_full_oracle.py) pro malé N je schválně bez matematických filtrů; úplné báze 2..p−1 a ranky ze síta. Výstup pro N=5000 právě (10,73,37,21,12). Udržuj jako nezávislé orákulum, ne produkční vyhledávač.
- Implementuj DigitOps.Digits, Reverse, Product, integer powers/roots, canonical lengths, přesné endpointy. Podmínka čtyř různých hodnot. Jednociferný případ a n<b lze bezpečně vyloučit. p<17 speciální úplná větev.
- Generuj celou doménu přes disjunktní M pásma (např. dekády s [lo,hi) kromě posledního N+1), k=2..60, b v přesném rozsahu z teorie §1. U p≥17 použij 42*x>b pro nevedoucí číslice a součinový limit; pro p<17 neaplikovat podmínky založené na π(x)>x/log(x). Žádné předpoklady o prvočíselnosti b. Partition high a,b,c,d, base ranges a digits musí skutečně pokrývat všechny původní integer boxy; vnitřní ořezy zaznamenat důvodem.
- Malé integrování: algoritmus pro N=73 musí obsahovat známé řešení, stejný p,q v N=72 nesmí; pro N=5,50,73,100,1000,5000 porovnej celé řešení proti orákulu. Test libovolných orientací i p,q rank délky s nulami nezávisle na tom, zda malé příklady mají reálný výsledek.

### M1 — rigorózní numerická jádra

- Signed FloorDiv, CeilDiv, FloorSum(BigInteger n,m,a,v) a AffineStrip.Count/Enumerate (teorie §3.1). Testuj n=0, m=1, záporné sklony, záporné posuny, paralelní hranice, nulovou šířku, rovnost na celočíselných hranách, b nad 2^53, velké jmenovatele. 10 000+ random testů proti přímému sum/floor; 1000+ pásů proti brute small; obrovský prázdný pás musí skončit bez enumerace jednotlivých b.
- Certifikované Interval, Log, Sqrt, Li, PrimeBounds, Dual/Gradient nebo explicitní derivace, outward rounding. Otestuj hranice x=2,17,10^12,10^18; porovnej enclosure s přesnými ranky síta na tisících bodů; testy přesnosti blízko hranic a upgrade precision. Pro li řadu eviduj dokázanou horní mez zbytku. Zaváděj racionální afinní obaly pouze s doloženým R; verify v random interior samples jako sanity test, nikoli náhrada důkazu.
- Miller–Rabin testy známých pseudoprvočísel, overflow a primality blízko limitu. Sítové π kontrola; primecount test malých a středních známých π (např. π(10^9)=50847534, π(10^12)=37607912018); drahé vyšší testy jsou manuální benchmark, ne default CI.
- Každá odmítací funkce vrací Reject(reason) nebo přeživší interval, případně Unknown — nikdy negenerovat reject při výjimce, timeout nebo nerozhodném zaokrouhlení.

### M2 — úplné K2, bez e

- TwoDigitCandidate: x=(a,b,c,d); e=ac−db dopočíst bez smyčky. Obě hladká rezidua F1,F2, obě orientace p<q / p>q. Exact domain contractor: a,c≥2, 1≤d<a, 1≤e<c, a,c<b, p,q≤N, gcd(a,b)=gcd(c,b)=gcd(a,c)=1. Na shortlistu obě Bütheho meze, primalita, π(p), až pak π(q).
- Fixní a,d: certifikovaná inverze a z interval a Taylor/gradient strip (teorie §3); Count odfiltruje velké prázdné bloky, Enumerate vypíše pouze lattice body. Pás obaluje libovolné řešení i při špatném Taylor kroku; adaptivní rozdělení je zrychlení. Neenumerovat e. Legacy she_direct.py a she_strip.py mají numerická omezení, přepis do C# dělej z důkazu. Při M pásmu obecné p/q bounds bez starého assert.
- Široké a,d intervaly: obecný TwoDigitBoxSolver (teorie §4), kontrakce p,q,n,m,e, afinní rezidua, dělení všech 4 dimenzí. Minimální korektní fallback přes intervalovou branch-and-bound (ne hlavní globální naivní smyčka). Implementuj i 4D lattice enumerator: přesné lineární transformace, racionální Gram–Schmidt a sphere enumeration (LLL volitelné zrychlení); nebo jiný exaktní polytope integer enumeration s dokumentovanou úplností. Při vyčerpání rozpočtu uzel nerozhodnutý, rozděl jej nebo ulož ke zpracování. Otestuj výpis bodů z malých 4D boxů proti brute včetně nulové šířky, záporných koeficientů, det !=±1, LLL transformace a bodů na hranici.
- Na N do 5000 porovnej celý výsledek K2 s orákulem; navíc porovnej **všechny analytické kandidáty** z náhodných malých boxů (nikoli jen velmi vzácná řešení). Obě orientace a složené báze musely být zastoupeny, vzorek nevybírat pouze z p<q. Zvyš N dle benchmarku.
- Reprodukuj předchozí vymezené oblasti: q∈[10^12,10^15), p<q, a≤4096 a q∈[10^15,10^18), p<q, a≤512. Legacy dvojciferný výpočet po analytických mezích 861/1091, obě prime 8/13, všechny přesně vyřazené. Všechny 21 řádků z data/direct-two-digit-candidates.csv musí být vypočteny či jejich vypuštění vysvětleno rigorózním silnějším filtrem. Při rozdílech (možné kvůli certifikaci) exportuj seznam a důvod, nedus výsledky jen pro shodu počtů. Převést count metrics: old_e_count pouze diagnostika, nové e-iterations = 0 pro hlavní solver.
- Velká a,d jsou klíč k úplnosti. Po M2 nehlaš, že rozsah je prohledán, pokud jen miniaturní subset proběhl. Lattice solver je výzkumné riziko: měř výkonnost vs intervalový fallback, neodvozuj univerzální složitost z prototypu při fixních a,d.

### M3 — obecná délka k≥3

- DigitBoxSolver: Horner intervaly p,q, produkt, monotónní rank bounds, součinový budget, endpoint gcd a malá síta. Zpracuj b ranges nebo fixní b, adaptivně děl neznámé číslice a b; průnik s M pásmem a limitem. Hlavní řešič musí využívat blokovou faktorizaci, reverse DP a last-digit inverse, ne úplnou enumeraci všech digitových vektorů.
- ReverseIntervalDp.Count(base,r,nlo,nhi,mlo,mhi,knownSuffix) dle teorie §5.1. Přesný BigInteger počet a existence. Rozhodnutí per-r, leading zeros v reverse přípustné, nelepit nulu na n vlevo. 5000+ random reference testů; n=120,b=10,m=21; b=10^9, r=2, interval všech n a m dává 10^18−10^9 bez iterace přes bázi. Přidat testy stejného n interval s prázdným reverzním průnikem a suffichem n.
- BlockProductSolver: padded prefix m, reverse do n suffix; obecné gcd řešení A*U≡R mod b^t; enumerace všech produktů v bounded progression; úplné uspořádané faktorizace s digit bounds. Testy g=1, g>1 dělitelné i nedělitelné, modulus=1, n s trailing zero, více shodných faktorů, multiple r. Neznámé U=1 a známé A=1 musí být korektně posouzeny (je-li A=1 a jde o poslední číslici, n<b => reject).
- LastDigitInverse: fixní prefix, A≥2; invertovat monotónní pás; případně exact π bisekce. Testy hranice c=1,b−1 a nulový počet kořenů. Obecné single digit inverze jen při certifikovaném znaménku derivace.
- Vzácnější případ ranků kratších než k a koncových nul v n musí projít DP či bezpečným fallback. Použít starou trojcifernou specializaci jen s prokázanými předpoklady, nikoli jedinou větev. Pro N=5000 full solver (=small p + K2 + general) shoda s oracle. Pro každou z k≥3,4,5 na malých intervalech porovnej aplikační kontraktory proti oracle přibližných kandidátů, aby absence řešení nebyla jediný test. Random generuj malé boxy a ověř, že žádný skutečně vyhovující bod z brute nezmizel.
- Limit 10^18 podporovat bez pevných cap k=3/4/a, bez prime-only base. Full run může být nedokončen; to je výpočetní otevřený problém, nikoli chyba návrhu domény.

### M4 — plánování, persistence, verifikace, benchmark

- Úlohy id = hash canonical (algorithm_version, config, M range, k, b range, digit/a,d intervals, path). Orientaci explicitně zaznamenat; pořadí p,q nesmí kanonizovat tak, že ztrácí součinová podmínka. Canonical identita řešení (b,p,q,n,m).
- Ledger (doporučeno SQLite WAL s transakcemi a deduplikací), stavy pending/running/split/completed/unresolved/error; důvody odmítnutí, count a checksum/manifest dětí (partition original parent). Split parent není complete dokud nejsou complete všechny děti; po restartu vrátit nedokončené running na pending. Při rozdělení nebo dokončení atomicky zapsat potomky/statistiky/candidate results. Kontrakce zaznamenat typ/parametry/interval důkazu; certifikace režimu s verzí matematiky a numeriky. Výsledky z různých verzí neslučovat jako kompletní bez migrace a kontroly.
- Worker pool, nastavitelný CPU limit/max threads, bounded fronta, cancellation Ctrl+C (zapsat checkpoint a neoznačit zbytek hotový). Průběžný report čas/boxes/throughput/candidates po filtrech/prime_calls/exact rank rejected/confirmed, pending count i unresolved. Coverage manifest nesmí předstírat % kompletnosti z modelových vah; zobraz skutečné dokončené disjunktní rozsahy a explicitní gaps. Procento jen s deklarovanou metrikou (např. normalizovaný disjunktní počet root úloh), nikdy % pravděpodobnosti.
- Export solutions.csv (b,p,q,n,m, k, orientation, evidence), analytic-candidates.csv/unresolved.csv, coverage.json, run-metadata.json s git SHA, SDK, platform, CPU/vlákna, knihovními verzemi, konfigurací, precision, bounds source a časy. Pro exact verifikaci neukládat pouze rozdíly ranků; ulož skutečné π(p),π(q), výpočetní backend/metadata. Nezapomeň že všechny hodnoty přes 2^53 musí zůstat celé.
- Pokud najdeš neznámou čtveřici, ulož nezávisle auditovatelný záznam, zastav/pokračuj dle --stop-on-first (default ne pro úplný režim), upozorni uživatele. Nepublikuj automaticky žádost o cenu, soutěžní podmínky ještě nejsou ověřené.

## 4. CLI kontrakt (návrh)

Pravidelný režim je certifikovaný; heuristický režim musí být explicitní a výsledky oddělené.

    dotnet run --project src/SheldonMirror.Cli -- plan --max 1000000000000000000 --db search.db
    dotnet run --project src/SheldonMirror.Cli -- search --db search.db --threads 4 --time-limit 00:15:00
    dotnet run --project src/SheldonMirror.Cli -- resume --db search.db --threads 4
    dotnet run --project src/SheldonMirror.Cli -- status --db search.db
    dotnet run --project src/SheldonMirror.Cli -- export --db search.db --out results
    dotnet run --project src/SheldonMirror.Cli -- verify --base 10 --p 73 --q 37
    dotnet run --project src/SheldonMirror.Cli -- benchmark --max 1000000 --threads 1
    dotnet run --project src/SheldonMirror.Cli -- oracle --max 5000

Volitelné filtry --min-max-prime, --digits 2, --base-min/--base-max, --a-max, --orientation pouze pro omezené explicitní plány; stav výsledku vždy partial relative to full domain, i když vybraná úloha complete. Plán default bez těchto omezení, orientace both. Parametr --rank-budget apod. smí odložit, nesmí uzavřít kandidáta. Heuristický mode nepoužívat v úplném ledgeru. Příkazy/testy uvést a ověřit v README.

## 5. Benchmark a výstup prvního Codex cyklu

Nejdřív M0+M1, potom M2 (fixní pás, full K2 box, 4D experiment) a M3. Pokud se do jednoho cyklu nevejde, commituj malé funkční milníky s testy, seznamem otevřených rizik a konkrétním TODO, nic nevydávej za hotové. Zachovej stávající dokumenty, nepiš znovu starou numerickou teorii. Výstupy ideálně do samostatné development větve/PR podle pokynu majitele.

Benchmarkovat:
- oracle N=5000 a porovnání kandidátů na malých náhodných boxech, opakovatelné seedy;
- všechny uniformní straty po velikosti b/M a a, včetně a velkého a orientace p>q, nikoliv jen modelově příznivé malé a;
- legacy oblasti M2 (výpis a porovnání kandidátů);
- náklady 4D mřížky (boxes, relaxace, lattice count/sphere leaves, reject rate), porovnání s fallback, kdy split/reduce;
- k≥3 podle délek a velikosti b, DP counts, modulární/faktorizační filtrování, celý solver vs test reference;
- přesná rank verifikace time separately, peak RAM, dávkové checkpointy, výkon per CPU-thread a determinismus restartu.

Odhad celého běhu extrapolovat s nejistotou ze stratifikovaného workloadu, ne z jedné omezené oblasti; neextrapolovat pro nenaměřené straty. Při příliš velkém workloadu výslovně uveď limity a doporuč nový teoretický vývoj či konkrétní další benchmark. Nespouštěj automaticky neomezené několikadenní vytížení notebooku. Žádná implementace neumí předem dokázat, že běh do 10^18 je levný.

## 6. Definition of done

A) Implementační: build/test úspěšný, CLI a reprodukce oracle/benchmarků fungují, full domain planner vyčerpávající, 2D strip bez e, obecná K2 i K≥3 jsou korektní, 4D výzkumná větev vyhodnocená, certifikovaná numerika a přesná verifikace, checkpoint/restart a coverage audit. Pokud 4D optimalizace není hotová, deklaruj samostatně stav "correct fallback, optimization pending"; pokud certifikovaná numerika chybí, deklaruj experimentální režim, nikoliv hotový úplný vyhledávač.

B) Výpočetní: teprve když všechny úlohy pro max(p,q)≤10^18, all bases/k, oba směry jsou certifikovaně complete a žádný pending/unresolved/error, může log říci "exhaustive search completed". To není současný stav a není požadováno spustit celý takový běh v prvním Codex cyklu.

C) Vědecký: každá nová čtveřice důkazně ověřena, nebo úplný export certifikovaných oblastí bez výsledku. Dokumentuj i negativní výsledky, odstranit případné chyby a invalidovat dříve prohledané oblasti, kterých se chyba dotýká. Nepoužívej náhodový model jako argument pro vyřazení.
