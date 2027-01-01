# Specifikace vyhledávače a ověřovací testy

Cílem je reprodukovatelné hledání všech orientovaných pětic $(b,p,q,n,m)$ podle [definice](../README.md) pro $\max(p,q)\le10^{18}$ včetně. Tento dokument stanoví požadavky na implementaci a její ověření. Dokončení jednotlivých oblastí se posuzuje podle [exportu stavu](windows.md#stav-a-export).

## Rozsah a pravidla vyřazování

- Zahrnout všechny celočíselné základy od 2 včetně složených, všechny možné délky a obě orientace. Podmínka součinu určuje $p$. Při obracení pořadí se mohou ztratit koncové nuly.
- Rozdělit prostor podle maxima prvočísel, délky, základu a číslic. Případ $p<17$ zpracovat samostatně. Odvození hranic a výjimek obsahuje [teorie vyhledávače](exhaustive-search-theory.md).
- Každá kontrakce musí zachovat všechna možná řešení. Při dělení intervalu $[l,h]$ na $[l,s]$ a $[s+1,h]$ musí být obě části neprázdné. Po vyčerpání rozpočtu oblast rozdělit nebo uložit k pokračování.
- Priorita určuje pořadí práce. Nejasný numerický výsledek, přerušení ani nedostupný výpočet přesného pořadí nesmějí uzavřít oblast jako prázdnou.

## Matematika a implementace

| Část | Požadavek a odpovídající kód |
|---|---|
| Doména | [Search.Plan a Search.Step](../src/SheldonMirror/Search.cs) vytvářejí a zužují celočíselné oblasti. Limity referenčních experimentů se do úplného plánu nepřenášejí. |
| Aritmetika | [Numbers](../src/SheldonMirror/Numbers.cs) používá celočíselné dělení se správným zaokrouhlením i pro záporné hodnoty. U mezivýsledků musí být doložen rozsah nebo použit `BigInteger`. Kontrola přetečení zůstává zapnutá. |
| Pořadí | Do $10^7$ se používá síto. Nad touto hranicí se [intervaly hustoty](rank-digits.md) odvozují s rezervou na zaokrouhlení. Odhad v `double` nesmí sám vyřadit kandidáta. |
| Dvě číslice | Dosadit $e=ac-db$. Použít [řezy](rank-cuts.md), [pásy a součty dolních celých částí](exhaustive-search-theory.md) a [4D mřížku](lattice4.md). Neprocházet všechny hodnoty $e$. |
| Delší zápisy | [Ranks](../src/SheldonMirror/Ranks.cs) počítá přípustné reverze po délkách, řeší kongruence i pro nesoudělné a soudělné koeficienty a vypisuje všechny uspořádané faktorizace. [Tabulky součinů](rank-tables.md) mohou práci sdílet mezi prefixy. |
| Ověření | [Verifier](../src/SheldonMirror/Verifier.cs) ověří prvočíselnost, číslice, různost a skutečná pořadí. Nad sítem používá Gourdonův algoritmus v `primecount`. Nový nález vyžaduje opakovanou rekonstrukci číslic a kontrolu obou pořadí algoritmem Deleglise–Rivat. |
| Ukládání | [Ledger](../src/SheldonMirror/Ledger.cs) ukládá kandidáty, počítadla, zbývající oblasti a kontrolní součty v transakci SQLite. Změna počtu vláken musí zachovat pokrytí i po obnovení. |

Samostatné [hledání zrcadel bez součinu](mirror-windows.md) a [minimum vynechání](dmin.md) mají vlastní pravidla a stav. Jejich pokrytí se k hlavnímu plánu nepřičítá.

## Kontrola změn

Z kořene repozitáře ve Windows se sadou .NET 10 SDK spusťte následující příkazy. První sestavení obnoví závislosti.

```powershell
dotnet build -c Release
dotnet run -c Release --project tests/Tests
dotnet run -c Release --project tests/Tests -- --dmin
dotnet run -c Release --project tests/TrayTests
```

[Hlavní testy](../tests/Tests/Program.cs) porovnávají malé rozsahy s nezávislým přímým výpočtem. Při limitu 72 musí kontrolní řešení chybět, při 73 už musí být přítomné. Do 5 000 vychází právě $(10,73,37,21,12)$.

Při úpravě filtrů porovnat i **celé množiny mezikandidátů** v malých oblastech. Stejný nulový počet konečných řešení nestačí. Zahrnout zejména tyto případy.

- [Mřížka](../tests/Tests/LatticeTests.cs) včetně bodů na hranici, intervalů nulové šířky a vyčerpání rozpočtu. U součtů podlah testovat i záporné koeficienty a hodnoty nad $2^{53}$.
- [Meze číslic](../tests/Tests/RankDigitTests.cs), [řezy podle pořadí](../tests/Tests/RankCutTests.cs) a [zbytky součinu](../tests/Tests/ResidueTests.cs) proti přímému výčtu. V obou orientacích zachovat i složené základy.
- Obrácení $120\to21$ v základu 10, pevný konec zápisu, různá délka pořadí, neprázdný interval bez přípustné reverze a kongruence s více řešeními.
- [Průchod přes pořadí](../tests/Tests/MirrorTests.cs) s posunutými intervaly, přechodem délky, ztrátou nuly a přerušením uprostřed práce.
- [Všech 21 dvojciferných kandidátů](../data/direct-two-digit-candidates.csv) z omezených běhů s $p<q$. Kontrola jejich okolí a přesných pořadí je odlišná od opakování celých běhů. [Postup s primecount](windows.md#instalace-a-testy) používá volbu `--primecount`.

Nezávislé referenční výpočty používají Python. První skript vyžaduje NumPy, SciPy a SymPy.

```powershell
python experiments/two-digit/she_strip.py
python experiments/general/she_rank_dp.py
python experiments/general/she_full_oracle.py 5000
```

## Reprodukovatelnost a dokončení

U měření zaznamenat verzi programu, rozsah, nastavení vláken, pořadí běhů a zahrnuté části výpočtu. Kontrolovat množiny předaných kandidátů stejně jako čas. Zrychlení jediného pásma nelze extrapolovat na celý plán.

Při obnovení ověřit identitu plánu a kontrolní součty. Neslučovat výsledky nekompatibilních verzí bez ověřené migrace. Otevřená ověření patří do `unresolved.csv`. U dokončené oblasti nesmějí zbývat nepokryté části ani otevření kandidáti.

Úplné prohledání vyžaduje zpracování všech oblastí včetně obou orientací a doložení správnosti použitých filtrů. Stav `completed` je záznam programu o vyčerpání úlohy. Nezávislý audit celého rozsahu zůstává otevřený.
