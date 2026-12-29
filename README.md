# SheldonMirror

Výzkumný projekt: hledání dalšího netriviálního Sheldonova zrcadla v jedné poziční číselné soustavě. Chceme překonat dosavadní výpočetní rozsahy **matematickými redukcemi a pravděpodobnostně řízeným numerickým hledáním**, ne pouhým procházením prvočísel.

## Definice cíle

Pro celočíselný základ $b\ge 2$ označme $R_b(x)$ obrácení číslic, $P_b(x)$ jejich součin a $\pi(x)$ počet prvočísel nepřevyšujících $x$.

Hledáme čtveřici navzájem různých kladných celých čísel $(p,q,n,m)$, kde:

- $p,q$ jsou prvočísla;
- $q=R_b(p)$;
- $n=\pi(p)=P_b(p)$;
- $m=\pi(q)=R_b(n)$.

Referenční řešení je $(73,37,21,12)$ při $b=10$. Cílem je **další** řešení, primárně s $\max(p,q)>10^{12}$. Podmínky případné Janečkovy soutěže bude nutné ověřit podle oficiálních pravidel.

## Dokumentace

| Dokument | Obsah |
|---|---|
| [Matematická teorie](docs/theory.md) | Nutné podmínky, prvočíselné meze, kongruence, bloková faktorizace a dosavadní výpočty |
| [Pravděpodobnostní a numerický model](docs/probabilistic-model.md) | Model součinu číslic, Monte Carlo, Riemannova R-funkce, nuly zeta funkce, řízení priorit |
| [Známé výsledky a kontrolní případy](docs/known-results.md) | Známá řešení, Janečkův výzkum, palindromy a varianty s různými základy |
| [Rešerše literatury](docs/literature.md) | Nalezená studie AIM271, vědecké práce, přesnější meze a referenční dvojice |
| [Odhad četnosti dalších řešení](docs/chance-estimate.md) | Model podle báze a velikosti čísel; řádový odhad a test na 60 milionech zápisů |
| [Přímé dvojciferné hledání](docs/two-digit-direct-search.md) | Algebraická inverze základu, kongruence a experimenty až do 10^18 |
| [Plán vývoje](docs/roadmap.md) | Milníky, C# architektura, reprodukovatelnost, ověřování a pokrytí prostoru |

## Strategie

1. Odvodit nutné podmínky a přímo dopočítávat části číslic pomocí kongruencí a rozkladu součinu.
2. Omezovat kandidáty garantovanými mezemi funkce $\pi(x)$ tam, kde jsou dostupné.
3. Heuristicky řadit kandidáty podle přesnějších numerických aproximací a očekávaných nákladů kontroly.
4. Výsledek potvrdit nezávislým exaktním výpočtem prvočíselnosti, pořadí a všech digitových podmínek.
5. Oddělit prokázaně prohledané oblasti od vzorkovaných oblastí.

## Stav k 29. 12. 2026

Pracovní matematické poznámky a předběžné experimenty jsou zaznamenány; ještě nebyl nalezen nový netriviální případ. Úplná implementace, nezávislé testy a reprodukce předběžných experimentů se teprve připravují. Absence nálezu v omezeném experimentu není důkazem neexistence.
