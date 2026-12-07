# 07 – GitHub Project och genomförandeplan

**Status:** [GitHub Project 12](https://github.com/users/NazarOps/projects/12) är skapat, offentligt och kopplat till [repot](https://github.com/NazarOps/ServiceAdviceManagement). De 36 planerade ärendena samt BUG-1 är kopplade med fält, milestones och iterationer. Vystrukturen och inbyggda automatiseringar har kopierats från [referensprojektet](https://github.com/users/klasolsson81/projects/3), utan dess issues; roller och innehåll har anpassats till detta case. Detta är historik för den tidigare planeringen; aktuell lokal plan efter kundsvaren den 7 december finns nedan. Issue-texter har därefter uppdaterats och elva nya stories skapats. Senaste CLI-listningen visade 48 objekt; slutkontroll av projektfält återstår. Inga applikationsfunktioner är implementerade.

## Lokal plan efter kundsvar – 7 december 2026

Ingen app är implementerad. Min plan med fastställda tidsregler, manuell arbetstid och svarsmål omfattar **23 stories: 14 Must, 6 Should och 3 Could**, med tre befintliga epics. Tabellen visar aktuell lokal plan med skapade issue-referenser. Varje story ska få en egen issue, epic-relation, branch och PR innan kod skrivs.

| Epic | Story | Priority | Size | Role | Use case | Vy | Issue / extern åtgärd |
| --- | --- | --- | --- | --- | --- | --- | --- |
| E1 | [US-1.1](04-user-stories.md#us-11--inloggning) Inloggning | Must | M | Alla | UC-1 | V1 | [#4](https://github.com/NazarOps/ServiceAdviceManagement/issues/4) |
| E1 | [US-1.2](04-user-stories.md#us-12--skicka-råd) Skicka råd | Must | M | Analytiker | UC-2 | V3 | [#5](https://github.com/NazarOps/ServiceAdviceManagement/issues/5) |
| E1 | [US-1.3](04-user-stories.md#us-13--alla-råd-och-status) Alla råd och status | Must | S | Analytiker | UC-3 | V2, V8 | [#6](https://github.com/NazarOps/ServiceAdviceManagement/issues/6) |
| E1 | [US-1.4](04-user-stories.md#us-14--prioritet-och-förfallodatum) Prioritet och förfallodatum | Must | M | Analytiker | UC-2, UC-10 | V3 | [#7](https://github.com/NazarOps/ServiceAdviceManagement/issues/7) |
| E1 | [US-1.5](04-user-stories.md#us-15--återkalla-före-tilldelning) Återkalla före tilldelning | Must | S | Analytiker | UC-9 | V8 | [#47](https://github.com/NazarOps/ServiceAdviceManagement/issues/47) |
| E1 | [US-1.6](04-user-stories.md#us-16--redigera-före-tilldelning) Redigera före tilldelning | Should | M | Analytiker | UC-10 | V3, V8 | [#48](https://github.com/NazarOps/ServiceAdviceManagement/issues/48) |
| E1 | [US-1.7](04-user-stories.md#us-17--korrigera-motorns-återförsäljare) Korrigera motorns återförsäljare | Should | M | Analytiker | UC-11 | V3 | [#49](https://github.com/NazarOps/ServiceAdviceManagement/issues/49) |
| E1 | [US-1.8](04-user-stories.md#us-18--sortera-efter-förfallodatum) Sortera efter förfallodatum | Should | S | Analytiker | UC-3 | V2 | [#50](https://github.com/NazarOps/ServiceAdviceManagement/issues/50) |
| E2 | [US-2.1](04-user-stories.md#us-21--återförsäljarens-motorer-och-inkorg) Återförsäljarens motorer och inkorg | Must | M | Återförsäljarchef | UC-3 | V4, V5 | [#8](https://github.com/NazarOps/ServiceAdviceManagement/issues/8) |
| E2 | [US-2.2](04-user-stories.md#us-22--tilldela-tekniker) Tilldela tekniker | Must | M | Återförsäljarchef | UC-4 | V5 | [#9](https://github.com/NazarOps/ServiceAdviceManagement/issues/9) |
| E2 | [US-2.3](04-user-stories.md#us-23--omtilldela-före-start) Omtilldela före start | Must | S | Återförsäljarchef | UC-4 | V5 | [#10](https://github.com/NazarOps/ServiceAdviceManagement/issues/10) |
| E2 | [US-2.4](04-user-stories.md#us-24--läsa-tillgängliga-råd-och-påbörja-eget) Läsa tillgängliga råd och påbörja eget | Must | M | Tekniker | UC-3, UC-5 | V6, V7 | [#11](https://github.com/NazarOps/ServiceAdviceManagement/issues/11) |
| E2 | [US-2.5](04-user-stories.md#us-25--omtilldela-under-pågående-kontroll) Omtilldela under pågående kontroll | Should | M | Återförsäljarchef | UC-4 | V5 | [#51](https://github.com/NazarOps/ServiceAdviceManagement/issues/51) |
| E3 | [US-3.1](04-user-stories.md#us-31--återrapportera-två-utfall) Återrapportera två utfall | Must | L | Tekniker | UC-6 | V7 | [#12](https://github.com/NazarOps/ServiceAdviceManagement/issues/12) |
| E3 | [US-3.2](04-user-stories.md#us-32--läsa-alla-tillgängliga-rapporter) Läsa alla tillgängliga rapporter | Must | S | Analytiker | UC-7 | V8 | [#13](https://github.com/NazarOps/ServiceAdviceManagement/issues/13) |
| E3 | [US-3.3](04-user-stories.md#us-33--svarsfrekvens-och-träffsäkerhet) Svarsfrekvens och träffsäkerhet | Must | M | Analytiker | UC-7 | V2 | [#14](https://github.com/NazarOps/ServiceAdviceManagement/issues/14) |
| E3 | [US-3.4](04-user-stories.md#us-34--grundläggande-händelsehistorik) Grundläggande händelsehistorik | Must | M | Alla | UC-7 | V8 | [#15](https://github.com/NazarOps/ServiceAdviceManagement/issues/15) |
| E3 | [US-3.5](04-user-stories.md#us-35--avsluta-serviceråd) Avsluta serviceråd | Must | S | Analytiker | UC-8 | V8 | [#52](https://github.com/NazarOps/ServiceAdviceManagement/issues/52) |
| E3 | [US-3.6](04-user-stories.md#us-36--annan-faktisk-rapportör) Annan faktisk rapportör | Should | M | Tekniker | UC-6 | V7, V8 | [#53](https://github.com/NazarOps/ServiceAdviceManagement/issues/53) |
| E3 | [US-3.7](04-user-stories.md#us-37--utökad-grundhistorik) Utökad grundhistorik | Should | S | Alla | UC-7 | V8 | [#54](https://github.com/NazarOps/ServiceAdviceManagement/issues/54) |
| E3 | [US-3.8](04-user-stories.md#us-38--detaljerad-ändringshistorik) Detaljerad ändringshistorik | Could | M | Alla | UC-7 | V8 | [#55](https://github.com/NazarOps/ServiceAdviceManagement/issues/55) |
| E3 | [US-3.9](04-user-stories.md#us-39--kommentarer-inom-råd) Kommentarer inom råd | Could | M | Alla | UC-3, UC-7 | V8 | [#56](https://github.com/NazarOps/ServiceAdviceManagement/issues/56) |
| E3 | [US-3.10](04-user-stories.md#us-310--åtgärdsgrad) Åtgärdsgrad | Could | S | Analytiker | UC-7 | V2 | [#57](https://github.com/NazarOps/ServiceAdviceManagement/issues/57) |

Storleksändringar i befintliga stories: US-1.4 S → M (datumvalidering), US-2.1 S → M (motorläsning) och US-3.1 M → L (två utfall, förklaringar och tidsberoenden). Övriga befintliga storlekar behålls preliminärt. US-2.3 är Must före start; US-2.5 bär Should-delen under pågående kontroll. US-3.4 är Must-grundhistorik; US-3.7/3.8 bär Should/Could. E1–E3 behåller prioritet Must och storlek L som preliminära epic-bedömningar, inte summerade arbetstimmar.

## Synkronisering med origin/main och senaste beslut

K1–K19 och designbeslut D1–D14 följer origin/main (5ebf521). D15–D21 kompletterar registret. Alla aktuella UC-/story-/MB-hänvisningar har rättats; Project-uppgifternas D1–D5 (#21–#25) är fortsatt en separat namnrymd. De befintliga issue-numren bevaras.

US-1.4 och #7 ska få uppdaterat AK-1.4.3 med tidsfristerna 14/7/3 kalenderdagar samt AK-1.4.4 om oförändrad tidsfrist och rapportering senast på förfallodatumet. US-3.1 och #12 ska få WorkDurationMinutes i modell/DTO/formulär samt AK-3.1.8. US-3.3 och #14 ska ange 95 % som mitt mål och få AK-3.3.5. Prioriteringar/storlekar i tabellen behålls; nya preciseringar ligger inom dessa stories. Inga nya story-issues behövs utöver de elva redan listade. Issue-texterna har därefter uppdaterats; implementation och slutverifiering återstår.

## Komplettering den 8 december – lärarens återkoppling

Återkopplingen från Nemanja är återgiven som underlag i min senaste instruktion: egen analys och motiveringar ska bevaras, Sams svar ska kopplas till påverkan, prioritet/datum ska vara obligatoriska och High inom tre dagar ska framgå. Mina fem AI-granskningspunkter och redovisningen av behållna/ändrade/avvisade AI-förslag slutför jag själv. Prototypen ska få en tillgänglig publiceringslänk och jag ska själv klicka igenom samtliga tre roller.

Nuvarande hinder inför kompletteringen är att Pages-publicering inte är genomförd/verifierad och min personliga genomgång inte kan ersättas av automatiska tester. [Publiceringsinstruktionerna](05-design/README.md#publicering-via-github-pages--förberedda-instruktioner) är förberedda. Mitt befintliga innehåll och kryss i AI-loggen bevaras; Codex slutför inte mina personliga granskningspunkter.

## Externa ändringar att godkänna

**Historisk ändringsplan före uppdateringarna den 7 december.** Issue-texterna har därefter uppdaterats och #47–#57 skapats. Senaste CLI-listningen visade 48 objekt. Slutkontroll av fält, vyer och automatiseringar återstår. GitHub Project-länken, issue-registret och Project-fälten har endast lästs den 7 december. Vid den tidigare kontrollen returnerade Project 37 objekt; #24 är Closed/Done, övriga #1–#37 är Open/Backlog. Kontrollen bevisar inte automatisk statusflytt eller min granskning.

### Befintliga issues – tidigare ändringsplan

| Issue | Konkret föreslagen ändring |
| --- | --- |
| #1–#3 | Behåll epic-ID och historik; uppdatera omfattning och sub-issue-listor enligt aktuell lokal tabell. |
| #4 | En enda roll och serverstyrd återförsäljartillhörighet i kriterierna. |
| #5 | Obligatorisk typ, rubrik, prioritet, datum och automatisk mottagare; uppdatera AK-1.2.1–4. |
| #6 | Titel och kriterier: analytikern läser alla råd, inte bara egna; uppdatera storyankare. |
| #7 | Could → Must, S → M; Low/Medium/High och obligatoriskt manuellt datum med backendvalidering; ange D8/D15: manuellt datum inom 14/7/3 kalenderdagar från Sent. Tidsfristen är uppfylld om rådet når Reported senast på förfallodatumet. Tilldelning, omtilldelning och start återställer inte tidsfristen. |
| #8 | S → M; inkludera chefens egen motorlista och organisationsfilter. |
| #9 | Tilldelning och Must-grundhändelse i samma transaktion. |
| #10 | Should → Must; omtilldelning före start behåller Assigned och får inte generellt ta bort legitim läsrätt. Hänvisa pågående del till nya US-2.5. |
| #11 | Teknikern läser egna tilldelade och egen återförsäljares öppna råd; bara egna Assigned får startas; InProgress obligatoriskt. |
| #12 | M → L; två obligatoriska rapportutfall, faktisk ReportedById, WorkDurationMinutes, förklaring och atomär rapport/Reported enligt D10/D16/D19. |
| #13 | Alla analytikers rapporter får läsas; visa båda utfallen och skilj tilldelad från faktisk rapportör. |
| #14 | Should → Must; globala svarsfrekvens/träffsäkerhet ersätter egna råd/median svarstid. Målvärdet 95 % är mitt D17; period/återkallningsregel är öppna. |
| #15 | Could → Must; Created/Assigned/Reported/Closed med användare/tid. Utökad/detaljerad historik till egna stories. |
| #16–#20 | Synka MB-kriterier, särskilt #17: legitim läsning av kollegors öppna råd är inte missbruk; skilj nekad start från Should-rapportering. Sätt #16 Role till Alla eftersom organisationsgränsen testas för både chef och tekniker; behåll övriga MB-roller enligt respektive angreppsförsök. |
| #21–#23 | Kundsvar, återställd K1–K19-/D1–D14-numrering från origin/main (5ebf521), elva UC, 23 stories, uppdaterad prototyp och faktisk verifieringsstatus. Behåll uppgifts-ID D1–D3. |
| #24 | Behåll faktisk stängningshistorik. Ny publicering är inte genomförd i denna uppgift; ändra inte tidigare Done retroaktivt. |
| #25, #30 | Ta nya faktiska boardbilder efter godkända externa ändringar; Epics ska visa Iteration. |
| #26–#29 | Synka schema/DTO:er, öppna beroenden, CI-testplan, alla tre roller och utökat Must-flöde inför drift/demo. |
| #31–#34 | Behåll villkorliga VG-uppgifter och verklig historik; uppdatera eventuell gammal standardtext om att kundsvar saknas. |
| #35 | Ta bort villkoret att US-3.3 bara byggs vid VG: funktionen är Must. Faktisk mätning, resultatredovisning och egen reflektion kvarstår som VG-bevis. |
| #36 | Synka fastställt Won't-scope; ingen återöppning, permanent radering eller formell godkännandeprocess. |
| #37 | Notera faktisk listning med 37 objekt; automatisk PR-/mergeflytt återstår att verifiera. Stäng inte utan verkliga bevis. |

Alla berörda gamla storyankare i issue-texter ska bytas till nuvarande rubriker i 04. Gamla standardtexter om att kundsvar saknas behöver uppdateras i #1–#36 där de förekommer. Titlar och kriterier ska beskriva nuvarande beteende utan att tidigare diskussion/historik raderas. Kopiera de faktiska AK-/MB-kriterierna från [04](04-user-stories.md), inte bara tabellens korttext.

### Nya issues skapade den 7 december

| Story / föreslagen titel | Epic | Priority | Size | Role | Spårning och kriterier | Issue |
| --- | --- | --- | --- | --- | --- | --- |
| US-1.5: Återkalla före tilldelning | E1 | Must | S | Analytiker | [US-1.5](04-user-stories.md#us-15--återkalla-före-tilldelning); UC-9; V8 | [#47](https://github.com/NazarOps/ServiceAdviceManagement/issues/47) |
| US-1.6: Redigera före tilldelning | E1 | Should | M | Analytiker | [US-1.6](04-user-stories.md#us-16--redigera-före-tilldelning); UC-10; V3, V8 | [#48](https://github.com/NazarOps/ServiceAdviceManagement/issues/48) |
| US-1.7: Korrigera motorns återförsäljare | E1 | Should | M | Analytiker | [US-1.7](04-user-stories.md#us-17--korrigera-motorns-återförsäljare); UC-11; V3 | [#49](https://github.com/NazarOps/ServiceAdviceManagement/issues/49) |
| US-1.8: Sortera efter förfallodatum | E1 | Should | S | Analytiker | [US-1.8](04-user-stories.md#us-18--sortera-efter-förfallodatum); UC-3; V2 | [#50](https://github.com/NazarOps/ServiceAdviceManagement/issues/50) |
| US-2.5: Omtilldela under pågående kontroll | E2 | Should | M | Återförsäljarchef | [US-2.5](04-user-stories.md#us-25--omtilldela-under-pågående-kontroll); UC-4; V5 | [#51](https://github.com/NazarOps/ServiceAdviceManagement/issues/51) |
| US-3.5: Avsluta serviceråd | E3 | Must | S | Analytiker | [US-3.5](04-user-stories.md#us-35--avsluta-serviceråd); UC-8; V8 | [#52](https://github.com/NazarOps/ServiceAdviceManagement/issues/52) |
| US-3.6: Annan faktisk rapportör | E3 | Should | M | Tekniker | [US-3.6](04-user-stories.md#us-36--annan-faktisk-rapportör); UC-6; V7, V8 | [#53](https://github.com/NazarOps/ServiceAdviceManagement/issues/53) |
| US-3.7: Utökad grundhistorik | E3 | Should | S | Alla | [US-3.7](04-user-stories.md#us-37--utökad-grundhistorik); UC-7; V8 | [#54](https://github.com/NazarOps/ServiceAdviceManagement/issues/54) |
| US-3.8: Detaljerad ändringshistorik | E3 | Could | M | Alla | [US-3.8](04-user-stories.md#us-38--detaljerad-ändringshistorik); UC-7; V8 | [#55](https://github.com/NazarOps/ServiceAdviceManagement/issues/55) |
| US-3.9: Kommentarer inom råd | E3 | Could | M | Alla | [US-3.9](04-user-stories.md#us-39--kommentarer-inom-råd); UC-3, UC-7; V8 | [#56](https://github.com/NazarOps/ServiceAdviceManagement/issues/56) |
| US-3.10: Åtgärdsgrad | E3 | Could | S | Analytiker | [US-3.10](04-user-stories.md#us-310--åtgärdsgrad); UC-7; V2 | [#57](https://github.com/NazarOps/ServiceAdviceManagement/issues/57) |

Gemensamt för dessa elva nya issues: Typ Story, etiketten story samt frontend/backend efter innehåll, Iteration Del B – v50 och milestone Del B – Bygg och leverera (13 december). Ärendena har skapats med Backlog som startläge. Kontrollera sub-issue-kopplingar till #1/#2/#3 och Priority, Size och Role enligt tabellen. Verkliga issue-nummer finns nu i 03/04/07. Öppna beroenden kvarstår.

### Project-fält, Must-vy och projektbeskrivning

Vid den tidigare läskontrollen hade #7/#15 fortfarande Could och #10/#14 Should. Därför saknas dessa fyra nuvarande Must-stories i ett korrekt filtrerat befintligt Must-urval. Då saknades även US-1.5 och US-3.5. Dessa är nu #47 och #52. Prioritetsändringarna har rapporterats genomförda; Must-vyn behöver fortfarande slutkontrolleras.

Stories och prioriteringar är godkända av mig. De planerade prioritets- och storleksändringarna har rapporterats genomförda och de nya Must-stories har skapats. Slutkontroll återstår. Behåll Must-vyn för endast Typ Story och Priority Must, grupperat efter Parent issue. Om vyn använder etiketten story ska alla story-issues ha den. Kontrollera att exakt de 14 Must-stories i tabellen visas med rätt epic och att Should/Could inte följer med. Vyer, filter och automatiseringar ska kontrolleras i den riktiga boarden; lokala dokument ändrar dem inte.

Uppdatera Project-beskrivning/README med mottagna kundsvar, aktuella huvudmått och min återstående granskning. Behåll milestones och iterationer; föreslå inga retroaktiva statusflyttar. Ta nya bilder av Board, Epics, Roadmap och Must efter ändringar; gamla bilder sparas som historik.

## Plan för Del B – 7–13 december 2026

Detta är en plan, inte arbetshistorik. Ingen app finns den 7 december. 14 Must-stories plus setup, tester, drift och demo gör veckan pressad. Genomförbarheten kan inte garanteras med öppna Must-regler; prioritera deras beslut den 7–8 december och håll Should/Could utanför huvudleveransen tills Must fungerar.

| Datum | Planerat resultat | Beroende / verifiering |
| --- | --- | --- |
| 7 dec | Slutgranska kundsvar och dokument; inhämta Del A-besked; förbered konkreta issue-ändringar | Jag granskar K-/D-numrering och verksamhetsregler; extern uppdatering kräver mitt godkännande. |
| 8 dec | Komplettering senast 23:59; besluta öppna Must-regler; förbered API/lager/Identity/EF/migreringar/seed och PR-CI i Del B | Följ Del A-besked. Tidsfrister och manuell arbetstid är beslutade i D15–D16. Tidszon, dygnsgräns, arbetstidens gränser, öppna statusar, rapportmatris, rapportör utan möjlig tilldelning och mätavgränsning behöver fortfarande beslutas. |
| 9 dec | US-1.1–1.5: skapa/läsa alla råd, prioritet/datum, återkallning och resurskontroll | Issues före kod, testspecifikation och faktisk PR per story. |
| 10 dec | US-2.1–2.4: egen motor-/rådlista, tilldelning/omtilldelning före start och obligatoriskt InProgress | Positiva läsfall och nekad åtkomst för chef/tekniker. |
| 11 dec | US-3.1/3.2/3.4/3.5: två utfall, atomär rapport, grundhistorik och avslut | Samtidighet/dubbletter, olöst problem kan avslutas, ingen återöppning. |
| 12 dec | US-3.3 huvudmått; fullständiga tester, publik drift, lokala körinstruktioner och testkonton | Minst 10 enhets- och 5 integrationstester; nekanden för alla tre roller; grön CI. |
| 13 dec | Verifiering av driftsatt huvudflöde, boardbilder, högst 5 min demo, v1.0 och samma länkar på DOJO/Learnpoint före 23:59 | Avsätt dagen för rättningar/leverans; flytta inte återstående Must till frivilligt. |

Should/Could och VG:s Docker/CD/säkerhetstillägg/reflektion planeras endast inom faktiskt återstående kapacitet. Mätvärdesfunktionen är Must; faktiska VG-mätbevis är ett separat leveranskrav. Om Must-beslut eller genomförande drar ut på tiden behöver jag justera genomförandeplanen med läraren, utan att redovisa ofärdigt som klart.

## Verifiering och extern driftstörning – historiska observationer

Den 2 december kontrollerades kopplingarna från varje issue till Project, samtliga fält, milestones, epic-relationer och säkerhetsetiketter. Board är grupperad efter Status; Epics och Must efter Parent issue. Roadmap använder Iteration som tidsunderlag. Sex inbyggda automatiseringar är aktiverade.

Samtidigt visade både den publika boardsidan och `projectV2.items` noll objekt, trots sparade medlemskap och fält på ärendena. GitHub rapporterade då en [driftstörning för bland annat Issues och Projects](https://www.githubstatus.com/incidents/121bhnw0ptrb). Den observerade begränsningen och återkontroll av automatiseringarnas faktiska beteende följs i [BUG-1, #37](https://github.com/NazarOps/ServiceAdviceManagement/issues/37). Aktiverad konfiguration är inte ett bevis på att fördröjda händelser redan har behandlats.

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

## Epics och story-issues – historisk plan före kundsvaren

Historik: E1, E2 och E3 skapades som epic-issues med de ursprungliga tolv stories som sub-issues. Tabellens gamla prioriteringar och titlar är inte aktuellt lokalt kravunderlag. Samtliga nedan börjar i **Backlog** vid faktisk skapandetid. Storyernas Typ är **Story**, Iteration **Del B – v50** och milestone **Del B – Bygg och leverera**. Lägg dem i Ready först när underlag och beroenden räcker.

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

Epic-fält: Typ Epic, Role Alla, Size L, Priority Must, Status Backlog och Iteration Del B – v50. Storlekar är preliminära relativa uppskattningar. I den tidigare planeringen var US-3.3 Should och kopplad till VG. Efter kundsvaren är US-3.3 Must även för G.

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

## Missbruksberättelser och övrigt arbete – historiskt planeringsunderlag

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

## Verkliga GitHub-ärenden – historiskt register med bevarade nummer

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
