# Přímé odvození základu u dvojciferného Sheldonova zrcadla

[Referenční experiment](../experiments/two-digit/she_direct.py) lokalizuje základ dvěma monotónními inverzemi a kongruencí. Zkoumal orientaci $p<q$ a omezenou první číslici. Používá aritmetiku s plovoucí řádovou čárkou, takže neposkytuje certifikát pokrytí. [Hlavní algoritmus](exhaustive-search-theory.md) zpracovává oba směry a dopočítává $e$ bez smyčky.

## 1. Fundamentální identita

Nechť v základu b mají obě prvočísla dvě číslice:

    p = a*b+c,       q = c*b+a,
    n = π(p) = a*c,  m = π(q),
    n = d*b+e,       m = e*b+d.

Obě pořadí nutně mají dvě číslice: pokud n<b, pak m=n, což je nemožné pro p≠q. Protože p,q>b jsou prvočísla, gcd(a,b)=gcd(c,b)=gcd(a,c)=1. Z toho gcd(n,b)=1 a e≠0; m má tedy rovněž dvě číslice. Platí a,c≥2, 1≤d<a a 1≤e<c. Poslední podmínka plyne z π(q)≤(q+1)/2 a c*b≥(q+1)/2: kdyby e≥c, dostali bychom m≥c*b+1>(q+1)/2.

Označme

    z = e/c = (π(q)−d)/(q−a),     0<z<1.

Z a*c=d*b+e a e=z*c dostaneme přesně

    c/b = d/(a−z),
    p = b*(a+d/(a−z)),
    q = b²*d/(a−z)+a.

Dále

    p/π(p) = (a*b+c)/(a*c)
           = b/c+1/a
           = (a−z)/d+1/a.

Klíčová identita je tedy

    p/π(p) = a/d + 1/a − (π(q)−d)/(d*(q−a)).

Ta váže poměr malých celých číslic a/d k prvočíselné hustotě u p. Nezávislost jednotlivých číslic a pořadí tedy není správná na úrovni jednotlivé větve.

Pro velká p a q z prvočíselné věty řádově plyne

    a/d ≈ ln(p)−1,
    p přibližně exp(a/d+1), b přibližně p/(a+d/a).

Jde jen o hrubou asymptotiku; úzké intervaly se odvozují z explicitních mezí, ne zaokrouhlením této aproximace. Zohlednění z je nezbytné, zejména pro malé a,d.

## 2. První inverze: lokalizace b ze známých a,d

Pracujeme v oblasti q = max(p,q) = M, X≤q<U, a≤A. Nutná mez základu z [odvození domény](exhaustive-search-theory.md) je

    sqrt(X)<b<sqrt(U ln U).

V současném prototypu požadujeme (A+1)*sqrt(U ln U)<X; to automaticky zaručuje p<X≤q. Později je možné rozdělit obecnější případ na více větví. B je vždy rozsah celočíselných základů, nikoli samotné prvočíselné hodnoty.

