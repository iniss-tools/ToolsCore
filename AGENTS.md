# ToolsCore – pokyny pre agentov

Spoločné knižnice nástrojov INISSTools (INISS – informačný systém železničných staníc, reverzovaná verzia 3.39).
Repozitár je súčasťou pracovného priečinka `INISSTools` (nie je git repozitár, každý podpriečinok má vlastné repo);
`ExControls` musí byť naklonovaný vedľa (`..\ExControls`). Komunikácia, texty UI aj komentáre v kóde (bez diakritiky)
sú slovenské.

Pravidlá desktopových programov (časť „Desktopové programy (WinForms)“) a logovania platia pre všetky programy nad
ToolsCore – GVDEditor, GVXEditor, RawBankEditor, ElenFontEditor, GTNSimulator, INISSKeygen; ich `AGENTS.md` sa sem odkazujú.

## Štruktúra

### ToolsCore.Iniss

`net10.0` bez WinForms – doména zdieľaná GVDEditorom, StationSimulatorom aj GTNSimulatorom. Nesmie odkazovať na
WinForms ani ExControls, menné priestory sú spoločné s `ToolsCore`.

- `Expressions/`, `StateDgm/`, `TabTab/`.
- `Calendar/` – dátumové obmedzenia `DateLimit` (poznámka ↔ bitové pole dní). Jazyk generovaných textov a krajina
  sviatkov je jediné okolité nastavenie `DateLimit.Loc`, sviatky pre jednu poznámku určí `HolidayLocale`; rovnaké
  poznámky číta aj INISS2.
- `Elen/` – písma tabúľ ELEN `.bin` (`ElenFontFile`, číta ich aj ElenFontEditor) a význam čísla písma
  (`ElenFontCode`, `FontIndex` = poradie písma v súbore; popisy pre obsluhu má GVDEditor v rozširujúcich členoch).
  Texty výnimiek `ElenFontFile` sú pre obsluhu v `Properties/Resources` (SK/CZ), typy výnimiek (`FormatException`,
  `EndOfStreamException`, `FileNotFoundException`) nemeniť – chytajú ich GVDEditor aj simulátor. Text po bodoch ako
  panel `ElenText.Render` → `ElenTextRaster` (znaky vedľa seba podľa šírky, vysoké číslice `0x14`–`0x1F`, kódovanie
  podľa výrobcu `EncodingFor`).
- `Grafikon/` – konštanty súborov `GvdFileConsts`, `Station`, `GVDInfo`/`InfoGvdFile`, `DirList`/`DirListFile`,
  `StationTracks` (koľaje z `Pozice_A` pre tabule).
- `Tables/` – entity tabúľ (`TablePhysical`, `TableCatalog`…), `TablesFile`, `InissTableMap` (tabule inštalácie
  v poradí INISSu), `DriverLines` (priradenie tabúľ k linkám, zistenia s kódom `DriverLineProblemCode` a textom zo
  zdrojov), `FlapLayouts` (moduly a zoznamy listov ERS/FERS z katalógu a obráteného TabTab), `ElsvoUnits`
  (spínacie jednotky zosilňovačov ELSVO zo stĺpcov 8/9 `Audio.txt`), `TableFaces` (údaje pre čelo tabule).
- `Registry/` – nastavenia INISSu v registri a `.INI` (čítanie `InissRegistryReader`, len vo Windows; zápis a názvy
  farieb má ToolsCore `InissRegistry`). Katalóg `RegCatalog.g.cs` a texty generuje `tools/gen_registry_catalog.py`
  z `registry.mdx`.
- `Tools/` – zvuková banka, `TxtProps`/CSV, `ParseUtils`/`StringUtils`/`PathUtils`, transakčné ukladanie viacerých
  súborov `FileTransaction` (grafikon, globálne nastavenia, banka zvukov), kroky späť a znova nad nemennými stavmi
  `UndoHistory<T>` (GVXEditor); `Updates/` – jadro aktualizácií.
- `Sheets/` – tabuľka na export a tlač `Sheet` (názov, stĺpce `SheetColumn` s kľúčom a druhom hodnoty `SheetValueKind`,
  riadky ako text), CSV `SheetCsv` (bodkočiarka, UTF-8 s BOM, hodnoty ako text), triedenie podľa druhu `SheetValueComparer`.
- `Comparison/` – spoločné jadro porovnania grafikonov GVDEditora a GVXEditora: položka `CompareItem` (druh zmeny, oblasť,
  názov, zmenené údaje `FieldChange`, stanice `Stations`, cieľ dvojkliku `Target`), opis entity ako zoznam údajov
  `FieldValue` a porovnanie podľa kľúča `EntityComparison.ByKey`, párovanie variantov `Pairing.Match` podľa skóre
  (`DaySimilarity` – dni jazdy, pri rôznych obdobiach dni v týždni), zoznam zmien `ChangeListBuilder`. Programy opisujú
  svoje dáta (`Domain/Comparison/GrafikonDescriber`) a porovnajú ich `GrafikonComparer`, jadro dáta programov nepozná.

### ToolsCore.Iniss2

