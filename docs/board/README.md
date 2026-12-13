# GitHub Project – inlämningsunderlag

Här finns skärmdumpar av det faktiska [GitHub Project](https://github.com/users/NazarOps/projects/12). Bilderna dokumenterar projektets utveckling och kompletterar dess historik.

Se även [fält, issues och vyer](../07-github-project.md) och [dokumentationsindex](../../README.md).

## Del A – 6 december 2026

De ursprungliga skärmdumparna finns bevarade i repositoryts Git-historik. Bilderna i den aktuella mappen har ersatts med uppdaterade versioner efter kundens svar och kompletteringen av Del A.

## Komplettering av Del A – 7 december 2026

Efter kundens svar har befintliga issues uppdaterats och elva nya stories skapats (#47–#57). Dokumentationen har synkroniserats med GitHub Project.

### Uppdaterade skärmdumpar

| Vy | Sparad bild | Visuell kontroll |
| --- | --- | --- |
| Board | [Board](github_project_board.jpg) | 48 objekt och fem statuskolumner. |
| Epics | [Epics](github_project_board_epics.jpg) | Gruppering efter epic samt Priority, Size, Role och Iteration. |
| Roadmap | [Roadmap](github_project_board_roadmap.jpg) | Uppdaterade issue-titlar och tidsplan för Del B. |
| Must | [Must](github_project_board_musts.jpg) | 14 Must-stories grupperade efter epic. |
| Stories | [Stories](github_project_board_stories.jpg) | 23 user stories. Kompletterande underlag. |

### Projektets innehåll

| Typ | Antal |
| --- | ---: |
| Epics | 3 |
| User stories | 23 |
| Missbruksberättelser | 5 |
| Uppgifter och avgränsningar | 16 |
| Bug | 1 |
| **Totalt** | **48** |

### Statusfördelning

| Status | Antal |
| --- | ---: |
| Backlog | 47 |
| Ready | 0 |
| In progress | 0 |
| In review | 0 |
| Done | 1 |
| **Totalt** | **48** |

### Epic-hierarki

| Epic | User stories | Missbruksberättelser | Totalt |
| --- | ---: | ---: | ---: |
| E1 – Skicka och skydda serviceråd | 8 | 1 | 9 |
| E2 – Fördela och utför kontroll | 5 | 2 | 7 |
| E3 – Återrapport och uppföljning | 10 | 2 | 12 |
| **Totalt** | **23** | **5** | **28** |

### MoSCoW

| Prioritet | User stories |
| --- | ---: |
| Must | 14 |
| Should | 6 |
| Could | 3 |
| **Totalt** | **23** |

### Automatiseringar

Följande automatiseringars konfiguration har kontrollerats visuellt den 7 december 2026.

| Workflow | Konfigurerad åtgärd | Aktiverad |
| --- | --- | --- |
| Auto-add sub-issues to project | Lägg till underärenden automatiskt | Ja |
| Item added to project | Status: Backlog | Ja |
| Item closed | Status: Done | Ja |
| Pull request linked to issue | Status: In review | Ja |
| Pull request merged | Status: Done | Ja |

Ready och In progress hanteras manuellt enligt projektets arbetsflöde.

Konfigurationen är verifierad, men automatiseringarnas faktiska beteende behöver fortfarande följas upp under utvecklingen.

Uppföljning: [BUG-1, issue #37](https://github.com/NazarOps/ServiceAdviceManagement/issues/37).

### Checklista för kompletteringen

- [x] Uppdaterad Board-bild med fem statuskolumner.
- [x] Uppdaterad Epics-bild med Priority, Size, Role och Iteration.
- [x] Uppdaterad Roadmap-bild med aktuell tidsplan.
- [x] Uppdaterad Must-bild med 14 Must-stories grupperade efter epic.
- [x] Verifierat antal Project-objekt.
- [x] Verifierat antal underärenden per epic.
- [x] Verifierat automatiseringarnas konfiguration.
- [ ] Slutkontroll av samtliga issue-fält mot dokumentationen.
- [ ] Verifiera automatiseringarnas faktiska beteende enligt #37.

## Del B – 13 december 2026

Skärmdumparna nedan dokumenterar projektets faktiska läge under slutverifieringen av Del B.

### Skärmdumpar

| Vy | Sparad bild | Visuell kontroll |
| --- | --- | --- |
| Board | [Board](del-b-board.jpg) | Fem statuskolumner och aktuell statusfördelning. |
| Epics | [Epics – del 1](del-b-epics.jpg) | Epic-hierarki och ärendestatus. |
| Epics | [Epics – del 2](del-b-epics_2.jpg) | User stories, prioriteringar och missbruksberättelser. |
| Epics | [Epics – del 3](del-b-epics_3.jpg) | Återrapport och uppföljning. |
| Roadmap | [Roadmap](del-b-roadmap.jpg) | Tidsplan och ärenden för Del B. |
| Must | [Must – del 1](del-b-must.jpg) | Obligatoriska stories och missbruksberättelser. |
| Must | [Must – del 2](del-b-must_2.jpg) | Återstående obligatoriska underärenden. |
| Must | [Must – fristående ärenden](del-b-no-parent-issue.jpg) | Dokumentationsuppgifter, epics och leveranskrav. |

### Statusfördelning vid dokumentationstillfället

| Status | Antal |
| --- | ---: |
| Backlog | 23 |
| Ready | 0 |
| In progress | 2 |
| In review | 0 |
| Done | 26 |
| **Totalt** | **51** |

### Uppföljning av obligatoriska krav

| Kategori | Färdiga | Totalt |
| --- | ---: | ---: |
| Must-user stories | 14 | 14 |
| Must-missbruksberättelser | 4 | 5 |
| **Totalt** | **18** | **19** |

Samtliga obligatoriska user stories är markerade som Done. Missbruksberättelse MB-2 (#17) återstår att slutverifiera vid dokumentationstillfället.

### Epic-hierarki

| Epic | Avslutade underärenden | Totalt | Progress enligt GitHub |
| --- | ---: | ---: | ---: |
| E1 – Skicka och skydda serviceråd | 6 | 9 | 66 % |
| E2 – Fördela och utför kontroll | 6 | 7 | 85 % |
| E3 – Återrapport och uppföljning | 6 | 12 | 50 % |
| **Totalt** | **18** | **28** | |

Epics innehåller även Should- och Could-stories. Progress behöver därför inte uppgå till 100 procent för att samtliga obligatoriska user stories ska vara färdiga.

Ej genomförda funktioner ligger kvar i Backlog för eventuell framtida utveckling.

### Checklista

- [x] Board-vyn dokumenterad.
- [x] Epics-vyn dokumenterad.
- [x] Roadmap-vyn dokumenterad.
- [x] Must-vyn dokumenterad.
- [x] Priority, Size, Role och Iteration synliga i Epics-vyn.
- [x] Must-stories och missbruksberättelser synliga i Must-vyn.
- [x] Bilderna visar projektets verkliga läge vid dokumentationstillfället.
- [x] Inga synliga hemligheter i skärmdumparna.
- [x] Slutlig uppdatering efter verifiering av återstående obligatoriska ärenden.

### Historik och avgränsningar

Tidigare skärmdumpar från Del A bevaras separat och i repositoryts Git-historik.

Skärmdumparna från Del B visar projektläget under slutverifieringen den 13 december 2026 och ska inte tolkas som att samtliga leveransuppgifter redan är avslutade.

Projektets aktuella status framgår av GitHub Project.

## Slutverifiering av Del B – 13 december 2026

Efter manuell verifiering av MB-2 (#17) och komplettering
av integrationstesterna i PR #80 är samtliga obligatoriska
user stories och missbruksberättelser markerade som Done.

### Slutliga skärmdumpar

| Epic | Sparad bild | Visuell kontroll |
| --- | --- | --- |
| E1 | [Must – E1](del-b-final-must-e1.jpg) | 6 av 6 obligatoriska ärenden avslutade. |
| E2 | [Must – E2](del-b-final-must-e2.jpg) | 6 av 6 obligatoriska ärenden avslutade. |
| E3 | [Must – E3](del-b-final-must-e3.jpg) | 7 av 7 obligatoriska ärenden avslutade. |

### Slutlig uppföljning av obligatoriska krav

| Kategori | Färdiga | Totalt | Progress |
| --- | ---: | ---: | ---: |
| Must-user stories | 14 | 14 | 100 % |
| Must-missbruksberättelser | 5 | 5 | 100 % |
| **Totalt** | **19** | **19** | **100 %** |

### Slutlig epic-hierarki

| Epic | Avslutade underärenden | Totalt | Progress enligt GitHub |
| --- | ---: | ---: | ---: |
| E1 – Skicka och skydda serviceråd | 6 | 9 | 66 % |
| E2 – Fördela och utför kontroll | 6 | 7 | 85 % |
| E3 – Återrapport och uppföljning | 7 | 12 | 58 % |
| **Totalt** | **19** | **28** | |

### Verifiering av MB-2

- MB-2.1: Otillåten start och rapportering nekas.
- MB-2.2: Skrivning med gammal version efter omtilldelning nekas.
- MB-2.3: Otillåten åtkomst över återförsäljargränsen nekas.
- Nekade operationer bevarar status, version och händelsehistorik.
- Inga rapporter skapas vid nekad rapportering.

### Automatiserade testresultat

| Testsvit | Godkända | Misslyckade |
| --- | ---: | ---: |
| MB-2 integrationstester | 5 | 0 |
| Fullständig integrationstestsvit | 26 | 0 |

Samtliga integrationstester godkändes lokalt.
MB-2-testerna ingår i den fullständiga integrationstestsviten.

### Avgränsningar

Samtliga 19 obligatoriska user stories och
missbruksberättelser är avslutade.

Detta innebär inte att samtliga administrativa uppgifter,
leveransuppgifter eller Should- och Could-stories är avslutade.

Tidigare skärmdumpar och statusfördelningar bevaras
som historiska ögonblicksbilder av projektets utveckling.

