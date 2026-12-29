# Úplné pokrytí do 10^18: eliminace e, celočíselné mřížky a digitové DP

29. 12. 2026. Navazuje na [přímé dvojciferné hledání](two-digit-direct-search.md) a [matematickou teorii](theory.md). Praktické zadání je v [specifikaci vyhledávače](search-application-spec.md).

**Stav:** odvozené nutné podmínky, návrh úplného konečného algoritmu a ověřené dílčí prototypy. Nejde o výsledek úplného prohledání do 10^18. Dvojciferný prototyp bez cyklu přes e drží stejná omezení a, orientace a numerické certifikace jako předchozí experimenty. Obecná 4D mřížková větev a úplný vyhledávač zatím nejsou implementovány ani benchmarkovány. Dosažitelnost celého rozsahu na notebooku není prokázána.

## 1. Přesná doména, bez vynechání žádné báze či orientace

N = 10^18, p,q ≤ N, b ≥ 2 celočíselný. Hledáme orientovanou podmínku
q=R_b(p), n=π(p)=P_b(p), m=π(q)=R_b(n), všechna čtyři čísla různá.
R_b obrací kanonické číslice a zahazuje vzniklé úvodní nuly. P_b je součin všech číslic. Zapisujeme jak p>q, tak p<q; záměna není symetrie součinové vlastnosti. Známou (10,73,37,21,12) zahrnujeme do výsledků jako kontrolní, nikoli novou. Limit je **maximum prvočísel**, nikoli limit báze, indexů ani rozsah pouze nad 10^12. Soutěžní definici zkontrolovat zvlášť.

Jednociferný p nemůže splnit p≠q. Nula v číslicích p znamená n=0, nemožné. Obě prvočísla tedy mají stejných k≥2 nenulových číslic. Pro p<17 stačí nezávisle přesně vyzkoušet konečný seznam p=2,3,5,7,11,13 a 2≤b<p; b≥p dává jednociferné p. Tento oddělený případ může mít q>p, proto filtrujeme podle p, nikoli M=max(p,q).

Pro p≥17 použijeme π(p)>p/log(p). Nechť M=max(p,q), a vedoucí a c poslední číslice p. Platí
n=a*c*product(middle) > a*b^(k-1)/log(p).
Protože ostatních k−2 číslic je <b, plyne c>b/log(p). Totéž platí pro každou nevedoucí číslici. Tedy q≥c*b^(k−1)>b^k/log(p) a:

    M < b^k < M log(M) ≤ N log(N) < 42 N.

Poslední ostrá konstanta 42 je záměrně bezpečné celé číslo pro N=10^18. Všechny nevedoucí číslice x splňují 42*x>b a
    42*(b−1)^(k−1) > b^(k−1).
Druhá podmínka vyplývá ze stejného součinového odhadu po vydělení a. U fixního b může vyloučit celé k. U intervalu b je poměr (b−1)/b rostoucí, takže lze bezpečně zkoušet jeho horní hranici.

Navíc b^(k−1)≤min(p,q)≤N, k≤1+floor(log_2 N)=60, b≥2. Pro interval maxima [X,U] včetně obou mezí můžeme použít přesné celočíselné odmocniny:
    b^k > X, b^k < 42 U, b^(k−1)≤U.
Použití >X místo >M je nutná, ne postačující podmínka. Alternativní slabší uzavřené hranice jsou bezpečné. Pro k=2, N=10^18 je b≤floor(sqrt(42N−1))≈6,481·10^9; k=3 přibližně 3,48·10^6; k=4 přibližně 80,5 tis. Každý skutečný základ je v konečném prostoru, včetně složených a malých. Přísný limit M ověřit na listech.

Pro vedoucí/poslední číslici v dvojciferném případě platí 1≤a,c≤min(b−1,floor((U−1)/b)) a a,c≤floor(sqrt(U)), protože a,c<b. Nepoužívat limit a=4096/512 z experimentů.

## 2. Dvě hladké nerovnosti bez e (dvojciferný případ)

