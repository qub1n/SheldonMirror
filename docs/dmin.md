# Minimum vynechaných prvočísel podle velikosti

Počítáme nejmenší počet vynechání ve společné podposloupnosti prvočísel, pro kterou by platily obě rovnosti pořadí v [definici zrcadla](../README.md). Zachováváme obě zkoumaná prvočísla. Pouze nula znamená shodu se skutečnými pořadími. [Příklady umělých pořadí](rank-counterexamples.md) ukazují, proč kladnou hodnotu nelze považovat za řešení.

## Spuštění

Z kořene projektu v .NET 10 lze zopakovat výpočet a otevřít statistiky ve Windows.

~~~powershell
dotnet run -c Release --project src/SheldonMirror -- dmin --max 999999999 --max-skip 3000 --time-limit 00:02:00
dotnet run -c Release --project src/Tray -- --dmin
~~~

Výchozí mez je 9 999 999 a rozpočet 1 000 vynechání. Režim používá jedno vlákno a vlastní síto s omezením na $N\le10^9$. Rozsah hlavního hledání se tím nemění. Režim nepoužívá databázi služby a neoznačuje v ní žádné úlohy za dokončené.

Při přerušení nebo časovém limitu skončí s kódem 2. Stejný příkaz pokračuje od prvního nedokončeného základu. Na Windows ukládá checkpointy a poslední úplný výsledek do %LOCALAPPDATA%\SheldonMirror\dmin. Volba --out DIR nastaví jiný adresář pro samostatné experimenty. Záložka **Minimum vynechání** načítá poslední dokončený dmin.json z výchozího adresáře. Obnovuje se i bez běžící služby.

- **Zachovat 73** zakáže změny prvních 21 pořadí.
- **Skrýt 73 ↔ 37** vynechá kontrolní řešení z výběru minima.
- Je-li přípustných dvojic na minimu více, zobrazuje se první z průchodu. Report obsahuje všechny nalezené kandidáty do rozpočtu.

## Výpočet minima

Pro základ $b$ označíme $q=R_b(p)$, $n$ součin číslic $p$, $m=R_b(n)$. Požadujeme prvočíselnost $p,q$ a čtyři různé hodnoty. Uspořádejme prvočísla jako $x<y$ a jejich příslušná požadovaná pořadí jako $u,v$. Pokud $u\ge v$, dvojice je nemožná. Jinak položme

$$
f=\pi(x)-u,\qquad g=\pi(y)-v.
$$

Před $x$ musíme vynechat přesně $f$ prvočísel a mezi $x,y$ dalších $g-f$. Nutné a postačující jsou nerovnosti $0\le f\le g$. Míst je dost, protože $u\ge1$ a $v-u\ge1$. Nejmenší celkový počet vynechání je tedy $D=g$. Při zákazu vynechání do 73 jsou kapacity těchto otevřených úseků omezené ještě na $\max(0,\pi(x)-22)$ a $\max(0,\pi(y)-\max(21,\pi(x))-1)$.

Pro $X\le\max(p,q)<10X$ hledáme minimum přes všechny základy, délky a obě orientace. Pokud je nastavená mez $N$ uvnitř dekády, report uvádí jen skutečně prohledanou část až po $N$ včetně. Při limitu vynechání $K$ najdeme přesné minimum, jakmile se v pásmu najde aspoň jeden kandidát s $D\le K$. Jinak víme pouze, že žádný takový kandidát neexistuje. Může chybět i jakákoli přípustná dvojice.

## Úplnost omezeného průchodu

[MinimumSkips](../src/SheldonMirror/MinimumSkips.cs) sestavuje tabulku prvočísel po blocích. Pořadí získá ze součtu před blokem a počtu nastavených bitů v jeho části. Nevyužívá aproximace pořadí.

1. Jedna číslice dává $p=q$. Nula v číslicích dává $n=m=0$. Pro $n<b$ by bylo $n=m$. Tyto případy odpadají.
2. Pro délku $k\ge2$ položme $B=b^{k-1}$. Obě krajní číslice jsou nejvýše $h=\min(b-1,\lfloor N/B\rfloor)$. Vedoucí číslice $a$ je nesoudělná s $b$, protože je poslední číslicí prvočísla $q>b$. Uvnitř rekurze se skládají oba zápisy současně. Je-li součin fixovaných číslic $F$ a zbývá $j$ vnitřních pozic, pak $n\le F b^j h$. Tato mez musí dosáhnout alespoň $\max(b,\pi(aB)-K)$.
3. V řádku $p=P+c$ s pevným prefixem a součinem prefixu $A$ je $n=Ac$. Musí platit $A\ge2$. Ze vztahu $\pi(P)-K\le Ac\le\pi(P+c)\le\pi(P)+c$ dostaneme celočíselný pás pro $c$. Po průniku s omezeními pro obě čísla se přímo ověří oba ranky a obrácení součinu, včetně případů s koncovými nulami.
4. Pro $k=2$ musí být $a,c\ge2$. Vezmeme horní mez $J$ pro $t/\pi(t)$ od 2 do $N$, získanou z opačných konců bloků síta. Pak $ab\le J\pi(p)\le J(ah+K)$. Při $b>Jh$ to omezí $a$ shora. Pro $b^2>N$ zbývají jen dvě číslice. Jakmile $\pi(2b)-K>\lfloor N/b\rfloor^2$, nelze splnit podmínky ani ve větších základech.

