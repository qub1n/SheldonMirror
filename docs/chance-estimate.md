# Heuristický odhad četnosti dalších Sheldonových čtveřic

29. prosince 2026. **Nejde o dokázanou pravděpodobnost existence nebo výhry.** Přirozená čísla a jejich vlastnosti jsou deterministické; odhad je výstup konkrétního statistického modelu, jehož předpoklady mohou selhat zejména při přechodu od přibližné k přesné digitové shodě. Soutěžní pravidla dosud nejsou veřejně závazně stanovena.

## Otázka

V dosavadním projektu jsme dokázali odvodit efektivní matematické filtry a model samotné součinové vlastnosti. Ten favorizoval přibližně pětimístné zápisy. Pro rozhodnutí, zda má výzkum ekonomický/výpočetní smysl, však potřebujeme zahrnout i zrcadlení pořadí, prvočíselnost obou hodnot a počet dostupných číselných soustav.

Pro základ b≥13, počet číslic k≥2, dvě různá prvočísla p,q a pořadí n,m požadujeme q=rev_b(p), n=π(p)=prod_b(p), m=π(q)=rev_b(n). Zaměřujeme se na maximum M=max(p,q). Základy 2–12 v pravděpodobnostní integraci vynecháváme vzhledem k Janečkovu tvrzenému ověření; nebylo nezávisle reprodukováno kromě známého desítkového důkazu.

## 1. Přesná nutná mez rozsahu základů

Pro p≥17 s k číslicemi a vedoucí číslicí a, končí-li p číslicí c, máme

    n = a*c*prod(middle digits) = π(p) > p/ln(p) ≥ a*b^(k-1)/ln(p).

Zbylých k−2 číslic je menších než b. Proto c > b/ln(p) a q ≥ c*b^(k-1) > b^k/ln(p).

Pro dekádu X≤M<10X tak platí

    X < b^k < 10 X ln(10 X).

(Drobné celočíselné krajní body při implementaci lze ponechat konservativně; podmínka je nutná, ne postačující.) Obě prvočísla mají shodnou délku k, protože p nemůže obsahovat nulové číslice. Číslice pořadí n a m mohou mít jinou délku než p,q; tato možnost je v modelu ošetřena přibližně.

## 2. Součinová pravděpodobnost

Model vychází z [dřívější analýzy](probabilistic-model.md). Předpokládejme vysoký b, p≈a*b^(k−1) a pro zbývající k−1 číslic použijme normalizované nezávislé spojité veličiny U_i přibližně rovnoměrné na (0,1). Pak

    S = −Σ ln(U_i) ~ Gamma(k−1, 1)
    prod_b(p) ≈ p exp(−S).

V bodě y≈li(p) (pracovní odhad π(p)) je hustota součinu

    f_P(y) ≈ [ln(p/y)]^(k−2) / ((k−2)! p).

Pro celočíselnou shodu produktu a pořadí aproximujeme pravděpodobnost masou hustoty v jednotkovém okolí, tedy hodnotou f_P(y). Podmíněné zbylé číslice na spojité ploše produktu mají proporce svých logaritmů s rozdělením Dirichlet(1,...,1). Poslední číslici lze generovat přes Beta(1,k−2), pro k=2 je jediný podíl 1. V diskrétním prostoru může být tento model chybný; zejména pro malé b se vyskytují silné efekty faktorizace a nedostatečná hustota dosažitelných součinů.

## 3. Zrcadlová a prvočíselná pravděpodobnost

Nechť r je počet číslic n v základu b. Heuristicky předpokládáme, že obrácený index R_b(n) trefí přesně požadovaný index m s pravděpodobností řádu b^(-r). Jde především o předpoklad rovnoměrnosti vhodných zbytků a nezávislosti na součinové podmínce. Pro r=1 netriviální čtveřice není možná a m nemůže mít více číslic než n. V orientované definici může mít méně.

Dále aproximujeme prvočíselnost p a q součinem 1/(ln(p)ln(q)). To ignoruje korelace vznikající z malých prvočíselných dělitelů, báze b, b±1 a vazby mezi p a q; singular series korekce nejsou zatím kalibrovány. Předpoklady tedy nejsou certifikované.

Pro typický p,q velikosti b^k a pořadí délky k je součinová šance řádu 1/p, zrcadlová šance řádu 1/b^k a kandidátů řádově b^k. Při fixované délce je počet možných b v dekádě řádu X^(1/k) (s možnými logaritmickými korekcemi) a agregovaná modelová četnost přibližně klesá jako

    λ_k(X) ∝ X^(-(1−1/k))

a další logaritmické faktory. To vysvětluje dominanci dvojciferných zápisů pro velká X; hustota samotné součinové vlastnosti není totéž jako četnost čtveřic napříč základy.

