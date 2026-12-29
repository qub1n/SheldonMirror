# Rešerše literatury: Sheldonova zrcadla

29. prosince 2026.

## 1. Karel Janeček, AIM271_v2 (říjen 2026)

- **[Art in Mathematics: Divine Signature in Numbers, PDF](https://firebasestorage.googleapis.com/v0/b/aim271-d7244.firebasestorage.app/o/AIM271_v2.pdf?alt=media&token=a0367cfe-d218-44ff-ad40-890bcdf2d26f)**, 19 stran. Veřejný přímý odkaz byl nalezen v [komentáři z 26. 12. 2026](https://runarov.cz/teletnik/2026/11/25/karel-janecek-a-bozsky-podpis-v-desitkove-soustave/). Klíčový je oddíl 3.3.1 (s. 6–11).
- V definici 3.2 rozlišuje samostatnou součinovou a zrcadlovou vlastnost a dále palindromy a netriviální čtveřice. Náš cíl je jeho Sheldon quadruple, navíc s požadavkem čtyř různých hodnot.
- Theorem 1 uvádí ověření jedinečnosti 73 pro základy 2 až 12; jde o autorovo tvrzení, s odkazem na původní desítkový důkaz a stručným sdělením o analogické verifikaci. Podrobný algoritmus ani certifikát pokrytí v rukopisu není.
- Theorem 2 uvádí jako jediný další Sheldonův případ pro prvočíslo pod 10^11 palindrom 103353707 v bázi 877 (jeho konkrétní hodnoty jsme nezávisle ověřili).
- Conjecture 1 a 2 formulují globální jedinečnost netriviální čtveřice a globální jedinečnost součinového zrcadlového palindromu. Jsou to hypotézy, nikoli odvozené věty pro všechny základy.

### Publikovaná čísla

Příklady počtů zrcadlových čtveřic bez součinové podmínky, s rozsahy přesně podle s. 7:

| Horní mez prvočísel | Rozsah základů | Počet čtveřic |
|---:|---|---:|
| 10^7 | všechny; nejvyšší nalezený základ 87779 | 58 |
| 10^8 | do 73373 | 112 |
| 10^9 | do 37373 | 160 |
| 10^10 | do 2112 | 40 |

Řádky mají různé rozsahy základu, takže nejsou srovnatelnou kumulativní řadou. Rukopis neupřesňuje, zda je zde horní mez vztažena k oběma prvočíslům, nebo k orientovanému prvnímu prvočíslu, a jak byly ošetřeny případné koncové nuly pořadí. V prosincovém [rozhovoru v CzechCrunch](https://cc.cz/vesmir-stoji-na-vypoctu-ktery-neni-nahodny-rika-matematik-karel-janecek/) autor uvádí celkem 384 dvojic; tento počet není plně doložen uvedenou tabulkou.

Podle rukopisu měl v dosud prohledané oblasti do 10^10 jako jediný základ dvě netriviální zrcadlové čtveřice základ 89. Uvádí příklady dalších základů: 2, 4, 5, 9, 10, 11, 13, 15, 17, 31, 61 a 78 (v PDF chybí oddělovací čárka), 131, 135, 153, 170, 323, 454, 477, 509; seznam končí výpustkou. **Úplný seznam čtveřic (b,p,q,n,m) ani odkaz na dataset v PDF nejsou.** Obrázky 1–6 obsahují souhrny a grafy, ne úplnou tabulku zrcadlových čtveřic.

### Heuristiky

Pro pevný základ b odhaduje autor počet netriviálních zrcadlových případů do x řádově jako log(log x)/log b. Pro zrcadlové palindromy navrhuje násobit sqrt(log x)/(2 log b) faktory závislými na b a Eulerově funkci φ(b); jde o model, nikoli dokázanou uniformní asymptotiku. Pro náš výpočet nelze tento pevně-bázový model bez dalšího použít v režimu, kdy b zároveň prudce roste s x a čísla mají jen několik číslic. Potřebujeme model četnosti podle (b,k,x), nikoli pouze x.

Pozor: samotná součinová podmínka je u proměnného základu slabší, protože pro n s p_n>2n a b=p_n−n má p_n číslice [1,n] v bázi b. V tomto případě n má jedinou číslici, takže netriviální zrcadlo nevznikne.

Kontakt pro vyžádání materiálů: **aim271@kareljanecek.com** ([WHAT news](https://www.whatnews.cz/interviews/karel-janecek-matematika-je-kostra-naseho-vesmiru/)); na [webu AIM](https://aim271.com/) je také aim271@aim271.com. Požadovat dataset včetně algoritmu, mezí a pravidel projektu. Zatím žádost nebyla odeslána.

## 2. Přímo související vědecké práce

### Byrnes, Spicer, Turnquist (2015): The Sheldon Conjecture

[Math Horizons 23(2), 12–15](https://doi.org/10.4169/mathhorizons.23.2.12) · [Čitelná verze s anotacemi](https://fermatslibrary.com/s/the-sheldon-conjecture).

Formulace původní hypotézy a numerické ověření prvních 10 milionů prvočísel v desítkové soustavě. Méně než šestina prvočísel měla prvočíselný reverz, ale netriviální současné zrcadlení pořadí splnilo jen 37/73. Tři prvočísla vyhověla samotnému součinu. Důležitý je přechod od prvků prvočíselné posloupnosti k omezené faktorizaci jejich indexů.

### Pomerance, Spicer (2019): Proof of the Sheldon Conjecture

[American Mathematical Monthly 126(8), 688–698](https://doi.org/10.1080/00029890.2019.1626672) · [PDF](https://math.dartmouth.edu/~carlp/sheldon02132019.pdf).

- Dokázaná jedinečnost v desítkové soustavě přes teoretickou horní hranici 10^45.
- V desítkové soustavě musí být index n součinem číslic 1 až 9 a tedy 7-hladkým číslem. Autoři enumerují takové indexy místo prvočísel a pomocí explicitních odhadů inverzní funkce li odvodí prefixy hledaných prvočísel. Jejich součiny musí dělit n a musí zůstat dostatek pozic pro zbylé faktory.
- V rozhodující části zbývá přibližně 1,865 milionu hladkých čísel, z nichž po dalších restrikcích pouze 45 kandidátů, které vyřadili kontrolou prefixu obráceného prvočísla.
- Oddíl 6 navrhuje zobecnění do jiných základen. Uvádí například samotný produktový případ 226697, 20160. prvočíslo, číslice [3,7,4,8,6,5] v základu 9. Dále heuristicky odhaduje četnost pravých zrcadel a palindromů.
- Pro nás: zkombinovat generování hladkých indexů s digitovou blokovou kongruencí. U velkých b je podmínka hladkosti slabší; o efektivitě musí rozhodnout měření.

### Luca, Sibiya (2026): Variations on Sheldon Primes

[INTEGERS 26A, #A16](https://math.colgate.edu/~integers/aap16/aap16.pdf) · [DOI](https://doi.org/10.5281/zenodo.23018196).

Rozšíření, kde se základ b prvočísel a základ b' jejich pořadí mohou lišit. Ukazují 16 položek (15 s různými základy a klasickou čtveřici) a předkládají heuristiku, podle níž by různých dvojic základen mělo být nekonečně mnoho. To nedokazuje výskyt dalšího netriviálního případu s b=b'.

Pro dvojciferná p a q postupují obráceně než hrubé hledání v b: vyberou číslice a,c, předepíší n=ac, spočtou p_n a přímo odvodí b=(p_n−c)/a. Poté kontrolují q=cb+a a možný základ pořadí přes dělitelnost součtu a rozdílu. Pro nás lze nahradit výpočet p_n v první fázi certifikovaným intervalem pro p_n, odvodit interval b a ponechat b'=b. Musí se porovnat s dosavadním blokovým postupem a ošetřit obě orientace produktu.

### Miramontes de León (2025): Some computations about Sheldon primes: variations on a conjecture

[Revista Digital: Matemática, Educación e Internet 25(2)](https://doi.org/10.18845/rdmei.v25i2.7602).

Numerický výzkum chování součinů číslic a pořadí prvočísel; zvažuje také alternativní uspořádání indexů. Pro náš přísný cíl má nižší prioritu, protože neusiluje o zachování všech podmínek stejného základu.

## 3. Doplňková analytická literatura a data

| Zdroj | Přínos |
|---|---|
| [Büthe (2016): Estimating π(x) and related functions under partial RH assumptions](https://arxiv.org/abs/1410.7015) | Zaručené intervaly s použitím již ověřené části Riemannovy hypotézy. |
| [Büthe: An analytic method for bounding ψ(x)](https://arxiv.org/abs/1511.02032) | Výrazně ostřejší jednostranná mez pro π(x) do 10^19, již zahrnutá v teorii. |
| [Platt, Trudgian (2021): The Riemann hypothesis is true up to 3·10^12](https://doi.org/10.1112/blms.12460) | Rigorózně ověřená oblast nul zeta funkce. |
| [Johnston (2022): Improving bounds on prime counting functions by partial verification of the Riemann hypothesis](https://doi.org/10.1007/s11139-022-00616-x) | Bez předpokladu plné RH zaručuje přímo použitelnou mez pro π až do 1.101·10^26; slabší až do 2.165·10^30. |
| [Axler (2024): Effective estimates for some functions defined over primes](https://math.colgate.edu/~integers/y34/y34.pdf) | Explicitní asymptotické odhady, p_n a π; potvrzení Johnstonovy meze. |
| [Reversible primes (2023)](https://arxiv.org/abs/2309.11380) | Sítové odhady dvojic oboustranně prvočíselných binárních zápisů. Nepokrývá obrácení indexů ani součin. |
| [OEIS A069469](https://oeis.org/A069469) a [A393322](https://oeis.org/A393322) | Indexy a prvočísla s desítkovou zrcadlovou vlastností; vhodné referenční testy. |
| [primecount](https://github.com/kimwalisch/primecount) | Přesné počítání prvočísel (Gourdon, Deleglise–Rivat); dokumentace deklaruje podporu vstupů do 10^31, nikoli praktický čas na běžném notebooku. |

### Nový praktický rozsah

Johnstonův výsledek dává pro 2657 ≤ x ≤ 1.101·10^26

  |π(x)−li(x)| < √x ln(x)/(8π).

Do 10^19 je naše stávající Bütheho jednostranná mez výhodnější; nad touto hranicí lze použít tento širší interval. Johnston také uvádí slabší mez |π(x)−li(x)| < √x ln(x) pro 2 ≤ x ≤ 2.165·10^30. Jde o platné matematické meze pro intervalové filtry, nikoli příslib, že celou oblast efektivně prohledáme. Použít dostatečnou přesnost (MPFR nebo intervalová aritmetika) a zaokrouhlování směrem ven.

### Přímé další kroky

1. Vyžádat Janečkův dataset a pokrytí.
2. Srovnat jeho pevně-bázové modely s vlastní kalibrací podle délky číslic a velikosti základu.
3. Pro malé základy zkusit generovat hladká pořadí a inverzní prefixy, pro velké základy řešit blokový součin, modulární inverzi a odvození báze z pořadí v dvojciferném případě.
4. Doplnit rigorózní intervaly dle Johnstonovy práce, případně hledat další ostřejší meze; exact verifier oddělit od hlavního hledání.
5. Oddělit výskyt zrcadlových dvojic od podmíněné četnosti součinových případů. Nevyvozovat matematickou nemožnost z extrémně malé modelové pravděpodobnosti.

## 4. Malá nezávislá rekonstrukce seznamu

Pro referenční kontrolu byl v této rešerši vytvořen jednorázový C++ prototyp s přesným sítem do 10^8 (nikoli produkční implementace). Pro základy 2,4,5,9,10,11,13,15,17,31,61,78,89,131,135,153,170,323,454,477,509,3920,87779 prošel všechny indexy prvočísel do této meze. Hledal pouze oboustranná zrcadla s p<q a max(p,q)≤10^8: m=R_b(n)>n, R_b(m)=n, p=p_n, q=p_m, R_b(p)=q, R_b(q)=p. Nebyly počítány orientované případy s nenávratným odříznutím nul, ani palindromy. Výsledkem je 17 případů, z toho jediný s úplnou součinovou vlastností (37/73; správná orientace p=73). Případ b=89 byl nalezen, druhý není v tomto prohledaném rozsahu. Výsledky lze nezávisle reprodukovat podle uvedených predikátů.

| b | p (menší) | q (větší) | n | m | součin číslic p i q |
|---:|---:|---:|---:|---:|---:|
| 2 | 67 | 97 | 19 | 25 | 0 |
| 4 | 1627 | 3673 | 258 | 513 | 12 |
| 9 | 1163 | 1747 | 192 | 272 | 30 |
| 10 | 37 | 73 | 12 | 21 | 21 |
| 11 | 64633 | 119233 | 6465 | 11235 | 768 |
| 13 | 164953 | 257353 | 15090 | 22626 | 0 |
| 15 | 24443 | 29077 | 2714 | 3162 | 1512 |
| 17 | 991 | 1567 | 167 | 247 | 105 |
| 31 | 353603 | 535133 | 30257 | 44207 | 140998 |
| 78 | 32533 | 44699 | 3491 | 4646 | 945 |
| 89 | 523 | 6947 | 99 | 891 | 390 |
| 135 | 490103 | 982151 | 40774 | 77222 | 165360 |
| 170 | 106427 | 222023 | 10146 | 19779 | 2436 |
| 454 | 175211 | 191519 | 15928 | 17287 | 162085 |
| 477 | 12011 | 41047 | 1440 | 4296 | 2150 |
| 509 | 13163 | 222967 | 1566 | 19854 | 10950 |
| 3920 | 892141 | 9020147 | 70714 | 603698 | 522327 |

Strojově čitelné výsledky: [CSV](../data/mirror-reference-1e8.csv). Jde o malý referenční seznam, ne o reprodukci všech 384 případů ani o nové matematické objevy. Pro velké hodnoty nemá prosté síto smysl.
