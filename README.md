# ServiceAdviceManagement

Individuellt utbildningsprojekt i **Objektorienterad programmering, avancerad (NET25GB_OPAV)**. Ett fiktivt Volvo Penta-case: följ ett serviceråd från analytiker via återförsäljarchef till tekniker och tillbaka som återrapport.

**Företaget har inte beställt lösningen.** Ingen integration med företagets system eller riktiga motordata ingår. Ingen företagslogotyp används. Alla användare, verkstäder och motorer i lösningen ska vara påhittade.

Repo: [NazarOps/ServiceAdviceManagement](https://github.com/NazarOps/ServiceAdviceManagement).

## Status och underlag

Dokumentationsutkast för Del A. README-länkar och leveransstatus uppdaterade **2026-12-06**. HTML-prototyp och fyra boardbilder finns i mappen. Ingen applikation, databas, CI eller driftsättning är implementerad. Kundsvar saknas i det tillgängliga underlaget. Antaganden ska bekräftas med Nemanja och dokumenten granskas av studenten innan inlämning; kundanalysen och frågorna ska vara studentens egna.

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
| 5 | [Design och wireframes](docs/05-design/README.md) · [Klickbar HTML-prototyp](docs/05-design/ServiceAdviceManagement-prototype.html) |
| 6 | [Teknisk plan, API, behörigheter och mätvärden](docs/06-teknisk-plan.md) |
| 7 | [GitHub Project: plan och krav](docs/07-github-project.md) · [Board-underlag](docs/board/README.md) |
| Övrigt | [AI-logg](docs/AI-log.md) · [Säkerhet](docs/säkerhet.md) · [Reflektionsunderlag](docs/reflektion.md) |
| Arbetsregler | [Bidrag](CONTRIBUTING.md) · [Agentinstruktioner](AGENTS.md) |

GitHub Project: [ServiceAdviceManagement – Volvo Penta](https://github.com/users/NazarOps/projects/12). [Alla issues](https://github.com/NazarOps/ServiceAdviceManagement/issues) omfattar tre epics, tolv stories, fem missbruksberättelser, sexton uppgifter/avgränsningar och ett ärende om den externa driftstörningen. Fält, iterationer, fyra vyer och inbyggda automatiseringar är upprättade. [Board-underlaget](docs/board/README.md) länkar till bilder av Board, Epics, Roadmap och Must samt beskriver kvarstående kontroll av Epics-bilden. Publicerad app och demovideo: **återstår i Del B**.

**Öppna prototypen:** ladda ner [HTML-filen](docs/05-design/ServiceAdviceManagement-prototype.html) och öppna den i en webbläsare med internetanslutning. Den använder diagrams.net-visaren och simulerar skärmbyten för alla tre roller. [Designens README](docs/05-design/README.md#klickbar-prototyp) beskriver flöden och hur prototypens sidnummer motsvarar dokumentens vy-id:n. Den tidigare [Markdown-skissen](docs/05-design/prototyp.md) finns kvar som textunderlag.

**Boardstatus 2026-12-06:** de sparade skärmdumparna visar nu ärenden i projektet. Den tidigare observationen om tom listning gäller därför inte det dokumenterade nuläget. Automatisk statusflytt är fortfarande inte verifierad; uppföljningen finns i [BUG-1, issue #37](https://github.com/NazarOps/ServiceAdviceManagement/issues/37).

## Kontroll före Del A-inlämning

- [ ] Egen kundanalys och egna motiveringar är granskade och bearbetade; AI-loggen beskriver vad som ändrats.
- [ ] Verkliga kundsvar och deras konsekvenser är dokumenterade; återstående antaganden är synliga.
- [ ] Use cases, stories, missbruksberättelser, vyer och teknikplan stämmer med varandra och med svaren.
- [ ] Prototypen går att klicka igenom för alla roller och formatet uppfyller lärarens krav.
- [x] GitHub Project, minst tre epics, sub-issues, fält, milestones, fyra vyer och automatiseringar finns på riktigt.
- [ ] Varje story har verklig issue-länk, use case, vy, prioritet och kriterier; board-skärmdumpar är sparade.
- [ ] Samma faktiska inlämningslänkar har lämnats i både DOJO och Learnpoint.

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
