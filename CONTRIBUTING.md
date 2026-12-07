# Arbetsflöde

Här beskrivs hur arbetet i **ServiceAdviceManagement** planeras, verifieras och levereras. Varje ändring ska kunna följas från issue till mergad PR. Uppdrag, dokumentation och inlämningar finns i [README](README.md); detaljer om boardet finns i [Project-planen](docs/07-github-project.md).

Arbetssättet är anpassat från [Stena Line-servicelogg: CONTRIBUTING.md](https://github.com/klasolsson81/stena-line-servicelogg/blob/main/CONTRIBUTING.md). Denna fil anger regler för vårt repo. [GitHub Project](https://github.com/users/NazarOps/projects/12) med vyer och automatiseringar är upprättat. Branchskydd och framtida CI behöver fortfarande sättas upp eller verifieras.

## Innehåll

- [Från issue till main](#från-issue-till-main)
- [Issues och spårbarhet](#issues-och-spårbarhet)
- [GitHub Project](#github-project)
- [Definition of Done](#definition-of-done)
- [Konventioner och spelregler](#konventioner-och-spelregler)
- [Sätta upp en ny dator](#sätta-upp-en-ny-dator)

## Från issue till main

```mermaid
flowchart LR
    I["Issue: Backlog"] --> R["Beskrivet och förberett: Ready"]
    R --> B["Egen branch: In progress"]
    B --> P["Länkad PR: In review"]
    P --> V["Verifiering och gröna kontroller"]
    V --> M["Merge commit till main: Done"]
```

1. **Registrera arbetet först.** Skapa en issue med syfte, kontrollerbara kriterier och Project-fält innan implementation. Koppla delarbete som sub-issue till rätt epic. Även dokumentation och konfiguration planeras som issues.
2. **Skapa en kopplad branch per issue.** Namnet följer `<prefix>/<nr>-<kort-namn>`, till exempel `feat/<nr>-tilldela-tekniker`. Använd ett verkligt issue-nummer:

   ```bash
   gh issue develop <nr> --name <prefix>/<nr>-<kort-namn> --checkout
   ```

3. **Gör små, begripliga commits.** Skriv `<prefix>: <beskrivning på svenska>`, exempelvis `docs: förtydliga teknikerns rapportflöde`. Använd samma prefix som i branchen.
4. **Öppna en PR för issuet.** Beskriv vad som ändrats, varför och hur det kontrollerats. Ange `Closes #<nr>`, story/use case och berörd vy. Följ den [befintliga PR-mallen](.github/issue_template/pull_request_template.md). Den behöver placeras på `.github/pull_request_template.md` för automatisk användning; tills dess kopieras innehållet manuellt.
5. **Verifiera och merga med merge commit.** Använd inte squash: separata commits ska behållas, inklusive faktiskt utförda steg från rött till grönt test. Stäng issuet genom PR:n och markera Done efter merge.

### Status och förflyttning

| Status | När den används | Förflyttning |
| --- | --- | --- |
| Backlog | Arbetet är registrerat men inte förberett. | Konfigurera automatisk status för nya objekt. |
| Ready | Krav, kriterier och nödvändiga beroenden är klara. | Flytta manuellt efter kontroll. |
| In progress | Arbetet har börjat på den kopplade branchen. | Flytta manuellt när arbetet startar. |
| In review | En länkad PR är öppen för granskning. | Automatisera om möjligt; flytta annars manuellt när PR:n öppnas. |
| Done | Kriterierna är uppfyllda och PR:n är mergad. | Konfigurera automatisk förflyttning vid merge. |

Uppdatera boardet medan arbetet pågår. Skapa inte retroaktiva statusbyten eller testcommits för att efterlikna en arbetsprocess.

### Skydd för main

Sätt upp ett ruleset för `main`: ändringar via PR, blockerad force push och blockerad radering. När CI finns ska gröna bygg- och testkontroller krävas före merge. Kontrollera inställningarna i vårt repo; referensrepots skydd och issue-nummer gäller inte automatiskt här.

### Prefix

| Prefix | Ändring |
| --- | --- |
| `docs` | Dokumentation eller planering |
| `feat` | Ny funktion enligt en story |
| `fix` | Rättning av fel eller säkerhetsbrist |
| `test` | Testarbete |
| `chore` | Konfiguration, CI eller beroenden |

## Issues och spårbarhet

Dedikerade issue-mallar finns inte ännu. Använd strukturerna nedan tills mallarna har skapats i `.github/ISSUE_TEMPLATE/`.

| Typ av issue | Titelmönster | Innehåll | Etikett |
| --- | --- | --- | --- |
| Epic | `Epic: <uppnådd förmåga>` | Mål, delarbete/sub-issues, underlag, avgränsning och färdigkriterier | Vid behov |
| Story | `US-x.y: <användarens möjlighet>` | Som/vill/så att, Givet/När/Så som checklista och spårningslänkar | `story` |
| Missbruksberättelse | `MB-x: <otillåten handling som nekas>` | Angreppsförsök, nekandekriterier och spårning | `security` |
| Task | `<verifierbart resultat>` | Bakgrund, nuläge, leverans, beroenden, avgränsning och färdigkriterier | Efter innehåll |

Titeln beskriver slutresultatet, exempelvis ”Chefen kan tilldela råd till en egen tekniker”. Lägg datum i milestone och iteration. Dela större arbete när delarna har olika beroenden eller ska utföras vid olika tidpunkter.

Under *Underlag och avgränsning* anges relationer som `Del av #<nr>`, `Beror på #<nr>` och `Underlag till #<nr>`. Hänvisa under *Ingår inte* till sådant som hanteras av andra issues. Taskens sista färdigkriterium är att den mergats via en PR med rätt `Closes`-referens. En epic är färdig när alla dess delar är klara.

Använd repots befintliga id:n:

| ID | Betydelse och källa |
| --- | --- |
| F1–F10 | [Mina publicerade kundfrågor](docs/02-kundfrågor.md) |
| A1–A7 | [Historiska antaganden och aktuell bedömning](docs/01-företaget.md#bekräftat-och-preliminärt) |
| E1–E3, US-x.y, MB-x | [Epics, stories och missbruksberättelser](docs/04-user-stories.md) |
| UC-x | [Use cases](docs/03-use-cases.md) |
| V1–V8 | [Vyer och prototyp](docs/05-design/README.md) |
| K1–K19 / D1–D21 | [Kundkrav](docs/01-företaget.md#bekräftade-kundkrav-k1k19) / [designbeslut](docs/02-kundfrågor.md#fastställda-designbeslut-d1d14); Project-uppgifternas D1–D5 är separata ID:n |

Acceptanskriterierna har stabila id:n, exempelvis `AK-2.2.1` för första kriteriet i US-2.2. Missbrukskriterier använder exempelvis `MB-1.1`. Behåll samma id i storydokument, issue och framtida tester så att kopplingen kan kontrolleras. Skapa inga påhittade issue- eller PR-länkar.

### Etiketter

Använd `story` för stories, `security` för missbruk/säkerhet, `use-case` för användningsfall, `design` för skisser/prototyp, `docs` för dokumentation och `bug` för fel i levererat beteende. Komplettera med `frontend`, `backend` eller `infra` för berörd del av lösningen.

## GitHub Project

Arbetet planeras i [ServiceAdviceManagement – Volvo Penta](https://github.com/users/NazarOps/projects/12). Tre epics och de tolv ursprungliga stories finns som riktiga sub-issues; elva nya story-issues behöver skapas enligt [Project-planen](docs/07-github-project.md).

| Fält | Värden |
| --- | --- |
| Status | Backlog, Ready, In progress, In review, Done |
| Priority | Must, Should, Could, Won't |
| Size | XS, S, M, L, XL |
| Typ | Epic, Story, Missbruksberättelse, Task, Design, Docs, Bug |
| Role | Analytiker, Återförsäljarchef, Tekniker, Alla |
| Iteration | Del A – v49: 30 nov–6 dec 2026; Del B – v50: 7–13 dec 2026 |

Använd fältnamnet **Typ** enligt referensens upplägg; det motsvarar kursuppgiftens **Type**. Fältvärdet ersätter inte etiketter.

Milestones är **Del A – Förstå kunden**, 2026-12-06, och **Del B – Bygg och leverera**, 2026-12-13. Vyerna ska visa statusboard, tabell per epic med Priority/Size/Role/Iteration, roadmap per iteration samt en vy med enbart Must-stories per epic. Spara verkliga skärmdumpar av samtliga fyra vyer i [docs/board/](docs/board/) vid varje inlämning.

## Definition of Done

För samtliga issues:

- [ ] Färdigkriterierna är verifierade och avbockade.
- [ ] Project-fälten Status, Priority, Size, Typ, Role och Iteration samt milestone är satta.
- [ ] Spårningen till epic, underlag, use case, vy och story är uppdaterad där den är relevant.
- [ ] Ändringen är mergad via PR med `Closes #<nr>` och godkända kontroller när CI finns.
- [ ] Berörd dokumentation och README stämmer med resultatet.
- [ ] Ingen riktig persondata eller hemlighet ingår; all verksamhetsdata är påhittad.
- [ ] Faktisk AI-användning och egna ändringar redovisas i [AI-loggen](docs/AI-log.md).

För kod i Del B gäller dessutom:

- [ ] Berörda acceptans- och missbrukskriterier har tester. Märk xUnit-tester med exempelvis `[Trait("Krav", "AK-2.2.1")]` eller `[Trait("Abuse", "MB-1.1")]`.
- [ ] Arbeta från ett faktiskt fallerande test till fungerande implementation och bevara stegen i commithistoriken. Fabricera inte testhistorik.
- [ ] Behörighet och dataavgränsning kontrolleras på serversidan, inklusive nekade anrop och oförändrad data efter nekande.
- [ ] Bygge och tester är gröna i GitHub Actions på varje PR.
- [ ] När formatterare införts passerar `dotnet format --verify-no-changes` och den konfigurerade Prettier-kontrollen.

Den totala leveransen ska innehålla minst **tio enhetstester och fem integrationstester med WebApplicationFactory**. Dokumentationsändringar verifieras med innehålls-, länk- och diagramkontroll; de kräver inga applikationstester.

## Konventioner och spelregler

Skriv dokumentation, issues, commits och PR:er på svenska; kod och identifierare på engelska. Använd PascalCase för C#-typer/metoder och React-komponenter samt camelCase för variabler och JSON. Behåll de befintliga svenska dokumentnamnen.

Målkonventionen är UTF-8, LF, fyra blanksteg i C# och två i React/JSON, med file-scoped namespaces i C#. `.editorconfig` och `.gitattributes` är fortfarande tomma och formatterare saknas; konfigurera dem i en separat setup-issue innan automatisk formateringskontroll krävs.

Detta är en individuell examination. Nemanja är kunden i ett fiktivt Volvo Penta-case. Kontakta inte företaget som uppdragstagare, använd inte dess logotyp och testa aldrig dess riktiga system, sidor eller appar. Använd endast påhittad data och testa enbart den egna appen. Kundanalysen och kundfrågorna ska vara mina egna. Skilj antaganden från kundbeslut och rapportera bara faktiskt genomförda tester, mätningar och reflektioner. Följ även [AGENTS.md](AGENTS.md).

## Sätta upp en ny dator

Installera Git och GitHub CLI. I Del B tillkommer .NET 10 SDK och Node.js; exakta versioner, paketinstallation och körkommandon dokumenteras i README när projekten finns.

```bash
gh auth login --scopes project
gh repo clone NazarOps/ServiceAdviceManagement
cd ServiceAdviceManagement
git config user.name "<ditt namn>"
git config user.email "<din GitHub-kopplade e-post>"
```

Använd samma Git-identitet på dina datorer. Behörigheten `project` används för att hantera GitHub Project via terminalen. Kommandona nedan är arbetsinstruktioner, inte åtgärder som har körts i detta dokumentationsarbete. Ersätt alla `<...>` med verkliga värden.

### Starta ett arbetspass

Kontrollera först att arbetskatalogen är ren eller att pågående ändringar är sparade på rätt branch.

```bash
git status --short
git switch main
git pull --ff-only
gh issue develop <nr> --name <prefix>/<nr>-<kort-namn> --checkout
# Arbeta, verifiera och gör fokuserade commits.
git push -u origin HEAD
gh pr create
```

Ange rätt `Closes #<nr>` i PR-beskrivningen och kontrollera att den kopplats till issuet. Efter granskning och godkända kontroller:

```bash
gh pr merge --merge --delete-branch
```

### Återuppta arbete på en befintlig branch

```bash
gh issue develop --list <nr>
git fetch
git switch <prefix>/<nr>-<kort-namn>
```
