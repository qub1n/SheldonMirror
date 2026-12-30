# Projekt Sheldonovo zrcadlo — matematická teorie v0.1
Datum: 28. prosince 2026

**Cíl:** najít novou čtveřici různých čísel, která splňuje současně součinovou a zrcadlovou vlastnost v jedné standardní poziční soustavě s celočíselným základem. Prioritou jsou oblasti, kde nejméně jedno prvočíslo přesahuje 10^12. Výhledově hodnoty do 10^19, kde jsou dostupné ostré explicitní meze počtu prvočísel; novější práce dovolují použít slabší rigorózní meze i za touto hranicí.

Toto jsou pracovní výzkumné poznámky, nikoli oznámení objevu nebo důkazu neexistence. Podmínky případné Janečkovy odměny je třeba porovnat s jejich oficiálním zněním.

## 1. Přesná definice

Označme b ≥ 2 kladný celočíselný základ, π(x) počet prvočísel nepřevyšujících x, P součin číslic a R_b obrácení číslic v bázi b. Hledáme prvočísla p, q a jejich skutečná pořadí n, m tak, aby

- q = R_b(p), p ≠ q,
- n = π(p) = P(p),
- m = π(q) = R_b(n).

Při obrácení zápisu se případné úvodní nuly zahodí. Čtveřice musí být netriviální (ne palindromická), a pro přísnou verzi mají být všechna čtyři čísla navzájem různá. Ověření primality a přesné π(p), π(q) je nezbytné; odhad nikdy není certifikátem řešení.

Známé řešení: b=10, p=73, q=37, n=21, m=12.

## 2. Prvočíselné odhady

Pro x ≥ 17 platí π(x)>x/ln x. Pro 2 ≤ x ≤ 10^19 je k dispozici explicitní Bütheho mez:

  0 < li(x) − π(x) ≤ (√x/ln x) [1,95 + 3,9/ln x + 19,5/(ln x)^2].

Proto můžeme počítat intervaly L(x) = li(x)−E(x), U(x) = li(x) namísto generování prvočísel. V implementaci musí být zaokrouhlování směrem ven; dosavadní prototyp používá numerickou rezervu, nikoli formálně certifikovanou intervalovou aritmetiku.

