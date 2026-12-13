# AI-logg

Uppgiften tillåter AI som hjälpmedel men kräver att analysen av kunden och kundfrågorna är mina egna. Jag ska kunna förklara allt jag lämnar in. Denna fil är repots AI-logg; uppgiftens benämning `docs/ai-logg` motsvaras här av det befintliga filnamnet `docs/AI-log.md`.

## 2026-12-02 – Dokumentationsutkast

| Område | Faktisk användning |
| --- | --- |
| Verktyg | Codex/ChatGPT; lokal textutläsning av kursunderlagen. |
| Underlag | Kursens case och uppgiftstext, numera samlade i [case-underlaget](underlag/case-volvo-penta.md) och [uppgiftsunderlaget](underlag/inlamningsuppgift-1.md), samt befintlig filstruktur och min GitHub-adress. |
| Bearbetning | Läste krav och caset; strukturerade dokumentation; tog fram förslag till personas, avgränsning, use cases, stories, missbruksberättelser, wireframes, teknisk plan och Project-plan. |
| Kundfrågor | Återgav de tio redan publicerade frågorna från Nazar K:s kommentar i casets Learnpoint-tråd. Inga nya frågor publicerades och inga kundsvar skapades. |
| Övrig kontroll | Läste offentlig företagsbakgrund via källänkarna i caset och GitHub-metadata. Ingen testning av företagets system eller kontakt med företaget utfördes. |
| Ändringar i repot | Fyllde befintliga Markdown-filer, lade till klickbar Markdown-skiss, Project-plan och board-checklista samt anpassade AGENTS och bidragsregler. Ingen applikationskod byggdes. |
| Korrigeringar av tidigare utkast | Ersatte generella scaffold-råd med uppgiftens .NET 10/React-krav, tre roller, minsta testantal, workflow och uttryckliga spelregler. Skilde kundfakta från arbetsantaganden. |
| Dokumentkontroll | Kontrollerade 16 Markdown-filer och 107 lokala länkar inklusive rubrikmål, tomma filer, kodblock och avslutande whitespace: inga fel hittades. Räknade sju use cases, tolv stories, fem missbruksberättelser och åtta wireframes. Ingen visuell Mermaid-rendering, appkörning eller applikationstestning genomfördes. |

## 2026-12-02 – Kursunderlag och GitHub-planering

Kurscaset och uppgiftskraven sammanställdes i två fristående Markdown-underlag; dokumentens källhänvisningar uppdaterades. På min begäran skapades GitHub Project, 36 planerade issues, tre epic-hierarkier, två milestones och nödvändiga fält/etiketter. Ett separat BUG-1-ärende lades till för det observerade listningsproblemet under GitHubs pågående driftstörning. Verkliga länkar och kriterie-id:n lades in i dokumentationen. Detta är planering och publicering av utkast, inte egen genomförd kundanalys eller implementerad funktionalitet.

## 2026-12-06 – README-länkar och leveransstatus

På min begäran uppdaterade Codex de tre README-filerna med länkar till den tillagda HTML-prototypen och de fyra faktiska boardbilderna. Designens README fick öppningsinstruktioner, rollflöden och en kopplingstabell mellan dokumentens V1–V8 och HTML-filens sidnummer. Rotens README beskriver nu den visuella prototypen och att boardbilderna visar ärenden. Boardens README skiljer sparade bilder från fullständig verifiering; Iteration syns ännu inte i den kontrollerade Epics-bilden.

Jag har tillfört och justerat prototypen samt lagt till och ersatt boardbilder efter granskning. Detta dokumenterar de observerade leveranserna, inte en genomförd egen kundanalys. Inga kundsvar eller personliga reflektioner har skapats i detta arbete. Verifiering: 18 Markdown-filer och 174 lokala länkar inklusive rubrikmål kontrollerades utan saknade mål. HTML-prototypens 49 sidlänkar pekar på befintliga mål bland dess 11 sidor. `git diff --check` gav inga fel. Ingen klicktestning i webbläsare genomfördes.

## 2026-12-06 – Min uppgift om kundåterkoppling

Jag uppgav att kunden ännu inte hade återkopplat, att kundsvar därför inte hade påverkat lösningen och att svar fortfarande inväntades. På min begäran förde Codex in uppgiften i `docs/reflektion.md` och justerade dokumentets status. AI:s bidrag var språklig bearbetning och införande av min egen uppgift; inga kundsvar eller andra personliga erfarenheter lades till.