`net10.0` bez WinForms, odkazuje `ToolsCore.Iniss` – súbory INISS2 (.NET, server IniSrv). Testy sú
v `ToolsCore.Iniss.Tests/Iniss2`.

- `Iniss2Installation` (nájde inštaláciu v koreni aj v priečinku `Server`, `DataDirectory` z priečinka inštalácie,
  servera alebo dát; `FyzBank.dat` v banke znamená 3.39), `Iniss2Server` (beh servera: mutex `INISRV_MUTEX` platí len
  v relácii a neurčí inštaláciu, inštaláciu určí spustený `*IniSrv*.exe` v jej priečinku – server číta vždy `Data`
  vedľa programu), `Iniss2Config` (z `Config.xml` port GTN, `NoLoadAGV`, `AGVPreTime`, `PPVDataDirectory`, `DataBackupPath`), `RawBank/` – `FyzBankXmlReader`, `FyzBankXmlWriter`.
- `Grafikon/`:
  - `DirListXml`, `GvFile` (vlak s trasou a variantmi: `Load` číta súbor tak, ako je, `Read`/`ForServer` vracia pohľad
    servera – stanice mimo DirList bez `Z`, `dcv` z `cv`, `MosFile` mení druh a delí varianty; zapisuje sa vždy súbor,
    nie pohľad servera; `GvValidity` dni z poznámky), `GvStationsFile`, `PositionsDefFile`, `PositionsFile`;
  - funkcie `LogText.vb`, označenia nad nimi a popisy z prvého označenia s textom `LogTextFile` (po riadkoch, fungujú
    aj na neúplnom texte počas písania); kľúče druhov `TrTypesFile`;
  - skript hlásení ako údaje `Script/`: `LogTextScript` (funkcie triedy `LogText` s rozsahom riadkov, označeniami
    a komentárom za `End Sub`; úprava vracia nový text, ostatné riadky po znakoch), hlásenie `ScriptReport` (zvuky,
    pauzy, zakomentované riadky, jazykové bloky a stráž `Jazyk <>`; vstavané metódy servera `BuiltinStep` z katalógu
    `ScriptBuiltins` s parametrami a predvolenými hodnotami podľa `LogTextBase` a volania funkcií skriptu `CallStep`, oboje
    len s jednoduchými argumentmi `ScriptArguments` – text, číslo, True/False/Nothing, AddressOf, cesta `VlakS.…`; príkazy
    oddelené dvojbodkou sa po zápise rozdelia na riadky; stráže `Guards` – `If výraz Then Return` na začiatku, sekcia
    `ZacatekSekce()`…`KonecSekce(bRollBack:=True)`, podmienky blokov `ScriptBlock.Conditions` – výraz VB.NET ako v kóde,
    vnorené If a `Else`; zapisovač skladá spoločný začiatok podmienok susedných blokov do jedného If, prázdna vetva je
    prázdny blok, ElseIf a Select Case ostávajú ručné), `ScriptReportReader` (funkcia je hlásenie, len keď
    ju `ScriptReportWriter` zapíše späť rovnako – porovnanie bez medzier a prázdnych riadkov; inak ručný kód s dôvodom),
    `ScriptReports` (zápis na mieste funkcie, nová funkcia za poslednú rovnakého druhu, zmazanie). Mení sa len upravená
    funkcia;
  - hlásenia stanice (`DodatkyFile`, `RazeniFile`, `ForeignFile`, `ReportKeysFile`), stanice v hlásení
    `TrainReportStationsFile` (`StaHlasVl.xml`), `ReportPatternsFile` (`StaHlasB.xml`/`StaHlasC.xml`) a
    `DefaultStationsFile` (`Default.Stations.xml`);
  - stavový diagram `StateDiagramFile` (`statedgm.xml`, výrazy sú kód VB.NET presne ako v súbore aj s obalom riadkov,
    názov podmienky `c/@n`, príznaky slovami `StateNodeFlags`), skript hlásení `LogTextFile.ReadText`/`WriteText` (CP1250,
    konce riadkov ostanú);
  - výluky, odklony a spoločné hlásenia obsluhy `VylukyFile`, `OdklonyFile`, `ConstReportsFile` (`Merge` pridá len
    hlásenia s novým vzorom a stanicami, čísla za najvyšším ako server), pohľad na stanicu `StationTimetable`
    (`ReadMany` – viac staníc nad jedným pohľadom servera, `Create` – to isté z dát v pamäti s neuloženými zmenami, zastavenia jedného vlaku majú spoločný `GvTrain`
    a `GvVariant`).
- `Tables/` – `CommLinesXml` (linky a presmerovanie na simulátor: mení len hodnotu `line`, pri sériovej linke aj
  `typ` na `TCP_CLIENT`, pôvodné v komentári; `Add` doplní linky s novým kľúčom a zvyšok súboru nechá po znakoch),
  `TablesFile` (podmienka `cond`, jas, `windef`), `TableCatalogFile` (`CatalogColumn.ContentFor` = obsah 3.39 → názov
  `inf`; údaj bez `pos` je ako na serveri riadok 0; prázdne `t`, `inf`, `cls` sa nezapíšu), `TabTabXml` (`ReadGlobal`
  = prvý TabTabGlobal.xml v poradí DirList ako server), texty tabúľ `TrainTextsFile` (`TTVlaky.xml`, sadu bez textov
  vlakov nezapíše ako server; `RemoveTrains` ju pre novú stanicu ponechá), `RouteTextsFile` (`TTTrasy.xml`)
  a `StationTextsFile` (`TTStanice.xml`).
