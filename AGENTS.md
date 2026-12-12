# Repository Guidelines

## Uppdrag och underlag

Individuell kursuppgift: ett fiktivt Volvo Penta-case om serviceråd och återrapportering. Läs [caset](docs/underlag/case-volvo-penta.md), [uppgiftskraven](docs/underlag/inlamningsuppgift-1.md) och aktuella kundsvar före ändringar. README är dokumentationsindex; `docs/01`–`04` beskriver analys, frågor, use cases och stories. `docs/05-design/` innehåller wireframes/prototyp, `docs/06-teknisk-plan.md` teknikval och `docs/07-github-project.md` Project-planen. Bevara befintliga svenska filnamn.

## Spelregler

- Företaget har inte beställt lösningen. Kontakta inte företaget som uppdragstagare och publicera inte dess logotyp.
- Testa aldrig företagets riktiga system, sidor eller appar. Testa endast den egna lösningen.
- Använd bara påhittade personer, kunder, adresser, personnummer, motorserienummer och drifttimmar. Ingen riktig motordata eller motorintegration.
- Nemanja är kunden. Kundfrågor går via Learnpoint: högst tio numrerade frågor; återanvänd de redan publicerade frågorna utan dubbelpublicering.
- AI är ett hjälpmedel. Kundanalysen och frågorna ska vara studentens egna. Markera förslag som utkast och redovisa faktisk användning samt studentens ändringar i `docs/AI-log.md`.
- Fabricera aldrig kundsvar, egna reflektioner, testresultat, mätningar eller arbetshistorik. Studenten ska kunna förklara allt.

## Arbetsflöde och spårbarhet

Del A först: analys, minst fyra use cases, tolv stories, tre missbruksberättelser, fem vyer, klickbar prototyp och teknisk plan. Koppla varje story till use case, vy och verklig issue. Håll antaganden skilda från bekräftade krav.

Följ Del A-beskedet innan implementation: bygg vid godkännande, justera enligt feedback; vid Ej godkänd komplettera och börja endast med säkra delar enligt uppgiften. Skapa issues före kod. Använd en branch och PR per story samt `Closes #<nummer>`. Följ Project-fält, epics och vyer i Project-planen; spara riktiga skärmdumpar i `docs/board/`.

## Teknik, stil och kommandon

Ingen applikation eller testmiljö finns ännu. Del B kräver .NET 10 Web API, Clean Architecture, CQRS, tydliga lager, DTO:er, validering, EF Core/migreringar och React. Planerade kataloger finns i teknikplanen. Dokumentera exakta körkommandon när projekten skapats.

Skriv svensk dokumentation och engelska kodnamn. Föreslagen stil: fyra blanksteg i C#, två i React/JSON; PascalCase för typer/komponenter, camelCase för variabler/JSON. Formatterare är inte konfigurerade. Använd `git status --short` och `git diff --check`; granska nya filer separat.

## Tester, PR och säkerhet

Verifiera länkar, Mermaid och konsekvens mellan dokument. Del B kräver minst tio enhetstester och fem integrationstester med WebApplicationFactory; testa även nekad åtkomst för alla tre roller. CI ska bygga/testa varje PR. PR beskriver beteende, issue och faktisk verifiering; lägg skärmbilder vid visuella ändringar.

Använd korta imperativa commitmeddelanden. Checka aldrig in riktiga hemligheter. Dokumentera endast genomförda säkerhetskontroller i `docs/säkerhet.md`; egen reflektion skrivs av studenten i `docs/reflektion.md`.

## Loggning

Logga all arbete och framsteg i `PROGRESS.md`

## Commits

Alla commits ska hänvisa till respektive issue. Inga commits får pushas automatiskt utan användarens granskning.
