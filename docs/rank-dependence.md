# Souvislost chyb obou pořadí

Vzorek z 29. prosince 2026 obsahuje [15 zamítnutých kandidátů](../data/rank-errors-15.csv) z tabulky hits po průchodu filtry služby. Vynechává kontrolní 73 a samostatný průchod zrcadel bez součinu, který má jiná výběrová pravidla. Zachovává orientaci součinu. Píšeme X = π(p) − n a Y = π(q) − m, kde n je součin číslic p a m je obrácené n. Pro obě prvočísla jsme ověřili pořadí i skok počítací funkce přes primecount.

| Veličiny | Pearson r | Permutační p | Spearman ρ | Permutační p |
|---|---:|---:|---:|---:|
| X, Y | 0,307 | 0,263 | −0,071 | 0,802 |
| Absolutní hodnoty | 0,165 | 0,595 | 0,039 | 0,893 |
| X, Y po přepočtu na šířku filtru | 0,073 | 0,795 | 0,000 | 1,000 |
| Absolutní hodnoty po přepočtu | 0,081 | 0,772 | 0,054 | 0,854 |

Pro kontrolu vlivu velikosti čísel dělíme každou chybu přibližnou poloviční šířkou analytického pásma pro příslušné prvočíslo. Jde o kontrolu citlivosti. Po vypuštění dvojice s největším q (základ 4 044 806) klesne Pearsonovo r pro X a Y na −0,167. Znaménka se shodují v osmi z patnácti případů. Test pomocí vzdálenostní kovariance pro X a Y dává p ≈ 0,197.

[Výpočet](../experiments/heuristics/rank_dependence.py) používá 200 000 náhodných permutací Y se stálým seedem. Pro korelace se porovnávají absolutní hodnoty statistik. Permutační výsledky jsou orientační, protože předpokládají zaměnitelnost pozorování za nulové hypotézy. Kandidáti vznikají deterministickým filtrováním, pocházejí z různých rozsahů a už samotný výběr zamítnutých dvojic vylučuje přesnou shodu. Z takto malého vzorku nelze potvrdit nezávislost ani určit pravděpodobnost dvou přesných nul.

Pro opakování spusťte `python experiments/heuristics/rank_dependence.py` s NumPy a SciPy. Volitelný první argument je cesta k primecount pro kontrolu dat.
