# Známé výsledky a kontrolní případy

Stav rešerše k 29. prosinci 2026. Všechny číselné hodnoty v tabulkách jsou v desítkové soustavě; zápis číslic v daném základu uvádíme jako seznam celočíselných hodnot.

## Přísný cíl

Pro základ b hledáme dvě různá prvočísla p, q, jejich pořadí n=π(p), m=π(q), přičemž q=R_b(p), m=R_b(n) a n=P_b(p). Požadujeme čtyři různá čísla. Součin číslic je požadován jen pro p; nelze jej požadovat pro obě prvočísla, protože při obrácení zápisu nenulových číslic by byly součiny stejné, a tedy p=q.

| b | p | q | n | m | P_b(p) | Klasifikace |
|---:|---:|---:|---:|---:|---:|---|
| 10 | 73 | 37 | 21 | 12 | 21 | Plné netriviální řešení |
| 2 | 67 | 97 | 19 | 25 | 0 | Pouze zrcadlová vlastnost |
| 17 | 991 | 1567 | 167 | 247 | 105 | Pouze zrcadlová vlastnost |
| 3920 | 9020147 | 892141 | 603698 | 70714 | 522327 | Pouze zrcadlová vlastnost |
| 877 | 103353707 | 103353707 | 5943436 | 5943436 | 5943436 | Palindrom, nikoli nová čtveřice |

Kontrolní případy byly nezávisle ověřeny funkcemi sympy.isprime a sympy.primepi. Tabulka není úplným seznamem Janečkových případů a nepředstavuje tvrzení o nové publikované matematice.

- b=2: p=[1,0,0,0,0,1,1], q=[1,1,0,0,0,0,1], n=[1,0,0,1,1], m=[1,1,0,0,1].
- b=17: p=[3,7,5], q=[5,7,3], n=[9,14], m=[14,9].
- b=3920: p=[2301,227], q=[227,2301], n=[154,18], m=[18,154].
- b=877: p=q=[134,331,134], n=m=[7,638,7]; 134²·331=5943436. Obě podmínky platí, ale čísla nejsou čtyři různá.

## Co je již známo

- Pomerance a Spicer v roce 2019 dokázali jedinečnost 73 jako Sheldonova prvočísla **v základu 10**. Nejde o důkaz pro všechny celé základy.
- Karel Janeček v rozhovoru pro CzechCrunch z prosince 2026 popsal kontrolu čísel do 10^10, pokračující výpočty do 10^11, 384 nalezených dvojic různých prvočísel se zrcadlovou vlastností napříč prověřenými bázemi a statisíce palindromických případů. Podle jeho sdělení jedinou netriviální dvojicí, jež splňuje navíc součinovou vlastnost, zůstává 37/73. Zmínil též jediný produktový palindrom v bázi 877.
- Přesnou hodnotu palindromu potvrzuje Janečkova nalezená říjnová studie [AIM271_v2.pdf](https://firebasestorage.googleapis.com/v0/b/aim271-d7244.firebasestorage.app/o/AIM271_v2.pdf?alt=media&token=a0367cfe-d218-44ff-ad40-890bcdf2d26f), Theorem 2; výpočet pořadí a vlastností je ověřen výše. Podrobná rešerše a další kontrolní případy jsou v [literatuře](literature.md).
- Úplný seznam zmíněných 384 dvojic, přesný rozsah prověřených bází a formální znění plánované výzvy zatím nemáme ověřené z primárního datového souboru. Veřejný web AIM 271 v době rešerše obsahuje odpočet do 27. 1. 2027 a kontakt aim271@aim271.com; úplný seznam není ani v dohledané studii. V [rozhovoru WHAT news](https://www.whatnews.cz/interviews/karel-janecek-matematika-je-kostra-naseho-vesmiru/) je navíc přímo uvedena adresa k vyžádání materiálů aim271@kareljanecek.com. Pro nezávislou reprodukci by bylo užitečné vyžádat CSV/TSV se sloupci b,p,q,n,m, definici palindromických a netriviálních případů a přesné pokrytí prostoru. Jiný rozhovor ve Forbes uvádí rozsah řádově 10^12; z těchto mediálních údajů nelze odvodit rigorózní certifikát pokrytí.
- Tvrzení o téměř jisté jedinečnosti ve všech bázích není matematický důkaz neexistence další netriviální čtveřice.

## Odlišná varianta: dvě báze

Luca a Sibiya (2026) publikovali variantu, kdy se součin číslic prvočísla a jeho obrácení počítají v bázi b, zatímco pořadí se obracejí v jiné bázi b'. Například p=653 a q=283 mají v bázi 38 zápisy [17,7] a [7,17]; jejich pořadí 119 a 61 mají v bázi 59 zápisy [2,1] a [1,2]. Součin 17·7=119. Jde o platné řešení této širší varianty, nikoli našeho přísného cíle. Publikace uvádí další příklady a hypotézu nekonečného počtu takových dvojic základů.

## Zdroje

- [Oficiální web AIM 271](https://aim271.com/).
- [Pomerance, Spicer: Proof of the Sheldon Conjecture (2019)](https://www.math.dartmouth.edu/~carlp/sheldonresub011119.pdf).
- [Luca, Sibiya: Variations on Sheldon Primes (2026)](https://math.colgate.edu/~integers/aap16/aap16.pdf).
- [CzechCrunch: rozhovor s Karlem Janečkem](https://cc.cz/vesmir-stoji-na-vypoctu-ktery-neni-nahodny-rika-matematik-karel-janecek/).
- [Runarov: Karel Janeček and a Divine Signature in Base Ten](https://runarov.cz/teletnik/en/2026/11/25/karel-janecek-divine-signature-decimal-system/) — zdroj veřejného odkazu na říjnové PDF.
- [Forbes Slovensko: rozhovor s Karlem Janečkem](https://www.forbes.sk/zbohatol-vdaka-matematike-dnes-hlada-kod-vesmiru-cesky-miliardar-vysvetluje-fascinaciu-cislom-271/).