## Výsledek k 31. prosinci 2026

Pro $N=999\,999\,999$ a $K=3000$ průchod našel 7 283 kandidátů. [Výsledky po dekádách](../data/dmin-decades.csv) obsahují základ, požadovaná i skutečná pořadí. Pro $X=10,100,\ldots,10^8$ jsme získali **0, 12, 35, 30, 122, 24, 53 a 1 603**. Poslední minimum realizuje $p=1\,107\,851$, $q=554\,296\,801$ v základu 84 716. Před menším prvočíslem by se muselo vynechat 1 231 členů a mezi oběma dalších 372.

Minima nejsou monotónní. Jediná nula je kontrolní dvojice. Z výsledku neplyne žádná dolní mez v dalších dekádách ani důkaz jedinečnosti.

Testy pro malé meze porovnávají celé množiny s přímým průchodem. Při $N=10^7$ a $K=50$ se všech 31 záznamů shodovalo se samostatným výpočtem v Pythonu. Pořadí vítězů všech osmi dekád byla zkontrolována oběma režimy primecount, Gourdon a Deleglise–Rivat. Výpočet při $N=10^7$ se po přerušení a obnovení shodoval s nepřerušeným během po bajtech.

~~~powershell
dotnet run -c Release --project tests/Tests -- --dmin
~~~

## Průběžné hledání od miliardy

[SkipSweep](../src/SheldonMirror/SkipSweep.cs) rozděluje rozsah od $10^9$ na devět dekád. Mez $10^{18}$ je složená, takže nemůže být koncovým prvočíslem. [Tabulka ověřených horních mezí](../data/dmin-upper-bounds.csv) zachycuje snímek po krátkých pokusech a započtení přesných pořadí už uložených v databázi hlavního hledání. U všech 18 pořadí souhlasily výsledky s druhým algoritmem primecount (volba -d). Sloupec boxes udává počet zpracovaných uzlů nového průchodu, nikoli podíl hotové práce.

Od verze `mirror-general-1` je ve službě výpočet minima pozastavený. Uložené výsledky i pozice zůstávají v adresáři `search.db.dmin`. V kombinovaném režimu CLI s volbou `--dmin` se pro $D_{\min}$ vyhrazují dvě vlákna z nastaveného limitu. Při limitu dvou vláken se vyhradí jedno, při jediném vlákně se jednotlivé výpočty střídají. Každé vyhrazené vlákno si bere samostatnou dekádu na úsek přibližně 250 ms a potom hned pokračuje další volnou dekádou. Přesné ověření pořadí může trvat déle. Druhé vlákno zatím pokračuje nezávisle.

Po dokončení úseku se soukromá kopie dekády vrátí do společného stavu. Přibližně každé dvě sekundy při návratu vlákna a při ukončení běhu se tento stav uloží do adresáře search.db.dmin vedle databáze. Pro právě zpracovávanou dekádu se ukládá poslední bezpečně dokončený úsek. Při chybě se zapíše příčina do logu, hlavní hledání pokračuje a doplňkový výpočet může navázat po restartu. Jeho boxy se nezapočítávají do certifikovaného pokrytí hlavní úlohy.

### Dynamické zužování

**Původní K** určuje plán průchodu. **Aktivní K** je limit pro další boxy. Průchod hledá dvě minima zároveň, celkové a se zachováním všech pořadí do 73. Druhá množina je podmnožinou první. Jakmile v ní máme přesně ověřenou dvojici s hodnotou $D_{73}$, můžeme bezpečně použít $K_{\mathrm{aktivní}}=\min(K,D_{73})$. Ani jedno minimum nemůže být větší než $D_{73}$. Samotný nález, který by přeskakoval některé z prvních 21 prvočísel, ke snížení společného limitu nestačí. Rovnost s limitem ponecháváme přípustnou.

