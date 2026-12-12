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

Första applikationsversionen finns lokalt med .NET 10 Web API, React, CQRS, EF Core-migreringar och syntetisk seed. Rollflödet och nekad åtkomst har verifierats med automatiska tester. CI-konfigurationen är skapad men ännu inte körd på GitHub; publik drift återstår. Öppna verksamhetsfrågor lämnas oavgjorda enligt studentens besked den 12 december. Se [körinstruktioner och aktuella begränsningar](backend/README.md).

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

Slutligt godkännande av kompletteringen inväntas från läraren.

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

[CI-konfigurationen](.github/workflows/ci.yml) bygger och testar vid PR, push till main och manuell start. Ingen GitHub Actions-körning är ännu verifierad och inget har pushats från implementationsarbetet. Krav på grön CI, granskade story-PR:er, publik drift, v1.0, verkliga mätresultat, aktuell Project-dokumentation och demovideo återstår inför leverans.

Öppna verksamhetsregler är oinställda i applikationen. Det isolerade testläget använder uttryckliga testvärden för att demonstrera hela flödet; dessa utgör inga nya kundbeslut. Aktuellt lärarbesked om Del A har inte lagts till i underlaget.

Läs [teststrategin](docs/06-teknisk-plan.md#teststrategi), [faktiska lokala säkerhetskontroller](docs/säkerhet.md), [arbetsloggen](PROGRESS.md) och [AI-loggen](docs/AI-log.md).