- `Devices/` – svetlá nástupíšť pre ústredne AK Signal `LightsXml`, audio linky `AudioXml` (len výstup, linka,
  adresa, kanál a fronta), log svetiel servera `LightLogFile` (`LOG\LIGHT<dátum>.xml`, riadok po riadku so
  zdieľaním zápisu).
- Súbory sa čítajú ako CP1250 bez ohľadu na hlavičku a zapisujú ako CP1250 s hlavičkou windows-1250 (`Iniss2Xml`).
  Zapisovače grafikonu (`Write`) používa export GVDEditora; dni variantu prevádza na českú poznámku
  `GvValidity.Text` ako server a klient. Server číta poznámky po česky aj po slovensky (rovnaké vzory začiatkov slov
  má `DateLimit`), jazyk ani krajinu sviatkov nič nenastavuje – sviatky sú vždy české.
- Súbory, ktoré mení GVXEditor (GV.XML, Positions, MOS, Dodatky, Razeni, Foreign, StaHlasVl, TTVlaky, Vyluky,
  Odklony, PositionsDef, GV.stanice, ReportKeys, ConstReports, StaHlasB/C, Default.Stations, TTTrasy, TTStanice,
  DirList, statedgm, TabTab, TabTabGlobal, Tables a TCatalog), majú dvojicu `Parse`/`Build` a `Write` cez `Iniss2Xml.Write`: nový súbor sa zapíše celý, existujúci sa
  upraví na mieste v texte (`Xml/XmlTextPatch` nad polohami `XmlSpanTree` a rozdielom `SequenceDiff`) – zmenia sa len
  zmenené prvky, komentáre, zápis ostatných prvkov a atribúty či prvky, ktoré `Build` nepozná, ostanú po znakoch; súbor
  bez zmeny sa nezapíše (`Write` vráti `false`). Výsledok sa prečíta späť a ak sa prvky nedajú spárovať alebo nesedí,
  zapíše sa celý s Warning v logu. `Build` píše atribúty v poradí XmlSerializer servera a len to, čo server zapisuje
  (predvolené hodnoty vynecháva, napr. `de="false"`, `do` bez konca); `Parse(Build(x))` musí vrátiť `x`.
- Doména 3.39 sem nepatrí a kód 3.39 na tento projekt neodkazuje (výnimka je export GVDEditora). Čítače a zapisovače
  ďalších súborov INISS2 pribúdajú, až keď ich niektorý program používa.

### ToolsCore.CodeEditor

WinForms nad `ToolsCore` (Scintilla.NET a AutocompleteMenu-ScintillaNET) – editor kódu GVDEditora (TabTab, stavový
diagram 3.39) a GVXEditora (VB.NET servera INISS2).

- `CodeEditorBox` (Scintilla s vlastnými posúvačmi pre tmavý režim): `ApplyTheme` podľa schémy, `UseVisualBasic` (lexer
  `vb` z Lexilla, farby `VisualBasicSyntax` podľa jasu pozadia, čísla riadkov; lexer nemá štýl metód – názov pred `(`
  prefarbí indikátor `VisualBasicMethods` vo viditeľných riadkoch), `SingleLine` (výraz v atribúte – bez
  okraja a posúvačov, Enter patrí oknu), `SetIssues` (podčiarknutie chýb a varovaní indikátormi s popisom pri myši),
  `SetSymbols` (dopĺňanie: členy za bodkou, ostatné mená od dvoch znakov), `ShowFindReplace` (okno `FFindReplace`).
- Texty SK/CZ v `Properties/Resources` (hľadanie a nahradzovanie).

### ToolsCore.Mcp

WinForms nad `ToolsCore` s ASP.NET Core (`FrameworkReference`) a `ModelContextProtocol.AspNetCore` – server MCP pre agentov
v procese programu (GVDEditor, GVXEditor); ostatné programy ho neodkazujú, aby nenesli ASP.NET Core.

- `McpServerHost` (Kestrel len na 127.0.0.1, Streamable HTTP bez relácie, `Authorization: Bearer` kľúč v konštantnom čase,
  odmietne cudzí `Origin`, upozornenia servera do Serilog) podľa `McpServerDefinition` (názov, pokyny pre agenta pri čítaní
  a pri zmenách, zostava s nástrojmi): nástroje sú statické metódy tried `[McpServerToolType]` v zostave programu, aj
  `internal`; s `ReadOnly = false` sa registrujú len s povolením zmien. Služby pre parametre nástrojov (prístup k dátam
  programu) dodá program v `ApplyAsync`. Chybu spustenia nehádže – je v `Error`, program beží ďalej.
