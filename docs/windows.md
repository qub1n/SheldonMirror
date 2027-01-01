# SheldonMirror ve Windows

[Instalace a testy](#instalace-a-testy) · [Statistiky hledání](#statistiky-hledání) · [Stav a export](#stav-a-export) · [Použitá matematika](#použitá-matematika-a-omezení)

## Ovládání

Po přihlášení vyhledejte v oznamovací oblasti ikonu „i“ s popiskem SheldonMirror. Může být schovaná pod šipkou. Klikněte pravým tlačítkem.

- **Statistiky hledání** otevřou průběh výpočtu. Funguje i dvojklik levým tlačítkem. Zavření okna nechá běžet ikonu i službu.
- **Zapnout i po restartu** spustí službu a nastaví automatický start Windows.
- **Vypnout do dalšího zapnutí** zastaví výpočet a přepne službu na ruční start. Přerušení tak přežije restart.
- **Počet procesorů** nabízí 1 až počet dostupných logických procesorů. Zaškrtnutá hodnota je maximální počet souběžných výpočetních vláken. Windows vybírá konkrétní jádra. Při malém počtu zbývajících úloh může být vytížení nižší. Volba zůstane uložená i po restartu.
- **Otevřít log** ukáže začátky a konce běhů, přibližně minutové statistiky, nálezy a chyby.
- **Ukončit pouze ikonu** ponechá službu běžet. Ikonu obnoví přihlášení nebo spuštění `C:\Program Files\SheldonMirror\SheldonTray.exe`.

Změna režimu služby vyžaduje potvrzení správce. Samotné Stop-Service ponechá stávající typ spuštění. Služba běží pod LocalService s prioritou Idle, standardně s jedním pracovním vláknem. Volné jádro může využít naplno. Na baterii se sama nevypne.

Windows odděluje služby od plochy. Služba zapíše nález do databáze, logu a souboru found-*.txt. Ikona kontroluje tyto soubory po 10 sekundách i po novém přihlášení a odešle oznámení jednou na uživatelský profil. Doručení závisí na nastavení oznámení Windows. Kontrolní 73/37 je výslovně odlišené od nového objevu. Všichni místní uživatelé mohou číst data služby.

## Statistiky hledání

U minima vynechání ukazuje **Po řezech** pokrytí prostoru po prvních osmi úrovních dvojciferných řezů a **Celkem** pokrytí včetně těchto úvodních eliminací. **Aktivní K** klesá s ověřenými nálezy. Původní limit je k dispozici po najetí na aktivní limit a také v posledním sloupci. [Podrobnosti výpočtu](dmin.md#dynamické-zužování)

Záložka **Minimum vynechání** ukazuje [výsledky po dekádách](dmin.md). Zelené body spojují hotová minima, oranžové trojúhelníky označují horní meze. Svislá osa zobrazuje $D+1$ v logaritmickém měřítku, aby bylo vidět i nulu. Vodorovná osa uvádí exponent dolní hranice dekády. Služba ukládá stav do %ProgramData%\SheldonMirror\search.db.dmin a samostatný výpočet do %LocalAppData%\SheldonMirror\dmin. Karta načte oba zdroje i po zastavení služby. Samostatně ji otevře [Minimum.cmd](../windows/Minimum.cmd).

Okno každé dvě sekundy načte konzistentní snímek SQLite pouze pro čtení. Řádek aktivní úlohy ukazuje pásmo maxima obou prvočísel, délku zápisu a základ dalšího boxu při posledním checkpointu. Podržením myši nad základem zobrazíte intervaly číslic. Volba **Všechny úlohy** zahrnuje i čekající a dokončené oblasti.

Dokončené úlohy mají různé náklady. Box je jeden zpracovaný uzel vyhledávacího stromu. Pokrytí konkrétní úlohy je jedna minus součet objemů zbývajících disjunktních boxů dělený původním objemem. Objem je součin počtů celých hodnot na každé ose, včetně d u dvojciferných čísel. Počítá se s přesnými celými čísly a zobrazené procento je zaokrouhlené dolů. Pokrytí obsahuje i kombinace vyloučené matematickými filtry. Stav nevyřešeného ověření zůstává samostatný.

Rychlost vychází z rozdílu počtu uložených kroků za posledních nejvýše 60 sekund od otevření okna. Po 8 sekundách se odhaduje zbývající čas úlohy jako objem zbývajících boxů dělený rychlostí úbytku objemu za totéž období. Odhad se objeví při měřitelném postupu. Souhrn ukazuje nejdelší odhad mezi souběžnými úlohami. Nezapočítává frontu. Jediný matematický řez může vyřadit obrovský objem, takže odhady mohou kolísat i o několik řádů. Změna počtu vláken zahájí nové měření.

V tabulce kandidátů mají přednost potvrzené nálezy a otevřená ověření. Následuje kontrolní řešení a vyřazené dvojice. Sloupce n a m obsahují hodnoty očekávané podle číslic. π(p) a π(q) jsou skutečná pořadí, pokud byla spočítána. Pomlčka značí chybějící výpočet. Na název stavu lze najet myší pro zdroj ověření. Ctrl+C zkopíruje vybraný řádek.

## Instalace a testy

Vyžaduje Windows x64, SDK .NET 10 a Windows Desktop Runtime 10. Příkazy spouštějte z kořene repozitáře. Instalační skript publikuje obě aplikace, ověřuje SHA-256 archivu primecount 9.1 a pro registraci služby vyvolá UAC. Knihovny i licence primecount zůstanou vedle EXE.

```powershell
dotnet build -c Release
dotnet run -c Release --project tests/Tests
dotnet run -c Release --project tests/TrayTests
powershell.exe -NoProfile -ExecutionPolicy Bypass -File windows\Install.ps1 -BuildOnly
Copy-Item build\install\SheldonMirror\primecount.exe tests\Tests\bin\Release\net10.0
dotnet run -c Release --project tests/Tests -- --primecount
```

### Instalace služby

Následující příkaz zaregistruje službu a rovnou spustí dlouhodobý výpočet včetně automatického startu po restartu Windows.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File windows\Install.ps1 -Start -Threads 1
```

Bez -Start je nová instalace ruční. Aktualizaci spusťte stejným příkazem bez -Threads, chcete-li zachovat uloženou volbu. Parametr -Remove odebere registraci služby a ikony, zachová programové soubory i data. Pro samostatný výpočet mimo instalaci umístěte primecount vedle spustitelného souboru. Vlastní CLI databázi založte v samostatné složce, protože log a notifikace se vztahují ke složce.

Pro aktualizaci samotné ikony bez zastavení služby použijte `powershell.exe -NoProfile -ExecutionPolicy Bypass -File windows\Install.ps1 -UserTray`. Tato volba aktualizuje soubor `%LOCALAPPDATA%\SheldonMirror\Tray\SheldonTray.exe` a jeho spouštění po přihlášení aktuálního uživatele. Varianta `-TrayOnly` aktualizuje kopii v Program Files s potvrzením správce.

Instalační účet může přímo měnit soubor threads.txt v datovém adresáři. Služba načítá nastavení po 750 ms. Při změně uloží rozpracované úlohy a znovu rozdělí práci. V logu se objeví stop a start výpočtu. Proces služby zůstává spuštěný. Při vypnuté službě se nastavení uplatní při příštím spuštění.

Pro aktualizaci samotného výpočetního jádra lze spustit [Aktualizovat.cmd](../windows/Aktualizovat.cmd) a potvrdit výzvu správce. Při aktualizaci instalátor zastaví službu, uloží databázi včetně případného WAL do podsložky backup-* a porovná kontrolní součty souborů. Verze plánu box-1 i identifikátory kořenů zůstávají stejné. Výpočetní metoda parallel-parts-1 před obnovením ověří manifest kořenů, stavy a kontrolní součty zbývajících oblastí. V tabulce upgrades zaznamená výchozí stav. Dříve dokončené oblasti zůstávají uzavřené.

### Zrcadla bez součinu

V záložce **Kandidáti se součinem** jsou vyřazené dvojice seřazeny vzestupně podle součinu chyb |π(p) − n| / π(p) a |π(q) − m| / π(q). Řazení porovnává přesné zlomky před zaokrouhlením a stránkováním. Obě chyby se zobrazují v procentech, jejich součin jako bezrozměrné číslo. Ukázáním na procenta se zobrazí rozdíl se znaménkem. Součin měří blízkost obou pořadí a nelze z něj přímo určit pravděpodobnost. Při startu služba doplní chybějící druhá pořadí starších kandidátů, u kterých už ověřila první pořadí.

Ve statistikách je pod hlavním plánem samostatná záložka **Zrcadla bez součinu**. Sloupce p a q jsou prvočísla, π(p) a π(q) jejich skutečná pořadí. Přepínač **Číslice v základu b** zobrazí tyto čtyři sloupce jako seznamy hodnot číslic. Základ, součin a rozdíl zůstávají desítkové. Odchylka je menší z hodnot |součin − pořadí| / pořadí pro obě prvočísla. Rozdíl používá stejné pořadí a zachovává znaménko. Přepínač **Nejmenší odchylka první** seřadí dvojice vzestupně. Vysvětlení koncové nuly je v nápovědě u π(q).

Ve verzi `mirror-general-1` služba přiděluje všechna nastavená vlákna [obecnému průchodu](../src/SheldonMirror/MirrorSweep.cs) do bilionu, nejvýše po mez zvoleného plánu. Specializované hledání se součinem a minimum vynechání zůstávají pozastavené i po restartu. Jejich uložené pozice zůstávají k dispozici. Po vyčerpání rozsahu se služba zastaví. Stejný režim lze na samostatné databázi spustit příkazem `resume --mirrors-only --db CESTA --threads 12`.

Průchod řadí dvojici tak, že p < q, a ověřuje obrácení obou prvočísel a většího pořadí m na menší n. Součin číslic je v obou směrech stejný. Pro shodu s n musí navíc platit obrácení n na m, protože při obrácení m může zmizet koncová nula. Pro shodu s m se do ověření předá obrácená čtveřice (q,p,m,n). [Verifier](../src/SheldonMirror/Verifier.cs) ověří prvočísla, číslice a pořadí. Součinové nálezy najdete mezi Sheldonovými kandidáty, ostatní dvojice na kartě Zrcadla bez součinu. Při nedostupném ověření nebo nesouladu s pořadím ze síta je záznam `unresolved`. Historický průchod, který součinové shody odfiltroval, se při přechodu na tuto verzi neopakuje.

Od verze `mirror-trillion-1` navazuje služba na [dokončených 100 miliard](mirror-frequency-100b.md) od pořadí 4 118 054 814. První nové pásmo pro větší prvočíslo je (100 000 000 000, 101 000 000 000]. Menší prvočíslo může ležet i v dřívějších pásmech. V `search.log` uvádí řádek `mirror sweep` dokončenou hranici, její pořadí, další cíl a šířku pásma. Během zpracování pásma se mění pozice uvnitř `mirror_progress`, dokončená hranice se zvýší až po průchodu všemi částmi. Hodnota `limit` na řádku `schedule` označuje hranici priority úloh se součinem.

Pro každou novou dvojici intervalů prvočísel se vytvoří tolik skupin, kolik vláken je přiděleno průchodu. Základy se rozdělí podle zbytku po dělení počtem skupin. Po obnovení určuje krok délka uloženého pole Lanes v mirror_progress. Rozpracovanou dvojici intervalů tedy služba dokončí se stejným rozdělením základů i při změně počtu vláken. Nálezy a všechny pozice se ukládají v jedné transakci. Tray ukazuje nejnižší rozpracovaný základ. Dokončení pásma vyžaduje dokončení všech skupin.

Verze `local-bands-1` využívá stejná vlákna i při přípravě síta nad miliardou. Prvočísla z dílčích sít spojuje podle hodnoty. V součinové větvi používá seznam přípustných číslic a společné meze pro poslední dvě číslice. [Princip, měření a reprodukce](local-bands.md)

Verze `rank-tables-1` sdílí tabulku rozkladů mezi prefixy, obrací delší pořadí po řádcích a přeskakuje intervaly základů podle mezí získaných ze síta. [Odvození a porovnání obou větví](rank-tables.md)

Verze `rank-crossings-1` ověřuje krátká okna tříciferných prvočísel před načtením celé tabulky a sdílí meze pro poslední tři číslice v součinové větvi. [Výsledky včetně pásma 33 001 až 161 246](rank-crossings.md)

Pro p < q a n < m procházíme větší pořadí m a počítáme n obrácením číslic m. Stejně jako v [průzkumu](mirror-patterns.md) stačí jeden směr, takže m smí končit nulou. Pokud obrácení menšího n dává větší m, nemohlo se zkrátit a opačný směr funguje také. Pro m < 2b je buď m jednociferné, nebo má tvar [1,d]. Při d > 0 nemůže být obrácené číslo menší, při d = 0 je n = 1 a prvočíslo 2 nemůže vytvořit dvojici s větším zrcadlem. Proto stačí b ≤ π(meze)/2. Dvě různá prvočísla musejí mít obrácené číslice a s pořadími tvořit čtyři různá čísla. Při shodě součinu a obrácení pořadí v příslušném směru se dvojice uloží mezi součinové kandidáty v tabulce `hits`.

Služba ověřuje i jednotlivé příklady z obou starších průzkumů podle nově vytvořeného síta. Do tabulky mirrors se každá dvojice bez součinové shody uloží jednou podle (b,p,q). Tyto nálezy se zapisují do search.log a do exportu mirrors.csv. Původní oznámení zůstávají určena pro plné řešení a kontrolu. Záznam mirror_progress má vlastní kontrolní součet. Nálezy z průzkumů nezvyšují pokrytí průchodu. Nálezy z ověřování hlavního plánu se mohou objevit i mimo rozsah samostatného průchodu. Údaje o pokrytí hlavního plánu se na zrcadla bez součinu nevztahují.

Oba průchody používají [přesné meze číslic a obrácení bloků pořadí](mirror-bands.md). Do miliardy čtou ze stávající tabulky prvočísel. U dvojciferných pořadí pomáhá pro q pomocná tabulka po 128 prvočíslech. U delších pořadí se může změnit pořadí kontrol uvnitř skupiny. Checkpoint leží za poslední celou skupinou nebo na dalším neprověřeném pořadí při vzestupném průchodu.

Když celé pásmo q leží pod b², průchod přes indexy využije [meze pro D − A](mirror-geometry.md). Nejprve zkontroluje obrácené číslo vůči hranicím bloku 1024 pořadí, potom teprve čte konkrétní prvočíslo. Stejné checkpointy platí pro oba postupy.

Nad miliardou používá služba [blokové síto](../src/SheldonMirror/PrimeTile.cs). V paměti drží pro každé z obou prvočísel nejvýše jedno pásmo šířky miliarda. Každé pořadí je 64bitové, hodnota prvočísla je uložena jako posun vůči začátku pásma. Pro větší prvočíslo q se nejprve projde (1, 2] miliard, pak (2, 3] miliard a tak dále. Pro každé pásmo q se projdou všechna potřebná pásma p až do q. Číslo Done se zvýší teprve po jejich dokončení. V tray se proto může základ vracet k dvojce. Při obnově se znovu vytvoří síta pro aktuální pásma a naváže se uloženým základem a pořadím. Pole DoneRank a Before obsahují počty prvočísel po dolní hranice pásem q a p. Starý dokončený průchod do miliardy naváže od pořadí 50 847 535.

Pro m = hb + d, kde h má t číslic, je n = d·b^t + rev(h). Omezíme d tak, aby n leželo v právě načteném pásmu a d nepřevyšovalo vedoucí číslici m. Větší d by dalo n > m. Při rovnosti rozhoduje přesné porovnání. Tím se vyhneme načítání celé tabulky prvočísel a zahrneme i d = 0.

### Kontrola poslední číslice

[Zkratka pro malé bloky](rank-digits.md#poslední-číslice-součinu) je aktivní pouze v hlavním hledání se součinem. Počty použití eviduje databáze ve statistikách úloh pod názvy `residue pairs` a `residue block`. Průchod bez součinové podmínky tento filtr nepoužívá.

### Kombinovaný režim CLI a přednost rozsahů do 100 miliard

[Plánovač](../src/SheldonMirror/SearchSchedule.cs) se používá při ručním spuštění bez `--mirrors-only`. Při aktivním hledání minima vynechání (`--dmin`) vyhradí dvě vlákna z celkového limitu a následující tabulka se vztahuje na zbytek. Při limitu 12 tak zbývá 10 vláken. Pokud jsou dostupná jen dvě vlákna, jedno dostane minimum vynechání. Při limitu jednoho vlákna se výpočty střídají.

| Vlákna po odečtení D min | Menší pásma | Dvě číslice se součinem | Skóre | Bez součinu |
|---:|---:|---:|---:|---:|
| 10 | 2 | 2 | 1 | 5 |
| 11 | 3 | 2 | 1 | 5 |
| 12 | 3 | 2 | 1 | 6 |

První tři skupiny hledají řešení se součinem. Pro menší pásma mají přednost úlohy do 100 miliard, nižší obsazenost, nižší horní mez a vyšší skóre. Skórová skupina vybírá podle skóre až do 10¹⁸. Obě skupiny dávají přednost ostatním délkám, pokud je vyhrazená skupina pro dvě číslice. Ta vybírá přednostně dvojciferné úlohy a zapíná [výpočet z větší číslice](mirror-geometry.md). Při třech až čtyřech součinových vláknech na ni připadá jedno vlákno, od pěti dvě. Při menším počtu není vyhrazena.

Skupiny sdílejí jednu frontu. Každou část úlohy zpracovává nejvýše jedno vlákno. Když není volná část preferovaného typu, vlákno pomůže jinde. Při shodné prioritě má přednost déle čekající úloha. Po dokončení průchodu bez součinu se jeho vlákna připojí k menším pásmům. Změna počtu vláken zachová pozici každé části průchodu.

V search.log je po startu zapsáno rozdělení pod označením schedule a první výběr každého hlavního vlákna pod worker. Počet přidělení úlohy jednotlivým skupinám ukazují položky small_slices, product_slices a score_slices. Počet oblastí vyřešených novou metodou je v čítači **product band**, počet probraných dvojic základu a číslice v **product pairs**. Formát zbývajících oblastí i pozice zrcadel bez součinu zůstávají stejné.

### Souběžné zpracování jedné úlohy

[Rozdělení práce](../src/SheldonMirror/WorkPartition.cs) vychází pouze ze zbývajících boxů uložených v databázi. Úlohy do 100 miliard se dělí až na tolik částí, kolik je vláken pro nižší pásma včetně vlákna po dokončení průchodu bez součinu. Při spuštění s méně zbývajícími úlohami než vlákny se mohou dělit i vyšší pásma. Pokud je málo boxů, nejširší interval [l,h] se rozdělí na [l,m] a [m+1,h], kde m je dolní celá část průměru. Při vyčerpání části může plánovač po uložení rozdělit zbývající práci z jiné části.

Každé vlákno počítá nad vlastními poli číslic. Při zápisu se jeho nový seznam spojí s posledními uloženými seznamy ostatních částí. Jedna transakce uloží celý zbývající prostor, kontrolní součet, přírůstky čítačů a nálezy. Dokončení vyžaduje prázdný společný seznam. Po přerušení se opakuje nejvýše neuložená práce. Změna počtu vláken může změnit rozdělení, ale zachovává identifikátor úlohy i pokrytí.

Tray ukazuje jeden řádek za původní úlohu, společnou rychlost a vzorek zbývající práce. Počet řádků tedy může být nižší než počet vytížených vláken. Čítač peak_workers ve statistikách úlohy ukazuje nejvyšší dosažený souběh. V logu je u prvního výběru každého vlákna položka part. Čísla částí platí jen v rámci jednoho běhu a jedné úlohy. Dvě části mohou mít stejný základ, pokud se liší rozsahy číslic.

### Přednost základů s vysokým skóre

Služba počítá [skóre základu](base-patterns.md) jako součin r/(r−1) přes všechny různé prvočíselné dělitele čísel b−1 a b+1. Dvojku počítá nejvýše jednou. Pro delší zápisy jde o extrapolaci hypotézy z dvojciferného průzkumu. Skóre nemá vliv na testy kandidátů ani se nepoužívá k vyřazování oblastí. V logu je při prvním spuštění kořene touto verzí uveden základ a jeho skóre.

[BasePriority](../src/SheldonMirror/BasePriority.cs) při výběru maxima prochází aritmetické posloupnosti odpovídající zbytkům ±1 modulo malá prvočísla. Součin vybraných prvočísel dělí b²−1 a pro interval končící v H nepřesáhne H². Nejmenší další prvočísla dávají při tomto omezení optimistickou mez skóre. Tato mez zkracuje pouze výběr priority.

[ScoredWork](../src/SheldonMirror/ScoredWork.cs) oddělí vítězný základ v z intervalu [L,H] a uchová obě neprázdné části [L,v−1] a [v+1,H] se stejnými rozsahy číslic. Tyto tři disjunktní části přesně pokrývají původní interval. V databázi zůstává běžný seznam zbývajících oblastí. Po restartu se priority dopočítají z tohoto seznamu.

Pracovní vlákna vybírají volné kořeny podle skóre a znovu je zařazují přibližně po dvou sekundách. Při shodě rozhoduje pořadí zařazení. Každá část má frontu s limitem 256 děleným počtem plánovaných částí, nejméně dvě oblasti. Při naplnění fronty se kratší strana po vítězi zpracuje do hloubky s předností lépe hodnocené poloviny. Tím se omezuje růst uloženého stavu. Kvůli tomuto omezení a paralelní práci není pořadí globálně sestupné. Nízké skóre může znamenat dlouhé čekání.

Pouze výpočetní část existující služby při nezměněných závislostech aktualizuje příkaz `powershell.exe -NoProfile -ExecutionPolicy Bypass -File windows\UpdateEngine.ps1`. Zálohuje také starou výpočetní knihovnu a nechá beze změny aplikaci v oznamovací oblasti, nastavení vláken a způsob spouštění služby.

## Stav a export

Dvojklik na [Stav.cmd](../windows/Stav.cmd) exportuje výsledky do `%LOCALAPPDATA%\SheldonMirror\results`. Totéž v PowerShellu lze provést za běhu.

```powershell
$exe = "$env:ProgramFiles\SheldonMirror\SheldonMirror.exe"
$db = "$env:ProgramData\SheldonMirror\search.db"
& $exe status --db $db
& $exe export --db $db --out results
& $exe verify --base 10 --p 73 --q 37
& $exe oracle --max 5000
& $exe benchmark --max 1000000 --threads 1
& $exe plan --max 1000000 --db build\demo\search.db
& $exe search --db build\demo\search.db --time-limit 00:00:02
& $exe resume --db build\demo\search.db --threads 2
```

- **coverage.json** obsahuje kořenové oblasti a přesný zásobník zbývajících intervalů. Meze jsou včetně. From a To omezují maximum p,q. Osy jsou základ, číslice p zleva a u K=2 také d. K=0 je zvláštní úloha p<17. Obě orientace jsou vždy zahrnuty. Velká čísla v JSON jsou řetězce.
- **solutions.csv** obsahuje kontrolní a potvrzené nálezy. **analytic-candidates.csv** eviduje přeživší dvojice prvočísel, které šly k přesnému ověření. Prázdné π(q) znamená, že k výpočtu nedošlo. **unresolved.csv** vypisuje otevřená ověření. Ta se zkusí znovu při dalším startu.
- **run-metadata.json** uvádí verzi algoritmu, limit, prostředí exportu a časy. Údaje o spuštěných vláknech jsou v search.log. Případné chyby startu jsou v search.db.log.

SQLite WAL s FULL synchronous ukládá nejpozději po dokončení kroku přesahujícího dvousekundový interval, při nálezu, zastavení a na konci kořene. Jeden krok může zahrnovat pomalé ověření π. V jedné transakci se mění kandidáti, stav, čítače i zásobník s kontrolním součtem. Pád může způsobit zopakování neuložené práce. Zálohujte celou složku ProgramData\SheldonMirror při zastavené službě.

**completed** označuje vyčerpanou kořenovou úlohu bez otevřených ověření. U rozpracovaných kořenů zbývají oblasti v poli remaining a případné otevřené kandidáty. Dokončenou část představuje rozdíl kořene a těchto mezer. Počty kořenů nevypovídají o podílu času do konce. Chyby a nedokončené úlohy se obnovují při startu. Změna verze algoritmu nebo limitu vyžaduje samostatnou databázi.

## Použitá matematika a omezení

CLI a služba sdílejí jednu assembly, aby používaly totožné výpočty a checkpointy. Samostatný proces Tray zajišťuje interakci s uživatelem. Výpočet postupuje od nižších pásem. Viz [teorie](exhaustive-search-theory.md).

- Síto do 10⁷, nad ním Bütheho obal. Fixní škála 2¹²⁸, log po normalizaci do [1,2] přes 48 členů 2 atanh(z), z≤1/3. Zbytek je nejvýše 2·3⁻⁹⁷/(97·(1−1/9)), méně než jednotka škály. Pro li se používá 0<γ<1 a dvojnásobek dalšího členu jako horní mez zbytku, jakmile poměr klesne pod 1/2. Uložené intervaly využívají monotónnost 1/log a horní mez chyby na celém segmentu. Na dvojici prvočísel se meze počítají znovu přímo.
- K=2 používá přesné dělení celočíselných boxů, [4D mřížku](lattice4.md) a pro pevné a,d pás odvozený z mezí π(q) dělených základem. Signed floor-sum přeskočí prázdné intervaly. Žádný cyklus přes e.
- [Meze hustoty prvočísel](rank-digits.md) zužují u K=2 číslice a základ, u delších zápisů každou neznámou číslici. Zaokrouhlené logaritmické předpovědi se ve výpočtu nepoužívají.
- Delší zápisy používají intervaly, rekurzivní počítání reverzí (úplné prostřední bloky se sečtou podle zbytku), kongruence součinu a uspořádané faktorizace. Příliš mnoho možností vede k dalšímu dělení. Pro poslední číslici v dosahu síta se používá přesná bisekce.
- Prvočíselnost ověřuje deterministický Miller–Rabin se sedmi svědky pro uint64 a násobením UInt128. Přesná π nad sítem počítá Gourdon, nový nález vyžaduje druhé ověření Deleglise–Rivat a kontrolu číslic. Bez backendu zůstává otevřený.

**Výzkumná verze.** Zbývá reprodukce celých dvou historických kampaní, širší měření výkonu a nezávislý audit kontrakcí. Ukládají se souhrnné důvody a aktivní zásobník. Použitá větev dělení boxů může být pro 10¹⁸ příliš pomalá. Stav completed není nezávislý matematický certifikát.

Na testovacím stroji trval běh do milionu na jednom vlákně asi 3,8 s, s vrcholem pracovní paměti okolo 102 MB. Po násilném ukončení a obnovení se shodovalo 1 640 529 kroků a jediné kontrolní řešení. Testy porovnávají malé rozsahy do 5 000 s nezávislým orákulem a izolovaná okolí 21 historických kandidátů včetně přesných π(p) při --primecount. Tato měření nedávají odhad času pro 10¹⁸.
