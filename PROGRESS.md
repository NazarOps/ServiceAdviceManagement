
## 2026-12-11 – Första applikationsversionen (pågår, #26)
- Codex läste AGENTS.md, caset, uppgiftskraven, kundsvaren, teknikplanen och arbetsflödet.
- Befintliga issues och Project-fält lästes. #26 flyttades till In progress på chore/26-databas-och-applikationsgrund.
- Påbörjade databasrelationer, unik rapport per råd, versionskontroll och applikationsgränssnitt. Öppna verksamhetsfrågor och Del A-status har efterfrågats; inga kundsvar eller lärarbesked antas.
- .gitignore skrevs oavsiktligt över och återställdes direkt efter studentens påpekande; git diff visar ingen innehållsändring. Inga .gitignore-filer ändras framöver. Första bygget lyckades utan varningar. Ny migrering skapades; nätfel vid NuGet gjorde att lokal restore kördes med NuGetAudit=false, vilket inte räknas som sårbarhetskontroll.
- #4 påbörjad på feat/4-inloggning. Fem inloggningstester kördes med WebApplicationFactory/SQLite och fallerade före implementation. EF Core-versionerna i testerna justerades till 10.0.16 efter upptäckt versionskonflikt. AGENTS.md lästes om: inga pushar utan användarens granskning. Inget har pushats.
- #4: fem integrationstester passerar efter implementation. API använder controllers enligt studentens instruktion och Program har explicit Main utan top-level statements. React-inloggning och rollstyrt skal tillagda; token hålls i minnet. npm audit rapporterade två paketproblem; uppdatering till rättad Vite-version pågår. Inget har pushats.
- #7: samtliga 15 enhetstestfall passerar efter datum-/fältvalidering. Kalenderns tidszon (O16) saknar standardvärde och måste konfigureras efter beslut. Datumfältet och API för formuläralternativ tillagda. npm audit fix rättade även esbuild; npm audit visar 0 kända sårbarheter.