**Rozšíření za 10^19 (rešerše 29. 12. 2026):** Johnston (2022) dokázal bez předpokladu plné RH, že pro 2657 ≤ x ≤ 1.101·10^26 platí |π(x)−li(x)| < √x ln(x)/(8π). Slabší mez √x ln(x) platí pro 2 ≤ x ≤ 2.165·10^30. V rozsahu do 10^19 zachováme ostřejší jednostrannou mez výše. Rozšíření matematicky podporovaného intervalu není tvrzením o výpočetně dosažitelné hranici kompletního hledání. Viz [Johnston](https://doi.org/10.1007/s11139-022-00616-x) a [rešerše](literature.md).

Zdroje:
- C. Pomerance, C. Spicer: Proof of the Sheldon Conjecture, 2019: https://math.dartmouth.edu/~carlp/sheldon02132019.pdf (jedinečnost v desítkové soustavě, explicitní prime-counting odhady).
- J. Büthe: An analytic method for bounding ψ(x): https://arxiv.org/abs/1511.02032 (2016).
- F. Luca, M. Sibiya: Variations on Sheldon Primes, INTEGERS 26A (2026): https://math.colgate.edu/~integers/aap16/aap16.pdf (připouští dvě báze; tato varianta není přísným cílem).
- Zpravodajský kontext o Janečkově rozsahu: https://www.forbes.sk/zbohatol-vdaka-matematike-dnes-hlada-kod-vesmiru-cesky-miliardar-vysvetluje-fascinaciu-cislom-271/

## 3. Věta A: nutná velikost číslic

Nechť p má k ≥ 2 číslic v základu b; první číslice je a, zbývající jsou x_0,...,x_(k−2). Nechť p,q ≥ 17.

Protože p ≥ a b^(k−1) a n=π(p)=a∏x_i:

  ∏x_i > b^(k−1)/ln p > b^(k−1)/(k ln b).

Jelikož všechny ostatní číslice jsou < b, nutně pro každou nevedoucí číslici platí

  x_i > b/(k ln b).

Silnější společný rozpočtový filtr:

  ∑ ln(b/x_i) < ln ln p.

Čím delší číslo, tím omezenější je kombinace malých číslic. Toto je nutná, ne postačující podmínka.

## 4. Věta B: shodná délka všech čtyř čísel ve vysoké bázi

Nechť c je poslední číslice p. Ze sekce 3 je c>b/(k ln b). Zrcadlové prvočíslo q má také k číslic (součin číslic nesmí být nula), tedy q≥c b^(k−1). Z toho

  m=π(q)>q/ln q > b^k/(k ln b)^2.

Pokud b>(k ln b)^2, pak m>b^(k−1). Současně m<b^k. Proto m má k číslic. Obrácením číslic nemůže vzniknout delší zápis a n=∏ číslic p<b^k, takže i n má k číslic; n nekončí nulou.

V relativně vysokých b tedy můžeme bez ztráty kandidátů předpokládat shodnou délku. Malé báze a smíšené délky vyžadují zvláštní větev algoritmu.

## 5. Dvojciferný případ: přímé vztahy

p=ab+c, q=cb+a, n=ac=db+e, m=eb+d.
Nutně

  ap−π(p)=a²b,
  aq−π(q)=a²+d(b²−1).

Je-li n<b, pak R_b(n)=n a z monotonie pořadí prvočísel p=q. Netriviální dvojice vyžaduje n≥b. Pokud p,q<b², pak m≤π(b²−1), a tudíž e=floor(m/b)≤floor(π(b²−1)/b). Tím se n omezuje na úzký úsek d b ≤ n ≤ d b + floor(π(b²−1)/b) a lze invertovat li pro malé množství možných vedoucích číslic a.

Asymptoticky pro cílené hledání v b při fixovaných a,d:
p≈exp(a/d+1+1/a). Jde o heuristickou lokalizaci, nikoli rigorózní globální vyloučení ostatních b.

## 6. Věta C: trojciferný případ, modulární inverze

Předpokládejme podmínky věty B. Zapišme:

  p = a b² + t b + c
  q = c b² + t b + a
  n = a c t = d b² + u b + f
  m = f b² + u b + d.

Z toho:

  p−q=(a−c)(b²−1),
  π(p)−π(q)=(d−f)(b²−1),
  a c t ≡ f (mod b).

V prvočíselném základu jsou všechny nenulové číslice invertibilní, takže pro zadané c,t,f získáme a jednoznačně:

  a ≡ f (c t)^(-1) (mod b).

Pro zadané a,c,f lze analogicky vypočítat t. Ve složeném základu řešíme lineární kongruenci: g=gcd(ac,b); nutně g | f, jinak řešení není. Pokud dělitelnost platí, kořeny leží v jedné třídě modulo b/g.

Pro každý c můžeme vést přesné intervaly pro f z li(q) a E(q), protože c b² ≤ q < (c+1)b². Šířka intervalu q je <b², takže skutečný prefix f=floor(π(q)/b²) může nabývat nejvýše dvou sousedních hodnot, pokud použijeme přesné π hranic. Numerické odhady s rezervou mohou ponechat více hodnot.

Dolní mez t > b²/(3 c ln b) plyne z věty A. Horní mez lze odvodit z n ≤ li(p) a a ≥ a_min, kde a_min plyne z n≥b². Funkce li((a+1)b²)/a je v této oblasti klesající: derivace má znaménko a b²/ln((a+1)b²) − li((a+1)b²) <0. Tím

  t ≤ li((a_min+1)b²)/(a_min c).

Při vyhodnocení horní a dolní meze používáme bezpečnou numerickou rezervu. Poté zbývá vyčíslit a z kongruence, vypočítat p,q,n,m a porovnat obě hodnoty n,m s intervaly π. Primalitu a přesná pořadí kontrolujeme až u posledních kandidátů.

Další větev k implementaci: hledání rozdílu z=d−f bez enumerace prostřední číslice. Funkce

  J(t)=li(a b²+t b+c)−li(c b²+t b+a)

je při a>c klesající v t (derivace b(1/ln p−1/ln q)<0). Proto z(b²−1) lze omezit pouze znalostí krajních hodnot J a chyb E. Pro pevné c,z je J rostoucí v a. To dovoluje inverzi a a typicky velmi úzký interval jeho kandidátních hodnot, bez procházení všech a.

## 7. Věta D: dopočtení celého bloku číslic

Obecné rozšíření pro k číslic a shodnou délku p,q,n,m:

Zvolíme s = floor((k−1)/2) neznámých číslic p bezprostředně pod první číslicí. První a zbývající neznámými nezasažené k−s−1 číslice p jsou pevné. Označme A jejich součin a U součin s neznámých číslic.

V q tvoří neznámé číslice blok na pozicích 1 až s od pravého okraje. Jejich vliv mění q o méně než b^(s+1). Nechť r=k−s−1. Prefix m délky r tak leží v oblasti od π(q_min) div b^(s+1) do π(q_max) div b^(s+1), která při přesných hodnotách π obsahuje nejvýše dvě sousední možnosti. Odhady mohou ponechat více.

Obrácením každého možného prefixu získáme konec n, tj. reziduum R modulo b^r. Pak:

  A U ≡ R (mod b^r).

Je-li gcd(A,b)=1, získáme U modulo b^r přímo. Protože U≤(b−1)^s<b^s≤b^r, máme nejvýše jednu celočíselnou hodnotu U pro každý prefix. Neznámé číslice získáme enumerací uspořádaných faktorizací této hodnoty U; použijeme dolní mez jednotlivých číslic a jejich součinový logaritmický rozpočet. Pro složené báze musíme řešit kongruenci s gcd(A,b^r), nikoli automaticky odmítat takovou bázi.

První příklad užitečného bloku: k=5, s=2, r=2. Dvě neznámé číslice nahradíme jediným přesně určeným součinem < b² namísto b² jednotlivých dvojic; poté enumerujeme jeho dělitele.

Toto je hlavní perspektivní směr pro délky 4 až 8. Před nasazením vyžaduje testy proti nezávislému bruteforce v malých soustavách a robustní intervalové počítání.

## 8. Experimentální výsledky (bez nového Sheldonova prvočísla)

Trojciferná větev, kladné prvočíselné báze, dvojice s max(p,q)>10^12. Časy jsou kumulativní (jeden běh Python/NumPy). Uvedená maxima jsou horní hranice zvolené délky, nikoli tvrzení, že byly exhaustivně ověřeny všechny hodnoty do maxima napříč základy.

| b | b³−1 | Kandidáti po modulární inverzi | Po hrubých mezích π a prahu 10^12 | Po zpřesnění π |
|---:|---:|---:|---:|---:|
| 10007 | 1002101470342 | 4980465 | 0 | 0 |
| 20011 | 8013207261330 | 19018566 | 448 | 0 |
| 30011 | 27029710891330 | 41467989 | 934 | 0 |
| 50021 | 125157566159260 | 111390989 | 1483 | 0 |
| 100003 | 1000090002700026 | 423706535 | 2891 | 0 |
| Celkem | — | 600564544 | 5756 | 0 |

Běh všech pěti bází přibližně 19,45 s. Prototyp využívá numerické odhady li s rezervou, není formální certifikací úplnosti. Podmínka shodné délky je v těchto bázích podle věty B splněna. Zatím žádný kandidát nepřežil zpřesnění odhadů.

Dřívější cílený dvojciferný test: 10 sousedních základů kolem 10^7, 219 hrubých kandidátů, 0 po zpřesnění. Heuristický test 334 dvojic (a,d) vedl až k oblastem q~2,76·10^18, 14 dvojic s oběma prvočísly přežilo numerické meze; přesný výpočet π(p) je vyloučil.

## 9. Plán matematického výzkumu a implementace

1. Formálně zkontrolovat věty A–D a otestovat jejich implementaci proti úplnému malému hledání.
2. Vyvinout intervalové odhady li s doloženým zaokrouhlováním směrem ven; používat pevná celá čísla (UInt128/BigInteger) v kongruencích a poziční aritmetice.
3. Zobecnit výpočet bloku na složené báze, zejména případy gcd(A,b)>1; rozhodnout způsob výběru základu bez opakování dosavadních prohledaných oblastí.
4. Odvodit ostré odhady hodnot z=d−f a obecně rozdílu obrácených zápisů. Použít binární vyhledávání a inverzi li k lokalizaci základů a číslic.
5. Oddělit prokazatelně úplné filtry od heuristické priority úloh. Nezaměňovat numerickou simulaci s důkazem.
6. Připravit následně C# vyhledávač s nezávislou kontrolou výsledků, checkpointy a zaznamenáním skutečného pokrytí prostoru. Použít přesný prime-counting algoritmus až pro kandidáty, kteří projdou všemi nutnými podmínkami.
7. Hypotéza řešitele: u vyšších délek je kombinace blokové kongruence, rozkladu součinu a odhadu rozdílu pořadí perspektivnější než samotná výpočetní síla. Není zaručeno, že další řešení existuje.


## Aktualizace: přímá inverze dvojciferného případu

Viz [Přímé odvození základu](two-digit-direct-search.md). Pro p=ab+c, q=cb+a, ac=db+e, π(q)=eb+d platí přesná identita p/π(p)=a/d+1/a−(π(q)−d)/(d(q−a)). Pomocí dvou monotónních inverzí a lineární kongruence jsme realizovali prototyp, který nevypočítává kandidáty enumerací každého základu. Na vymezených podoblastech do 10^18 byly všechny nalezené kandidáty přesně vyřazeny; úplnost floating-point prototypu musí být ještě rigorózně certifikována.

## Aktualizace: úplná doména do 10^18 a eliminace e

Viz [novou matematickou teorii](exhaustive-search-theory.md): eliminace e=ac−db, dva hladké reziduální pásy, přesný floor-sum enumerátor a návrh 4D celočíselné mřížky. Pro délky ≥3 přidán přesný digitový DP test obrácení rank intervalů a obecná bloková kongruence se smíšenými délkami. [Implementační zadání](search-application-spec.md) stanovuje certifikaci, celou doménu a akceptační testy; zatím není celé hledání provedeno.

## Geometrie a součinová podmínka

[Geometrické řešení pro zadané číslice](mirror-geometry.md) popisuje mřížku v rovině i ve čtyřech souřadnicích, komplexní kořeny, meze pro D − A a přesný výpočet nejvýše dvou součinových kandidátů ze tří vstupů. Značení je zde orientováno podle velikosti prvočísel. U desítkového příkladu tak součin patří většímu číslu 73.