Používáme [Bütheho mez](https://arxiv.org/abs/1511.02032) pro 2≤t≤10^19:

    0 < li(t)−π(t) ≤ E(t),
    E(t)=sqrt(t)/ln(t)*(1.95+3.9/ln(t)+19.5/ln(t)^2).

Funkce li(t)/t klesá pro t dostatečně velké; E(t)/t rovněž. Pro q∈[Qlo,Qhi] můžeme proto bezpečně uzavřít z do intervalu

    zlo = li(Qhi)/Qhi − E(Qlo)/Qlo − (a+d)/(Qlo−a),
    zhi = li(Qlo)/Qlo + (a+d)/(Qlo−a),

po průniku s [0,1]. Korekce plyne z identity z = π(q)/q + (a π(q)/q−d)/(q−a).

Označme T(p)=p/li(p). T je rostoucí na používaném rozsahu. Z π(p)>p/ln p pro p≥17 dostaneme

    0 < p/π(p)−T(p) < E(p)*ln(p)^2/p.

Pravá strana klesá v našem rozsahu p. Označme horní mez této chyby v uvažovaném intervalu D. Pak nutně

    a/d+1/a−zhi/d−D < T(p) < a/d+1/a−zlo/d.

Díky monotonní inverzi T lze z těchto hodnot získat Plo, Phi. Ze vztahu p=b*(a+d/(a−z)) přímo plyne

    Plo/(a+d/(a−zhi)) ≤ b ≤ Phi/(a+d/(a−zlo)).

Při zpětném dosazení úzkého intervalu b do q=b²*d/(a−z)+a se zúží též interval q, následně z, p a opět b. Iterujeme do stabilizace nebo do dosažení stanoveného počtu iterací. Komplexita nezávisí na počtu celých b v původním rozsahu.

Také d nepotřebujeme procházet od 1 do a−1. Z d=(a−z)/(p/π(p)−1/a), počátečních hranic p a globálních hranic z lze odvodit malý celočíselný interval přípustných d pro každé a.

## 3. Druhá inverze: celočíselné e určí úzký interval b a jeho reziduální třídu

Jakmile máme interval b a z, vypočítáme možné hodnoty poslední číslice prvního pořadí e:

    e = b*d*z/(a−z).

Neprocházíme všechny b v intervalu. Enumerujeme pouze celočíselná e ve výše omezeném rozsahu. Z podmínky a*c=d*b+e dostáváme

    d*b ≡ −e (mod a).

Nechť g=gcd(a,d). Musí platit g|e a pro a/g>1 je

    b ≡ −(e/g)*(d/g)^(-1) (mod a/g).

Pro pevná a,d,e již q závisí pouze na b:

    c = (d*b+e)/a,
    q(b) = (d*b²+e*b)/a+a,
    m(b) = e*b+d.

Definujme hladkou funkci

    H(b) = (li(q(b))−d)/b−e.

Je-li kandidát řešení, pak 0 < H(b) ≤ E(q(b))/b. Pro interval platných řešení z předchozí fáze můžeme pravou stranu omezit přes

    E(q)/b ≤ sqrt(d/(a−zhi)+a/Blo²) * (1.95+3.9/ln(X)+19.5/ln(X)^2)/ln(X).

Pro použitý rozsah je H rostoucí. Derivace:

    H'(b) = [b*q'(b)/ln(q)−li(q)+d]/b²,
    b*q'(b) = q−a+d*b²/a.

V doméně b>e≥1,d≥1 platí b*q'(b)>1.5*(q−a). Dostatečnou podmínkou kladné derivace je li(q) < 1.5*(q−a)/ln(q). Pro použité rozsahy ji prototyp kontroluje konzervativní explicitní mezí odvozenou integrací po částech a li(sqrt(q))≤sqrt(q):

    li(q)/(q/ln(q)) ≤ (1+ln(q)/sqrt(q))/(1−2/ln(q)).

