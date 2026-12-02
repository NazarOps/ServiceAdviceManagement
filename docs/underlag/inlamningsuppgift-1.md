# Inlämningsuppgift 1 – Förstå kunden och bygg lösningen

Sammanställning av kursens uppgiftskrav i **Objektorienterad programmering, avancerad (NET25GB_OPAV)**, tillgängliga 2026-12-02. Kursens original och eventuella senare förtydliganden finns på [Learnpoint: Inlämningsuppgift 1](https://nbi-handelsakademin.learnpoint.se/GroupForms/Group_LearningContent_Item.aspx?Id=5945&ItemId=23738). Detta underlag innehåller uppgiftskrav, inte studentens egna lösningsbeslut.

## Uppdraget

Uppgiften är individuell, utgör Kunskapskontroll 1 och betygssätts med IG, G eller VG. Studenten väljer ett fiktivt kundcase inspirerat av ett produktbolag i Göteborg eller Mölndal. Beskrivningen är avsiktligt ofullständig och behöver undersökas genom kundfrågor.

- **Del A, vecka 4:** förstå företaget, användarna och problemet före implementation.
- **Del B, vecka 5:** bygg och driftsätt lösningen efter besked om Del A.

Projektets valda case är [Volvo Penta](case-volvo-penta.md).

## Tidslinje

Alla klockslag nedan avser kursens lokala tid i Sverige, år 2026.

| Händelse | Tid |
| --- | --- |
| Uppgiften och tio case publiceras | Måndag 30 november |
| Välj case på Learnpoint | 30 november kl. 23:59 |
| Sista dag för kundfrågor | Onsdag 2 december kl. 23:59 |
| Kunden besvarar frågorna | Torsdag 3 december |
| Livefrågestund med följdfrågor | Fredag 4 december |
| Inlämning Del A | Söndag 6 december kl. 23:59 |
| Besked på Del A | Måndag 7 december |
| Komplettering vid Ej godkänd | Tisdag 8 december kl. 23:59 |
| Inlämning Del B | Söndag 13 december kl. 23:59 |

Case väljs genom en kommentar på företagets Learnpoint-sida. Högst tre studenter per case; de tre första kommentarerna gäller. Om valet uteblir kan ett case tilldelas.

## Spelregler

- Företaget har inte beställt något. Caset är fiktivt och ska inte framställas som ett verkligt kunduppdrag.
- Kontakta inte företaget som uppdragstagare och använd inte dess logotyp i publicerat material.
- Testa aldrig företagets riktiga system, sidor eller appar. Vecka 3:s spelregler gäller fortfarande.
- Använd endast påhittad data; inga riktiga personer, kunder, adresser eller personnummer.
- Nemanja spelar kunden. Kundfrågor ställs på casets Learnpoint-sida.
- AI får användas som hjälpmedel. En kort AI-logg ska beskriva användningen och studentens ändringar. Kundanalysen och frågorna ska vara studentens egna.
- Studenten måste kunna förklara hela inlämningen. Inlämningsuppgift 3 innehåller en kodintervju.

## Kundfrågor

Ställ högst tio numrerade frågor per student, före deadline, som kommentar på det valda casets sida. Läs först beskrivningen och andra studenters frågor. Frågor som redan besvarats i beskrivningen eller av andra får inget nytt svar.

Kunden svarar i samma tråd och alla på caset får använda de gemensamma svaren. Bra frågor undersöker användare, ansvar, arbetsflöden, fel, prioriteringar och avgränsningar. Fredagens frågestund ger utrymme för följdfrågor.

## Del A – Obligatoriska leveranser

Använd ett nytt GitHub-repo. Del A-dokumentationen ska ligga i `docs/` som Markdown. Uppgiften anger filnamnsstammar utan svenska tecken; detta repo behåller sina befintliga svenska filnamn och länkar dem från README.

| Del | Krav | Fil i detta repo |
| --- | --- | --- |
| 1. Företaget | Beskriv företaget med egna ord och källor, intressenter, minst två personas med en per användarroll, problemet i en mening samt vad som ingår och inte ingår. | [01-företaget.md](../01-företaget.md) |
| 2. Kundfrågor | Redovisa egna frågor, kundens svar och hur varje svar förändrade lösningen. | [02-kundfrågor.md](../02-kundfrågor.md) |
| 3. Use cases | Use case-diagram i Mermaid eller bild och minst fyra use cases. Varje fall har aktör, förvillkor, huvudflöde, alternativ och felflöden. | [03-use-cases.md](../03-use-cases.md) |
| 4. Stories | Minst tolv user stories med id, acceptanskriterier i Givet/När/Så och MoSCoW-prioritet. Minst tre missbruksberättelser med id och nekandekriterier. | [04-user-stories.md](../04-user-stories.md) |
| 5. Design | Skisser, wireframes för minst fem vyer och en länk till en klickbar prototyp, exempelvis Figma, med huvudflödet för varje roll. | [05-design/](../05-design/README.md) |
| 6. Teknik | Domänmodell eller ER-diagram, arkitekturskiss, API-endpoints, behörighetsmatris med datagränser och två verksamhetsmått. | [06-teknisk-plan.md](../06-teknisk-plan.md) |
| 7. Planering | GitHub Project enligt kraven nedan. | [07-github-project.md](../07-github-project.md) |

README ska länka till samtliga delar, prototypen och det verkliga GitHub Project.

## GitHub Project – Obligatoriska krav

Projektet ska visa hela uppgiften och den faktiska arbetsprocessen, inte enbart ett slutläge.

| Fält enligt kursuppgiften | Värden |
| --- | --- |
| Status | Backlog, Ready, In progress, In review, Done |
| Priority | Must, Should, Could, Won't |
| Size | XS, S, M, L, XL |
| Type | Epic, Story, Missbruksberättelse, Task, Design, Docs, Bug |
| Role | Den användarroll som arbetet gäller |
| Iteration | Del A – v49 och Del B – v50, en vecka per iteration |

I detta repos arbetsflöde benämns Type-fältet **Typ**; se [CONTRIBUTING](../../CONTRIBUTING.md).

- Minst tre epic-issues. Varje user story ska vara en sub-issue till sin epic.
- Varje story-issue innehåller storyn, kriterier som checklista, länk till rätt use case och samtliga fältvärden.
- Missbruksberättelser märks med `security`.
- Etiketter: `story`, `security`, `use-case`, `design`, `docs`, `bug`, `frontend`, `backend`, `infra`.
- Milestones: **Del A – Förstå kunden** den 6 december och **Del B – Bygg och leverera** den 13 december.
- Minst fyra vyer: board per Status; tabell per epic med Priority, Size, Role och Iteration; roadmap per iteration eller datum; Must-vy med endast Must-stories per epic.
- Issues skapas före kod. En branch och PR per story. PR:n stänger rätt issue med `Closes #<nr>`.
- Aktivera automatisering för nya objekt till Backlog och mergad PR till Done.
- Spara en skärmdump av varje vy i `docs/board/` vid båda inlämningarna.
- Boardhistoriken ska visa det verkliga arbetet. Fyll inte i en påhittad process i efterhand.

## Besked och godkännande av Del A

**Godkänd:** börja bygga. **Godkänd med justeringar:** börja bygga och åtgärda feedback under veckan. **Ej godkänd:** komplettera senast 8 december kl. 23:59; börja ändå bygga det som är säkert enligt uppgiftens instruktion.

För godkänd Del A ska alla sju delar finnas och hänga ihop. Varje story ska kunna spåras till use case, prototypvy och issue. Behörighetsmatrisen ska täcka samtliga roller och vilken data de får se. Must-stories ska lösa huvudproblemet och vara genomförbara på en vecka. Kundsvarens konsekvenser ska synas.

## Del B – Implementation och leverans

Bygg alla Must-stories med:

- .NET 10 Web API med tydliga lager, DTO:er, validering och felhantering.
- Databas, EF Core, migreringar och påhittad testdata.
- React-frontend för Must-vyerna med laddnings- och feltillstånd.
- Inloggning och minst två roller. Följ Del A:s behörighetsmatris: varje roll ser endast tillåten data; övrig åtkomst nekas med 401, 403 eller 404.
- Minst tio enhetstester och fem integrationstester med WebApplicationFactory. Testerna ska bevisa både acceptans- och missbrukskriterier.
- GitHub Actions som bygger och testar varje PR, med grönt resultat.
- Inga hemligheter i repot.
- Driftsättning på publik adress, exempelvis Azure eller annan lämplig plattform.

Del B-inlämningen innehåller repo-länk med tagg **v1.0**, driftlänk och Project-länk. README ska ha testkonton per roll med enbart påhittade demolösenord, lokala körinstruktioner och alla relevanta länkar. Lämna också en demovideo på högst fem minuter: huvudflödet för varje roll och minst ett missbruksförsök som nekas.

## Betygskrav

**G** kräver godkänd Del A, samtliga uppfyllda Must-stories, testbevisad inloggning/rollhantering/dataavgränsning, grön CI, publik drift, README, demo och ett GitHub Project som uppfyller kraven och visar arbetsförloppet.

**VG** kräver dessutom:

1. Docker och docker compose samt CD till drift direkt från GitHub Actions.
2. Faktiskt uppmätta resultat för Del A:s två verksamhetsmått, redovisade i README.
3. Minst ett säkerhetstillägg från vecka 4, övning 12 eller 13: roterande refresh tokens eller ett tak för inloggningsförsök.
4. Egen säkerhetsgenomgång med vecka 3:s curl-metod mot den egna driftsatta appen, dokumenterad med fynd och rättningar i [säkerhet.md](../säkerhet.md).
5. Egen [reflektion](../reflektion.md) om designbeslut, kundsvarens påverkan, avvägningar och nästa version.
6. Spårning från varje story till mergad PR samt en verklig boardhistorik med löpande arbete under veckan.

## Koppling till kursens lärandemål

| Mål | Tillämpning i uppgiften |
| --- | --- |
| Kunskaper 1–2 | API, lager, DTO:er och ändringsbara/återanvändbara komponenter. |
| Kunskaper 3–4 | Tester utifrån kriterier, inklusive enhets- och integrationstester. |
| Kunskaper 5 | Driftsättning; Azure räknas i uppgiften. |
| Kunskaper 6 | Självständigt arbete från kundförståelse till drift. |
| Färdigheter 7 | GitHub Project, branches, PR:er och CI. |
| Färdigheter 8 | Inloggning, behörighet och dataavgränsning. |
| Färdigheter 9 | Databas, migreringar och relationer. |
| Kompetenser 10 | Driftsatt klient-/serverlösning. |
| Kompetenser 11 | Förklara val genom README, use cases, reflektion och demo. |

## Inlämning på två ställen

Lämna samma faktiska länkar i både DOJO och Learnpoint före respektive deadline. I DOJO används Del A-/Del B-uppgifterna för Inlämningsuppgift 1. På Learnpoint används **Inlämningsuppgift 1 – Del A: Inlämning** respektive **Del B: Inlämning**.

Del A: repo, GitHub Project och prototyp. Del B: repo/tagg, GitHub Project, driftsatt app och demo. Ge Nemanja läsrättighet om repot är privat. Val av case och kundfrågor görs på casets Learnpoint-sida.

## Vidare läsning från uppgiften

- [GitHub Projects: snabbstart](https://docs.github.com/en/issues/planning-and-tracking-with-projects/learning-about-projects/quickstart-for-projects).
- [GitHub: sub-issues](https://docs.github.com/en/issues/tracking-your-work-with-issues/using-issues/adding-sub-issues).
- [GitHub Projects: inbyggda automatiseringar](https://docs.github.com/en/issues/planning-and-tracking-with-projects/automating-your-project/using-the-built-in-automations).
- [Mermaid: ER-diagram](https://mermaid.js.org/syntax/entityRelationshipDiagram.html).
- [Figma för utbildning](https://www.figma.com/education/).
