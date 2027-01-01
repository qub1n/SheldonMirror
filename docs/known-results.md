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

[Přehled literatury](literature.md) uvádí zdroj palindromu i důkaz jedinečnosti pro základ 10. Další kontrolní dvojice jsou v [katalogu](mirror-results.md).

## Odlišná varianta: dvě báze

Luca a Sibiya (2026) publikovali variantu, kdy se součin číslic prvočísla a jeho obrácení počítají v bázi b, zatímco pořadí se obracejí v jiné bázi b'. Například p=653 a q=283 mají v bázi 38 zápisy [17,7] a [7,17]; jejich pořadí 119 a 61 mají v bázi 59 zápisy [2,1] a [1,2]. Součin 17·7=119. Jde o platné řešení této širší varianty, nikoli našeho přísného cíle.
