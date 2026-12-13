# Reflektion – Del B

**Projekt:** ServiceAdviceManagement  
**Datum:** 2026-12-13  
**Ambitionsnivå:** VG  
**Relaterade issues:** #35 (VG5), #14 (US-3.3)

## 1. Viktigaste designbesluten

### Clean Architecture

Jag valde Clean Architecture eftersom jag ville tillämpa Separation of Concerns, vilket också är en arkitekturprincip som vi har arbetat med under utbildningen.

Jag bedömde även Vertical Slice Architecture som ett möjligt alternativ, men eftersom applikationen innehåller tydliga verksamhetsregler, behörighetsgränser och statusövergångar valde jag att strukturera applikationen med separata lager.

En nackdel med Clean Architecture är att den kräver mer arbete vid projektets uppstart. Flera projekt, beroenden och ansvarsområden behöver definieras innan implementationen kan påbörjas. Jag anser däremot att denna struktur är motiverad när applikationen har en tydlig domän med komplexa affärsregler.

Genom att separera ansvarsområdena i olika lager minskar kopplingen mellan verksamhetslogiken och tekniska implementationer, vilket underlättar testning, underhåll och framtida vidareutveckling.

Backendapplikationen är uppdelad i fyra projekt:

- **Domain** – domänmodeller och verksamhetens grundläggande begrepp.
- **Application** – användningsfall, verksamhetsregler och applikationslogik.
- **Infrastructure** – dataåtkomst och tekniska implementationer.
- **API** – endpoints, autentisering och kommunikation med klienten.

Arkitekturen beskrivs mer detaljerat i [backendens arkitekturdokumentation](../backend/ARCHITECTURE.md).

### CQRS

Jag valde CQRS som ytterligare ett sätt att tillämpa Separation of Concerns. Genom att separera operationer som förändrar systemets tillstånd från operationer som hämtar information blir koden mer organiserad och lättare att navigera.

Detta är särskilt användbart i en applikation där exempelvis skapande, tilldelning, omtilldelning och återrapportering av serviceråd har olika verksamhetsregler.

Uppdelningen gör det också lättare att identifiera vilken del av applikationen som ansvarar för en specifik operation.

### Docker

Jag valde att containerisera applikationen med Docker för att minska problemen som kan uppstå när en applikation körs i olika miljöer.

En Docker-avbildning paketerar applikationen tillsammans med dess nödvändiga beroenden och körmiljö. Det innebär att andra utvecklare kan köra applikationen utan att manuellt behöva installera och konfigurera samtliga tekniska beroenden.

Miljöspecifika inställningar, såsom databasanslutningar och autentiseringsnycklar, behöver fortfarande konfigureras separat.

Containeriseringen bidrar därmed till en mer reproducerbar körmiljö och förenklar driftsättningen.