- `McpSettings` – abstraktné nastavenie v config.xml (atribúty `Enabled`, `AllowWrites`, `Port`, `Key`; kľúč šifrovaný
  `UserSecret` s entropiou `<Program>.McpServer.Key`); program má odvodenú triedu s názvom servera pre klienta, začiatkom
  kľúča a predvoleným portom (GVDEditor `gvd_` 5490, GVXEditor `gvx_` 5491 – môžu bežať naraz).
- `McpSettingsPage` – stránka nastavení Agenti (MCP) do okna nastavení programu (`ExOptionsPanel` s jej inštanciou):
  texty o dátach programu `HintText`/`WritesText`/`WritesHintText`, `LoadSettings(settings, server)` pri otvorení,
  `SaveSettings()` pri uložení; kopírovanie konfigurácie pre Claude Code a VS Code alebo adresy a hlavičky s kľúčom
  pre iného klienta MCP, nový kľúč, stav servera. Texty nesmú pôsobiť, že server ide len s Claude Code a VS Code. Texty SK/CZ
  v `Properties/Resources`.

### ToolsCore (WinForms vrstva)

- `AppInit`, formuláre, `Commands`, `XML` štýly, `FormUtils`, `Utils`, `GlobalResources`, logovanie `Tools/AppLog`.
  Beh programu bez okna (`gtnsim` GTNSimulatora) začína `AppInit.ConsoleInitialization` – log, config.xml len na
  čítanie (bez resetu a presunu) a jazyk, bez WinForms.
- `Tools/AppDock` – ukotviteľné panely hlavného okna (`ExDockManager` s textami `GlobalResources.Dock_*`, obnovenie
  rozloženia z `ConfigBase.DockLayout`, neplatné len do logu); `ApplyThemeAndFonts` dá písma aj skrytým a plávajúcim
  panelom (tému im dá `ExDockManager.ApplyTheme`). Používajú ho GVXEditor, GVDEditor, RawBankEditor, ElenFontEditor
  a GTNSimulator. `SetZoneSize` berie logické body (96 DPI) – správca ich prepočíta podľa DPI okna sám.
- `Tools/IssueReport` – formuláre GitHub Issues (tlačidlo v okne chyby `FError`, príkazy `ReportBug` a `SuggestFeature`
  v Pomocníku programov): repozitár = názov programu, formuláre a `id` polí sú v repozitári `iniss-tools/.github` – meniť
  oboje (aj web StationSimulatora `lib/issues.ts` a docs `src/data/programs.ts`).
- `Forms/Elen/ElenBoardView` – bodová tabuľa ELEN (LED, veľkosť bodu podľa prvku, blikanie, orámovanie kódu, klik na
  znak); náhľad na tabuli v ElenFontEditore a `LedPreview` GVDEditora.
- `Forms/Print/` – okno tlače tabuľky `FPrintSheet` podľa `SheetPrintRequest` (rozloženia, deň `SheetPrintDay`, stĺpce
  s predvolene skrytými, `Build(rozloženie, deň)` vráti časti ako `Sheet`): výber a poradie stĺpcov, zoradenie, orientácia,
  písmo, náhľad `SheetPrintDocument`, tlač, PDF cez tlačiareň Microsoft Print to PDF a uloženie tabuľky; nastavenie sa
  pamätá podľa `Id` v config.xml (`PrintSettings`). Uloženie zošita Excelu alebo CSV `SheetExport.SaveAsync` (xlsx cez
  `Tools/XlsxWriter`, hárok pre každú časť; CSV jedna tabuľka so stĺpcom Časť). Okno generuje `tools/gen_fprintsheet.py`.
- `Forms/Compare/CompareView` – panel výsledku porovnania (UserControl do `ExDockPanel`): filtre druhu zmeny, oblasti
  a stanice (len keď položky stanice majú), zmenené údaje vybranej položky, uloženie a tlač cez `FPrintSheet`.
  `CompareAsync(prepare)` – `prepare` beží na vlákne okna a zachytí stav (aj neuložené zmeny), vrátená práca beží na
  pozadí; Porovnať znova zopakuje `prepare`. Program volá `MarkStale` po zmene dát, `Clear` po otvorení iných dát,
  dvojklik/Enter je udalosť `ItemActivated` s `CompareItem.Target`. Panel generuje `tools/gen_compareview.py`.
  Oba generátory používajú `formgen.py` z `GVXEditor/tools` – kým sa Designer.cs neupraví ručne, zmena patrí do
  generátora.
