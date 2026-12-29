# SheldonMirror: pokyny pro vývoj

- Aktuální implementační zadání: [docs/search-application-spec.md](docs/search-application-spec.md). Před vývojem přečti také [docs/exhaustive-search-theory.md](docs/exhaustive-search-theory.md) a `README.md`.
- Jazyk aplikace C#. Primární cíl je úplná doména `max(p,q) <= 10^18` pro všechny celočíselné základy, délky a obě orientace. Heuristiky mohou prioritizovat, nikdy tiše vylučovat. V k=2 eliminuj e a používej pásy/mřížky, v dalších délkách reverse DP a blokovou faktorizaci.
- Zachovej referenční experimenty a přesné kandidáty; porovnávej na malých nezávislých orákulech, ne jen na nulovém počtu řešení. Žádné tiché overflow ani necertifikované numerické odmítnutí v certifikovaném režimu.
- Odlišuj implementované vyhledávací metody, experimentálně zkoušené oblasti a skutečně certifikovaně dokončené oblasti. Nespouštěj automaticky dlouhé nákladné kampaně. Nedokončené/nejisté úlohy zůstávají pending/unresolved. Udržuj checkpointy a reprodukovatelné reporty.
- Referenční Python testy: `python experiments/two-digit/she_strip.py`, `python experiments/general/she_rank_dp.py`, `python experiments/general/she_full_oracle.py 5000`. Prototypy s li v double nejsou důkazem úplnosti.