## 2026-12-07 – Synkronisering efter kundsvar och mina beslut

Jag har tillfört Sams tio svar, som jag mottog den 7 december. Jag har analyserat svaren och själv fattat beslut om verksamhetsreglerna: behålla obligatoriskt InProgress, behålla InProgress och ursprunglig starttid vid omtilldelning, separera InspectionOutcome från ResolutionOutcome samt ange hur kontrollutfallen påverkar träffsäkerheten. AI har strukturerat, synkroniserat och uppdaterat dokumentationen utifrån dessa beslut. Jag har därefter godkänt stories och prioriteringar.

Sams svar har kopierats ordagrant. De tio ursprungliga frågorna har bevarats och jämförts med den lokala Learnpoint-PDF:ens sida 4 efter normalisering av radbrytningar.

Codex och ChatGPT har ställt frågor till mig angående verksamhetsregler och designbeslut samt presenterat olika lösningsförslag. Jag har själv bedömt förslagen och fattat samtliga slutliga beslut. Företagsanalysen, problemformuleringen och personas har bevarats efter min granskning. Tidigare arbetsantaganden A1–A7, originalskissen och ursprunglig prototyp-XML finns kvar för att dokumentera projektets utveckling.

**Historisk begränsning i den tidigare synkroniseringen, nu rättad mot origin/main:** Den då använda lokala utgångskopian saknade K1–K19 och designregistret D1–D14. Dessa register har upprättats med efterfrågade ID:n utifrån mina tillförda svar och instruktioner. Ingen överensstämmelse med en otillgänglig äldre registers numrering påstås. Project-uppgifternas redan befintliga D1–D5 (#21–#25) har behållits som separat namnrymd. Den jämförelsen har nu utförts av AI mot hämtade origin/main (5ebf521), med återställd numrering och uppdaterade hänvisningar enligt loggposten nedan. Min personliga granskning bockas inte av automatiskt.

AI:s faktiska ändringar omfattar UC-1–UC-11, 23 stories med 69 AK-/MB-kriterier, reviderade missbruksberättelser, MoSCoW, domän-/rapportmodell, enum-värden, separata API-operationer, åtkomst, samtidighet, transaktioner, historik, mätvärden och testplan. Elva nya stories har uttryckligen markerats utan issue-nummer. HTML-prototypen har uppdaterats tillsammans med dess inbäddade XML-källa. Ingen fristående Draw.io-källfil fanns att uppdatera. Inga applikationsprojekt eller applikationstester har implementerats.

GitHub Project 12, issue-registret #1–#37 och Project-fälten har endast lästs. Project returnerade 37 objekt; fyra befintliga stories har ännu lägre prioritet än den aktuella lokala Must-planen. Externa ändringar är en konkret godkännandelista i 07, inte genomförda ändringar. Gamla boardbilder har bevarats och visuellt lästs som historik. Inga commits, pushes, nya issues eller ändringar av externa fält/statusar har utförts.

Lokala verifieringsverktyg har lagts till tillfälligt under den redan ignorerade mappen `.task-work/`; de är inte applikationsberoenden eller del av leveransen. Min egen genomgång, prototypformatets godtagbarhet, extern spårning och öppna verksamhetsfrågor är fortfarande återstående arbete.

### Faktisk verifiering av dokumentationen

| Kontroll | Resultat den 7 december |
| --- | --- |
| Markdown och interna länkar | 18 Markdown-filer och 370 lokala länkar inklusive rubrikmål kontrollerade utan saknade mål. |
| Källbevarande | Sams svar, de tio frågorna, företagsanalys/problem/personas, ursprunglig Markdown-skiss och historisk HTML/XML jämförda utan ändrat källinnehåll. Originalets textwireframes finns också som historisk källtext. |
| ID och spårning | Alla 43 gamla AK-/MB-ID:n finns kvar; 25 AK och ett MB-kriterium tillkom. Elva UC har samtliga efterfrågade avsnitt; 23 stories och fem missbruksberättelser finns. Prioritet, storlek och roll överensstämmer mellan 04 och aktuell plan i 07. Nya issues saknas uttryckligen, så full extern spårning är ännu inte uppnådd. |
| Status och innehåll | Statusdiagrammets elva övergångar inklusive självslingor/slutmarkörer kontrollerade mot besluten. Sökning efter gamla åtkomstregler, enum-värden, prioriteringar och mätdefinitioner genomförd; ersatta positiva krav finns kvar endast i märkta historikblock eller historiska issue-register. |
| Mermaid | Samtliga fem diagram parsade och renderade till SVG med Mermaid i lokal headless Chromium utan diagramfel. Kontrollen ersätter inte min visuella genomgång av diagrammen. |
| HTML-källa | 21 aktiva sidor och 84 sidlänkar med existerande mål; ursprunglig XML bevarad inaktiv. Ingen separat Draw.io-fil fanns. |
| Faktisk klickkontroll | Den egna lokala HTML-prototypen laddades med diagrams.net-visaren i headless Chromium. Alla 21 sidor var nåbara och alla 84 aktiva sidlänkar klickades till förväntat mål; inga JavaScript-fel observerades. Skärmbilder av inloggning, rådformulär, rapportformulär och resultatvy granskades visuellt. |
| Begränsningar | Prototypen är statisk, internetberoende och har ritade valfält; formulärval, backendvalidering, inloggning, lagring och dataåtkomst är inte funktionstestade. Öppna verksamhetsregler är fortsatt öppna. Inga applikations-, säkerhets- eller användartester genomfördes. |
| Git | git diff --check gav inga whitespace-fel. Endast lokala dokumentations-/prototypändringar, inga commits eller externa skrivningar. |

## 2026-12-07 – godkända stories

Jag har godkänt stories och prioriteringar. AI har ändrat perspektivet i projektdokumentationen, tagit bort uppgiften om att stories saknar mitt godkännande och förtydligat att de externa GitHub-ändringarna fortfarande återstår. Kursens uppgiftstext, ordagranna kundsvar och historiska originalskisser har bevarats. Inga verksamhetsregler, story-ID:n eller acceptanskriterier har ändrats i denna språkliga uppdatering.

Verifiering: 370 interna länkar kontrollerade utan saknade mål; prioriteringar, ID:n och statusmodell är fortsatt konsekventa. Företagsanalys, problemformulering och personas har samma innehåll; intressentraden om mitt ansvar har ändrats till jag-form. git diff --check gav inga whitespace-fel. Ingen commit, push eller extern GitHub-ändring har gjorts.

## 2026-12-07 – AI-assisterad synkronisering mot origin/main och mina senaste beslut

Innan dokumenten ändrades läste AI den lokala dokumentationen och jämförde den med origin/main efter git fetch origin main. Referensen är 5ebf521. Jämförelsen visade att main innehåller min utökade företagsanalys, problemformulering, personas och motiveringar samt den ursprungliga K1–K19-/D1–D14-numreringen. Den tidigare lokala synkroniseringen hade använt en äldre utgångspunkt och gett flera ID:n annan betydelse. Det är nu korrigerat: analysen från main är återställd, ursprungliga motiveringar och Sams tio svar bevarade, och aktuella hänvisningar i UC/stories/MB rättade. A1–A7 bevaras som märkta historiska ögonblicksbilder.

Jag har beslutat om Low 30, Medium 14 och High 3 kalenderdagar, manuellt datumval, startpunkt Sent, uppfyllelse vid Reported och ingen återställning vid tilldelning/omtilldelning/start. Jag har även beslutat om faktisk arbetstid i manuellt angiven WorkDurationMinutes, automatiska systemtider och svarsmålet 95 %. High inom tre dagar är kundkrav; de övriga preciseringarna är mina designbeslut D15–D17. D18–D21 samlar redan planerade kompletterande säkerhets-, transaktions-, matris- och mätdefinitioner utan att återanvända D1–D14 för andra ämnen.

AI har synkroniserat dokumentationen, spårningen, domän-/rapportmodellen, DTO-planen, testplanen och prototypen utifrån mina beslut. Kombinationsmatrisen är fortsatt preliminär. Sju verksamhetsfrågor lämnas öppna enligt min lista i 02. Tre nya AK-ID:n dokumenterar preciseringarna inom befintliga stories; inga nya verksamhetsfunktioner eller applikationsprojekt har skapats.

Mina personliga granskningsrutor, egna motiveringar och reflektioner har inte bockats av eller skrivits åt mig. Inga commits, pushes eller externa GitHub-ändringar har gjorts. Git fetch har endast uppdaterat lokala fjärreferenser för jämförelsen. Verifieringsresultaten för denna version dokumenteras efter faktisk kontroll nedan.

## Min slutgranskning

Min prototyp, mina boardbilder och mina verksamhetsbeslut beskrivs i denna AI-logg. Jag har godkänt stories och prioriteringar, redovisat mina egna motiveringar och genomfört följande kontroller inför inlämningen:

- [X] Kontrollera företagsbeskrivningen och formulera min egen analys av problemet, användarna och scope.
- [X] Bedöma om de föreslagna personas och lösningsreglerna stämmer; ändra eller ta bort sådant som inte kan motiveras.
- [X] Kontrollera de redan införda ordagranna kundsvaren, K-/D-numreringen och följdändringarna mot min egen analys.
- [X] Kontrollera spårning, tekniska val och vad prototypformatet behöver omfatta.
- [X] Beskriva vilka AI-förslag som behölls, ändrades eller avvisades och varför.

### Min granskning av AI-förslag och egna designbeslut

Jag har använt Codex och ChatGPT som stöd för att dokumentera kraven, diskutera olika lösningsförslag och strukturera dokumentationen. Jag har själv granskat förslagen och fattat de slutliga designbesluten utifrån kundens krav och min egen bedömning.

Motiveringarna nedan bygger på mina egna resonemang, som ChatGPT har hjälpt mig att bearbeta språkligt.

#### D7 – Statusmodell

Jag valde att behålla `InProgress` som en obligatorisk status eftersom jag, ur användarens perspektiv, skulle vilja kunna se om ett ärende har tilldelats, påbörjats eller avslutats. Att ett ärende har tilldelats en tekniker innebär inte nödvändigtvis att arbetet har påbörjats.

Kunden har inte uttryckligen efterfrågat denna status eftersom jag inte tog upp den i mina kundfrågor. Jag bedömer däremot att den skulle skapa ett mervärde för kunden genom bättre insyn i ärendets utveckling. Jag skulle därför rekommendera denna lösning till kunden och förklara nyttan med den.

#### D8 – Förfallodatum

Jag valde att låta analytikern ange förfallodatum manuellt eftersom en automatisk lösning kan göra felaktiga bedömningar. För MVP vill jag prioritera precision och ge analytikern kontroll över tidsfristen, samtidigt som backend validerar att datumet uppfyller kraven för vald prioritet.

I en framtida version kan automatisk beräkning av förfallodatum implementeras.

#### D9 – Omtilldelning

Jag valde att tillåta omtilldelning även under pågående arbete eftersom en tekniker kan bli sjuk, sluta sin anställning eller av andra anledningar inte kunna slutföra uppgiften. Återförsäljarchefen ska då kunna tilldela servicerådet till en annan tekniker så att arbetet kan fortsätta.

Jag valde även att behålla statusen `InProgress` vid omtilldelning eftersom ärendet redan har påbörjats. Ett byte av ansvarig tekniker innebär inte att ärendet börjar om från början.

#### D10 – Rapportmodell

Jag valde att separera `InspectionOutcome` och `ResolutionOutcome` för att hålla rapporten kort, tydlig och enkel att följa. Ett gemensamt rapportutfall kan skapa otydligheter kring vad som har konstaterats vid kontrollen och vad som faktiskt har åtgärdats. Genom att separera dessa två utfall blir det enklare att förstå och följa upp rapportens resultat.

#### D15 – Tidsfrister

AI föreslog ursprungligen tidsfrister på 30 kalenderdagar för låg prioritet och 14 kalenderdagar för medelhög prioritet. Efter egen bedömning valde jag att ändra dessa till maximalt 14 respektive 7 kalenderdagar.

Jag anser att dessa tidsfrister är rimliga och ger teknikerna tillräckligt med tid för att hantera serviceråden utan att arbetet drar ut på tiden i onödan. För hög prioritet behåller jag kundens uttryckliga krav på maximalt tre dagar.

#### D16 – Arbetstid

Jag valde att låta teknikern ange den faktiska arbetstiden manuellt eftersom jag vill prioritera precision och grundläggande funktionalitet i MVP. Automatisk beräkning av arbetstiden garanterar inte att den registrerade tiden motsvarar den faktiska arbetstiden.

Jag vill därför undvika att introducera en automatiserad lösning som riskerar att ge missvisande resultat. Automatisk tidsregistrering kan istället övervägas i en framtida version.

#### D17 – Svarsfrekvens

Jag valde att sätta målet för svarsfrekvensen till 95% eftersom jag anser att det är ett tillfredsställande resultat som visar att lösningen har uppnått sitt huvudsakliga syfte. Målet innebär att nästan alla serviceråd får återkoppling, utan att kräva en fullständig svarsfrekvens på 100%.

## 2026-12-07 – AI-stöd för GitHub-administration och dokumentationssynkronisering

ChatGPT tog fram förslag till issue-texter och PowerShell-skript för att skapa och uppdatera GitHub-ärenden. Jag körde skripten lokalt med GitHub CLI och gjorde även manuella ändringar av issues och projektfält. Elva nya stories skapades som #47–#57. Befintliga story-, MB-, epic- och uppgiftstexter uppdaterades; #24 lämnades avsiktligt orörd. Senaste CLI-listningen visade 48 Project-objekt.

ChatGPT tog därefter fram ett lokalt dokumentationsskript för att införa issue-länkar och uppdatera projektstatus i 03, 04 och 07 utan nya verksamhetsbeslut. Jag körde Preview och därefter Execute. Min terminal visade tre modifierade dokument, 69 tillagda och 69 borttagna rader samt inga whitespace-fel från git diff --check (endast LF/CRLF-varningar). Tillfälliga skript och säkerhetskopior togs bort från arbetsmappen.

ChatGPT tog även fram uppdaterade versioner av rotens README, boardens README och denna logg. Rotens tidigare tidsfrister 30/14/3 korrigerades till mitt senare beslut 14/7/3 enligt D15. Tidigare loggposter bevaras som historik. Inga nya personliga granskningsrutor har bockats av. Slutkontroll av länkar, projektfält, vyer, automatiseringar och min egen prototypgenomgång återstår. Ingen applikationskod eller applikationstestning ingår i detta arbete.

## 2026-12-08 – Publicering och personlig granskning av prototypen

Jag har publicerat den klickbara HTML-prototypen via GitHub Pages och lagt till en fungerande länk i projektets huvudsakliga README.

Med stöd av ChatGPT har jag personligen klickat igenom huvudflödena för samtliga tre roller:

- Analytiker: skapa serviceråd, följa ärendets status, läsa återrapport och avsluta serviceråd.
- Återförsäljarchef: läsa den egna återförsäljarens serviceråd, tilldela och omtilldela tekniker.
- Tekniker: läsa tilldelade serviceråd, påbörja kontroll och lämna återrapport.

Jag har även granskat GitHub Projects vyer, projektfält och konfigurationen av automatiseringarna samt uppdaterat skärmbilderna i dokumentationen.

ChatGPT har fungerat som stöd vid granskningen och väglett mig genom kontrollerna. Jag har själv utfört navigeringen i prototypen och kontrollerat resultatet.

Prototypgranskningen avser navigation och visuella verksamhetsflöden. Faktisk autentisering, behörighetskontroll, backendvalidering och datalagring har inte testats. GitHub-automatiseringarnas konfiguration har granskats, men detta innebär inte att samtliga automatiseringar har funktionstestats.

## Mall för nästa verkliga loggpost

| Datum | AI användes till | Förslag jag kontrollerade | Vad jag själv ändrade och varför | Verifiering |
| --- | --- | --- | --- | --- |
| Fyll i efter faktiskt arbete | — | — | — | — |

Påstå inte att tester, kundmöten, mätningar eller egna reflektioner har genomförts om de inte har det. Publicera inga hemligheter eller verkliga personuppgifter i promptar eller logg.

## 2026-12-09 – AI-stöd för DbContext-registrering (utkast)

Codex rättade registreringen av AppDbContext: en gemensam AddInfrastructure-metod använder Npgsql och anslutningsnamnet ServiceAdviceManagementDb. Den syntaktiskt felaktiga dubbletten togs bort och API-starten kopplas till registreringen. Arbetet hör till befintlig uppstartsuppgift #26 och utförs på feat/Initial_Project_Setup.

Studentens granskning och egna ändringar är ännu inte dokumenterade. Verifieringsresultat förs in efter faktisk körning.

## 2026-12-09 – Initial migrering med AI-stöd (utkast)

På studentens uttryckliga begäran skapade och tillämpade Codex InitialMigrationForProject för AppDbContext. Migreringen och modellögonblicksbilden finns i backend/ServiceAdviceManagement.Infrastructure/Database/Migrations. PostgreSQL-databasen ServiceAdviceManagement på localhost:5432 skapades och sex modelltabeller samt __EFMigrationsHistory lades till. Ingen seeddata skapades. Arbetet hör till uppstartsuppgift #26.

Faktisk verifiering: EF-kommandonas byggen lyckades, database update avslutades med Done och migrations list bekräftade den tillämpade migreringen 20261209192717_InitialMigrationForProject. EF-verktyget 10.0.4 gav en versionsvarning mot EF Core 10.0.16. Inga enhets- eller integrationstester kördes. Studentens granskning och egna ändringar är ännu inte dokumenterade.

Exakta kommandon från backend/ServiceAdviceManagement.API:

```powershell
dotnet ef migrations add InitialMigrationForProject --project ..\ServiceAdviceManagement.Infrastructure\ServiceAdviceManagement.Infrastructure.csproj --startup-project .\ServiceAdviceManagement.API.csproj --context AppDbContext --output-dir Database\Migrations -- --environment Development
dotnet ef database update InitialMigrationForProject --project ..\ServiceAdviceManagement.Infrastructure\ServiceAdviceManagement.Infrastructure.csproj --startup-project .\ServiceAdviceManagement.API.csproj --context AppDbContext -- --environment Development
dotnet ef migrations list --no-build --project ..\ServiceAdviceManagement.Infrastructure\ServiceAdviceManagement.Infrastructure.csproj --startup-project .\ServiceAdviceManagement.API.csproj --context AppDbContext -- --environment Development
```

## 2026-12-09 – Migreringen tillämpad på databas med gemener (utkast)

Studenten preciserade att måldatabasen är serviceadvicemanagement, med enbart gemener. Lokal utvecklingskonfiguration pekade redan på detta namn vid kontrollen. Codex körde följande kommando från backend/ServiceAdviceManagement.API:

```powershell
dotnet ef database update --project ..\ServiceAdviceManagement.Infrastructure\ServiceAdviceManagement.Infrastructure.csproj --startup-project .\ServiceAdviceManagement.API.csproj --context AppDbContext -- --environment Development
```

Bygget lyckades och InitialMigrationForProject tillämpades. En direkt, läsande psql-kontroll mot serviceadvicemanagement på localhost:5432 bekräftade sex modelltabeller i public samt __EFMigrationsHistory med 20261209192717_InitialMigrationForProject, EF Core 10.0.16. Den tidigare körningen mot ServiceAdviceManagement avsåg en separat databas; den raderades inte. Inga nya migreringsfiler eller seeddata skapades i detta steg. Studentens granskning och egna ändringar är ännu inte dokumenterade.

## 2026-12-11 – Implementation av första versionen (utkast, #26)
Codex läste underlaget och påbörjade implementation på studentens begäran. Förslag och kod ska granskas av studenten. Studentens egna ändringar och granskning är ännu inte dokumenterade. Öppna verksamhetsregler och aktuellt Del A-besked har efterfrågats i chatten. Faktisk verifiering redovisas efter körning i PROGRESS.md.

## 2026-12-12 – Återupptagen implementation och komponentmappar (utkast, #70)
Codex fortsatte studentens avbrutna session, färdigställde Reacts komponent- och funktionsmappar, granskade importer och körde verifieringen. Faktiskt resultat: 30 enhetstestfall, 24 integrationstestfall, tre API-klienttester, två webbläsartester och frontendbygget passerade. Sju skärmbilder skapades av de verkliga webbläsartesterna. Studenten bad att öppna verksamhetsfrågor lämnas tills vidare; inga nya produktionsregler fastställdes. Studentens granskning av kod och egna ändringar är ännu inte dokumenterade. Inget har pushats.

## 2026-12-12 – CI och formattering (utkast, #27)
Codex skapade ett lokalt GitHub Actions-arbetsflöde, konfigurerade C#-formatteringskontroll och Prettier samt formaterade befintlig kod. Lokalt passerade 30 enhetstestfall och 24 integrationstestfall i Release, tre klienttester, två webbläsartester, formatteringskontrollerna och frontendbygget. GitHub Actions har inte körts och inga ändringar har pushats. Skärmbilder från löpande tester sparas i ignorerad byggkatalog; dokumentationsbilder kan uppdateras uttryckligen. Studentens kodgranskning och egna ändringar är ännu inte dokumenterade.

## 2026-12-12 – Körinstruktioner och publiceringsstöd (utkast, #26)
Codex skrev körinstruktioner och kontoöversikt, uppdaterade README och dokumenterade faktiska lokala säkerhetskontroller. API:ts publiceringssteg inkluderar nu React och utesluter lokal utvecklingskonfiguration. Publiceringen och en faktisk HTTP-kontroll av paketets index, tillgångar, SPA-navigation och API:s 401/404/405 passerade. Saknat React-index nekades vid ett negativt publiceringsförsök. CI-filen anropar samma kontroller men har inte körts på GitHub. Studenten bad att öppna frågor lämnas tills vidare; inga kundsvar, lärarbesked, egna reflektioner eller studentgranskningar har hittats på. Studentens granskning av kod, dokumentation och egna ändringar är ännu inte dokumenterade. Inga ändringar har pushats.

## 2026-12-12 – Felsöka seed mot äldre databasschema (utkast, #26)
Codex analyserade studentens faktiska 23502-fel, läste migreringsstatus och tillämpade den redan befintliga EnforceRelationshipsAndConcurrency-migreringen. Det äldre NOT NULL-villkoret på Users.DealershipId togs därmed bort enligt den befintliga modellen. Seedningen verifierades genom en tillfällig API-start samt faktiska inloggningar för analytiker, chef och tekniker; fyra demomotorer och analytikerns null-koppling verifierades. README kompletterades med felsökning och migrationskommando. Ingen ny kodregel, inget kundsvar eller studentreflektion fabricerades. Studentens egen granskning av dokumentationsändringen återstår. Inget har pushats.

## 2026-12-12 – Rätta Playwrights CI-plattform (utkast, #27)
Codex läste den faktiska GitHub Actions-felloggen och låste verify-jobbet till ubuntu-24.04 eftersom projektets Playwright 1.58.2 saknar Chromium-stöd för ubuntu26.04-x64. Lokala dry-run-kontroller av nedladdningsadresser för Chromium och headless-shell samt Prettier och git diff --check passerade. Ingen faktisk Linux-installation eller ny CI-körning har utförts. Ändringen finns på fix/27-playwright-ubuntu-runner och har inte committats eller pushats. Studentens granskning och egna ändringar är ännu inte dokumenterade.

Studenten gav därefter uttryckligt klartecken att committa och pusha rättningen. Codex granskade diffen igen och kontrollerade git diff --check inför publiceringen. Klartecknet innebär inte att en egen kodgranskning eller egna ändringar från studenten har dokumenterats.

## 2026-12-12 – AI-assisterad kravgranskning av Del A/Del B (#11, #14, #29, #30)
- **Faktisk AI-användning:** Codex läste kursens tre lokala PDF-original, befintliga kundsvar, dokumentation, kod och tester; granskade GitHub via API och testloggar samt kontrollerade den egna Render-appen med syntetiska demokonton. Resultatet finns i [08-kravgranskning.md](08-kravgranskning.md).
- **Verifierat av agenten:** grön CI på bdfb75f med 30 enhetstestfall, 24 integrationstestfall och fem klient-/webbläsartester enligt GitHub-loggen; faktisk HTTPS-drift, rollinloggning och utvalda nekanden; tom teknikerlista över öppna statusar; aktuella demomått 100 % och 60 %; Project-/PR-/taggluckor. Ingen lokal omkörning av testsviten gjordes i denna session och inga verksamhetsposter skapades eller ändrades.
- **Agentens förslag:** prioritera teknikerns läsrätt, rätta README/körvägar, redovisa mätdata, färdigställa tagg/video/boardbilder och ärligt förklara PR-processens avvikelse. Verksamhetsbeslut och externa publiceringar har inte genomförts.
- **Studentens egna ändringar och bedömning:** inte tillförda under denna granskning. Studenten behöver själv granska slutsatserna, bekräfta beslutsursprung för driftvärden och skriva sin reflektion/egna säkerhetsbedömning. Rapporten är ett AI-assisterat granskningsunderlag, inte studentens personliga erfarenhetsredovisning eller lärarens betyg.

## 2026-12-12 – Administrativ stängning av uppfyllda issues

- På studentens uttryckliga begäran bedömde Codex aktuella issue-kriterier mot kod och de verkliga CI-/driftbevisen från kravgranskningen. Följande 18 issues stängdes manuellt med verifieringsunderlag: #4, #5, #6, #7, #8, #9, #12, #13, #15, #16, #18, #19, #20, #47, #52, #68, #69, #70.
- Agenten bockade verifierade AK-/MB-kriterier och normaliserade #7:s äldre HTML till befintlig Markdown-story med fungerande absoluta länkar. Ingen PR skapades eller ändrades; saknade story-PR:er är fortfarande en verklig processavvikelse under #30.
- #10, #11, #17 och #14 samt övriga ofärdiga uppgifter lämnades öppna. #10 preciserades som berörd av samma oinställda läspolicy. Inga verksamhetsbeslut, egna studentreflektioner eller nya testresultat skrevs in. Ingen applikationskod ändrades eller pushades.

## 2026-12-13 – Manuell verifiering, verksamhetsmått och egen reflektion (#10, #11, #14, #35)

### Verktyg

ChatGPT, Visual Studio, Visual Studio Code, webbläsarens utvecklarverktyg, GitHub och Render.

### Faktisk AI-användning

Jag har använt ChatGPT som stöd för att:

- Felsöka konfigurationen i den driftsatta miljön.
- Bryta ned acceptanskriterier i konkreta testfall.
- Förstå API-svar och HTTP-statuskoder.
- Förbereda manuella API-anrop för positiva och negativa testfall.
- Kontrollera beräkningarna av svarsfrekvens och träffsäkerhet.
- Strukturera dokumentationen av faktiska testresultat i README.
- Strukturera och språkligt bearbeta min egen reflektion inför VG-redovisningen.

### Mina egna aktiviteter och verifieringar

Jag har själv genomfört manuella funktionstester i den driftsatta applikationen genom att logga in med olika demokonton, skapa serviceråd, tilldela och omtilldela tekniker, påbörja kontroller, återrapportera och avsluta ärenden.

Jag har även genomfört manuella API-anrop via webbläsarens utvecklarverktyg för att kontrollera behörigheter, otillåtna statusövergångar och versionskonflikter.

Vid felsökning av teknikerns läsrätt korrigerades konfigurationen för öppna statusar i Render. Därefter verifierades teknikerns åtkomst till egna och öppna serviceråd inom den egna återförsäljaren.

Projektets 30 enhetstester kördes lokalt med 30 godkända resultat.

### Verifiering av verksamhetsmått

Det faktiska demounderlaget omfattade tio serviceråd, varav ett återkallat, fem återrapporterade och tre rapporter med bekräftade avvikelser.

Följande resultat verifierades:

- Svarsfrekvens: 55,6 % (5/9).
- Träffsäkerhet: 60 % (3/5).
- Målvärde för svarsfrekvens: 95 %.

Jag kontrollerade de fem återrapporterna och jämförde de manuella beräkningarna med applikationens resultat.

Två olika analytikerkonton visade samma statistik.

Gränsfall för mätvärden verifierades genom simulerade API-svar med Local Overrides i webbläsarens utvecklarverktyg. Användargränssnittet visade korrekt skillnad mellan 0 % och Ej mätbart. Ingen databasändring genomfördes för dessa gränsfall.

### Egen reflektion

ChatGPT ställde frågor till mig inom följande områden:

1. Viktigaste designbesluten.
2. Kundens påverkan.
3. Avvägningar och prioriteringar.
4. Verifiering och problemlösning.
5. Verksamhetsmått.
6. Nästa version.
7. Eget lärande och användning av AI.

Jag besvarade frågorna med egna ord utifrån mina erfarenheter, motiveringar och observationer.

ChatGPT bearbetade därefter mina svar språkligt, förtydligade tekniska begrepp och sammanställde dem i ett förslag till [reflektion.md](reflektion.md).

AI har bland annat förtydligat definitionerna av CQRS, Repository Pattern, containerisering och skillnaden mellan svarsfrekvens och svarstid.

Jag ansvarar för att granska den slutliga formuleringen och säkerställa att reflektionen överensstämmer med mina egna erfarenheter och tekniska kunskaper.

### Begränsningar

Demomätningarna bygger uteslutande på påhittad data och visar ingen verklig verksamhetseffekt hos Volvo Penta.

De manuella testerna och automatiserade testerna innebär inte att applikationen är garanterat felfri eller att en fullständig säkerhetsrevision har genomförts.