- `Forms/Problems/ProblemsView` – panel Problémy GVDEditora, GVXEditora a RawBankEditora (ako Zoznam chýb vo
  Visual Studiu): filtre závažnosti *Chyby: X* s oddeľovačmi, **Prejsť na miesto** a **Opraviť** s textom (zapína
  `CanNavigate`/`CanFix`, stav `NavigateEnabled`/`FixEnabled`), ďalšie tlačidlá programu `AddAction`, priebeh, text stavu
  a vpravo hľadanie `Forms/ToolStripSearchBox` (bez ohľadu na veľké písmená a diakritiku v kóde, popise, riešení
  aj umiestnení, počty filtrov = nájdené riadky, Esc ho zruší). Stĺpce sú vo všetkých programoch rovnaké a pevné
  v návrhu – ikona závažnosti (názov pre výber stĺpcov z `ToolTipText`), **Kód**, **Popis**, **Riešenie**,
  **Umiestnenie**; program len dodá riadky `ShowProblems` s `IProblemRow` (`Severity`, `Key` – výber ostane na riadku
  s rovnakým kľúčom, `Code` – stabilný identifikátor druhu v PascalCase z katalógu programu, uvádza ho aj dokumentácia
  a MCP, `Description` bez miesta, `Solution`, `Location`); program bez riešení stĺpec skryje `HasSolution = false`.
  Dvojklik/Enter prejde na miesto, bez neho opraví.
  Tlačidlo obnovenia panel nemá, program ho obnovuje sám (návrat do programu zistí `Tools/AppActivation.IsReturn`
  vo `WndProc`). Panel generuje `tools/gen_problemsview.py` (`formgen.py` z `GVXEditor/tools`).
- `Forms/Calendar/` – okno dátumovej poznámky s kalendárom `FDateLimitEdit.SetDateLimit` a pruh dní variant
  `CalendarStrip` (`CalendarStripData`/`CalendarStripRow`); spoločné pre GVDEditor a GVXEditor.
- `Utils` (dialógy, grafika, kôš, prvky), `FormUtils` a `ParseUtils`/`StringUtils`/`PathUtils` (Iniss) sú
  `static partial` podľa oblasti – novú metódu dať do zodpovedajúceho súboru.
- Kódovanie EWA↔WAV len cez `EwaCodec` (aj dĺžka nahrávky `Duration` z hlavičky WAV). Excel číta len `XlsReader`
  (ExcelDataReader – .xls aj .xlsx, bez Office Interop) a zapisuje len `XlsxWriter` (ClosedXML), shell Windows (Kôš,
  jump list) cez Vanara.
- `Icons/` – banka ikon SVG `AppIcons`:
  - Fluent UI System Icons Regular prefarbené na sivú/akcent, každá kresba pre 16/20/24/28/32 px
    `nazov_velkost[_dark].svg`; stavové ikony `status-*` vo vyplnenom štýle, niektoré dvojfarebné ako vo VS (obrys
    Regular nad výplňou Filled tej istej farby s krytím 0,3).
  - `Choose` vyberie najväčšiu kresbu alebo jej celý násobok, ktorý sa zmestí, a vystredí ju na celé body – nikdy
    nezväčšuje o necelý násobok; odznaky `Badges` pre každú mriežku s výrezom.
  - Ikony pridá `tools/import_icons.py`, odznaky `tools/gen_badges.py`, ikony súborov so štítkom prípony
    `tools/gen_file_icons.py`; licencia `Icons/LICENSES.md`.
  - Položky `IconToolStripButton`/`SplitButton`/`DropDownButton`/`MenuItem`/`Label`/`StatusLabel` – návrhár ukladá
    len `IconName`/`IconBadge`, kreslí sa vo veľkosti `ImageScalingSize` a variante podľa jasu pozadia. Toolbary majú
    ikony vo veľkosti z návrhára podľa DPI, nie podľa písma; neaktívne ikony sivé polopriehľadné (`MyMenuRenderer`).
  - `ImageList` plní `IconImages.Fill` (kľúč = názov ikony), ikona pre prvok `IconImages.For(prvok, "status-error")`,
    `ErrorProvider.Icon = IconImages.ErrorIcon(this)`; ikonu chyby buniek `DataGridView` kreslí `GridErrorIcons`
    (napája ju téma mriežky). `ExMessageBox` berie ikony cez háčik `ExMessageBox.IconProvider` (`AppInit` →
    `IconImages.ForMessage`). Stromy stránok nastavení (ExOptionsView) sú bez ikon ako vo VS a Rideri.
- Formáty INISS vždy `CultureInfo.InvariantCulture`/`Ordinal` a text zapisovaný do súboru nikdy z názvu C#
  (`enum.ToString()`, `nameof`, `Enum.Parse`) – explicitné kľúče; súbory INISS sú CP1250 (`Encodings.Win1250`),
  výnimka je `FyzBank.xml` INISS2 – server sa pri ňom riadi hlavičkou XML, zapisujeme UTF-8 s BOM. Úplná
  špecifikácia formátov je v `iniss-tools-docs/docs/iniss/formaty-suborov/`, INISS2 v `docs/iniss2/formaty-suborov/`.

## Vydania a aktualizácie

Postup a jednorazové nastavenie v `Installer/README.md`.

- Značka `vX.Y`/`vX.Y.Z` v repozitári programu spustí jeho `.github/workflows/release.yml` → spoločný
  `.github/workflows/release-app.yml` tohto repozitára: runner Windows, závislosti z `main` naklonované vedľa seba
  ako v `INISSTools`, Inno Setup 7.1 s overeným súčtom, `Installer/Build-Installer.ps1` (overí verziu inštalátora)
  a `Publish-Release.ps1`.