### Dvojciferný speciální případ

p=ab+c, q=cb+a, n=ac. Pro fixované a,b≥2 se rozdíl F(c)=ac−π(ab+c) mezi sousedními c zvýší přesně o a nebo a−1. Má tedy nejvýše jeden celočíselný kořen. Pokud lokálně předpokládáme rovnoměrný posun této mřížky, šance přesného zásahu je řádu 1/a (jde o hypotézu, ne o větu). Dále pro n,m o dvou číslicích potřebujeme dvě zrcadlové digitové shody; modelově pravděpodobnost řádu 1/b². Příspěvek jednoho a,b je pak přibližně 1/(a*b²*ln(p)*ln(q)). V případě p a q se shodnými číslicemi nebo ranky je třeba případ vyloučit. Tato forma je užitečná pro přímé hledání, nikoli enumeraci všech digitových dvojic.

## 4. Numerická integrace

Použitý [Python prototyp](../experiments/heuristics/sheldon_model.py) provádí importance sampling integer b a vedoucí číslice a s logaritmickou prioritou (inverzní váhy odpovídají přesné pravděpodobnosti výběru každého celočíselného intervalu), poté vzorkuje podmíněnou spojitou součinovou plochu. Používá p≈a*b^(k−1), q≈c*b^(k−1), li(p), li(q), přibližné délky indexů a nutnou horní mez b. Počítá

    (b−1)^(k−1) * f_P(li(p)) * b^(-r) / (ln(p)*ln(q))

na každou volbu b,a, s omezeními pro dekádu a s příslušnou importance vahou. Pro b blízko 13 je aproximace zvlášť slabá. Při velmi vysokých b už binární float neodpovídá každému jednotlivému celému základu; jde výhradně o numerický model, nikoli vyhledávací program. Použitá aproximace k-ciferných p a q ignoruje jejich další vedoucí číslice; je nejpřesnější u vysokých základů a nepatologických vedoucích číslic.

Tabulka celkového očekávaného počtu netriviálních řešení přes b≥13. Každý řádek je **celá dekáda** hodnot maxima M, nikoliv jeden pokus. Hodnoty mají pouze řádovou interpretaci.

| Dekáda maxima M | Modelová λ |
|---|---:|
| 10^4–10^5 | 3,56·10^-4 |
| 10^6–10^7 | 1,29·10^-5 |
| 10^8–10^9 | 7,04·10^-7 |
| 10^10–10^11 | 4,91·10^-8 |
| 10^11–10^12 | 1,35·10^-8 |
| 10^12–10^13 | 3,73·10^-9 |
| 10^15–10^16 | 8,53·10^-11 |
| 10^18–10^19 | 2,06·10^-12 |
| 10^21–10^22 | 5,24·10^-14 |
| 10^24–10^25 | 1,37·10^-15 |
| 10^27–10^28 | 3,71·10^-17 |

Pro dekády od 10^10 do 10^31 byl použit N=60000 na každé k a dekádu, seed=421, pro dřívější vybrané dekády N=120000, seed=217. (Pro reprodukci níže uvedeného CSV viz příkaz na konci dokumentu.) Součet modelových příspěvků pro M od 10^12 do 10^31 vyšel přibližně **5,2·10^-9**. Pokud by dodatečně platila Poissonova aproximace, pravděpodobnost alespoň jednoho výsledku by byla přibližně λ; v tomto čistě modelovém smyslu řádově 1 ku 200 milionům. Tento údaj není empiricky zkalibrovaná míra pravděpodobnosti existence další čtveřice, ani odhad úspěchu konkrétního omezeného výpočtu. Nejde o matematickou horní mez ani o důkaz neexistence. 

### Závislost na délce a základu v dekádě 10^12–10^13

| k | Rozsah základů vyplývající z nutné meze | λ za všechny báze této délky |
|---:|---:|---:|
| 2 | 1000000–17301331 | 3,67·10^-9 |
| 3 | 10000–66893 | 5,58·10^-11 |
| 4 | 1000–4159 | 4,54·10^-12 |
| 5 | 252–785 | 7,12·10^-13 |
| 6 | 100–258 | 7,00·10^-13 |
| 7 | 52–116 | 5,49·10^-13 |
| 8 | 32–64 | 3,54·10^-13 |

Přibližně 98,3 % modelového očekávání v této dekádě připadá na k=2. To není pořadí výnosu na CPU-sekundu. Dvojciferných základen je mnohem více a vyhledávání může být nákladnější. Pěticiferné zápisy zůstávají zajímavé pro blokovou matematickou redukci a jako test jiných strukturálních efektů.

### Příklady jednotlivých základen

Pro stejnou dekádu 10^12–10^13 samostatná integrace (500000 vzorků na příklad, seed 42, počítaná v uvedeném pořadí v samostatném jednorázovém prototypu) dala:

| b | k | λ pouze pro tento b |
|---:|---:|---:|
| 1500 | 4 | 4,7·10^-15 |
| 20000 | 3 | 2,8·10^-15 |
| 2000000 | 2 | 4,8·10^-16 |
| 5000000 | 2 | 6,2·10^-16 |
| 10000000 | 2 | 1,6·10^-16 |
| 15000000 | 2 | 3,6·10^-17 |

Z toho je patrné, proč agregovaná četnost přes všechny základy preferuje k=2, a přitom jednotlivý vyšší základ nemusí být výhodnější než jednotlivý nižší základ.

## 5. Kontrola modelu na 60 milionech přesných celočíselných zápisů

Druhý [samostatný prototyp](../experiments/heuristics/sheldon_near.py) náhodně generoval nenulové celočíselné číslice pro k=2 až 8 v reprezentativním základu b=floor((10X)^(1/k)), X=10^12 nebo 10^15. Na rozdíl od integrace skutečně vypočítal digitové součiny a obrácené zápisy; π bylo nahrazeno pouze li. Není to obecný výběr všech b a nebyla testována skutečná prvočíselnost (zaznamenala se pouze parita jako velmi hrubá kontrola). Akceptační pásma byla široká: |n−li(p)|<0,1 li(p) a |R_b(n)−li(q)|<0,1 li(q). Predikované zrcadlové zásahy vznikly z modelu rovnoměrnosti obráceného indexu. Pro první podmínku byla použita hustota součinu.

| Test | Očekáváno | Pozorováno |
|---|---:|---:|
| Blízká součinová podmínka | 1243254 | 1246716 |
| Blízké obě podmínky | 5915 | 4701 |
| Pouze k=2, blízké obě podmínky | 36,5 | 40 |

Celkový rozdíl u společné podmínky je asi 20,5 %. Pro některé jednotlivé straty (např. k=5–6, X=10^15) se model mýlí přibližně faktorem 2,5–3. To je užitečná kontrola přibližné geometrie, ale **neověřuje přesnou celočíselnou rovnost**; široká pásma pokrývají mnoho hodnot indexu i zbytkových tříd. Nelze z ní odvodit, že násobná chyba přesné četnosti bude také jen desítky procent. Rovněž nebyla otestována korelace primalit. 

## 6. Doporučení

- Nealokovat velký výpočetní rozpočet pouze na posouvání maxima. Model předpovídá velmi rychle klesající četnost a úplné pokrytí prostoru je samo o sobě nereálné.
- Nejprve ověřit úplné pokrytí Janečkova deklarovaného rozsahu; podle dostupných zdrojů jsou přesné meze a orientace čtveřic nejasné. Prověřit právě neprohledané oblasti s nejvyšším modelovým očekáváním.
- Pro malé a střední základy použít hladká pořadí a rigorózní matematické vylučování. Pro velké základy nejprve analyzovat dvojciferné kořeny přímo a odvození báze přes inverzi π.
- Kalibrovat diskrétní část modelu z reálných zbytků π(p), π(q) a součinové odchylky ve známých zrcadlových čtveřicích; vyžádat celý Janečkův dataset. K tomu navrhnout cílený exaktní test přes `primecount` nebo síto v menší oblasti.
- Pokud číselný model, diskrétní kalibrace a matematická analýza nedají důvod čekat zásadní odchylku od velmi nízkého modelového očekávání, další masivní hledání nedává smysl. Výsledek stále může existovat, nic zde nevyvrací jeho existenci.

## Data a reprodukce

- [Odhady podle dekád a délek](../data/chance-model-decades.csv).
- [Výsledky testů přibližné shody](../data/chance-near-misses.csv).
- [Integrace](../experiments/heuristics/sheldon_model.py) a [Monte Carlo](../experiments/heuristics/sheldon_near.py). Python, NumPy 2.3.5, SciPy 1.17.0; experimentální kód, nikoli plánovaná C# implementace.

Pro reprodukci CSV s intervaly 10^10…10^31 (celkový součet zahrnuje i další k):

```python
import sys, math
sys.path.insert(0, "experiments/heuristics")
from sheldon_model import estimate
for j in range(10,31):
    x=10.**j
    vals=[(k,estimate(x,k,N=60000,seed=421)[0])
          for k in range(2,int(math.log(10*x)/math.log(13))+2)]
    print(j, "%.5e"%sum(v for k,v in vals),
          " ".join("%d:%.5e"%(k,v) for k,v in vals[:8]))
```

Druhý test se spustí `python experiments/heuristics/sheldon_near.py`. Všechna tato čísla jsou výsledky statistického modelu, nikoli prohledaná oblast.
