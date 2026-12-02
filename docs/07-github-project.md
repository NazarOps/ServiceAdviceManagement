# 07 – GitHub Project och genomförandeplan

**Status:** [GitHub Project 12](https://github.com/users/NazarOps/projects/12) är skapat, offentligt och kopplat till [repot](https://github.com/NazarOps/ServiceAdviceManagement). De 36 planerade ärendena samt BUG-1 är kopplade med fält, milestones och iterationer. Vystrukturen och inbyggda automatiseringar har kopierats från [referensprojektet](https://github.com/users/klasolsson81/projects/3), utan dess issues; roller och innehåll har anpassats till detta case. Kundsvar och slutlig prioritering inväntas. Inga applikationsfunktioner är implementerade.

## Verifiering och extern driftstörning

Den 2 december kontrollerades kopplingarna från varje issue till Project, samtliga fält, milestones, epic-relationer och säkerhetsetiketter. Board är grupperad efter Status; Epics och Must efter Parent issue. Roadmap använder Iteration som tidsunderlag. Sex inbyggda automatiseringar är aktiverade.

Samtidigt visade både den publika boardsidan och `projectV2.items` noll objekt, trots sparade medlemskap och fält på ärendena. GitHub rapporterar en pågående [driftstörning för bland annat Issues och Projects](https://www.githubstatus.com/incidents/121bhnw0ptrb). Den observerade begränsningen och återkontroll av automatiseringarnas faktiska beteende följs i [BUG-1, #37](https://github.com/NazarOps/ServiceAdviceManagement/issues/37). Aktiverad konfiguration är inte ett bevis på att fördröjda händelser redan har behandlats.

## Fält enligt uppgiften

| Fält | Värden |
| --- | --- |
| Status | Backlog, Ready, In progress, In review, Done |
| Priority | Must, Should, Could, Won't |
| Size | XS, S, M, L, XL |
| Typ | Epic, Story, Missbruksberättelse, Task, Design, Docs, Bug |
| Role | Analytiker, Återförsäljarchef, Tekniker, Alla; använd exakt samma stavning i hela boardet |
| Iteration | Del A – v49: 30 nov–6 dec 2026; Del B – v50: 7–13 dec 2026, en vecka vardera |

Etiketter: `story`, `security`, `use-case`, `design`, `docs`, `bug`, `frontend`, `backend`, `infra`. Fältet **Typ** motsvarar kursuppgiftens **Type** och följer upplägget i CONTRIBUTING. Etiketter kompletterar och ersätter inte fältet.

Milestones i repot: **Del A – Förstå kunden**, förfallodatum 2026-12-06, och **Del B – Bygg och leverera**, 2026-12-13.

## Epics och story-issues

E1, E2 och E3 finns som epic-issues och samtliga tolv stories är kopplade som riktiga sub-issues. Samtliga nedan börjar i **Backlog** vid faktisk skapandetid. Storyernas Typ är **Story**, Iteration **Del B – v50** och milestone **Del B – Bygg och leverera**. Lägg dem i Ready först när underlag och beroenden räcker.

| Epic | Story / innehåll | Priority | Size | Role | Etiketter |
| --- | --- | --- | --- | --- | --- |
| E1 – Skicka och skydda serviceråd | US-1.1 Logga in med roll | Must | M | Alla | story, frontend, backend, security |
| E1 | US-1.2 Skapa och skicka serviceråd | Must | M | Analytiker | story, frontend, backend |
| E1 | US-1.3 Visa egna råd och status | Must | S | Analytiker | story, frontend, backend |
| E1 | US-1.4 Ange prioritet | Could | S | Analytiker | story, frontend, backend |
| E2 – Fördela och utför kontroll | US-2.1 Visa återförsäljarens inkorg | Must | S | Återförsäljarchef | story, frontend, backend |
| E2 | US-2.2 Tilldela tekniker | Must | M | Återförsäljarchef | story, frontend, backend |
| E2 | US-2.3 Omtilldela före start | Should | S | Återförsäljarchef | story, frontend, backend |
| E2 | US-2.4 Visa och påbörja eget uppdrag | Must | M | Tekniker | story, frontend, backend |
| E3 – Återrapport och uppföljning | US-3.1 Lämna återrapport | Must | M | Tekniker | story, frontend, backend |
| E3 | US-3.2 Läsa återrapport | Must | S | Analytiker | story, frontend, backend |
| E3 | US-3.3 Mäta återkoppling | Should | M | Analytiker | story, frontend, backend |
| E3 | US-3.4 Visa händelsehistorik | Could | M | Alla | story, frontend, backend |

Epic-fält: Typ Epic, Role Alla, Size L, Priority Must, Status Backlog och Iteration Del B – v50. Storlekar är preliminära relativa uppskattningar. US-3.3 behöver höjas till Must i den praktiska VG-planen om VG är målet.

Varje story-issue ska innehålla:

```markdown
## User story
Som ... vill jag ... så att ...

## Acceptanskriterier
- [ ] Givet ... När ... Så ...

## Spårning
- Epic: koppla som sub-issue i GitHub
- Use case: länk till rätt UC-rubrik i docs/03-use-cases.md
- Vy/prototyp: länk till rätt V-rubrik i docs/05-design/prototyp.md
- Kundfråga/antagande: F... / A...

## Verifiering
Beskriv vilka tester eller kontroller som ska bevisa kriterierna.
```

Kopiera de verkliga kriterierna från [storydokumentet](04-user-stories.md), inklusive nekanden och fel. Lägg tillbaka den faktiska issue-länken i spårningstabellen där. Exempel på dokumentlänk i en framtida issue: [UC-4](https://github.com/NazarOps/ServiceAdviceManagement/blob/main/docs/03-use-cases.md#uc-4--tilldela-eller-omtilldela-tekniker); länken blir användbar när filen finns på main.

## Missbruksberättelser och övrigt arbete

Missbruks-issues använder Typ **Missbruksberättelse**, etiketten **security**, Priority Must, Status Backlog, Size S, Iteration Del B – v50 och Del B-milestone. Bevara MB-id och kriterierna från storydokumentet.

| Issue | Epic | Role | Use case |
| --- | --- | --- | --- |
| MB-1 Annan återförsäljares råd | E2 | Återförsäljarchef | UC-3 |
| MB-2 Annan teknikers uppdrag | E3 | Tekniker | UC-5/6 |
| MB-3 Falsk roll/avsändare | E1 | Tekniker | UC-1/2 |
| MB-4 Tilldelning över organisationsgräns | E2 | Återförsäljarchef | UC-4 |
| MB-5 Rapportmanipulation och skripttext | E3 | Alla | UC-6/7 |

Planera även följande separata uppgifter. Gemensamt startläge: Backlog, Role Alla, Priority Must om inget annat anges. Varje rad anger Typ, Size, iteration och milestone genom delkolumnen.

| Uppgift | Typ | Size | Del | Etiketter |
| --- | --- | --- | --- | --- |
| Granska egen kundanalys och integrera kundsvar | Docs | M | A | docs |
| Verifiera UC-diagram och spårning | Docs | S | A | docs, use-case |
| Granska minst fem vyer och klickbar prototyp | Design | M | A | design |
| Skapa Project, fält, vyer och skärmdumpar | Task | M | A | docs |
| Sätt upp projekt, databas/migreringar och syntetisk seed | Task | M | B | backend, infra |
| Lägg CI för bygge och tester på varje PR | Task | S | B | infra |
| Driftsätt, dokumentera testkonton och lokalkörning | Task | M | B | infra, docs |
| Spela in demo, tagga v1.0 och dokumentera inlämningslänkar | Docs | S | B | docs |
| VG: compose + CD + inloggningsskydd + egen säkerhetsgenomgång | Task | L | B | infra, security |
| VG: egen reflektion och uppmätta mätresultat | Docs | S | B | docs |

VG-uppgifterna är villkorliga tillägg; ändra prioritet och dela upp den stora teknikuppgiften om VG väljs. Del A-issues ska inte markeras Done enbart för att ett AI-utkast finns.

## Fyra obligatoriska vyer

1. **Board:** kolumner efter Status.
2. **Per epic:** tabell grupperad efter epic/parent issue, med Priority, Size, Role och Iteration synliga.
3. **Roadmap:** tidslinje per Iteration eller faktiska datum.
4. **Must:** bara Typ Story och Priority Must, sorterat/grupperat efter epic.

Inbyggda automatiseringar för nya objekt, länkade PR:er, stängda ärenden och mergade PR:er är aktiverade. Nya objekt ska hamna i Backlog, länkad PR flytta till In review och merge flytta till Done. Följ upp beteendet på verkliga ändringar. Lägg skärmdumpar av varje vy i `docs/board/` vid båda inlämningarna; se [namnförslag och checklista](board/README.md).

## Arbetssätt och färdigdefinition

Issues ska finnas före koden. Arbeta på en branch och en PR per issue, så att varje story får egen branch och PR. Följ `<prefix>/<nr>-<kort-namn>`, exempelvis `feat/<nr>-tilldela-tekniker`, enligt CONTRIBUTING. PR-beskrivningen innehåller `Closes #<verkligt nummer>`, ändrat beteende, testbevis och relevanta skärmbilder. Flytta In progress när arbetet startar och In review när en länkad PR öppnas. Done kräver uppfyllda kriterier, granskning, relevanta gröna kontroller och mergad PR med merge commit utan squash.

Spara faktisk utvecklingshistorik. Fyll inte i gamla statusändringar eller fabricerade tidpunkter för att efterlikna ett jämnt flöde. README ska länka till det verkliga projektet, och alla stories ska kunna följas mellan UC, vy, issue och senare PR.

## Verkliga GitHub-ärenden

Skapade 2026-12-02. De flesta börjar i Backlog. Publiceringsärendet #24 följer sin faktiska branch/PR; Done betyder inte att kundanalys eller applikation är färdig. VG-uppgifterna är villkorliga och W1 är utanför leveransen.

| ID | Issue | Epic | Priority | Iteration |
| --- | --- | --- | --- | --- |
| E1 | [#1: Epic: Skicka och skydda serviceråd](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | — | Must | Del B |
| E2 | [#2: Epic: Fördela och utför kontroll](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | — | Must | Del B |
| E3 | [#3: Epic: Återrapport och uppföljning](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | — | Must | Del B |
| US-1.1 | [#4: US-1.1: Användaren kan logga in med sin roll](https://github.com/NazarOps/ServiceAdviceManagement/issues/4) | [#1](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | Must | Del B |
| US-1.2 | [#5: US-1.2: Analytikern kan skicka råd till rätt återförsäljare](https://github.com/NazarOps/ServiceAdviceManagement/issues/5) | [#1](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | Must | Del B |
| US-1.3 | [#6: US-1.3: Analytikern ser enbart egna råd och status](https://github.com/NazarOps/ServiceAdviceManagement/issues/6) | [#1](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | Must | Del B |
| US-1.4 | [#7: US-1.4: Analytikern kan ange rådets prioritet](https://github.com/NazarOps/ServiceAdviceManagement/issues/7) | [#1](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | Could | Del B |
| US-2.1 | [#8: US-2.1: Chefen ser sin återförsäljares inkorg](https://github.com/NazarOps/ServiceAdviceManagement/issues/8) | [#2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | Must | Del B |
| US-2.2 | [#9: US-2.2: Chefen kan tilldela råd till en egen tekniker](https://github.com/NazarOps/ServiceAdviceManagement/issues/9) | [#2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | Must | Del B |
| US-2.3 | [#10: US-2.3: Chefen kan omtilldela ett råd före start](https://github.com/NazarOps/ServiceAdviceManagement/issues/10) | [#2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | Should | Del B |
| US-2.4 | [#11: US-2.4: Teknikern kan se och påbörja egna uppdrag](https://github.com/NazarOps/ServiceAdviceManagement/issues/11) | [#2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | Must | Del B |
| US-3.1 | [#12: US-3.1: Teknikern kan lämna en strukturerad återrapport](https://github.com/NazarOps/ServiceAdviceManagement/issues/12) | [#3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | Must | Del B |
| US-3.2 | [#13: US-3.2: Analytikern kan läsa återrapporten på sitt råd](https://github.com/NazarOps/ServiceAdviceManagement/issues/13) | [#3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | Must | Del B |
| US-3.3 | [#14: US-3.3: Analytikern kan mäta återkopplingen](https://github.com/NazarOps/ServiceAdviceManagement/issues/14) | [#3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | Should | Del B |
| US-3.4 | [#15: US-3.4: Behörig användare kan följa rådets händelsehistorik](https://github.com/NazarOps/ServiceAdviceManagement/issues/15) | [#3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | Could | Del B |
| MB-1 | [#16: MB-1: Läsning över återförsäljargränsen nekas](https://github.com/NazarOps/ServiceAdviceManagement/issues/16) | [#2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | Must | Del B |
| MB-2 | [#17: MB-2: Åtkomst till en annan teknikers uppdrag nekas](https://github.com/NazarOps/ServiceAdviceManagement/issues/17) | [#3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | Must | Del B |
| MB-3 | [#18: MB-3: Förfalskad roll eller avsändare ger ingen behörighet](https://github.com/NazarOps/ServiceAdviceManagement/issues/18) | [#1](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | Must | Del B |
| MB-4 | [#19: MB-4: Tilldelning till främmande tekniker nekas](https://github.com/NazarOps/ServiceAdviceManagement/issues/19) | [#2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | Must | Del B |
| MB-5 | [#20: MB-5: Rapportmanipulation och skriptexekvering förhindras](https://github.com/NazarOps/ServiceAdviceManagement/issues/20) | [#3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | Must | Del B |
| D1 | [#21: Egen kundanalys och verkliga kundsvar är inarbetade](https://github.com/NazarOps/ServiceAdviceManagement/issues/21) | — | Must | Del A |
| D2 | [#22: Del A har sammanhängande use cases, stories och behörigheter](https://github.com/NazarOps/ServiceAdviceManagement/issues/22) | — | Must | Del A |
| D3 | [#23: Alla roller kan klicka igenom en godtagbar prototyp](https://github.com/NazarOps/ServiceAdviceManagement/issues/23) | — | Must | Del A |
| D4 | [#24: GitHub Project och fristående dokumentationsunderlag är publicerade](https://github.com/NazarOps/ServiceAdviceManagement/issues/24) | — | Must | Del A |
| D5 | [#25: Del A har verkliga skärmdumpar av fyra Project-vyer](https://github.com/NazarOps/ServiceAdviceManagement/issues/25) | — | Must | Del A |
| B1 | [#26: API, lager, databas och syntetisk seed kan köras lokalt](https://github.com/NazarOps/ServiceAdviceManagement/issues/26) | — | Must | Del B |
| B2 | [#27: Varje PR byggs och testas av GitHub Actions](https://github.com/NazarOps/ServiceAdviceManagement/issues/27) | — | Must | Del B |
| B3 | [#28: Appen är publikt driftsatt med dokumenterade demokonton](https://github.com/NazarOps/ServiceAdviceManagement/issues/28) | — | Must | Del B |
| B4 | [#29: Version v1.0 och en högst fem minuter lång demo är inlämnade](https://github.com/NazarOps/ServiceAdviceManagement/issues/29) | — | Must | Del B |
| B5 | [#30: Del B har verkliga skärmdumpar och spårbara story-PR:er](https://github.com/NazarOps/ServiceAdviceManagement/issues/30) | — | Must | Del B |
| VG1 | [#31: VG: app och databas kan startas med Docker compose](https://github.com/NazarOps/ServiceAdviceManagement/issues/31) | — | Should | Del B |
| VG2 | [#32: VG: GitHub Actions kan driftsätta verifierad version](https://github.com/NazarOps/ServiceAdviceManagement/issues/32) | — | Should | Del B |
| VG3 | [#33: VG: upprepade inloggningsförsök begränsas](https://github.com/NazarOps/ServiceAdviceManagement/issues/33) | — | Should | Del B |
| VG4 | [#34: VG: egen curl-genomgång har dokumenterade fynd och rättningar](https://github.com/NazarOps/ServiceAdviceManagement/issues/34) | — | Should | Del B |
| VG5 | [#35: VG: egen reflektion och faktiska mätresultat är redovisade](https://github.com/NazarOps/ServiceAdviceManagement/issues/35) | — | Should | Del B |
| W1 | [#36: Avgränsning: verkliga integrationer och notiser ingår inte](https://github.com/NazarOps/ServiceAdviceManagement/issues/36) | — | Won't | Del B |
| BUG-1 | [#37: Boardets sparade issues visas efter GitHubs driftstörning](https://github.com/NazarOps/ServiceAdviceManagement/issues/37) | — | Must | Del A |
