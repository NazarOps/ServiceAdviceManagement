# AI-logg

Uppgiften tillåter AI som hjälpmedel men kräver att analysen av kunden och kundfrågorna är studentens egna. Studenten ska kunna förklara allt som lämnas in. Denna fil är repots AI-logg; uppgiftens benämning `docs/ai-logg` motsvaras här av det befintliga filnamnet `docs/AI-log.md`.

## 2026-12-02 – Dokumentationsutkast

| Område | Faktisk användning |
| --- | --- |
| Verktyg | Codex/ChatGPT; lokal textutläsning av kursunderlagen. |
| Underlag | Kursens case och uppgiftstext, numera samlade i [case-underlaget](underlag/case-volvo-penta.md) och [uppgiftsunderlaget](underlag/inlamningsuppgift-1.md), samt befintlig filstruktur och studentens GitHub-adress. |
| Bearbetning | Läste krav och caset; strukturerade dokumentation; tog fram förslag till personas, avgränsning, use cases, stories, missbruksberättelser, wireframes, teknisk plan och Project-plan. |
| Kundfrågor | Återgav de tio redan publicerade frågorna från Nazar K:s kommentar i casets Learnpoint-tråd. Inga nya frågor publicerades och inga kundsvar skapades. |
| Övrig kontroll | Läste offentlig företagsbakgrund via källänkarna i caset och GitHub-metadata. Ingen testning av företagets system eller kontakt med företaget utfördes. |
| Ändringar i repot | Fyllde befintliga Markdown-filer, lade till klickbar Markdown-skiss, Project-plan och board-checklista samt anpassade AGENTS och bidragsregler. Ingen applikationskod byggdes. |
| Korrigeringar av tidigare utkast | Ersatte generella scaffold-råd med uppgiftens .NET 10/React-krav, tre roller, minsta testantal, workflow och uttryckliga spelregler. Skilde kundfakta från arbetsantaganden. |
| Dokumentkontroll | Kontrollerade 16 Markdown-filer och 107 lokala länkar inklusive rubrikmål, tomma filer, kodblock och avslutande whitespace: inga fel hittades. Räknade sju use cases, tolv stories, fem missbruksberättelser och åtta wireframes. Ingen visuell Mermaid-rendering, appkörning eller applikationstestning genomfördes. |

## 2026-12-02 – Kursunderlag och GitHub-planering

Kurscaset och uppgiftskraven sammanställdes i två fristående Markdown-underlag; dokumentens källhänvisningar uppdaterades. På studentens begäran skapades GitHub Project, 36 planerade issues, tre epic-hierarkier, två milestones och nödvändiga fält/etiketter. Ett separat BUG-1-ärende lades till för det observerade listningsproblemet under GitHubs pågående driftstörning. Verkliga länkar och kriterie-id:n lades in i dokumentationen. Detta är planering och publicering av utkast, inte egen genomförd kundanalys eller implementerad funktionalitet.

## 2026-12-06 – README-länkar och leveransstatus

På studentens begäran uppdaterade Codex de tre README-filerna med länkar till den tillagda HTML-prototypen och de fyra faktiska boardbilderna. Designens README fick öppningsinstruktioner, rollflöden och en kopplingstabell mellan dokumentens V1–V8 och HTML-filens sidnummer. Rotens README beskriver nu den visuella prototypen och att boardbilderna visar ärenden. Boardens README skiljer sparade bilder från fullständig verifiering; Iteration syns ännu inte i den kontrollerade Epics-bilden.

Studenten har i samtalet tillfört och justerat prototypen samt lagt till och ersatt boardbilder efter granskning. Detta dokumenterar de observerade leveranserna, inte en genomförd egen kundanalys. Inga kundsvar eller personliga reflektioner har skapats i detta arbete. Verifiering: 18 Markdown-filer och 174 lokala länkar inklusive rubrikmål kontrollerades utan saknade mål. HTML-prototypens 49 sidlänkar pekar på befintliga mål bland dess 11 sidor. `git diff --check` gav inga fel. Ingen klicktestning i webbläsare genomfördes.

## 2026-12-06 – Studentens uppgift om kundåterkoppling

Studenten uppgav att kunden ännu inte hade återkopplat, att kundsvar därför inte hade påverkat lösningen och att svar fortfarande inväntades. På studentens begäran förde Codex in uppgiften i `docs/reflektion.md` och justerade dokumentets status. AI:s bidrag var språklig bearbetning och införande av studentens egen uppgift; inga kundsvar eller andra personliga erfarenheter lades till.

## Studentens granskning – återstår

Studentens tillförda prototyp och boardbilder beskrivs ovan. Egen bearbetning av kundanalysen och motivering av AI-förslagen återstår att redovisa. Analysutkastet är ett AI-assisterat underlag, inte ett intyg på egen genomförd analys. Före inlämning ska studenten:

- [ ] Kontrollera företagsbeskrivningen och formulera sin egen analys av problemet, användarna och scope.
- [ ] Bedöma om de föreslagna personas och lösningsreglerna stämmer; ändra eller ta bort sådant som inte kan motiveras.
- [ ] Föra in verkliga kundsvar och uppdatera alla följdändringar.
- [ ] Kontrollera spårning, tekniska val och vad prototypformatet behöver omfatta.
- [ ] Beskriva vilka AI-förslag som behölls, ändrades eller avvisades och varför.

## Mall för nästa verkliga loggpost

| Datum | AI användes till | Förslag jag kontrollerade | Vad jag själv ändrade och varför | Verifiering |
| --- | --- | --- | --- | --- |
| Fyll i efter faktiskt arbete | — | — | — | — |

Påstå inte att tester, kundmöten, mätningar eller egna reflektioner har genomförts om de inte har det. Publicera inga hemligheter eller verkliga personuppgifter i promptar eller logg.
