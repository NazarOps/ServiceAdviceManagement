# ServiceAdviceManagement

Individuellt utbildningsprojekt i **Objektorienterad programmering, avancerad (NET25GB_OPAV)**. Ett fiktivt Volvo Penta-case: följ ett serviceråd från analytiker via återförsäljarchef till tekniker och tillbaka som återrapport.

**Företaget har inte beställt lösningen.** Ingen integration med företagets system eller riktiga motordata ingår. Ingen företagslogotyp används. Alla användare, verkstäder och motorer i lösningen ska vara påhittade.

Repo: [NazarOps/ServiceAdviceManagement](https://github.com/NazarOps/ServiceAdviceManagement).
Klickbar prototyp: [Öppna prototypen via GitHub Pages](https://nazarops.github.io/ServiceAdviceManagement/05-design/ServiceAdviceManagement-prototype.html).

## Status och underlag

Dokumentation för Del A uppdaterad lokalt **2026-12-07** efter Sams kundsvar och mina fastställda designbeslut. Planerat huvudflöde: Sent → Assigned → InProgress → Reported → Closed; återkallning Sent → Cancelled. Rapporten skiljer kontrollutfall från åtgärdsresultat. Analytikern följer samtliga råd med svarsfrekvens och träffsäkerhet. Ingen applikation, databas, CI eller driftsättning är implementerad. Issue-texter och backlog har uppdaterats; min slutgranskning, kontroll av Project-fält och vyer samt vissa verksamhetsbeslut återstår.

Fastställda egna preciseringar: Low 14, Medium 7 och High 3 kalenderdagar från Sent till Reported utan återställning vid tilldelning, omtilldelning eller start. Faktisk arbetstid anges manuellt i WorkDurationMinutes; systemtider registreras automatiskt. Mitt svarsmål är 95 %. High inom tre dagar är kundkrav; preciseringarna och målvärdet är mina beslut.

Underlag:

- [Kurscase: Volvo Penta](docs/underlag/case-volvo-penta.md): verksamhet, problem, roller, avgränsningar och dokumenterad kunddialog.
- [Inlämningsuppgift 1](docs/underlag/inlamningsuppgift-1.md): spelregler, tidsplan, leveranser, Project-krav och bedömning.

## Dokumentation

| Del | Innehåll |
| --- | --- |
| 1 | [Företag, intressenter, personas och scope](docs/01-företaget.md) |
| 2 | [Befintliga kundfrågor, svar och ändringslogg](docs/02-kundfrågor.md) |
| 3 | [Use case-diagram och användningsfall](docs/03-use-cases.md) |
| 4 | [User stories, acceptanskriterier och missbruksberättelser](docs/04-user-stories.md) |
| 5 | [Design och wireframes](docs/05-design/README.md) · ([Klickbar prototyp – GitHub Pages](https://nazarops.github.io/ServiceAdviceManagement/05-design/ServiceAdviceManagement-prototype.html)) |
| 6 | [Teknisk plan, API, behörigheter och mätvärden](docs/06-teknisk-plan.md) |
| 7 | [GitHub Project: plan och krav](docs/07-github-project.md) · [Board-underlag](docs/board/README.md) |
| Övrigt | [AI-logg](docs/AI-log.md) · [Säkerhet](docs/säkerhet.md) · [Reflektionsunderlag](docs/reflektion.md) |
| Arbetsregler | [Bidrag](CONTRIBUTING.md) · [Agentinstruktioner](AGENTS.md) |

GitHub Project: [ServiceAdviceManagement – Volvo Penta](https://github.com/users/NazarOps/projects/12). [Alla issues](https://github.com/NazarOps/ServiceAdviceManagement/issues) omfattar tre epics, 23 stories (14 Must, 6 Should, 3 Could), fem missbruksberättelser, sexton uppgifter/avgränsningar och ett driftärende. Senaste CLI-listningen visade 48 Project-objekt. Elva nya stories har skapats som #47–#57 och issue-länkarna har uppdaterats i 03/04/07. Slutkontroll av projektfält, fyra vyer och automatiseringar återstår. Se [ändringshistorik och kontrollmål](docs/07-github-project.md#externa-ändringar-att-godkänna) och [board-underlaget](docs/board/README.md). Publicerad app och demovideo: **återstår i Del B**.

**Öppna prototypen:** ladda ner [HTML-filen](docs/05-design/ServiceAdviceManagement-prototype.html) och öppna den i en webbläsare med internetanslutning. Den använder diagrams.net-visaren och simulerar skärmbyten för alla tre roller. [Designens README](docs/05-design/README.md#klickbar-prototyp) beskriver flöden och hur prototypens sidnummer motsvarar dokumentens vy-id:n. Den uppdaterade [Markdown-skissen](docs/05-design/prototyp.md) har klickbara textflöden; originalskissen är bevarad som historiskt underlag.

**Inför kompletteringen den 8 december:** publicering av den aktuella prototypen via en tillgänglig länk och min egen genomklickning av alla tre rollflöden återstår. [Förberedda GitHub Pages-instruktioner](docs/05-design/README.md#publicering-via-github-pages--förberedda-instruktioner) beskriver stegen efter mitt godkännande. Ingen publicerad prototypadress eller personlig genomgång har verifierats i detta arbete.

**Boardstatus 2026-12-06:** de sparade skärmdumparna visar nu ärenden i projektet. Den tidigare observationen om tom listning gäller därför inte det dokumenterade nuläget. Automatisk statusflytt är fortfarande inte verifierad; uppföljningen finns i [BUG-1, issue #37](https://github.com/NazarOps/ServiceAdviceManagement/issues/37).

## Kontroll före Del A-inlämning

- [ ] Jag slutgranskar min analys, mina motiveringar och K-/D-hänvisningarna mot origin/main (5ebf521).
- [x] Sams tillförda svar är införda ordagrant med datum och skilda från mina designbeslut.
- [x] Jag har godkänt stories och prioriteringar.
- [ ] Jag granskar den lokala konsekvenskontrollen, teknikplanen och prototypen.
- [ ] Prototypformatets godtagbarhet och min egen genomklickning är bekräftade.
- [ ] Externa ändringar är godkända/genomförda och alla 14 Must-stories syns i Must-vyn.
- [x] Elva nya stories har fått verkliga issue-länkar i dokumentationen.
- [ ] Uppdaterade boardbilder finns och Epics visar Iteration.
- [ ] Samma faktiska inlämningslänkar har lämnats i både DOJO och Learnpoint för aktuell komplettering.

Jag har godkänt stories och prioriteringar. Övriga kontroller ovan återstår inför inlämningen. Tidigare leveranser och boardbilder bevaras. [Öppna verksamhetsfrågor](docs/02-kundfrågor.md#återstående-verksamhetsfrågor).

## Tidsplan och inlämning

| Aktivitet | Deadline enligt uppgiften |
| --- | --- |
| Kundfrågor till Nemanja på Learnpoint, högst tio numrerade | 2 december 2026 kl. 23:59 |
| Kundsvar / följdfrågor live | 3 / 4 december |
| Del A: dokumentation, prototyp och GitHub Project | 6 december kl. 23:59 |
| Besked på Del A | 7 december |
| Komplettering vid Ej godkänd | 8 december kl. 23:59 |
| Del B: driftsatt lösning, tagg `v1.0`, Project och demovideo | 13 december kl. 23:59 |

Lämna samma länkar i både DOJO och Learnpoint. Ge Nemanja läsrättighet om repot är privat. Bygg efter godkänd Del A; vid Godkänd med justeringar bygg och rätta enligt feedback. Vid Ej godkänd komplettera och börja endast med det som är säkert enligt uppgiftens instruktion.

## Köra och verifiera

Det finns ännu inga körbara projekt eller testkommandon. Planerad lösning är .NET 10 Web API, EF Core och React enligt uppgiftskraven. Exakta kommandon läggs till när projektfilerna finns. Granska tills vidare Markdown, länkar och Mermaid-diagram; `git status --short` visar nya filer och `git diff --check` kontrollerar whitespace i spårade ändringar.

Del B kräver minst tio enhetstester, fem integrationstester med WebApplicationFactory och grön GitHub Actions på varje PR. Läs [testplanen](docs/06-teknisk-plan.md#teststrategi). Testkonton per roll, lokala körinstruktioner, driftlänk, mätresultat och videolänk ska läggas till efter faktisk implementation och verifiering.