- Bez tokenov a secretov – len `GITHUB_TOKEN` behu; všetky repozitáre programov aj závislostí sú verejné a klonujú sa
  bez prihlásenia. Inštalátory zatiaľ nie sú podpísané.
- Každý program vydáva vo vlastnom repozitári: koncept vydania → inštalátor + `update.json` (tvar `UpdateIndex`
  s jedným programom) → zverejnenie, za posledné len ak nie je staršie. Program číta
  `https://github.com/<repo>/releases/latest/download/update.json`.
- Verzia programu = `<Version>` v jeho projekte (SDK `GenerateAssemblyInfo`, v `AssemblyInfo.cs` len
  Guid/ComVisible/InternalsVisibleTo; `Build/AppRelease.props` importovaný na konci projektu). Vydanie ju prepíše
  `-p:Version` a pridá `AssemblyMetadata UpdateIndex` – zostava bez neho aktualizácie nekontroluje.
- Jadro `ToolsCore.Iniss/Updates` (`UpdateIndex`, `ReleaseVersion`, `UpdateSource.FromAssembly`, `UpdateChecker` –
  index, stiahnutie s kontrolou veľkosti a SHA-256). Desktop `ToolsCore/Updates/AppUpdates` (`CheckOnStartup`
  z `Load` hlavného okna, príkaz `CheckUpdates` s `CanExecute = AppUpdates.Available`, voľba
  `ConfigBase.CheckUpdates`, čas a preskočená verzia v `AppRegistry`, inštalátor `/SILENT /RELAUNCH=1`) + okno
  `FUpdateApp`.
- Spoločný základ inštalátorov `Installer/`: `Common.iss` ([Setup], jazyky, verzia z .exe), `DotNet.iss` (chýbajúci
  .NET 10 ponúkne stiahnuť, udalosti [Code] cez `<event(...)>`), `AppSetup.iss` (desktopové programy).

## Logovanie

- Zápis cez statický `Serilog.Log` (`using Serilog;`) – v `ToolsCore.Iniss` (balík `Serilog`) aj v programoch. Kam
  záznamy idú, určuje program: desktop `ToolsCore/Tools/AppLog` (`Start` hneď na začiatku `AppInit.Initialization`,
  `Stop` pri ukončení a reštarte), server StationSimulator vlastný `SerilogSetup` – záznamy domény tak skončia v logu
  servera.
- Desktop: denné súbory `%LocalAppData%\<Program>\logs\<Program>-RRRRMMDD.log` (`AppLog.Directory`, príkaz Pomocník →
  Otvoriť priečinok s logmi = `ErrorReport.OpenLogFolder`), 31 súborov, najviac 10 MB (potom ďalší súbor), `shared` –
  viac inštancií zapisuje do jedného súboru s číslom procesu v riadku; úroveň Information, v debuggeri Debug.
- Šablóny s pomenovanými vlastnosťami (`Log.Warning(e, "Grafikon {Path} sa nepodarilo nacitat", path)`), nikdy
  interpolácia, `string.Format` ani texty z `Resources` – správa je slovenská bez diakritiky a nezávisí od jazyka UI;
  výnimka ide ako prvý argument (nie `e.Message`). `Log.ForContext` neukladať do statického poľa (zachytil by logger
  pred `AppLog.Start`). V triede s vlastným členom `Log` (napr. udalosť) písať `Serilog.Log`.
- Úrovne: Information = operácia používateľa alebo programu (otvorenie, uloženie, import, export, spustenie procesu,
  presun do Koša, zmena agenta cez MCP), Warning = prekonaná chyba alebo nekonzistentné dáta (preskočený riadok,
  duplicitný kľúč, zlyhané mazanie dočasného súboru, odmietnutá požiadavka služby), Error = operácia zlyhala,
  Fatal = pád programu, Debug = podrobnosti len pri ladení.
- Každý `catch`, ktorý chybu zahodí alebo ju len ukáže (`Utils.ShowError`, `IDialogService`), ju aj zapíše
  s kontextom (súbor, priečinok, operácia). `ErrorReport.Show` zapisuje sám – pred dlhou operáciou, ktorej chyba ide
  cez neho, zapísať Information s tým, čoho sa týka. Zahodenie bez záznamu len pri zámernej náhrade (TryParse,
  overenie vstupu používateľa, zrušenie).
- Nelogovať tajné hodnoty (kľúče API, heslá, tokeny, šifrované hodnoty), telá požiadaviek ani dotazy URL s textom
  používateľa; nelogovať v horúcich cestách (kreslenie, udalosti buniek, každá správa protokolu – nanajvýš Debug).

## Desktopové programy (WinForms)

- DPI (SystemAware, GTNSimulator PerMonitorV2) nastavuje `AppInit.Initialization`/`Main` cez
  `Application.SetHighDpiMode`, nie `app.manifest` (WFO0003) ani `ApplicationHighDpiMode` (bez
  `ApplicationConfiguration.Initialize` nemá účinok). `WFO1000` – verejné vlastnosti vlastných prvkov označiť
  `[Browsable(false)] [DesignerSerializationVisibility(Hidden)]`.