Docker-konfigurationen finns i [backend/Dockerfile](../backend/Dockerfile). Relaterat arbete finns i [PR #71](https://github.com/NazarOps/ServiceAdviceManagement/pull/71).

### Verksamhetsregler

Utöver de tekniska arkitekturbesluten har jag fattat egna designbeslut för att komplettera kundens krav.

| Beslut | Motiv | Referens |
| --- | --- | --- |
| Tre roller med separata datagränser | Begränsa åtkomsten utifrån användarens ansvar och organisation. | F1, K1–K4 |
| Mottagare härleds från vald motor | Minska risken att serviceråd skickas till fel återförsäljare. | D5 |
| Statusen InProgress före återrapportering | Tydliggöra när en tekniker har påbörjat en kontroll. | D7 |
| Manuellt val av förfallodatum | Ge analytikern flexibilitet samtidigt som backend säkerställer att tidsgränserna följs. | D8, D15 |
| Separata InspectionOutcome och ResolutionOutcome | Skilja mellan en bekräftad avvikelse och ett åtgärdat problem. | D10 |
| Händelsehistorik | Skapa spårbarhet genom att dokumentera vem som genomförde en operation och när. | K17, D13 |
| Separat registrering av faktisk arbetstid | Skilja teknikerns faktiska arbetstid från ärendets totala genomloppstid. | D16 |
| Svarsfrekvens och träffsäkerhet | Möjliggöra uppföljning av återkoppling och bekräftade avvikelser. | D14, D17, D21 |

Jag valde att behålla statusen InProgress eftersom ett tilldelat serviceråd inte nödvändigtvis innebär att arbetet har påbörjats. Ur användarens perspektiv anser jag att det är viktigt att kunna skilja mellan dessa situationer.

Jag valde även att separera kontrollutfallet från åtgärdsresultatet eftersom en bekräftad avvikelse inte automatiskt innebär att problemet har åtgärdats. Genom att hålla dessa uppgifter separata blir rapporten tydligare och verksamhetsmåtten lättare att definiera.

De dokumenterade verksamhetsreglerna och designbesluten finns i [den tekniska planen](06-teknisk-plan.md) och [kundfrågor och beslut](02-kundfrågor.md).

## 2. Kundens påverkan

### Från antaganden till tydliga verksamhetskrav

Innan jag fick svar på mina kundfrågor var det svårt att avgöra hur systemet skulle bete sig i olika situationer. Jag behövde därför utgå från egna antaganden och min egen bedömning av verksamhetens behov.

Efter att jag mottagit kundens svar den 7 december 2026 fick jag en tydligare bild av vilka affärsregler som behövde implementeras. Det gjorde att jag kunde fatta mer välgrundade beslut istället för att gissa vad kunden förväntade sig av systemet.

### Nya krav och förändringar

Ett konkret exempel på kundens påverkan var hanteringen av prioritet och förfallodatum.

I den ursprungliga planeringen klassificerades prioritet som Could, medan tidsfrister låg utanför första versionens scope. Efter kundens svar på F5 ändrades prioritet till Must och förfallodatum blev obligatoriskt enligt K9–K10.

Kundens krav på att högprioriterade serviceråd ska vara klara inom tre dagar påverkade därför både systemets verksamhetslogik och användargränssnitt.

Jag kompletterade detta med egna designbeslut där låg prioritet motsvarar högst 14 kalenderdagar och medelhög prioritet motsvarar högst sju kalenderdagar.

| Prioritet | Tidsgräns | Beslutsgrund |
| --- | ---: | --- |
| Låg | 14 kalenderdagar | Eget designbeslut, D15 |
| Medel | 7 kalenderdagar | Eget designbeslut, D15 |
| Hög | 3 kalenderdagar | Kundkrav K10, preciserat i D15 |

Mina egna kompletterande beslut om manuellt val av förfallodatum och tillåtna tidsgränser dokumenteras i D8 och D15.

Detta är ett exempel på hur kundens återkoppling förändrade min ursprungliga planering och hur jag kompletterade ett bekräftat krav med egna designbeslut.

### Övrig påverkan på systemet

| Kundfråga | Påverkan på systemet |
| --- | --- |
| F1 | Bekräftade en roll per användare samt roll- och organisationsbaserad dataåtkomst. |
| F2 | Servicerådets datamodell utökades med bland annat typ, prioritet och förfallodatum. |
| F3 | Bekräftade att varje motor tillhör exakt en återförsäljare. |
| F4 | Fastställde huvudflödet och ansvarig roll för respektive statusövergång. Jag kompletterade flödet med InProgress enligt D7. |
| F5 | Prioritet ändrades från Could till Must och förfallodatum blev obligatoriskt. |
| F6 | Omtilldelning före start ändrades från Should till Must. Rapportering av en kontroll som inte kunde utföras blev obligatorisk. |
| F7 | Analytikern ska läsa rapporten och avsluta ärendet. Rapporteringen avslutar inte längre ärendet automatiskt. |
| F8 | Återkallning före tilldelning och förbud mot återöppning av avslutade råd fastställdes. |
| F9 | Grundläggande händelsehistorik bekräftades som ett obligatoriskt krav. |
| F10 | Uppföljning av träffsäkerhet och verksamhetens mål om återkoppling på nästan alla serviceråd förtydligades. |

Samtliga kundsvar och deras påverkan finns dokumenterade i [kundfrågor och beslut](02-kundfrågor.md).

### Hantering av obesvarade verksamhetsfrågor

För de verksamhetsfrågor som förblev obesvarade försökte jag sätta mig in i både kundens och användarnas perspektiv för att bedöma vilka lösningar som kunde vara lämpliga.

I verkliga utvecklingsprojekt kan det vara nödvändigt att fatta preliminära beslut när fullständiga krav saknas och sedan justera lösningen när ytterligare information blir tillgänglig.

Jag har därför dokumenterat mina egna beslut separat från kundens bekräftade krav. Vissa obesvarade verksamhetsregler har gjorts konfigurerbara för att möjliggöra framtida justeringar utan att de behöver betraktas som slutgiltiga kundbeslut.

Exempel på sådana regler är mätperiod, hantering av återkallade serviceråd, öppna statusar för tekniker och minsta tillåtna arbetstid.

### Betydelsen av kunddialogen

Kunddialogen hjälpte mig att förstå verksamhetsproblemet bättre och undvika överdriven teknisk komplexitet, så kallad overengineering.

Istället för att implementera funktionalitet utifrån vad jag själv trodde kunde vara användbart kunde jag fokusera på de funktionella och icke-funktionella krav som var relevanta för verksamheten.

En viktig lärdom är att en tekniskt avancerad lösning inte nödvändigtvis är en bättre lösning om den inte motsvarar kundens faktiska behov.

## 3. Avvägningar och prioriteringar

### MoSCoW och projektets omfattning

Jag anser att MoSCoW är en bra metod för att strukturera och prioritera arbetet. Metoden gör det lättare att skilja mellan obligatorisk funktionalitet och funktionalitet som tillför ytterligare värde men som inte är nödvändig för systemets grundläggande användbarhet.

Jag valde att prioritera samtliga Must-stories eftersom dessa representerar systemets obligatoriska krav. Should- och Could-stories är också värdefulla, men om tiden inte räcker till kan dessa lämnas till en senare version utan att systemets grundläggande verksamhetsflöde försvinner.

Ett konkret exempel är [US-2.5 – Omtilldela under pågående kontroll](https://github.com/NazarOps/ServiceAdviceManagement/issues/51).

Jag hade tidigare fattat designbeslut D9 om att även tillåta omtilldelning under pågående kontroll, eftersom en tekniker exempelvis kan bli sjuk eller av andra anledningar inte kunna slutföra uppgiften.

Denna funktion är däremot klassificerad som Should och har därför inte prioriterats framför leveransen av samtliga Must-krav.

Konsekvensen är att återförsäljarchefen i den nuvarande versionen kan omtilldela serviceråd före start, men inte efter att teknikern har påbörjat kontrollen.

Detta är en medveten avgränsning av den nuvarande versionen och en funktion som kan vidareutvecklas senare.

### Säkerhet

Vid implementationen av säkerheten utgick jag från de principer och tekniker som vi har arbetat med under utbildningen.

Jag valde att använda JWT med kort giltighetstid, rollbaserad auktorisering och begränsning av API-endpoints utifrån användarens behörighet.

Utöver rollbaserad auktorisering begränsas åtkomsten till verksamhetsdata utifrån användarens organisation. En återförsäljarchef ska exempelvis inte kunna komma åt en annan återförsäljares serviceråd enbart genom att känna till rådets identifierare.

Genom att separera applikationens ansvarsområden i olika lager ville jag även skapa en tydligare struktur för verksamhetsregler och behörighetskontroller.

Säkerhetsrelaterade beslut och avgränsningar finns dokumenterade i [säkerhetsdokumentationen](säkerhet.md).

### Val av driftsättningsplattform

Jag övervägde att driftsätta applikationen på en egen VPS eftersom jag redan hyr en server med Ubuntu.

En sådan driftsättning hade gett mig möjlighet att utveckla mina kunskaper inom Linux, serverkonfiguration och manuell driftsättning. Samtidigt hade det krävt ytterligare tid för konfiguration och verifiering av driftmiljön.

Med hänsyn till projektets deadline valde jag därför Render, som erbjuder en enklare process för driftsättning av containeriserade applikationer.

Detta var en medveten avvägning mellan mitt eget tekniska lärande och möjligheten att leverera en fungerande applikation inom den tillgängliga tiden.

### Tekniska förbättringsmöjligheter

Om jag hade haft mer tid skulle jag gärna ha driftsatt applikationen på min egen VPS för att få mer praktisk erfarenhet av Linux och manuell driftsättning.

Jag skulle även vilja undersöka om Repository Pattern hade kunnat bidra till en tydligare abstraktion av dataåtkomsten.

Applikationen har redan en abstraktion genom IStore. Separata repositories skulle därför behöva motiveras av konkreta behov och inte införas enbart för att följa ett designmönster.

Nyttan behöver vägas mot den ytterligare komplexitet som sådana abstraktioner medför, särskilt eftersom EF Core redan erbjuder flera motsvarande funktioner.

## 4. Verifiering och problemlösning

### Automatiserade och manuella tester

Jag anser att automatiserade tester är mycket användbara för att verifiera systemets implementation. De gör det möjligt att upprepa samma tester vid förändringar i koden utan att manuellt behöva kontrollera varje enskild funktion.

Manuella tester är samtidigt ett viktigt komplement, särskilt när hela verksamhetsflöden och systemets beteende ur användarens perspektiv behöver verifieras.

Eftersom applikationen innehåller tydliga affärsregler och begränsningar för statusövergångar är det viktigt att testa både tillåtna och otillåtna operationer.

Den 13 december 2026 körde jag projektets 30 enhetstester med följande resultat:

| Testresultat | Antal |
| --- | ---: |
| Totalt antal enhetstester | 30 |
| Godkända | 30 |
| Misslyckade | 0 |
| Överhoppade | 0 |

Utöver dessa genomförde jag manuella funktionstester i den driftsatta miljön.

Godkända tester innebär däremot inte att systemet är helt felfritt. De visar att systemet uppfyller de beteenden och förutsättningar som omfattas av respektive test.

### Felsökning vid driftsättning

Under driftsättningen på Render uppstod flera tekniska problem.

| Problem | Åtgärd |
| --- | --- |
| Felaktiga filsökvägar i Docker och GitHub Actions | Uppdaterade sökvägar och byggkonfiguration efter förändringar i projektstrukturen. |
| Saknad eller otillräcklig JWT-konfiguration | Konfigurerade en giltig signeringsnyckel i driftmiljön. |
| Felaktig anslutningssträng till PostgreSQL | Uppdaterade anslutningssträngen för den driftsatta databasen. |
| Databasmigreringar hade inte körts | Aktiverade migreringar vid applikationens uppstart. |
| Demodata saknades i driftmiljön | Aktiverade initialisering av demodata. |
| Felaktiga konfigurationsvärden för verksamhetsregler | Korrigerade bland annat skiftlägeskänsliga statusvärden för teknikerns synlighet. |

Arbetet med dessa problem har gjort mig mer uppmärksam på vikten av att kontrollera filsökvägar, applikationskonfiguration och miljövariabler.

Även mindre skillnader i konfigurationen kan påverka systemets funktionalitet. Det är därför viktigt att kontrollera bland annat databasanslutningar, JWT-utfärdare, signeringsnycklar och vilka inställningar som används i respektive miljö.

Efter korrigeringarna kunde jag logga in och genomföra verksamhetsflöden i den driftsatta applikationen.

### Verifiering av säkerhet i backend

Jag anser att säkerheten inte får vara beroende av klientens implementation. Även om användargränssnittet döljer funktioner som användaren saknar behörighet till kan användaren fortfarande försöka anropa API:et direkt.

Därför genomförde jag manuella API-tester med hjälp av webbläsarens utvecklarverktyg.

Bland annat verifierades följande situationer:

| Testscenario | Observerat resultat |
| --- | --- |
| API-anrop utan giltig JWT | HTTP 401 Unauthorized |
| Försök att läsa otillgängliga rapporter och händelser | HTTP 404 Not Found |
| Försök att starta ett serviceråd som är tilldelat en annan tekniker | HTTP 403 Forbidden |
| Försök att avsluta ett serviceråd utan analytikerbehörighet | HTTP 403 Forbidden |
| Försök att omtilldela ett serviceråd efter att kontrollen har påbörjats | HTTP 409 Conflict |
| Försök att förändra ett serviceråd med en inaktuell versionsidentifierare | HTTP 409 Conflict |
| Försök att starta en redan påbörjad kontroll | HTTP 409 Conflict |

Vid tester av otillåtna statusövergångar och inaktuella versionsidentifierare kontrollerade jag även att servicerådets tillstånd inte förändrades.

Dessa tester visade att backend kunde avvisa de testade otillåtna operationerna, oberoende av vilka funktioner som var tillgängliga i användargränssnittet.

Relaterade issues:

- [US-2.3 – Omtilldelning, #10](https://github.com/NazarOps/ServiceAdviceManagement/issues/10)
- [US-2.4 – Teknikerns åtkomst och start av kontroll, #11](https://github.com/NazarOps/ServiceAdviceManagement/issues/11)
- [US-3.3 – Uppföljning av verksamhetsmått, #14](https://github.com/NazarOps/ServiceAdviceManagement/issues/14)

### Förbättring av testprocessen

I framtida projekt skulle jag vilja lägga större vikt vid automatisering av mindre, återkommande tester.

Genom att automatisera fler kontroller av enskilda funktioner och verksamhetsregler skulle jag kunna minska behovet av repetitiva manuella tester och istället lägga mer tid på att verifiera komplexa verksamhetsflöden och användarupplevelsen.

### Reflektion kring arbetsprocessen

Den tidigare [kravgranskningen](08-kravgranskning.md) identifierade även en avvikelse från den planerade GitHub-processen.

Alla stories hade skapats före den incheckade implementationen, men arbetet hade inte genomförts med en separat branch och stängande PR för varje story.

Istället genomfördes delar av implementationen genom större gemensamma förändringar. Färdiga stories har därefter verifierats och stängts manuellt.

Detta innebär att spårbarheten mellan enskilda stories, commits och pull requests inte är lika tydlig som den ursprungliga arbetsprocessen föreskrev.

I framtida projekt skulle jag vilja dela upp implementationen i mindre förändringar och koppla varje pull request tydligare till respektive issue.

## 5. Reflektion kring verksamhetsmåtten

### Svarsfrekvensens betydelse

Jag anser att återkoppling är viktig eftersom tid är en betydelsefull resurs för verksamheten. Uteblivna svar kan skapa osäkerhet och försvåra analytikerns fortsatta arbete.

Genom att mäta svarsfrekvensen får analytikern en tydligare bild av hur stor andel av de skickade serviceråden som har fått återkoppling.

Svarsfrekvensen visar däremot inte hur snabbt återkopplingen har kommit. För att kunna följa detta skulle systemet behöva kompletteras med ett separat mätvärde för svarstid.

### Träffsäkerhetens betydelse

Genom att följa träffsäkerheten kan analytikern se hur stor andel av samtliga återrapporter som innehåller bekräftade avvikelser.

Detta ger analytikern ett underlag för att följa upp sina bedömningar och identifiera eventuella förbättringsmöjligheter över tid.

Mätvärdet ska däremot inte betraktas som ett fullständigt mått på diagnostisk träffsäkerhet.

Definitionen av träffsäkerhet dokumenteras i D14 och kompletterar kundkrav K18 från F10.

### Val av målvärde

Jag valde 95 procent som målvärde för svarsfrekvensen eftersom jag anser att det är ett rimligt mål som samtidigt tillåter vissa avvikelser.

Ett målvärde på 100 procent skulle innebära att samtliga serviceråd som ingår i beräkningen måste få återkoppling för att målet ska uppnås.

Kunden uttryckte i F10 att verksamhetens mål är att få återkoppling på nästan alla serviceråd, vilket dokumenteras i K19.

Det specifika målvärdet på 95 procent är däremot mitt eget designbeslut D17 och inte ett bekräftat kundkrav.

### Faktiska resultat

Vid verifieringen av den driftsatta demomiljön den 12–13 december 2026 uppmättes följande resultat:

| Mätvärde | Resultat |
| --- | ---: |
| Totalt antal serviceråd | 10 |
| Återkallade serviceråd | 1 |
| Serviceråd som ingår i svarsfrekvensens nämnare | 9 |
| Serviceråd med rapport | 5 |
| Bekräftade avvikelser | 3 |
| Svarsfrekvens | 55,6 % |
| Träffsäkerhet | 60 % |
| Målvärde för svarsfrekvens | 95 % |

**Beräkning av svarsfrekvens:**

5 / 9 × 100 ≈ 55,6 %

**Beräkning av träffsäkerhet:**

3 / 5 × 100 = 60 %

Mätperioden omfattade all tid och samtliga analytikers serviceråd. Återkallade serviceråd exkluderades från svarsfrekvensens nämnare enligt den konfiguration som valdes för demomiljön.

Dessa avgränsningar är preliminära demobeslut och inte bekräftade kundkrav.

Resultaten överensstämde med de manuella beräkningarna. Två olika analytikerkonton visade samma resultat.

Gränsfall verifierades även genom simulerade API-svar i webbläsaren för att kontrollera att användargränssnittet skiljer mellan ett faktiskt nollvärde och ett mätvärde som saknar beräkningsunderlag.

| Testfall | Förväntat och observerat resultat |
| --- | --- |
| 0 rapporter av 0 serviceråd | Ej mätbart |
| 0 bekräftade avvikelser av 0 rapporter | Ej mätbart |
| 0 rapporter av 10 serviceråd | 0 % |

Dataset, beräkningsmetoder, mätperiod, reproducerbarhet och begränsningar redovisas mer detaljerat i [projektets README](../README.md).

### Begränsningar och slutsatser

Eftersom projektet är en fiktiv inlämningsuppgift och endast använder påhittad data går det inte att dra några slutsatser om Volvo Pentas verkliga verksamhet utifrån dessa resultat.

Den uppmätta svarsfrekvensen på 55,6 procent ska inte heller betraktas som ett misslyckande att uppnå målvärdet på 95 procent. Datasetet skapades för att verifiera olika verksamhetsflöden och innehåller därför serviceråd i olika statusar.

Applikationen är dessutom en MVP, vilket innebär att fokus ligger på att leverera och verifiera den grundläggande funktionaliteten snarare än att skapa en komplett verksamhetslösning.

Demounderlaget skapades manuellt. Återskapande av hela datasetet från en tom databas har inte verifierats separat.

Gränsfallen i användargränssnittet verifierades med simulerade API-svar, inte genom att tömma den driftsatta databasen.

Två analytikerkonton visade samma statistik, men ett separat dataset där båda analytikerna har skapat egna serviceråd har inte verifierats.

Syftet med demomätningarna är därför att verifiera att systemet beräknar och presenterar verksamhetsmåtten enligt de dokumenterade reglerna, inte att påvisa en verklig verksamhetseffekt.

## 6. Nästa version

### Vidareutveckling av funktionalitet

Om projektet skulle vidareutvecklas efter inlämningen skulle jag prioritera följande funktioner:

- Automatiska påminnelser inför förfallodatum.
- Notiser vid tilldelning, statusförändringar och återrapportering av serviceråd.
- En mer detaljerad ändringshistorik som kompletterar den befintliga händelsehistoriken.

Påminnelser och notiser skulle kunna minska risken för att serviceråd glöms bort och därmed bidra till en högre svarsfrekvens.

En mer detaljerad ändringshistorik skulle även kunna förbättra spårbarheten genom att tydligare visa vilka uppgifter som har förändrats, när förändringen genomfördes och av vem.

Dessa funktioner är mina egna förslag på vidareutveckling och ska inte betraktas som bekräftade kundkrav.

### Säkerhet och robusthet

Om applikationen skulle användas i en verklig verksamhet skulle jag vilja utöka testtäckningen för att ytterligare verifiera systemets robusthet och säkerhet.

Jag skulle även vilja driftsätta applikationen på en egen VPS för att få större kontroll över driftmiljön och utveckla mina kunskaper inom Linux och serveradministration.

Detta skulle samtidigt innebära ett större ansvar för bland annat säkerhetsuppdateringar, nätverkskonfiguration, övervakning och säkerhetskopiering.

En egen VPS innebär inte automatiskt bättre säkerhet. Säkerheten är beroende av hur driftmiljön konfigureras och underhålls.

### Användargränssnitt och statistik

Jag är nöjd med det nuvarande användargränssnittet och anser att det uppfyller applikationens grundläggande behov.

I en framtida version skulle jag däremot vilja implementera mer visuell återkoppling och komplettera de numeriska verksamhetsmåtten med diagram och grafer.

Det skulle kunna göra det lättare för analytikern att identifiera förändringar i svarsfrekvens och träffsäkerhet över tid, förutsatt att systemet även stödjer statistik för olika tidsperioder.

### Teknisk vidareutveckling

Utöver en egen driftmiljö skulle jag vilja utvärdera användningen av Repository Pattern för att ytterligare abstrahera dataåtkomsten.

Jag ser däremot inget omedelbart behov av att förändra den övergripande arkitekturen. Framtida tekniska förändringar bör motiveras av konkreta behov snarare än att ytterligare komplexitet införs utan tydlig nytta.

## 7. Eget lärande och användning av AI

### Tekniskt lärande

Det mest intressanta tekniska området som jag har fått fördjupa mig i under projektet är Docker och containerisering.

Jag har sedan tidigare erfarenhet av bland annat SSH, curl och GitHub Actions, vilket är tekniker och verktyg som jag fick möjlighet att arbeta med under min första LIA-period.

Projektet har därför gett mig möjlighet att tillämpa mina tidigare kunskaper i ett självständigt utvecklingsprojekt och samtidigt utveckla min förståelse för containerisering och driftsättning av en fullstackapplikation.

### Användning av AI som utvecklingsverktyg

Under projektets gång har jag använt AI som ett stöd inom flera delar av utvecklingsprocessen:

- Nedbrytning av verksamhetsproblemet i mindre och mer hanterbara delar.
- Analys och förtydligande av krav.
- Planering och strukturering av utvecklingsarbetet.
- Dokumentation av förändringar och beslut.
- Stöd under utvecklingsarbetet.
- Felsökning och verifiering av systemets funktionalitet.
- Språklig bearbetning och strukturering av denna reflektion utifrån mina egna svar.

Arbetssättet bygger på de metoder som vi har arbetat med under utbildningen, där fokus ligger på problemlösning, förståelse av systemets beteende och effektiv användning av tillgängliga utvecklingsverktyg.

Jag har försett AI med uppgiftsunderlaget från Learnpoint samt den planering och dokumentation som togs fram under Del A. Dessa underlag har fungerat som ramar för det fortsatta arbetet.

AI har gjort det möjligt att effektivisera delar av utvecklingsprocessen. Det innebär däremot inte att behovet av kvalitetssäkring, teknisk förståelse och verifiering försvinner.

Min bedömning är att ett motsvarande projekt i en verklig verksamhet skulle kräva åtminstone flera veckors utvecklingsarbete, även med AI som stöd. Det finns alltid en risk att krav, gränsfall eller tekniska detaljer förbises när utvecklingen sker under tidspress.

### Granskning och eget ansvar

Jag upplevde inte några större meningsskiljaktigheter med AI:s förslag under Del B eftersom arbetet huvudsakligen utgick från det befintliga uppgiftsunderlaget och den dokumenterade planeringen från Del A.

Under Del A diskuterade jag däremot olika lösningsförslag med AI och fattade egna beslut om bland annat statusmodellen, förfallodatum, omtilldelning och rapportmodellen.

Det innebär inte att AI:s resultat automatiskt kan betraktas som korrekt. Systemets beteende har därför verifierats genom automatiserade tester, manuella funktionstester och direkta API-anrop.

AI-användningen dokumenteras separat i [projektets AI-logg](AI-log.md).

Denna reflektion bygger på mina egna motiveringar, erfarenheter och svar på reflektionsfrågor. AI har använts för att strukturera, formulera och tekniskt förtydliga innehållet.

### Självständig teknisk förståelse

Jag känner mig framför allt trygg med att förklara hur backendapplikationen är uppbyggd och hur API-klienten kommunicerar med backend.

Jag kan motivera den övergripande arkitekturen, separationen av ansvarsområden och hur applikationens olika delar samverkar.

För mig är det viktigt att inte enbart kunna leverera en fungerande applikation, utan även förstå hur den är uppbyggd och varför olika tekniska beslut har fattats.

### Förbättring av mitt arbetssätt

I framtida utvecklingsprojekt skulle jag vilja bli ännu bättre på att bryta ned större problem i mindre och tydligare arbetsuppgifter.

Även om detta kan uppfattas som en självklar metod anser jag att det är viktigt för att kunna behålla överblicken, minska risken för förbisedda detaljer och verifiera funktionaliteten stegvis.

Jag skulle även vilja avsätta mer tid för utveckling, testning och dokumentation för att undvika onödig stress inför en deadline.

En viktig lärdom från projektet är därför att effektiv utveckling inte enbart handlar om hur snabbt funktionalitet kan implementeras, utan även om att avsätta tillräckligt med tid för förståelse, verifiering och kvalitetssäkring.

## 8. Sammanfattande reflektion

Projektet har gett mig möjlighet att kombinera kunskaper från utbildningen och min tidigare LIA-period i ett sammanhängande fullstackprojekt.

Jag har arbetat med hela utvecklingsprocessen, från kravanalys, kunddialog och prioritering till arkitektur, implementation, testning, dokumentation och driftsättning.

Genom att prioritera obligatoriska krav framför ytterligare funktionalitet har jag kunnat fokusera på att leverera systemets grundläggande verksamhetsflöde inom projektets tidsram.

Projektet har även gett mig en bättre förståelse för betydelsen av tydliga verksamhetskrav, dokumenterade designbeslut och verifiering av systemets faktiska beteende.

Jag ser den nuvarande applikationen som en fungerande MVP för det fiktiva verksamhetsproblemet. Det finns flera möjligheter till vidareutveckling, men dessa behöver prioriteras utifrån framtida verksamhetsbehov, tekniska förutsättningar och tillgängliga resurser.

## 9. Historisk observation från Del A

Den 6 december 2026 dokumenterade jag följande observation:

> Kunden har ännu inte återkopplat på mina frågor. Därför har kundens svar hittills inte påverkat lösningen. Jag inväntar fortfarande svar.

Denna observation beskriver situationen före kundens återkoppling och är inte längre aktuell.

Den 7 december 2026 mottog jag svar på samtliga tio kundfrågor. Svarens påverkan på systemets utformning beskrivs i avsnitt 2 i denna reflektion samt i [kundfrågor och beslut](02-kundfrågor.md).

Den ursprungliga observationen bevaras för att dokumentera hur projektet har utvecklats mellan Del A och Del B.

## Relaterad dokumentation

- [Projektets README](../README.md)
- [Företaget och kundens problem](01-företaget.md)
- [Kundfrågor och beslut](02-kundfrågor.md)
- [Use cases](03-use-cases.md)
- [User stories](04-user-stories.md)
- [Teknisk plan](06-teknisk-plan.md)
- [GitHub Project-plan](07-github-project.md)
- [Kravgranskning](08-kravgranskning.md)
- [Säkerhetsdokumentation](säkerhet.md)
- [AI-logg](AI-log.md)
- [Backenddokumentation](../backend/README.md)
- [Backendarkitektur](../backend/ARCHITECTURE.md)
- [US-3.3 – Verksamhetsmått, issue #14](https://github.com/NazarOps/ServiceAdviceManagement/issues/14)
- [VG5 – Egen reflektion och faktiska mätresultat, issue #35](https://github.com/NazarOps/ServiceAdviceManagement/issues/35)