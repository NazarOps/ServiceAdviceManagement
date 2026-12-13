# Kravgranskning av Del A och Del B

> Uppdatering efter granskningen: 18 färdiga issues har stängts manuellt på studentens begäran. Se uppföljningen sist i rapporten; de ursprungliga tabellerna är en ögonblicksbild före stängningarna.

Granskad 12 december 2026. Driftkontrollerna utfördes cirka 23:31–23:33 svensk tid. AI-assisterat granskningsunderlag för studentens kontroll; detta är ingen lärarbedömning eller personlig studentreflektion.

**Bedömning: samtliga kriterier är ännu inte uppfyllda.** Huvuddelen av applikationen är byggd, CI är grön och Render-appen fungerar. Återstående G-risker är teknikerns ofullständiga läsrätt i drift, README/egna acceptanskriterier, leveransmaterial och arbetsprocessens PR-spårning. Flera VG-tillägg saknas.

## Underlag och avgränsning

- Originalen `case.pdf` (4 sidor), `del-a.pdf` (6 sidor, innehåller både G- och VG-krav) och `del-b.pdf` (2 sidor) i projektroten har lästs. `case.pdf` styrker också de tio publicerade egna kundfrågorna. PDF-versionen från 2 december innehåller inte Sams senare svar; dessa har granskats i [02-kundfrågor.md](02-kundfrågor.md), inte kontrollerats mot inloggat Learnpoint.
- [Kravsammanställning](underlag/inlamningsuppgift-1.md), dokument 01–07, stories, säkerhet, reflektion, AI-logg, README, arkitektur, källkod och tester har granskats.
- Lokal branch `main`, commit `bdfb75fa1a0437434dcce3af634ec4ab61f8b22e`, motsvarade senaste GitHub-main vid kontrollen. Den exakta Render-committen exponeras inte av appens kontrollerade endpoints och är inte fastställd.
- GitHub REST/GraphQL har använts för Actions-loggar, PR:er, issues, föräldrakopplingar, Project-fält, vyer, iterationer, taggar, releaser och deployments.
- [Render-appen](https://service-advice-app.onrender.com/) har kontrollerats via HTTPS med offentliga demokonton. Befintliga råd, rapporter och historik har lästs. Nekade operationer och en tom ogiltig skapandebegäran har provats. Inga serviceråd, rapporter eller statusändringar skapades under granskningen.
- Denna session har inte kört om den lokala testsviten. Faktiska testresultat har lästs från den gröna CI-körningen för ovanstående commit. Ingen fullständig genomklickning i en webbläsare mot Render har utförts här. Kursens krav på studentens egen curl-genomgång är separat.

Status betyder **Uppfyllt** när kontrollerat underlag stödjer kravet, **Delvis** när en konkret del saknas, **Saknas** när leveransen saknas i det granskade materialet och **Ej verifierat** när åtkomligt underlag inte räcker.

## Del A: leveranser

| Krav | Status | Underlag och kvarstående kontroll |
| --- | --- | --- |
| Företaget med egna ord och källor, problemet i en mening, intressenter, personas och scope | Uppfyllt i dokumentationen | [01](01-företaget.md) innehåller tre rollpersonas och avgränsningar. Att analysen är studentens egen kan inte avgöras genom kodgranskning. |
| Högst tio numrerade egna frågor, kundsvar och påverkan | Uppfyllt i materialet | Frågorna finns i originalets case-PDF och [02](02-kundfrågor.md). Tio daterade svar, tidigare antaganden och egna beslut hålls isär. Senare svar är inte självständigt autentiserade mot Learnpoint. |
| Use case-diagram och minst fyra fullständiga use cases | Uppfyllt i dokumentationen | [03](03-use-cases.md) har 11 use cases med aktör, förvillkor, huvud-, alternativ- och felflöden. Mermaid-källorna har lästs; rendering har inte körts om. |
| Minst tolv stories med ID, Givet/När/Så och MoSCoW samt tre missbruksberättelser | Uppfyllt | [04](04-user-stories.md): 23 stories, varav 14 Must, 6 Should och 3 Could, samt 5 missbruksberättelser. |
| Varje story spårbar till use case, prototypvy och verklig issue | Uppfyllt i dokumentationen | Samtliga 23 har denna mappning i 04 och motsvarande issue finns på GitHub. Issue-formatets avvikelse för #7 redovisas nedan. |
| Minst fem wireframes och klickbar prototyp med rollflöden | Underlag finns; full klickkontroll ej upprepad | [Design](05-design/README.md) har åtta vyer, HTML-prototyp och publik Pages-länk. README dokumenterar studentens tidigare genomgång. Publiceringens senaste Pages-jobb är grönt. |
| Domän-/ER-modell, arkitektur, API-endpoints, behörighetsmatris och två mätvärden | Uppfyllt som plan, med öppna preciseringar | [06](06-teknisk-plan.md) innehåller delarna. Definitionen av öppna teknikerstatusar är fortfarande ofastställd; O9/O15/O16 beskrivs som öppna trots driftvärden. |
| README länkar till alla delar, prototyp och Project | Uppfyllt för Del A | Länkarna finns. Granskningen av lokala Markdown-filvägar hittade en trasig länk i säkerhetsdokumentet, se nedan. |
| Godkänt Del A-besked och inlämning i både DOJO och Learnpoint | Ej verifierat | Aktuellt godkännande finns inte i materialet. README säger att slutligt besked inväntas och har kvar en öppen inlämningsruta. Det bevisar inte att läraren har underkänt arbetet. |

## GitHub Project och arbetsflöde

[Project 12](https://github.com/users/NazarOps/projects/12) innehöll **51 objekt**, inte dokumentationens historiska 48.

| Krav | Status | Faktiskt fynd |
| --- | --- | --- |
| Status, Priority, Size, Type/Typ, Role och Iteration med föreskrivna värden | Uppfyllt för storyplanen | Fälten och valen finns. Iterationerna Del A och Del B är vardera sju dagar. Type heter Typ enligt repots dokumenterade konvention. |
| Alla fält på varje story | Uppfyllt | Alla 23 storyobjekt har status, prioritet, storlek, roll, typ och iteration. #68–#70 saknar flera fält; det är övriga tasks. |
| Tre epics och varje story som sub-issue | Uppfyllt | #1–#3 finns; alla 23 stories har korrekt förälder i GraphQL. |
| Storytext, riktiga acceptanschecklistor och use case-länk i varje story-issue | Delvis | [#7](https://github.com/NazarOps/ServiceAdviceManagement/issues/7) innehåller inklistrad HTML med `disabled`-checkboxar och nämner UC-2 som text, men saknar Markdown-tasklista och klickbar use case-länk. Övriga 22 har checklistemarkörer och use case-länk. |
| Security-etikett på missbruksberättelser och föreskrivna repoetiketter | Uppfyllt | #16–#20 har `security`; samtliga föreskrivna etiketter finns. |
| Två milestones med rätt datum | Uppfyllt | Del A: 6 december; Del B: 13 december 2026. |
| Fyra Project-vyer | Uppfyllt för förekomst | Board, Epics, Roadmap och Must finns. Must-filtern är `priority:Must label:story`. Sparad Epics-bild visar gruppering och Priority, Size, Role, Iteration. Nuvarande samtliga grupp-/sorteringsinställningar är inte återkontrollerade i UI. |
| Issues före kod | Underlaget stödjer detta för stories | De 23 story-issuesen skapades 2–7 december. Första incheckade API-upplägget är från 9 december. Exakt tidpunkt för skrivandet av varje lokal kodrad kan inte bevisas. |
| En branch och PR per story, med `Closes #nummer` | Inte uppfyllt i verifierbar GitHub-spårning | Alla 23 story-issues är öppna och saknar stängande PR-referens. Ingen av de 14 Must-storiesen har en sådan PR-koppling. Det finns mergade samlings-/infrastruktur-PR:er, men de ersätter inte storykravet. Endast PR #38 har en stängningskoppling, till task #24. |
| Backlog- och merge-till-Done-automatisering | Ej omverifierat | [Board-underlaget](board/README.md) beskriver tidigare visuellt kontrollerad konfiguration. Faktiskt beteende återstår enligt #37. Inga testissues har skapats här. |
| Verklig boardhistorik och aktuella bilder vid båda inlämningarna | Delvis | Äldre bilder finns. Samtliga 14 Must-stories står fortfarande In progress och Del B-bilderna saknas. Tasks #26/#27 står också pågående trots mergade PR:er. Detta är en spårbarhetslucka; ingen historik ska konstrueras i efterhand. |

PR-historik: [samtliga PR:er](https://github.com/NazarOps/ServiceAdviceManagement/pulls?q=is%3Apr). För befintligt arbete behöver faktiska commits och PR:er redovisas ärligt, och avvikelsen från storyprocessen förklaras. Tomma efterhands-PR:er bevisar inte att processen följdes.

## Del B: teknik, tester och leverans

| Krav | Status | Bevis eller lucka |
| --- | --- | --- |
| .NET 10 Web API, tydliga lager, DTO:er, validering och felhantering | Uppfyllt i kod och CI | API, Application, Domain och Infrastructure är separata projekt. Domain saknar projektberoenden; Application beror på Domain. HTTP transporteras med DTO:er och ProblemDetails/valideringsfel. |
| Clean Architecture och CQRS enligt repots teknikplan | Uppfyllt i strukturen | Commands/queries har separata kontrakt och handlers; datalagring ligger bakom IStore. Se [backend/ARCHITECTURE.md](../backend/ARCHITECTURE.md). |
| EF Core, databas, migreringar och påhittad seed | Uppfyllt som implementation | PostgreSQL-provider, två migreringar, relations-/unikhets-/versionsregler och syntetiska konton/motorer finns. Render API läser verkligt lagrade demoposter. Full PostgreSQL-migrering från tom databas har inte körts i denna session; integrationstesterna använder SQLite. |
| React för Must-vyer med laddning, tomma lägen och fel | Uppfyllt i kod och CI | Rollvyer, formulär, rapport/historik/mått och gemensamma LoadState/ErrorBox finns. Chromium-testerna kör rollflödet och mobil/nätfelsåterförsök. |
| Inloggning och minst två roller | Uppfyllt | Tre roller, hashade lösenord och signerade JWT. Inloggning verifierad i Render. |
| Behörighetsmatris och dataavgränsning | Delvis | Nekad åtkomst och återförsäljargränser fungerar i provade driftanrop och CI. Teknikern saknar dock läsrätt till kollegors öppna råd eftersom driftens lista över öppna statusar är tom. |
| Minst tio enhetstester och fem WebApplicationFactory-integrationstester | Uppfyllt | Senaste CI: 30 enhetstestfall och 24 integrationstestfall passerar. Fallen omfattar alla tre roller, organisationsgränser, felaktiga statusövergångar, överpostning, versionskonflikt och rollback. Därutöver 3 API-klienttester och 2 Chromium-tester. |
| CI bygger och testar PR:er, grönt resultat | Uppfyllt för senaste versionen | [Build and test #49006674799](https://github.com/NazarOps/ServiceAdviceManagement/actions/runs/49006674799) är grön på main; även senaste kontrollerna för PR #71 och #75 är gröna. Tidigare felkörningar finns, vilket inte innebär att senaste versionen är röd. |
| Inga hemligheter i repot | Ingen hemlighet hittad i begränsad kontroll | Endast appsettings.json är spårad av appsettings-filerna; lokal konfiguration ignoreras. En mönsterkontroll av spårade textfiler hittade inga GitHub-token, AWS-accessnycklar eller privata nycklar. Offentligt demolösenord och markerad test-JWT-nyckel är testdata. Ingen uttömmande Git-historik-/hemlighetsskanning har genomförts. |
| Publik driftsättning | Uppfyllt för tillgänglighet och kontrollerade API-funktioner | [Render](https://service-advice-app.onrender.com/) gav 200 för HTML, JS, CSS och /api/health. Tre rollinloggningar fungerar. Hela skrivflödet har inte utförts på nytt i drift under denna kontroll. |
| README: konton, korrekt lokal körning och alla leveranslänkar | Delvis | Konton finns. Render- och demovideolänk saknas. Status om CI/drift är inaktuell. Frontendkommandona i backend/README.md pekar på fel katalog efter flytten till projektroten. |
| Repo taggat v1.0 | Saknas | GitHubs tags-endpoint returnerade en tom lista. Ingen release fanns heller; en release är dock inte i sig ett kurskrav utöver taggen. |
| Demovideo högst fem minuter, alla roller och minst ett nekat missbruk | Ej redovisat | Ingen videofil eller demovideolänk hittades i granskade leveransdokument. En eventuell video utanför repot har inte tillhandahållits. |
| Samma faktiska leveranslänkar i DOJO och Learnpoint | Ej verifierat | Dessa inloggade inlämningar har inte kontrollerats. |

## De 14 Must-storiesen

”Kod + CI” nedan betyder att implementationen och relevant automatisk verifiering finns. Det innebär inte att varje acceptanskriterium har provats manuellt i Render eller att PR-/leveranskraven är klara.

| Story / issue | Funktion | Bedömning |
| --- | --- | --- |
| US-1.1 / #4 | Inloggning | Kod + CI; driftinloggning provad. Utgången JWT valideras i kod, men testet för saknad/förfalskad token är inte ett uttryckligt utgångstest. |
| US-1.2 / #5 | Skicka råd till härledd mottagare | Kod + CI; tom ogiltig begäran i drift gav 400 utan ny post. |
| US-1.3 / #6 | Analytikern ser alla råd/status | Kod + CI; global lista läst i drift. |
| US-1.4 / #7 | Prioritet och kalenderfrist | Kod + CI; 14/7/3 dagar. Issues checklist-/länkformat behöver rättas. |
| US-1.5 / #47 | Återkalla före tilldelning | Kod + CI; Cancelled-post finns i drift. |
| US-2.1 / #8 | Chefens råd och motorer | Kod + CI; Norr/Söder läste endast egna motorer/råd i drift. |
| US-2.2 / #9 | Tilldela egen aktiv tekniker | Kod + CI; främmande/inaktiv tilldelning nekas i testerna. |
| US-2.3 / #10 | Omtilldela i Assigned | Kod + CI; ny starträtt och bevarad deadline verifieras automatiskt. |
| US-2.4 / #11 | Teknikern läser öppna råd och startar eget | **Delvis i drift:** egna råd/startregler finns, men AK-2.4.1 uppfylls inte med tom TechnicianOpenStatuses. |
| US-3.1 / #12 | Strukturerad rapport och manuell tid | Kod + CI; befintlig driftåterrapport innehåller båda utfallen och 45 manuella arbetsminuter. Driftens minimum 1 minut behöver dokumenteras som beslut. |
| US-3.2 / #13 | Läsa återrapporter | Kod + CI; befintlig rapport läst i drift. |
| US-3.3 / #14 | Svarsfrekvens/träffsäkerhet | **Delvis:** korrekta driftmått returneras men AK-3.3.3 kräver dessutom dataset och faktiska resultat i README; det saknas. |
| US-3.4 / #15 | Aktör och tid i grundhistorik | Kod + CI; befintliga händelser lästa i drift. |
| US-3.5 / #52 | Avsluta efter rapport/läsbekräftelse | Kod + CI; Closed-poster med spårbara tider finns i drift. |

Oimplementerade Should/Could-funktioner, exempelvis redigering, motorflytt, omtilldelning under InProgress och annan faktisk rapportör, räknas inte automatiskt som G-luckor. Deras avgränsning ska framgå ärligt. Samtliga stories saknar dock den föreskrivna stängande PR-kopplingen.

## Faktiska observationer i Render

Ögonblicksbild 12 december cirka 23:31–23:33 svensk tid; data kan därefter ändras av andra demoanvändare.

| Kontroll | Faktiskt svar |
| --- | --- |
| GET / samt refererade JS/CSS-filer; GET /api/health | 200 |
| GET /api/advice utan token | 401 |
| Inloggning analyst.demo, manager.north och tech.north | 200 och korrekt serverroll; även manager.south och tech2.north fungerade |
| Chef/tekniker skapar råd eller läser analytikermått | 403 |
| Analytiker försöker tilldela råd | 403 |
| Chef/tekniker läser främmande råd, rapport och historik | 404; provat i båda återförsäljarriktningarna för chef samt för två Norr-tekniker |
| Analytikerns globala lista | 6 råd: 4 Closed, 1 Reported, 1 Cancelled |
| Chef Norr / chef Söder | 4 / 2 råd och vardera 2 motorer |
| GET /api/options | Europe/Stockholm; minsta arbetstid 1 minut; AllTime; återkallade exkluderas; **technicianOpenStatuses = []** |
| GET /api/metrics | Svarsfrekvens **5/5 = 100 %**; träffsäkerhet **3/5 = 60 %**; mål 95 % |

Detta är faktiska mätningar på syntetiska demoposter, inte effekter på en riktig verksamhet eller bevisad diagnostisk träffsäkerhet. Driftens period-, återkallnings-, tidszons- och minutvärden är observerad konfiguration; de får inte beskrivas som nya kundsvar utan belägg.

## VG: tilläggskriterier

| VG-krav | Status | Kvarstår |
| --- | --- | --- |
| Docker och docker compose | Delvis | Dockerfile finns och [Docker CI #49006674789](https://github.com/NazarOps/ServiceAdviceManagement/actions/runs/49006674789) är grön. Ingen compose-fil är spårad. |
| CD till drift direkt från GitHub Actions | Saknas i workflows | Docker-jobbet bygger med `push: false`. Inget deployjobb eller Render-hook finns. Eventuell automatisk deploy i Render motsvarar inte i sig Actions-CD. Render-kontots inställningar har inte inspekterats. |
| Två verkligt uppmätta mätresultat i README | Delvis | Resultaten kan mätas och har uppmätts ovan, men dataset, avgränsning och resultat är inte redovisade i README. Detta är också ett eget Must-kriterium, AK-3.3.3. |
| Roterande refresh tokens eller tak för inloggningsförsök | Saknas i kod | Login verifierar lösenord och utfärdar 15-minuters access-token. Ingen refresh-tokenhantering eller inloggningsbegränsning finns. Ingen belastnings-/bruteforcekontroll har gjorts mot drift. |
| Studentens egen curl-genomgång av driften, fynd och rättningar | Saknas som färdig redovisning | [säkerhet.md](säkerhet.md) har mallar och tidigare lokala kontroller, inte den färdiga egna driftgenomgången. Den här agentens API-kontroller via Python/HTTPS är separat underlag. |
| Egen reflektion om beslut, kundsvar, avvägningar och nästa version | Saknas som färdig text | [reflektion.md](reflektion.md) är fortfarande ett reflektionsunderlag. Studenten behöver själv skriva den. |
| Varje story till mergad PR och verkligt löpande boardflöde | Inte uppfyllt i tillgänglig spårning | Ingen av de 23 storiesen har en stängande PR-koppling. Det går inte att skapa en sann tidigare arbetsprocess genom att flytta kort eller skapa tomma PR:er nu. |

## Konkreta rättningar att prioritera

1. **G: slutför teknikerns läspolicy.** Fatta/dokumentera beslut om O13 och konfigurera godkända öppna statusar i Render. `AdviceAccess.Visible` använder arrayen direkt; tom lista ger bara aktuell tilldelning. Testkonfigurationen innehåller Sent/Assigned/InProgress, men dessa är uttryckligen testvärden och har inte godkänts som produktionsbeslut i underlaget. Kontrollera efter ändring både legitim läsning och nekad start/rapport på kollegans råd. Berör #11, #17.
2. **G: slutför README och mätredovisningen.** Lägg in Render, grön CI, aktuella driftvärden, faktisk demoavgränsning och resultat. 100 % och 60 % är denna tidsbundna mätning, medan 95 % är målet. Låt studenten bekräfta beslutsursprunget för O9/O15/O16. Berör #14, #28, #35.
3. **G: rätta körkommandona.** Från `backend/` ska `cd frontend` vara `cd ../frontend` och `npm --prefix ./frontend run build` vara `npm --prefix ../frontend run build`. Kontrollera motsvarande screenshot-sökvägar efter frontendflytten. `backend/frontend` finns inte. Berör #26.
4. **G: färdigställ leverans.** Efter granskning av slutversionen: tagg v1.0, videolänk med högst fem minuter, riktiga Del B-boardbilder och samma slutliga länkar i båda kurskanalerna. Aktuellt Del A-besked behöver styrkas. Berör #29, #30.
5. **G/VG: redovisa faktisk storyspårning.** Koppla verifierbart genomfört arbete till riktiga commits/PR:er och rätta statusar/kriterier efter saklig kontroll. Förklara tidigare processavvikelse; fabricera inga granskningar eller tidigare kortförflyttningar. Rätta särskilt #7:s HTML-checklista och use case-länk. Berör #7, #30.
6. **VG: bygg saknade tillägg** enligt öppna #31–#35: compose, Actions-CD, inloggningsbegränsning eller roterande refresh tokens samt studentens egna säkerhetsgenomgång/reflektion.

Övriga konkreta dokumentationsfynd:

- [README.md](../README.md), raderna 21 och 166, och [backend/README.md](../backend/README.md), raderna 131–145, säger fortfarande att CI/drift inte verifierats. Det motsägs av faktiska resultat ovan.
- [säkerhet.md](säkerhet.md), rad 72, länkar till `../backend/frontend/tests/browser/workflow.spec.js`. Filen ligger i `../frontend/tests/browser/workflow.spec.js`. Det var den enda saknade lokala Markdown-filvägen i den utförda länkkontrollen; fragment och externa länkar har inte validerats uttömmande.
- Teknikplanens UC-2-kontrakt säger 404 för okänd motor, medan CreateAdviceHandler ger 400 med fältfel. Harmoniera dokumentation och avsedd validering; storyns AK-1.2.2 kräver nekande men låser inte den statuskoden.
- Flera nyare commitmeddelanden saknar issuehänvisning, i strid med repo-regeln. Ändra inte publicerad historik för att ge sken av en annan process; använd korrekt hänvisning framåt.

## Slutsats och begränsningar

Det finns starkt tekniskt underlag för stora delar av G: lager/CQRS, databas, React, tre roller, missbrukstester, grön CI och tillgänglig Render-drift. **En grön CI innebär ändå inte att alla Must- och leveranskrav är klara.** Framför allt återstår AK-2.4.1 i drift, AK-3.3.3 i README, tagg/video och verifierbar storyprocess. VG är ännu inte färdigt.

Inga applikationsändringar, commits, pushar, Project-förflyttningar eller kundkontakter har utförts. Granskningen fastställer inte lärarens betyg, äktheten hos senare Learnpoint-svar eller studentens egen arbetsinsats. Säkerhetskontrollerna är avgränsade funktionstester, inte en fullständig säkerhetsrevision.

## Uppföljning: manuella issue-stängningar efter studentens begäran

Efter den ursprungliga granskningen begärde studenten att uppfyllda issues skulle stängas. Följande **18 issues** stängdes manuellt som completed med kod-/CI-underlag och verifierade acceptanskriterier: #4, #5, #6, #7, #8, #9, #12, #13, #15, #16, #18, #19, #20, #47, #52, #68, #69, #70.

Det omfattar 11 Must-stories, fyra missbruksberättelser och tre strukturuppgifter. De tre kvarstående Must-storiesen är #10, #11 och #14. Vid omläsningen av #10 upptäcktes att även AK-2.3.1 uttryckligen kräver den tidigare teknikerns läsrätt efter omtilldelning. Den ursprungliga tabellens bedömning ”kod + CI” för #10 räcker därför inte för full driftuppfyllelse med tom TechnicianOpenStatuses. #17 kvarstår av samma läspolicyskäl.

#7:s issue-format och use case-länkar rättades i samband med stängningen. Den tidigare HTML-checklistan ersattes med det befintliga Markdown-storyunderlaget och absoluta GitHub-länkar. Stängningsbeskrivningarna anger verifieringens faktiska omfattning; de utger inte kodgranskning för att vara nya separata drifttester.

**Manuell stängning skapar ingen stängande story-PR.** Den ursprungliga granskningens PR-fynd kvarstår i #30. Uppgifterna ovan är aktuellt administrativt läge; de ursprungliga tabellerna beskriver läget före dessa stängningar. Ingen PR, commit eller publicerad historik har ändrats.