- Formuláre sú `Localizable` (SK `*.resx`, CZ `*.cs.resx`); texty cez `Properties/Resources.resx` + `.cs.resx`
  + ručne upravený `Resources.Designer.cs`.
- Žiadny text UI natvrdo v kóde (GVDEditor, ToolsCore, RawBankEditor, ElenFontEditor – každý má vlastné
  `Properties/Resources` so SK aj CZ; úplnosť prekladu ElenFontEditora stráži `LocalizationTests`): hlásenia,
  validátory, názvy v `Enumeration`, `DisplayName`/`Category` cez `ResDisplayName`/`ResCategory`; s parametrami
  `string.Format(CultureInfo.CurrentCulture, Resources.X, …)`. V kóde ostávajú len dáta INISS (kľúče, texty
  zapisované do súborov, texty hlásení INISSu, slovník importu) a logy.
- `*.Designer.cs` písať ručne (WinForms designer MCP ho zničí). Aby ho VS návrhár zobrazil správne: `ApplyResources`
  a resx položky `Dock/Location/Size/TabIndex` + `>>Name/Type/Parent/ZOrder` pre každý prvok (aj `SplitterPanel`);
  stĺpce `DataGridView` s `<metadata name="cX.UserAddedColumn">True</metadata>`, blok stĺpca na konci
  `InitializeComponent`, `AutoGenerateColumns = false` v konštruktore. VS s otvoreným súborom ho pri uložení
  prepíše – upozorniť používateľa.
- Príkazy hlavných okien (GVDEditor, RawBankEditor, ElenFontEditor) idú cez `CommandSet`/`AppCommand`: katalóg
  `GvdCommands`/`RbeCommands`/`EfeCommands` (ID = názov prvku skratky v config.xml, nemeniť; skratky v `ShortcutMap`;
  text príkazu vždy zo `Resources`, nikdy identifikátor – okno nastavení bez hlavného okna ho ukáže; spoločné príkazy
  Pomocníka `Commands/HelpCommands`),
  tlačidlo aj položku ponuky naviazať v `CreateCommands` cez `Bind` (prepínače s `CheckOnClick` cez `BindState`),
  povolenie len cez `CanExecute` + `UpdateCommandStates()`, nie `xxx.Enabled =` ani nové `_Click` páry. Dlhé
  operácie `async` + `Task.Run` + `IProgress<T>`, nie BackgroundWorker.
- Téma: Ex* prvky implementujú `IThemeable` (ExControls `Theming/`: `ExTheme`, `ExThemer`); štandardné prvky
  WinForms štýluje ToolsCore obsluhami v `FormUtils.RegisterThemeHandlers` (`Style.ToExTheme()`). Nový Ex* prvok =
  `ApplyTheme`, nový štandardný typ = `ExThemer.Register<T>`, nie nová vetva `switch`. Kontajner dá tému najprv obsahu
  a až potom nastaví vlastné farby – `DataGridView` so zdedenou farbou textu ju prepíše do štýlu buniek a `KeepDefaults`
  by si ju zapamätal ako pôvodnú (po prepnutí na svetlú schému by texty ostali biele). Roh medzi posuvníkmi
  `DataGridView` kreslí tabuľka systémovou farbou – pri tmavých posuvníkoch ho prekreslí `Tools/GridScrollCorner`.
  Zoznamy, stromy a `RichTextBox` s okrajom v návrhu majú vo vlastnom štýle okraj farbou témy ako `ExTextBox`
  (`ExTools.SetBorderColor`), prvok bez okraja ostáva bez neho (obsah panelu `ExDockPanel` dať bez okraja – rám kreslí
  panel); editor kódu má okraj okolo textu aj posuvníkov (`CodeEditorBox.ApplyBorder`).
  Schéma podľa režimu Windows sa prepína aj za behu: hlavné okno volá v `Load` `SystemTheme.Follow(session, this, obnova)`
  (obnova ako po uložení nastavení, prepnutie aj `FormUtils.RefreshTheme` všetkých okien robí ToolsCore). Farby, ktoré si
  časť okna vzala zo schémy sama a `ApplyTheme` ich nezmení (Scintilla, graf, farby buniek, ikony podľa pozadia), obnoví
  `this.WhenThemeChanged(...)` – nastavovať ich v `Load`, nie v konštruktore, posuvníky aj späť na svetlé.
  `SetFormFont` zapína `AutoSize` len oknám s pevnou veľkosťou – okno s meniteľnou veľkosťou by sa inak nedalo zmenšiť.
  Zakázaný `Label` počíta farbu textu z pozadia (tmavé ešte stmaví) – popis bez vlastného pozadia dostane vo vlastnom štýle
  priehľadné pozadie, zakázaný text je potom sivý v oboch režimoch.
  Win32 obsahuje len použité deklarácie (v net10 projektoch `[LibraryImport]`).