Zápis: p=ab+c, q=cb+a, n=ac=db+e, m=eb+d. n<b by znamenalo R_b(n)=n a p=q. Z gcd(c,b)=gcd(a,b)=1 vyplývá gcd(ac,b)=1, takže e≠0; m má dvě číslice. Nutně a,c≥2, 1≤d<a, 1≤e<c, a≠c; gcd(a,c)=1. (Důkazy v předchozí teorii.) Pak **eliminujeme e přesně**, nikoli aproximací:

    e = ac−db
    m = b(ac−db)+d = abc−d(b²−1).

Nechť E(x) je Bütheho jednostranná chyba, kde pro 2≤x≤10^19:
    0 < li(x)−π(x) ≤ E(x)
    E(x)=sqrt(x)/log(x)*(1.95+3.9/log(x)+19.5/log(x)^2).

Zdroj: [Büthe, věta 2, (1.9),(1.10)](https://arxiv.org/pdf/1511.02032).
Definujeme hladké reziduální funkce nad reálnými x=(a,b,c,d):

    F1(x)=ac−li(ab+c)
    F2(x)=ac−db−(li(cb+a)−d)/b.

Každé řešení splňuje
    −E(p) ≤ F1 ≤ 0
    −E(q)/b ≤ F2 ≤ 0.

Tyto dvě pásové nerovnosti spolu s celočíselnou aritmetikou, 1≤e<c a přesným ověřením kandidátů fungují bez rozdílu pro p>q i p<q. Nenahrazují přesnou rovnost π. Vysoký základ zvětšuje mřížku, ale E(q)/b je malé (řádově logaritmicky klesá, protože q<b²). F2 proto poskytuje velmi tenký pás.

## 3. Fixní a,d: e-free řešení přes celočíselný pás v (b,c)

V předchozí teorii jsme získali interval b∈[B0,B1] a z=e/c∈[z0,z1] ⊆[0,1] po monotónní inverzi. Pro každý takový interval:
    c/b=d/(a−z)
    c∈[B0*d/(a−z0), B1*d/(a−z1)].

Předchozí implementace vyžadovala q≥X>(a+1)B1. **Obecné rozšíření:** vezmi obě p,q v [2,U], p=b*(a+d/(a−z)), q=b²*d/(a−z)+a. Kontrakcí q,p,z,b zužuj bez podmínky p<q; dolní mez q≥b²/log(U) pro p≥17, horní U. Pro M v [X,U] musí alespoň jedno z p,q dosáhnout X; rozděl orientace nebo použij disjunkci. Inverzi T=p/li(p) s přesnými intervaly prováděj pouze v doméně, kde byla doložena monotonie; jinak bezpečná intervalová bisekce nebo přímá 4D větev níže. Starý kód nelze jen zbavit assert a považovat za úplný.

Pro fixní a,d pracuj s F2(b,c), nikoli s H(b,e). Na celém obdélníku b∈[B0,B1], c∈[C0,C1] s b>0,q=bc+a>1:
    F2_b = −d−c/(b log q)+(li(q)−d)/b²
    F2_c = a−1/log q > 0 pro uvažovaná p,q≥17 a a≥2.
Druhé derivace:
    F2_cc = b/(q log(q)^2)
    F2_bc = c/(q log(q)^2)
    F2_bb = 2c/(b² log q)+c²/(b q log(q)^2)−2(li(q)−d)/b³.

Zvol střed (b0,c0) v obdélníku. Označ wb,wc maximální odchylku souřadnic od středu. Nechť Mbb,Mbc,Mcc jsou certifikované horní meze absolutních hodnot druhých derivací na *celém* obdélníku (nikoli jen v koncových bodech, užij intervalovou aritmetiku). Taylorův zbytek je nejvýš
    R = Mbb*wb²/2 + Mbc*wb*wc + Mcc*wc²/2.

Alternativně použij obecný intervalový gradient z §4. Je-li Δ certifikovaná horní mez E(q)/b pro možné kandidáty a L(b,c) přesná racionální afinní aproximace F2 včetně rezervy na numerickou chybu R,
    −Δ−R ≤ L(b,c) ≤ R.

Toto jsou dvě rovnoběžné přímky, které lze při kladném koeficientu c přepsat
    l(b) ≤ c ≤ u(b),
kde l,u jsou racionální afinní funkce. Jejich rozdíl je konstantní, nezáporný. V této oblasti lze najednou najít všechny celočíselné dvojice (b,c), **bez enumerace b ani e**. Teprve z těchto bodů dopočítáme e=ac−db; kongruence db≡−e mod a je automaticky splněna.

### 3.1 Přesné počítání bodů pomocí floor-sum

Pro celé b∈[L,H], afinní dolní l(b) a horní u(b) s l≤u je počet bodů v pásu (bez dodatečného obdélníkového omezení c):
    count(L,H)= Σ_{b=L..H} [floor(u(b))+floor(−l(b))+1].
Vzorec včetně rovnosti hranic platí i při záporných koeficientech. Součet běžných floor funkcí vyhodnotíme přes celočíselnou eukleidovskou rekurzi
    FloorSum(n,m,a,v)=Σ_{i=0..n-1} floor((a*i+v)/m), m>0.
Převod u(b)=(A*b+V)/m: v=V+A*L, n=H−L+1. Podepsaná a,v normalizovat matematickým divmod (zbytek 0..m−1), nikoli C# truncating dělením. Algoritmus O(log m) eukleidovských kroků, nikoli O(H−L). [Reference pro floor-sum](https://atcoder.github.io/ac-library/master/document_en/math.html); implementuj BigInteger verzi bez modulárního overflow.

Pokud count=0, vyřaď celý interval. Jinak rozděl [L,H] na dvě disjunktní poloviny a rekurzivně vypiš jen neprázdné; na listě b vypiš od ceil(l(b)) po floor(u(b)). Pro K bodů má strom nejvýše O(1+K log(H−L+1)) počítání, může ale obsahovat mnoho falešných bodů širokého obalu. Všechny vypsané body ještě filtruj původním obdélníkem a digitovými/rank podmínkami. Pokud pás l,u protíná další hranice c, lze nepovinně rozdělit na intervaly, kde jsou aktivní konkrétní racionální přímky. Neodčítej počty pro nesprávně seřazené hranice.

Při velkém Taylorově zbytku adaptivně půl interval b a znovu spočítej užší c rozsah z poměru c/b (případně zpřesni z). Alternativně rozděl c. Zbytek je bezpečný i v širokém pásu; volba dělení je výkonnostní, nikdy důvod k vyloučení bodů.

### 3.2 Změřený numerický prototyp

[Implementace she_strip.py](../experiments/two-digit/she_strip.py) používá starou první inverzi, výše uvedený Taylorův pás a přesná racionální floor-sum počítání, ale samotný obal li, E, derivací a z je floating-point s rezervou. **Není certifikovanou intervalovou implementací.** Záměrně má stejné omezení orientace a a jako předchozí běhy, aby šlo výsledky porovnat.

| Metrika | 10^12≤q<10^15, a≤4096 | 10^15≤q<10^18, a≤512 |
|---|---:|---:|
| Kombinace celých b v první inverzi (součet přes a,d) | 337599649 | 78861077 |
| Starý počet zkoušených e | 355478 | 64140 |
| Nový počet zkoušených e ve smyčce | 0 | 0 |
| Afinních pásů | 52943 | 1383 |
| Volání count | 159975 | 155847 |
| Body z pásů před dalšími filtry | 4190 | 5729 |
| Po obou analytických mezích a digitových filtrech | 861 | 1091 |
| Obě prvočísla | 8 | 13 |
| Čas numerické části (jeden běh, souběžně obě oblasti) | 24,28 s | 3,30 s |

Identických všech 21 prvočíselných kandidátů potvrzeno porovnáním přesných celočíselných devític s [předchozím CSV](../data/direct-two-digit-candidates.csv); přesné π(p) je v předchozím experimentu vyloučilo. Žádné nové řešení. 10 000 náhodných testů signed floor-sum a 1000 náhodných testů enumerace pásu shodně s přímým výpočtem. Časy odpovídají podmínkám běhů; neprokazují univerzální zrychlení. Druhý běh byl přibližně stejně rychlý jako starý. Počet afinních pásů a floor-sum operací je jiná metrika než počet e.

## 4. Velké a,d: obecná čtyřrozměrná mřížka a úplná větev

Není rozumné projít všechny dvojice a,d až do a=10^9. Fixní větev je jen zrychlení/přechod k celočíselné mřížce. Globální metoda nesmí mít její omezení.

Rozděl celočíselný prostor (a,b,c,d) do disjunktních uzavřených boxů (integer intervals a split [lo,mid], [mid+1,hi]). Kořen odvodit z §1 a 1≤d<a, a,c<b, 42c>b, p,q v limitu, n≥b. Z podmínek F1,F2, e≥1, e<c a geometrie p,q,n,m kontrahuj intervaly; po kontrakci nikdy nesmí zmizet skutečný bod. Na širokých boxech je možno nejprve užít levné bounds consistency, na užších výkonnější afinní pásy.

### 4.1 Obecná racionální linearizace s důkazem bezpečnosti

Pro každou F_i na celém reálném boxu X s b>0,p,q>1:
- zvol racionální střed x0; vypočti rigorózní interval hodnoty F_i(x0),
- vypočti intervaly všech parciálních derivací D_ij na celém boxu (lze použít intervalové automatické derivování),
- vyber racionální f0_i v intervalu F_i(x0) a racionální v_ij v D_ij,
- nechť err0_i je maximální vzdálenost f0_i od hranic hodnotového intervalu a r_ij maximální vzdálenost v_ij od hranic D_ij; w_j=max|x_j−x0_j|.
Pak pro L_i(x)=f0_i+Σ v_ij(x_j−x0_j) platí
    |F_i(x)−L_i(x)| ≤ R_i=err0_i+Σ r_ij*w_j.
Důkaz: integruj gradient na úsečce z x0 do x; celý segment leží v boxu.
Proto každé možné řešení je v pásu
    −Δ_i−R_i ≤ L_i(x) ≤ R_i,
kde Δ_1≥sup E(p), Δ_2≥sup E(q)/b pro kandidáty v rozsahu. Lze použít intervalový horní odhad E s x∈[2,U] a příslušnou kontrakcí; nevztahuj Bütheho odhad na body mimo jeho doménu. Pro gradient používáme hladkou li i na okolních reálných bodech; ty nemusí být řešením.

Derivace v pořadí a,b,c,d:
    ∇F1=(c−b/log p, −a/log p, a−1/log p, 0)
    ∇F2=(c−1/(b log q), −d−c/(b log q)+(li(q)−d)/b²,
           a−1/log q, −b+1/b).
Toto je konkrétní základ pro certifikovanou polyedrickou relaxaci,
ne předpoklad nezávislosti nebo lokální náhodnosti pořadí.

### 4.2 Jak najít body bez vnějších smyček přes všechny a,d

Máme racionální polyedr: box + dvě afinní pásová omezení + případné další bezpečné lineární podmínky. Implementační varianty:

A. Povinný korektní fallback: přesný intervalový branch-and-bound do singletonů (na singletonu exact tuple). V každém uzlu lze vyřadit prázdné intervaly a nemožné afinní pásy, řešit lineární nerovnosti propagací, nebo fixní a,d převést na 2D floor-sum. Konečnost zaručena striktním dělením celých intervalů, neodvozuje výkonnost.

B. Výzkumné zrychlení: celočíselná mřížka dimenze 4. Zvol v1_d=0, v1_c>0, v2_d<0 (středové derivace tyto podmínky splňují). Vynásob racionální řádky v1,v2 společnými kladnými jmenovateli M1,M2. Transformace
    z = H x = (a,b, M1*v1·x, M2*v2·x)
je celočíselná čtvercová matice, det(H)≠0 díky diagonálním c,d koeficientům. Box a oba pásy dávají přesné celočíselné uzavřené intervaly z_i. Body z leží v mřížce H Z^4; dodatečné podmínky na c,d a původní box kontrolujeme po návratu x=H^(-1)z.

Možný přesný enumerátor:
- po úpravě afinních konstant a zaokrouhlení pásů dovnitř na celočíselné z_i, získej box [l_i,u_i]; je-li některý prázdný, bezpečně skonči;
- střed t_i=(l_i+u_i)/2, měřítko s_i=max(1,(u_i−l_i)/2); celý box je obsažen v elipsoidu Σ((z_i−t_i)/s_i)^2≤4;
- v mřížce diag(1/s_i) H Z^4 enumeruj body v uzavřené kouli kolem diag(1/s_i)t s poloměrem 2. To je problém pevné malé dimenze. Lze použít LLL pro redukci báze a Fincke–Pohst/Gram–Schmidt rekurzi pro enumeraci; pro certifikovaný režim přesné racionální sklony, Gramova matice, bezpečné outward celočíselné meze odmocnin; LLL změna musí být ověřená unimodulární. Alternativně použít jiný exact integer polytope solver s doloženým úplným výpisem.
- každý z v kouli zkontroluj v původním z-boxu, rekonstruuj celočíselné x, zkontroluj původní box, přesná omezení a obě rank meze. Koule je jen obal; falešné body lze vyřadit.
- pokud hrozí příliš drahá enumerace nebo je R_i veliké proti Δ_i, přeruš úlohu bezpečně a rozděl původní box. Nikdy neznač nedokončený box za prázdný. Při zopakování deduplikuj výsledky a kontroluj pokrytí.
Tato konstrukce eliminuje potřebu vnější smyčky přes každé a,d; neprokazuje, že počet potřebných boxů bude malý. Nejdříve ověř na malých nezávislých orákulech, kalibruj čas podle velikosti, teprve poté rozsáhlý běh. Pokud nepřinese užitek, vylepšuj kontraktory a dělení, nevydávej heuristickou LLL prázdnost za důkaz.

Volitelná další kontrakce: z z=e/c, T=p/π(p)−1/a plyne d=(a−z)/T; s intervaly z,T>0 dostáváme afinní obal (a−zhi)/Thi ≤ d ≤ (a−zlo)/Tlo. Vhodné k vyřazování celých pásů (a,d) i pomocí floor-sum. Pro pevný b,c e∈floor([π_min(cb+1),π_max(cb+b−1)]/b), a díky gcd(c,b)=1 platí a≡e*c^(-1) mod b. Tato alternativní lokální modulární větev je úplná, pokud zvažuje všechny e z prefixového intervalu, ale není vhodná jako hlavní globální dvojciferný enumerátor.

## 5. Libovolný počet číslic k≥3: úplné kontraktory a digitové DP

Nechť p=Σ x_i*b^(k−1−i), q=Σ x_i*b^i, n=∏x_i, i=0..k−1 a všechny 1≤x_i<b. Žádný předpoklad, že n,m mají k číslic nebo že n nekončí nulou. Neplatí ani 2ciferný vztah pro ranky obecně.

Počáteční úlohy jsou disjunktní rozsahy M,k,b; uvnitř intervalová větev na b a digitových intervalech. Pokud b není singleton, použij celočíselné polynomial interval Horner evaluations pro p,q,n a rankové bounds; rozděl b do menších bloků, když kontrakce stagnuje. Většinou k≥3 lze po cenově řízeném dělení fixovat b (horní meze viz §1). Pro fixní b, částečné digitové intervaly (prefix/suffix/middle) vypočti:
    Pmin,Pmax, Qmin,Qmax, product_min,product_max
a bezpečné celočíselné rank intervaly
    I = [product_min,product_max] ∩ [π_lower(Pmin),π_upper(Pmax)]
    J = [π_lower(Qmin),π_upper(Qmax)],
průnik s platnou doménou. π_lower(x) = ceil(li_lower(x)−E_upper(x)) a π_upper(x)=floor(li_upper(x)), po průniku s [0,x] (lze použít přesné síto pro malé x). Použij monotonii π; zlepši I dolní mezí b (n<b implikuje n=m) a J≤max rank. Když libovolný interval prázdný, skonči. p,q v částečném boxu mohou přesáhnout N: před rank bounds omez jejich možné rozsahy průnikem [2,N]; je-li prázdný, vyřaď. Obě celková maxima pod X => vyřaď; nelze-li rozhodnout M pásmo, ponech do listu. Gcd(a,b), gcd(c,b), gcd všech číslic (jen nutné; nevyžaduj gcd middle s b), malá prvočíselná síta fungují jako další přesné filtry.

### 5.1 Nový kontraktor: digitové DP pro obrácení celého intervalu

Pro fixní b a r možná délka n (rozděl I podle b^(r−1)≤n<b^r) je reversace r číslic funkce do [0,b^r−1]. I a J ořízni na přípustné rozsahy, J zapisuj padded r číslicemi. Test:
    exists n∈I: reverse_r(n)∈J ?
je přesně řešitelný DP bez enumerace jednotlivých ranků nebo hodnot číslic. Začni od nejvyšší číslice n. Udržuj čtyři relativní porovnání (-1,0,+1):
    cmp(n_so_far,I_lo), cmp(n_so_far,I_hi),
    cmp(rev_partial,J_lo_suffix), cmp(rev_partial,J_hi_suffix).
Pro první dva stavy rozhoduje první rozdílná číslice (starý nenulový stav přetrvává). Pro poslední dva nová číslice představuje vyšší pozici v reverzi, takže její nenulové porovnání přepisuje starý stav, rovnost nechává starý. Na každé pozici se čtyřmi relevantními číslicemi hranic rozděl povolené hodnoty číslice v [0,b−1] nejvýše na 9 intervalů, na nichž jsou všechna čtyři porovnání konstantní; multiplicita = délka intervalu. První číslice n≥1; poslední může být 0. Předem známé suffix číslice (produktové reziduum) lze vynutit.

Máme nejvýše 3^4 stavů a 9 transitions skupin na pozici. Závěrečný stav vyhovuje >=lo,<=hi pro obě porovnání. Pro počet n sčítej celočíselné multiplicity, pro existenci pouze booleany. **Je-li počet nulový pro všechny r, celý digitový box je vyloučen.** Vedoucí nuly v reverse jsou ošetřeny padded J, včetně případů n=120, R_10(n)=21. Pokud je počet malý, lze DP zpětně enumerovat jen skutečně přípustné ranky a faktorizovat jejich součin, případně vypočíst p jako n-té prvočíslo (dražší). DP test počtu sám o sobě neověřuje produkt ani exact rank.

[Prototyp she_rank_dp.py](../experiments/general/she_rank_dp.py): 5000 náhodných testů proti přímému výpočtu (i s pevným suffichem), případ koncové nuly, a test báze 10^9 pro celý interval, bez enumerace 10^18 hodnot. Výsledky správné; samotný DP pracuje přesnými celými čísly.

### 5.2 Blok produktu namísto enumerace číslic

Pro částečný zápis v bázi b nechť A je součin pevných číslic, U' součin s neznámých číslic. Rank n=A U'. Pro každou možnou délku n=r a každou možnou hodnotu prefixu délky t **padded** m (z J div b^(r−t); volit t dle nákladů) získáme obrácením t číslic reziduum R:
    A U' ≡ R (mod b^t).
Nechť g=gcd(A,b^t). Pokud g∤R, prefix je nemožný. Jinak vyděl g a použij modulární inverzi; všechny přípustné U' jsou v jedné třídě modulo b^t/g. Vypiš všechny U' v intervalu od součinu minim neznámých číslic po součin maxim, zúženém n∈I. Pokud g=1 a s≤t, U'<b^s≤b^t, nejvýš jedna hodnota U'. Rozlož U' na všechny uspořádané faktorizace do s povolených číslic (omezení pozic, ne pouze množiny). Při příliš velkém počtu prefixů, třídních reprezentantů či faktorizací nedělej heuristický výběr; příslušný box dál rozděl. Funguje i pro složené báze a smíšené délky indexů. Pro k=3 viz také [specializovaný rozdíl ranků a kongruence](theory.md#6-věta-c-trojciferný-případ-modulární-inverze), ale pouze pokud jsou předpoklady k-ciferných ranků certifikovány.

### 5.3 Eliminace poslední číslice pro všechny délky

Je-li při fixním b znám celý prefix p bez poslední číslice c, piš p=P0+c a n=A*c. Pro netriviální n≥b a 1≤c<b musí být A≥2. Přesný rozdíl
    f(c)=A*c−π(P0+c)
je striktně rostoucí (mezi sousedními c se zvyšuje o A nebo A−1). Má nejvýš jeden celočíselný kořen. Levná hladká funkce A*c−li(P0+c) je rovněž striktně rostoucí; invertuj pás [−sup E,0] certifikovanou bisekcí. Pro zbývající krátký interval použij další kontraktory, síta nebo přesnou monotónní bisekci s π podle nákladů. Nemusíš procházet všechny c. Při A<2 je netriviální případ nemožný.
Místo poslední lze obecně eliminovat libovolnou jedinou číslici s váhou w=b^j, pokud certifikovaná dolní mez sklonu hladkého rezidua A−w/log p je kladná (nebo horní záporná). V takovém případě jde o hladkou nutnou inverzi; exact f nemusí být monotónní, pokud A≤w. Pro nulový/neznámý sklon použij dělení.

### 5.4 Konečný korektní algoritmus

Na každém boxu: omez rozsahy a gcd, intervalové rank bounds, DP, kontraktory součinu, bloková faktorizace či inverze a 2D/4D lattice kde použitelné. Pokud jde vypsat malý úplný seznam, ověř ho; jinak deterministicky rozděl některý dosud nesingletonový interval do disjunktních potomků. Opravdu provedené kontrakce zachovávají všechny potenciální body. Konečné celočíselné domény a striktní menšení garantují terminaci při neomezených zdrojích; efektivitu ne. Každý skutečný kandidát má jedinečnou původní úlohu a cestu (nebo úplný modulární výpis). List se musí zkontrolovat přesně; titul "complete" až po zpracování všech úloh. Heuristický model smí měnit pořadí, nikoli rozsah.

## 6. Certifikace numeriky a význam pro model

Funkce li(x)=Ei(log x) pro x>1 lze počítat pomocí konvergentní řady
    li(x) = gamma + log(log x) + Σ_{j≥1} (log x)^j/(j*j!).
Při t=log x>0 a u_j=t^j/(j*j!), u_{j+1}/u_j=t*j/(j+1)^2 < t/(j+1).
Po J členech, je-li t_hi/(J+2)<1, je zbytek ≤ horní_u_(J+1)/(1−t_hi/(J+2)); je kladný. Hodnoty gamma, log, sqrt a řadu počítej intervalově (MPFR/Arb nebo ověřený ekvivalent, řízené zaokrouhlení), přičti horní zbytek. Výpočet li a E s jistotou, nikoliv pevné volné floating-point epsilon. Doporučený 128–192bit start s adaptací přesnosti. Vzorce derivací vyhodnocuj směrem ven; racionální afinní obaly finalizuj jako BigInteger čísla. Pro bezpečná rozhodnutí v nejasné hraniční oblasti zvyš přesnost, nebo ponech kandidáta. Heuristický rychlý double předfiltr smí pouze navrhnout certifikované odmítnutí; nikdy kandidáta sám vyřadit v úplném režimu.

Nový obal popisuje silnou aritmetickou závislost mezi číslicemi a ranky, ale nezvyšuje počet možných pravých řešení. Dosavadní experiment nedává statistický důkaz, že diskretizace nebo korelace mění dřívější extrémně nízký heuristický odhad o řády. Sledovat počet bodů pásu, kongruence, primalit a přesných rank shod po strátách; porovnávat s původním modelem, nezaměňovat numerické přeživší s řešeními. Rozsah mimo plánované dokončené boxy zůstává otevřený.