Rostoucí H lze invertovat na dolní i horní hranici. Z takto krátkého intervalu b pak přímo vybereme hodnoty určené kongruencí. Výsledná šířka intervalu řádově odpovídá 2*sqrt(a/d)≈2*sqrt(ln(p)) (asymptotický odhad z H' a E), tedy **jednotkám či nízkým desítkám základů i při velmi vysokých číslech**. V prvním hlavním běhu měl neprázdný interval průměrně 12,34 jednotek b, ve druhém 12,09.

Výpočetní cesta:

1. Zvolit a a dopočítat nutný rozsah d.
2. Iterací lokalizovat b,z.
3. Procházet pouze e dělitelné gcd(a,d).
4. Inverzí H a kongruencí přímo vybrat celočíselné b.
5. Dopočítat c, p,q,n,m; otestovat přesné poziční podmínky, koprimalitu a obě prvočíselné meze.
6. Teprve u přeživších ověřit prvočíselnost a π(p) exaktně. Pokud se π(p)=n, následuje exaktní π(q).

## 4. Výsledky nezávislého numerického experimentu

Rozsahy X≤q<U, p je menší prvočíslo právě s požadovaným součinem. Pro druhou orientaci p>q nebyla tato implementace nasazena.

| Metrika | 10^12≤q<10^15, a≤4096 | 10^15≤q<10^18, a≤512 |
|---|---:|---:|
| Potenciálních (a,d) před intervalovým filtrem | 8386560 | 130816 |
| Testované (a,d) | 82872 | 1167 |
| Neprázdné (a,d) větve | 52307 | 726 |
| Celých b v prvních intervalech (součet přes větve) | 337599649 | 78861077 |
| Testované e | 355478 | 64140 |
| Neprázdné intervaly z H | 312023 | 57625 |
| Kandidáti b po kongruenci | 3891 | 4876 |
| Po kontrole číslic a koprimality | 1080 | 1320 |
| Po obou prvočíselných intervalových mezích | 861 | 1091 |
| Obě p a q prvočísla | 8 | 13 |
| Přesné π(p)=a*c | **0** | **0** |
| Nové Sheldonovy čtveřice | **0** | **0** |
| Čas algebraického/numerického běhu | 39,94 s | 3,12 s |

Čas je čas jednoho konkrétního běhu Python/SciPy v tomto prostředí, bez kompilace C++, bez přesného počítání π a bez předchozích výzkumných experimentů. Počet celých b v prvních intervalech se sčítá přes (a,d); stejný základ se může objevit vícekrát. Redukce z 337,6 milionu na 3891 je redukce počtu kandidátních kombinací, nikoli přímo naměřený osmdesátitisícinásobný časový speedup oproti jinému algoritmu.

Menší testovací případy:
- X=10^12,U=10^15,A=256: 269 větví, 6079971 podmínek b ve větvích, 7472 hodnot e, 992 kandidátů b, 5 dvojic prvočísel, přesné π(p) všechny vyloučilo.
- X=10^12,U=10^15,A=2048: 13915 větví, 122753777 podmínek b ve větvích, 133350 hodnot e, 2811 kandidátů b, 6 dvojic prvočísel, všechny vyloučeny.
- Nezávislý referenční test X=10^6,U=10^8,A=18: přímočarý enumerátor projde všechny celočíselné b,a a všechny c ve vhodném prvním intervalu. Shodně s novou implementací našel 4 kandidáty po analytických mezích a jednu identickou dvojici prvočísel, která neprošla exaktním π(p). Ověření není obecný důkaz korektnosti floating-point implementace.

### Jedna konkrétní větev

U a=20,d=1 v prvním velkém běhu vyšla lokalizace

    b ∈ [70813263, 70899502],
    e ∈ [110384, 110526],
    b ≡ −e (mod 20).

Namísto 86240 celých b procházíme 143 možných e a každý z nich poskytne malý interval okolo přímo spočteného b, přičemž z něj vybíráme jen jednu třídu modulo 20.

### Přesná verifikace

Soubor [direct-two-digit-candidates.csv](../data/direct-two-digit-candidates.csv) obsahuje všech 21 prvočíselných dvojic a jejich přesné π(p). Všechny nesouhlasí s a*c, tedy π(q) už není potřeba spočítat. Příklady:

| b | p | q | Požadované n | Skutečné π(p) | Odchylka |
|---:|---:|---:|---:|---:|---:|
| 8511569 | 315388583 | 3919832871607 | 17039610 | 17039842 | +232 |
| 13802709 | 1091113189 | 9650550473281 | 55235062 | 55235233 | +171 |
| 3186860011 | 76617566099 | 423616027990284209 | 3190220040 | 3190216430 | −3610 |

Pro nižší prvočísla kontrolujeme výpočet SymPy primepi (prvních šest kandidátů nižšího běhu), dále vlastní jednoduchou C++ implementací Lehmerova algoritmu. Nezávisle byla produkována správná známá π(10^9)=50847534 a π(10^12)=37607912018; vybrané kandidáty byly porovnány se SymPy. C++ implementace je určena pro menší p z těchto experimentů, nikoli pro π(q) až do 10^18.

## 5. Reprodukce

Pracovní prototypy: [she_direct.py](../experiments/two-digit/she_direct.py), [she_direct_oracle.py](../experiments/two-digit/she_direct_oracle.py), [she_lehmer.cpp](../experiments/two-digit/she_lehmer.cpp). Python se SciPy/NumPy a SymPy; C++ slouží pouze k nezávislému exaktnímu ověření prvočíselného pořadí.

```bash
cd experiments/two-digit
python she_direct_oracle.py
python she_direct.py 1000000000000 1000000000000000 4096
python she_direct.py 1000000000000000 1000000000000000000 512
g++ -O3 -std=c++17 she_lehmer.cpp -o she_lehmer
# Vložit menší p z CSV, jejichž přesné pořadí chceme nezávisle ověřit.
```