- Dialógy len `Utils.ShowQuestion/ShowWarning/ShowError/ShowInfo` alebo `ExMessageBox.Show`, nikdy
  `MessageBox.Show`. Dialóg súboru alebo priečinka zrušený krátko po prvom otvorení v procese čaká v `ShowDialog`
  na shell až 6 s (okno dialógu už zmizlo, program nereaguje) – preto vždy `await dialog.ShowDialogAsync(form)`
  (`Utils`, vlastné STA vlákno, vlastník = formulár, v `UserControl` `FindForm()`), nikdy `ShowDialog`. Obsluha môže
  byť `async void`, po `await` skontrolovať `IsDisposed` a stav, ktorý sa medzitým mohol zmeniť; kým predchádzajúci
  dialóg nedobehol, ďalší sa neotvorí a vráti `Cancel`. Téma: `ApplyThemeAndFonts()`, dynamické prvky `FormUtils.ChangeStyleOfControls`, používať `Ex*`
  prvky. Ikony len z banky SVG `ToolsCore/Icons` (položky `Icon*` s `IconName`/`IconBadge`, v kóde `AppIcons.Get`,
  zoznamy `IconImages.Fill`), nie PNG – `GlobalResources` má už len šípky trás mapy GVDEditora; novú ikonu doplniť do
  `tools/import_icons.py`, nepoužité ikony z repa mazať.
- Veľkosť tlačidiel: pri predvolenom písme Segoe UI 9 (`AppFonts`, rozmery 7×15) je tlačidlo 88×27 px – v návrhu
  s `AutoScaleDimensions` 7×15 teda 88×27, v návrhu 6×13 len 75×23 (pri Segoe sa zväčší o 7/6 a 15/13). Dlhší text
  rieši `AutoSize`, nie väčší rozmer v návrhu.
- `FAppSettingsBase` nemá `AutoScaleDimensions` zámerne: škáluje ho len zdedené okno programu (6×13). S rozmermi
  v základe by sa jeho prvky škálovali dvakrát, preto riadok nevracať (VS návrhár ho pri uložení doplní); rozmery
  prvkov v ňom platia ako v návrhu 6×13.
- GUI nespúšťať cez Bash – overuje ho používateľ ručne. Bez klikania sa formulár dá overiť harnessom (reflexia
  + `DrawToBitmap`).

## Príkazy

```bash
dotnet build ToolsCore.slnx -nologo -v q
# domena; --filter "FullyQualifiedName~StateDgm"
dotnet test ToolsCore.Iniss.Tests/ToolsCore.Iniss.Tests.csproj
dotnet test ToolsCore.slnx
# instalator vo verzii vydania do artifacts/ (ako workflow; -Publish pre StationSimulator);
# z Git Bash ISCC volat s MSYS_NO_PATHCONV=1
powershell -File Installer/Build-Installer.ps1 -Project ../GVDEditor/GVDEditor/GVDEditor.csproj `
  -Installer ../GVDEditor/GVDEditorInstaller.iss -Version 1.10
```

## Spoločné pravidlá

- `Directory.Build.props`: `TreatWarningsAsErrors`, `Nullable`, `ImplicitUsings`, `AnalysisLevel latest-recommended` –
  build bez jediného varovania; zámerne vypnuté pravidlá len tam (`NoWarn` s dôvodom), varovanie opraviť v kóde,
  výnimočné potlačenie priamo na nájdenom člene (`[SuppressMessage(..., Justification = ...)]` – Rider nerešpektuje
  potlačenie na triede). Vlastnosti s `get => field ??= …` Rider považuje za nullable – explicitné pole. Kopírovací
  konštruktor recordu s primárnym konštruktorom nespúšťa inicializátory polí – priradiť všetky členy.
- Jeden typ najvyššej úrovne na súbor (vnorené typy môžu ostať), viac súvisiacich súborov do vlastného priečinka.
- Kultúra: UI `CultureInfo.CurrentCulture`, formáty a logy `InvariantCulture`.
- Testy MSTest, metódy `Oblast_CoOveruje`. Nové parsery/validátory overiť korpusovo nad `D:\INISSroot` (reálne dáta,
  len na stroji používateľa), taký test do repa nedávať; do repa len testy s vlastnými dátami (DataRow, `TestData`)
  vrátane round-trip testu.
- Skripty: generátory ukladať ako súbor (bash heredoc mení `\\` a `\n`); v `.ps1` žiadna diakritika.

## Commity (Conventional Commits)

Commitovať len na požiadanie. Správy podľa [Conventional Commits](https://www.conventionalcommits.org/):
`<typ>(<oblasť>): <popis>`.

- Typ: `feat`, `fix`, `refactor`, `perf`, `docs`, `test`, `build` (projekty, balíky, inštalátor), `ci` (workflow),
  `style`, `chore`, `revert`.
- Oblasť nepovinná, malými písmenami (napr. `iniss`, `icons`, `updates`, `installer`, `theme`, `log`).
- Popis anglicky v rozkazovacom spôsobe, malým písmenom, bez bodky, najviac 72 znakov; názvy tried v backtickoch.
  Telo po prázdnom riadku vysvetľuje prečo; nekompatibilná zmena (verejné API knižnice, formát súborov) má `!`
  a pätičku `BREAKING CHANGE: …`.
- Príklad: ``feat(log): replace custom `Log` with Serilog``.
