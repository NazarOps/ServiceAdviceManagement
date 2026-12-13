# ServiceAdviceManagement

Individuellt utbildningsprojekt i **Objektorienterad programmering, avancerad (NET25GB_OPAV)**. Ett fiktivt Volvo Penta-case: följ ett serviceråd från analytiker via återförsäljarchef till tekniker och tillbaka som återrapport.

**Företaget har inte beställt lösningen.** Ingen integration med företagets system eller riktiga motordata ingår. Ingen företagslogotyp används. Alla användare, verkstäder och motorer i lösningen ska vara påhittade.

Repo: [NazarOps/ServiceAdviceManagement](https://github.com/NazarOps/ServiceAdviceManagement).

Klickbar prototyp: [Öppna prototypen via GitHub Pages](https://nazarops.github.io/ServiceAdviceManagement/05-design/ServiceAdviceManagement-prototype.html).

## Status och underlag

Dokumentationen för Del A har uppdaterats den **7–8 december 2026** efter Sams kundsvar, mina fastställda designbeslut och lärarens återkoppling.

Planerat huvudflöde: Sent → Assigned → InProgress → Reported → Closed; återkallning Sent → Cancelled.

Rapporten skiljer kontrollutfall från åtgärdsresultat. Analytikern följer samtliga råd med svarsfrekvens och träffsäkerhet.

Kundanalysen, verksamhetskraven, user stories, GitHub Project och prototypen har granskats. Den klickbara prototypen är publicerad via GitHub Pages och jag har personligen klickat igenom huvudflödena för samtliga tre roller.

Applikationen är implementerad med .NET 10 Web API, Clean Architecture, CQRS, React, EF Core och PostgreSQL. Lösningen är containeriserad med Docker och publikt driftsatt på Render. Rollbaserade verksamhetsflöden, behörighetskontroller och statistiska beräkningar har verifierats genom automatiserade och manuella tester.

**[Öppna den driftsatta applikationen](https://service-advice-app.onrender.com/)**

Del A är godkänd. Återstående öppna verksamhetsfrågor hanteras genom uttryckliga demokonfigurationer och betraktas inte som bekräftade kundkrav.

Se [körinstruktioner och aktuella begränsningar](backend/README.md).

Fastställda egna preciseringar: Low 14, Medium 7 och High 3 kalenderdagar från Sent till Reported utan återställning vid tilldelning, omtilldelning eller start. Faktisk arbetstid anges manuellt i WorkDurationMinutes; systemtider registreras automatiskt. Mitt svarsmål är 95 %. High inom tre dagar är kundkrav; övriga preciseringar och målvärdet är mina beslut.

Underlag:

- [Kurscase: Volvo Penta](docs/underlag/case-volvo-penta.md): verksamhet, problem, roller, avgränsningar och dokumenterad kunddialog.
- [Inlämningsuppgift 1](docs/underlag/inlamningsuppgift-1.md): spelregler, tidsplan, leveranser, Project-krav och bedömning.

## Dokumentation

| Del | Innehåll |
| --- | --- |
| 1 | [Företag, intressenter, personas och scope](docs/01-företaget.md) |
| 2 | [Kundfrågor, svar och ändringslogg](docs/02-kundfrågor.md) |
| 3 | [Use case-diagram och användningsfall](docs/03-use-cases.md) |
| 4 | [User stories, acceptanskriterier och missbruksberättelser](docs/04-user-stories.md) |
| 5 | [Design och wireframes](docs/05-design/README.md) · [Klickbar prototyp – GitHub Pages](https://nazarops.github.io/ServiceAdviceManagement/05-design/ServiceAdviceManagement-prototype.html) |
| 6 | [Teknisk plan, API, behörigheter och mätvärden](docs/06-teknisk-plan.md) |
| 7 | [GitHub Project: plan och krav](docs/07-github-project.md) · [Board-underlag](docs/board/README.md) |
| Övrigt | [AI-logg](docs/AI-log.md) · [Säkerhet](docs/säkerhet.md) · [Reflektionsunderlag](docs/reflektion.md) |
| Arbetsregler | [Bidrag](CONTRIBUTING.md) · [Agentinstruktioner](AGENTS.md) |

## GitHub Project

[ServiceAdviceManagement – Volvo Penta](https://github.com/users/NazarOps/projects/12) används för planering, prioritering och uppföljning av projektets utveckling.

### Projektets innehåll vid Del A-granskningen

| Typ | Antal |
| --- | ---: |
| Epics | 3 |
| User stories | 23 |
| Missbruksberättelser | 5 |
| Uppgifter och avgränsningar | 16 |
| Driftärende | 1 |
| **Totalt** | **48** |

### MoSCoW-prioritering

| Prioritet | User stories |
| --- | ---: |
| Must | 14 |
| Should | 6 |
| Could | 3 |
| **Totalt** | **23** |

Elva nya stories har skapats som #47–#57 efter kundens svar. Befintliga issues och dokumentationens issue-länkar har uppdaterats.

[Alla issues](https://github.com/NazarOps/ServiceAdviceManagement/issues).

### Projektvyer

Följande vyer har granskats inför kompletteringen:

- Board – fem statuskolumner och 48 Project-objekt.
- Epics – gruppering efter epic samt Priority, Size, Role och Iteration.
- Roadmap – aktuell tidsplan för Del B.
- Must – 14 Must-stories grupperade efter epic.

Uppdaterade skärmdumpar finns i [board-underlaget](docs/board/README.md). Tidigare versioner bevaras i Git-historiken.

Automatiseringarnas konfiguration har granskats. Fullständig verifiering av samtliga issue-fält och automatiseringarnas faktiska beteende återstår. Uppföljning av automatiseringarna finns i [BUG-1, issue #37](https://github.com/NazarOps/ServiceAdviceManagement/issues/37).

Se även [ändringshistorik och kontrollmål](docs/07-github-project.md#externa-ändringar-att-godkänna).

## Klickbar prototyp

**[Öppna prototypen via GitHub Pages](https://nazarops.github.io/ServiceAdviceManagement/05-design/ServiceAdviceManagement-prototype.html)**

Prototypen använder diagrams.net-visaren och simulerar skärmbyten för samtliga tre roller.

Alternativt kan [HTML-filen](docs/05-design/ServiceAdviceManagement-prototype.html) laddas ner och öppnas i en webbläsare med internetanslutning.

### Personlig granskning

Den 8 december 2026 klickade jag personligen igenom huvudflödena för samtliga tre roller:

| Roll | Huvudflöde | Genomgånget |
| --- | --- | --- |
| Analytiker | Skapa, följa upp och avsluta serviceråd | Ja |
| Återförsäljarchef | Läsa och tilldela serviceråd | Ja |
| Tekniker | Påbörja kontroll och återrapportera | Ja |

Granskningen avser prototypens navigation och visuella verksamhetsflöden. Faktisk autentisering, behörighetskontroll, backendvalidering och datalagring verifieras under Del B.

[Designens README](docs/05-design/README.md#klickbar-prototyp) beskriver flöden och hur prototypens sidnummer motsvarar dokumentens vy-id:n.

Den uppdaterade [Markdown-skissen](docs/05-design/prototyp.md) har klickbara textflöden. Originalskissen är bevarad som historiskt underlag.

## Kontroll före Del A-inlämning

- [x] Jag har slutgranskat min analys, mina motiveringar och K-/D-hänvisningar.
- [x] Sams tillförda svar är införda ordagrant med datum och skilda från mina designbeslut.
- [x] Jag har godkänt stories och prioriteringar.
- [x] Jag har granskat teknikplanen och prototypen.
- [x] Prioritet och förfallodatum ingår i Must-kraven.
- [x] Prototypen är publicerad via GitHub Pages.
- [x] Jag har personligen klickat igenom huvudflödena för samtliga tre roller.
- [x] Befintliga issues har uppdaterats och elva nya stories har fått verkliga issue-länkar.
- [x] Samtliga 14 Must-stories visas i Must-vyn.
- [x] Uppdaterade boardbilder finns och Epics visar Iteration.
- [x] Automatiseringarnas konfiguration har granskats.
- [x] AI-loggen innehåller mina egna motiveringar och genomförda granskningspunkter.
- [ ] Samma faktiska inlämningslänkar har lämnats i både DOJO och Learnpoint för aktuell komplettering.

Tidigare leveranser och dokumentversioner bevaras i Git-historiken.

[Öppna verksamhetsfrågor](docs/02-kundfrågor.md#återstående-verksamhetsfrågor).

Del A är godkänd av läraren

## Tidsplan och inlämning

| Aktivitet | Deadline enligt uppgiften |
| --- | --- |
| Kundfrågor till Nemanja på Learnpoint, högst tio numrerade | 2 december 2026 kl. 23:59 |
| Kundsvar / följdfrågor live | 3 / 4 december |
| Del A: dokumentation, prototyp och GitHub Project | 6 december kl. 23:59 |
| Besked på Del A | 7 december |
| Komplettering vid Ej godkänd | 8 december kl. 23:59 |
| Del B: driftsatt lösning, tagg `v1.0`, Project och demovideo | 13 december kl. 23:59 |

Kundens svar mottogs den 7 december 2026.

Lämna samma länkar i både DOJO och Learnpoint. Ge Nemanja läsrättighet om repot är privat.

Vid Ej godkänd kompletteras Del A samtidigt som de delar av implementationen som är fastställda och inte påverkas av återstående frågor kan påbörjas enligt lärarens återkoppling.

## Köra och verifiera

[Körinstruktioner, konfiguration och demokonton](backend/README.md) beskriver både isolerat testläge utan PostgreSQL och vanlig lokal körning med PostgreSQL. Krav: stabilt .NET 10 SDK och Node.js 22; PostgreSQL tillkommer för vanlig applikationskörning.

Förberedda demokonton efter seed:

| Roll | Konto | Offentligt demolösenord |
| --- | --- | --- |
| Analytiker | `analyst.demo` | `Demo-Service-2026!` |
| Återförsäljarchef, Norr | `manager.north` | `Demo-Service-2026!` |
| Tekniker, Norr | `tech.north` | `Demo-Service-2026!` |

Fler påhittade konton och datagränser finns i körinstruktionerna. Återanvänd aldrig demolösenordet för riktiga konton.

Den 12 december 2026 passerade 30 enhetstestfall, 24 WebApplicationFactory-integrationstestfall, tre API-klienttester och två Chromium-tester lokalt. Backend, React och publiceringspaketet verifierades också. [Sju verkliga appbilder](backend/docs/screenshots/README.md) visar det syntetiska testflödet. Mätvärdena i bilderna är testdata, inte verksamhetsresultat.

[CI-konfigurationen](.github/workflows/ci.yml) bygger och testar vid PR, push till main och manuell start. Applikationen är containeriserad med Docker och driftsatt på Render med PostgreSQL. Manuella funktionstester har genomförts i den driftsatta miljön.

Öppna verksamhetsfrågor har inte slutligt fastställts av kunden. Den driftsatta demomiljön använder följande uttryckliga konfigurationsvärden:

| Verksamhetsregel | Demokonfiguration |
| --- | --- |
| Kalenderns tidszon | Europe/Stockholm |
| Minsta rapporterade arbetstid | 1 minut |
| Öppna statusar för tekniker | Sent, Assigned, InProgress |
| Återkallade råd ingår i svarsfrekvensen | Nej |
| Mätperiod | AllTime |

Dessa konfigurationsvärden möjliggör demonstration och verifiering av applikationens verksamhetsflöden men utgör inga nya kundbeslut.

Läs [teststrategin](docs/06-teknisk-plan.md#teststrategi), [faktiska lokala säkerhetskontroller](docs/säkerhet.md), [arbetsloggen](PROGRESS.md) och [AI-loggen](docs/AI-log.md).

## Verifiering av verksamhetsmått (US-3.3)

Den 12–13 december 2026 verifierades svarsfrekvens och träffsäkerhet manuellt i den publikt driftsatta applikationen på Render.

### Konfiguration och avgränsningar

Följande verksamhetsregler användes vid verifieringen:

| Regel | Konfigurerat värde |
| --- | --- |
| Mätperiod | AllTime |
| Återkallade råd ingår i svarsfrekvensens nämnare | Nej |
| Analytiker | Samtliga |
| Målvärde för svarsfrekvens | 95 % |
| Kalenderns tidszon | Europe/Stockholm |

Mätperioden, tidszonen och hanteringen av återkallade råd är valda demokonfigurationer, inte bekräftade kundkrav. Målvärdet på 95 % är studentens eget mål.

### Demounderlag

Följande syntetiska dataset användes vid verifieringen:

| Serviceråd | Motor | Status | Kontrollutfall |
| --- | --- | --- | --- |
| Test av synlighet Söder | DEMO-ENGINE-003 | Sent | – |
| Test av synlighet Norr | DEMO-ENGINE-001 | Assigned | – |
| Kontroll av smörjsystem | DEMO-ENGINE-001 | InProgress | – |
| Kontroll av bränslesystem | DEMO-ENGINE-001 | InProgress | – |
| tedwfewf | DEMO-ENGINE-001 | Closed | Confirmed |
| test | DEMO-ENGINE-001 | Reported | Confirmed |
| Misstänkt avvikelse i laddningssystemet | DEMO-ENGINE-004 | Closed | UnableToPerform |
| Misstänkt avvikelse i kylsystemet | DEMO-ENGINE-002 | Closed | UnableToPerform |
| Misstänkt slitage på bränslefilter | DEMO-ENGINE-003 | Cancelled | – |
| Avvikande oljetryck under drift | DEMO-ENGINE-001 | Closed | Confirmed |

Sammanställning av datasetet:

- Totalt antal serviceråd: 10.
- Återkallade serviceråd: 1.
- Serviceråd som ingår i svarsfrekvensens nämnare: 9.
- Serviceråd med återrapport: 5.
- Rapporter med bekräftad avvikelse: 3.
- Rapporter där kontrollen inte kunde utföras: 2.

Samtliga fem återrapporter granskades individuellt genom applikationens detaljvyer och händelsehistorik.

### Beräkning av svarsfrekvens

Svarsfrekvens = antal serviceråd med återrapport / antal skickade serviceråd × 100.

**5 / 9 × 100 ≈ 55,6 %**

Det återkallade servicerådet ingår inte i nämnaren enligt vald demokonfiguration.

### Beräkning av träffsäkerhet

Träffsäkerhet = antal rapporter med bekräftad avvikelse / totalt antal återrapporter × 100.

**3 / 5 × 100 = 60 %**

Samtliga kontrollutfall ingår i nämnaren, även UnableToPerform. Avslutade serviceråd med återrapport ingår också. Åtgärdsresultatet påverkar inte beräkningen.

### Faktiska verifieringsresultat

| Mätvärde | Manuellt beräknat | Applikationens resultat | Resultat |
| --- | ---: | ---: | --- |
| Svarsfrekvens | 55,6 % | 55,6 % | Godkänt |
| Träffsäkerhet | 60 % | 60 % | Godkänt |
| Totalt antal serviceråd | 10 | 10 | Godkänt |
| Målvärde | 95 % | 95 % | Godkänt |

Statistiken kontrollerades med två separata analytikerkonton, `analyst.demo` och `analyst2.demo`. Båda kontona visade identiska mätvärden och samma beräkningsunderlag.

### Verifiering av gränsfall

Backendens beräkningsregler och frontendens presentation granskades. Samtliga 30 enhetstester passerade vid lokal körning den 13 december 2026.

Frontendens hantering av saknat beräkningsunderlag verifierades med simulerade API-svar genom Local Overrides i webbläsarens utvecklarverktyg.

| Testfall | Förväntat resultat | Faktiskt resultat | Status |
| --- | --- | --- | --- |
| Svarsfrekvens 0/0 | Ej mätbart | Ej mätbart | Godkänt |
| Träffsäkerhet 0/0 | Ej mätbart | Ej mätbart | Godkänt |
| Svarsfrekvens 0/10 | 0 % | 0 % | Godkänt |
| Redovisning av underlag | Täljare och nämnare visas | Täljare och nämnare visas | Godkänt |

### Reproducerbarhet

Datasetet kan återskapas i en separat testdatabas med seedade demokonton och motorer:

1. Konfigurera verksamhetsreglerna enligt tabellen ovan.
2. Skapa tio serviceråd enligt datasetets tabell.
3. Återkalla ett serviceråd innan tilldelning.
4. Lämna ett serviceråd i status Sent.
5. Tilldela ett serviceråd utan att påbörja det.
6. Tilldela och påbörja två serviceråd utan att återrapportera.
7. Tilldela, påbörja och återrapportera fem serviceråd med tre Confirmed och två UnableToPerform.
8. Avsluta fyra av de fem återrapporterade serviceråden.
9. Logga in som analytiker och öppna Uppföljning.
10. Jämför resultatet med de dokumenterade beräkningarna.

Förväntat resultat är 55,6 % svarsfrekvens och 60 % träffsäkerhet.

### Begränsningar

- Datasetet skapades manuellt och ingår inte som ett automatiserat seedscenario.
- Återskapningsinstruktionerna har inte verifierats genom en ny körning från en tom databas.
- Gränsfallen i frontend verifierades med simulerade API-svar, inte mot en tom PostgreSQL-databas.
- Identiska mätvärden verifierades för två analytikerkonton. Ett separat dataset med serviceråd skapade av båda analytikerna har inte funktionstestats.
- Träffsäkerheten representerar andelen bekräftade avvikelser bland återrapporterade serviceråd, inte en fullständig statistisk bedömning av diagnostisk träffsäkerhet.

Samtliga resultat baseras på syntetisk demodata i ett fiktivt utbildningscase. Resultaten visar att applikationens mätvärden fungerar för det verifierade underlaget, inte att lösningen har uppnått någon verklig verksamhetseffekt hos Volvo Penta.