Po nalezení lepší dvojice se další boxy řeší s užšími intervaly obou pořadí. Již vyřazené oblasti nemohou obsahovat řešení pod novým limitem. Rozpracované boxy i výsledky zůstávají uložené a po restartu se aktivní limit znovu odvodí z uložené dvojice. U čekajících kandidátů lze vynechat výpočet většího pořadí, pokud už menší vyžaduje více vynechání než ověřená mez. Pokud tato mez leží nad původním rozpočtem, zachováváme příležitost najít i lepší horní mez nad rozpočtem.

### Dvě procenta pro jednotlivé řádky

**Celkem** pro dané $X,U,K$ používá objem každého boxu $V=\prod_i(H_i-L_i+1)$ přes všechny osy plánu včetně číslice $d$ pro dvě číslice. Od počátečního objemu odečítáme součet objemů zbývajících boxů a jeden bod za každou dvojici čekající na ověření. Výsledek dělíme počátečním objemem a převádíme na procenta se zaokrouhlením dolů.

**Po řezech** používá menší pevný prostor. Pro obě dvojciferné větve se samostatně přehraje osm úrovní dělení do šířky při původním $K$. Listy s kandidáty k ověření si ponechají celý svůj objem. U delších zápisů se započítává původní prostor. Zbytek se měří průnikem této pevné oblasti s uloženými boxy a čekajícími body. Pomocný výpočet pouze měří pokrytí, nezasahuje do vyhledávací fronty. Proto funguje i pro starší checkpointy. U starého reportu bez tohoto údaje se zobrazí pomlčka.

Samotné snížení aktivního limitu nemění jmenovatele ani jednoho procenta. Při novém průchodu s větším původním $K$ pokrytí začíná znovu. Procenta neměří čas ani počet prověřených prvočísel. Hodnota 100 % vyžaduje prázdnou frontu včetně ověření. Dokončený průchod může i při 100 % dát jen dolní mez.

Samostatný příkaz používá vlastní checkpoint. Příklad na Windows po instalaci aktualizované služby lze spustit v PowerShellu.

~~~powershell
& "$env:ProgramFiles\SheldonMirror\SheldonMirror.exe" dmin-wide --time-limit 00:00:30
~~~

Vedle spustitelného souboru musí být primecount.exe. Bez časové volby se provede 15 sekund práce. Návratový kód 2 značí rozpracovaný výpočet. Parametr --max omezí horní mez, --out určí adresář výstupů a --db umožní převzít již ověřené dvojice z čitelné SQLite databáze. Pro odlišné --max použijte jiný adresář. Příkaz resume --dmin spouští obě úlohy společně nad zvolenou databází obdobně jako služba.

Každý průchod využívá následující podmínky.

1. Pro horní konec dekády $U$ platí $p\ge ab^{k-1}$, $n\le aU/b$ a $\pi(p)\le n+K$. Odtud $b^k\le42(U+Kb)$. Pro dvě číslice tedy stačí $b\le\sqrt{42U}+42K$. Pro delší zápisy použijeme nejdřív $b^{k-1}\le U$. Případ $p<17$ se do těchto dekád nedostane, protože $b<p$ a obrácení dává $q<bp$.
2. Dolní meze pro $n,m$ jsou oproti skutečným pořadím posunuté o $K$. Pro hustotu na intervalu $[L,H]$ se dolní mez sníží o $K/L$ se zaokrouhlením ven. Pro dvě číslice zůstává vztah $ac-bd$ v celočíselném pásu, pro ostatní délky se používá reverzní DP a faktorizace bloků. Řezy vyžadující přesnou rovnost s pořadím se nepoužívají.
3. Pro první dvě dekády je počáteční $K=10\,000$, pro ostatní $K=100\,000$. Přesné ověření může přinést dvojici s $D>K$, například z širšího analytického intervalu. Taková dvojice určuje platnou horní mez. Pokud po úplném průchodu zbude nejlepší hodnota nad $K$ a nejvýše deset milionů, průchod se zopakuje s touto hodnotou jako novým rozpočtem. Při absenci dvojice do rozpočtu lze po dokončení tvrdit pouze $D_{\min}>K$.
4. Výsledky zaznamenávají nejmenší ověřené $D$ celkem i s podmínkou zachování prvních 21 pořadí. Kladné $D$ nemůže být novým Sheldonovým zrcadlem. Záložka rozlišuje přesná minima a průběžné horní meze, které se ještě mohou snížit. Služba a lokální průchod mají nezávislé checkpointy. Při shodných intervalech se bere lepší dvojice a počty boxů se nesčítají.
