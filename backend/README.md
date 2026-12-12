# Köra ServiceAdviceManagement

Första versionen har .NET 10 Web API, React, CQRS-handlers och EF Core med PostgreSQL. Alla konton, återförsäljare och motorer är påhittade. [Projektets README](../README.md) är index för kursunderlag, krav och design.

Implementerat huvudflöde: **Sent → Assigned → InProgress → Reported → Closed**, med omtilldelning före start och återkallning i Sent. API:t kontrollerar roll, återförsäljare, aktuell tilldelning, status och version. Rapportering sparar rapport, status och historik tillsammans. Ingen riktig motorintegration ingår.

Öppna verksamhetsfrågor lämnas oavgjorda enligt studentens besked den 12 december. Produktionsregler för O9/O13/O15/O16 är därför oinställda. Det begränsar den vanliga applikationen enligt tabellen nedan; ett isolerat testläge visar hela flödet med uttryckliga testvärden.

## Förutsättningar

- Stabilt .NET 10 SDK och Node.js 22 med npm.
- PostgreSQL för vanlig lokal körning; en egen tom utvecklingsdatabas och en användare med rätt att migrera den.
- Kör kommandona från `backend/` om inget annat anges. PowerShell används i exemplen.

## Snabbtest utan PostgreSQL

Detta är testmiljön, med SQLite i minnet och samma konton som i integrationstesterna. Ingen befintlig databas används. Data försvinner när API-processen avslutas.

Terminal 1:

```powershell
dotnet restore ./tools/SmokeHost/SmokeHost.csproj
dotnet run --project ./tools/SmokeHost --no-restore --no-launch-profile
```

Terminal 2:

```powershell
cd frontend
npm ci
$env:SAM_API_URL = 'http://127.0.0.1:5208'
npm run dev -- --port 5178
```

Öppna <http://127.0.0.1:5178>. Testmiljön använder Europe/Stockholm, minst noll arbetsminuter, all tid som mätperiod, återkallade råd utanför svarsfrekvensen och Sent/Assigned/InProgress som öppna råd. Dessa värden är **syntetisk testkonfiguration**, inte kundsvar eller fastställda verksamhetsregler.

## Lokal applikation med PostgreSQL

Ange din egen anslutning i .NET User Secrets. Ersätt platshållarna; checka inte in anslutningsuppgifter.

```powershell
dotnet restore ./ServiceAdviceManagement.slnx
dotnet user-secrets set 'ConnectionStrings:ServiceAdviceManagementDb' 'Host=localhost;Port=5432;Database=serviceadvicemanagement;Username=<lokal användare>;Password=<lokalt lösenord>' --project ./ServiceAdviceManagement.API
dotnet user-secrets set 'Database:MigrateOnStartup' 'true' --project ./ServiceAdviceManagement.API
dotnet user-secrets set 'Demo:Seed' 'true' --project ./ServiceAdviceManagement.API
dotnet run --project ./ServiceAdviceManagement.API --launch-profile http
```

Migreringar tillämpas vid start endast när `Database:MigrateOnStartup=true`. `Demo:Seed=true` skapar idempotent två analytiker, två återförsäljare med egna chefer/tekniker och fyra demomotorer. Inga serviceråd eller rapporter fabriceras som användararbete. Använd en separat kursdatabas: startflaggorna ska inte riktas mot någon annans databas.

I en andra terminal:

```powershell
cd frontend
npm ci
npm run dev
```

Öppna <http://127.0.0.1:5173>. Vite vidarebefordrar `/api` till <http://localhost:5207>. Hälsokontroll: <http://localhost:5207/api/health>. OpenAPI-dokumentet finns på `/openapi/v1.json` i Development.

En tillfällig JWT-nyckel skapas i Development om `Jwt:Key` saknas. Omstart avslutar då befintliga sessioner. Utanför Development krävs en separat slumpmässig `Jwt__Key` på minst 64 tecken via driftens hemlighetshantering. JWT lagras endast i React-appens minne; omladdning kräver ny inloggning.

### Seed misslyckas med 23502 för Users.DealershipId

Analytiker har avsiktligt `DealershipId = null`. Den första databasmigreringen krävde ett värde; `EnforceRelationshipsAndConcurrency` ändrar kolumnen till nullable och inför relationerna. Om endast den första migreringen är tillämpad räcker det inte att slå på `Demo:Seed`.

Tillämpa befintliga migreringar före seed, antingen med startflaggan `Database:MigrateOnStartup=true` ovan eller manuellt från `backend/`:

```powershell
dotnet ef database update --project ./ServiceAdviceManagement.Infrastructure/ServiceAdviceManagement.Infrastructure.csproj --startup-project ./ServiceAdviceManagement.API/ServiceAdviceManagement.API.csproj --context AppDbContext -- --environment Development
```

Det manuella kommandot kräver installerat `dotnet-ef`. Starta därefter om API:t med seed aktiverad. Analytikern ska inte få en påhittad återförsäljarkoppling för att kringgå ett äldre databasschema.

Den 12 december verifierades detta mot den konfigurerade utvecklingsdatabasen: den väntande migreringen tillämpades, seedningen lyckades, analytikerns återförsäljarkoppling var null och inloggning för alla tre roller samt fyra demomotorer verifierades via API:t. Detta var en avgränsad start- och seedkontroll, inte en fullständig PostgreSQL-körning av alla integrationstester.

## Demokonton

Samtliga aktiva konton använder det offentliga, påhittade demolösenordet **`Demo-Service-2026!`**. Återanvänd det aldrig för riktiga konton.

| Konto | Roll | Tillhörighet |
| --- | --- | --- |
| `analyst.demo`, `analyst2.demo` | Analytiker | Samtliga råd |
| `manager.north` | Återförsäljarchef | Demo Marin Norr |
| `tech.north`, `tech2.north` | Tekniker | Demo Marin Norr |
| `manager.south` | Återförsäljarchef | Demo Marin Söder |
| `tech.south` | Tekniker | Demo Marin Söder |

`inactive.north` är avsiktligt inaktivt och nekas inloggning och tilldelning.

## Öppna regler och befintligt beteende

| Fråga | Konfigurationsnyckel | När värde saknas |
| --- | --- | --- |
| O16, kalender och dygnsgräns | `BusinessRules:CalendarTimeZoneId` | Skapande är avstängt i formuläret och nekas med 503 i API; förseningsbedömning saknas. |
| O15, lägsta arbetstid | `BusinessRules:MinimumWorkDurationMinutes` | Rapportering är avstängd i formuläret och nekas med 503 i API. |
| O13, öppna råd för kollegor | `BusinessRules:TechnicianOpenStatuses` | Teknikern ser enbart sina egna tilldelade råd inom sin återförsäljare. |
| O9, period och återkallade råd | `BusinessRules:MetricsPeriod`, `BusinessRules:IncludeCancelledInResponseRate` | Måtten visas som oavgränsade utan procentsatser. Periodfrågan stöder för närvarande endast explicit `AllTime`. |

Sätt värden först efter dokumenterat beslut. Miljövariabler använder `__` i stället för `:`, exempelvis `BusinessRules__CalendarTimeZoneId`. Arrayvärden använder index, exempelvis `BusinessRules__TechnicianOpenStatuses__0`.

O12:s kombinationsmatris har inte fastställts: enumvärden, obligatoriska uppgifter och förklaringar valideras, men en preliminär matris görs inte till slutligt kontrakt. Annan faktisk rapportör, redigering och motorflytt är senare funktioner. [Kundfrågor och designbeslut](../docs/02-kundfrågor.md) innehåller hela underlaget.

## Tester och formattering

```powershell
dotnet test ./ServiceAdviceManagement.slnx --configuration Release
dotnet format whitespace ./ServiceAdviceManagement.slnx --no-restore --verify-no-changes
dotnet restore ./tools/SmokeHost/SmokeHost.csproj
cd frontend
npm ci
npm run format:check
npm test
npm run build
npx playwright install chromium
npm run test:browser
```

Playwright startar och stänger egna servrar på 5208 och 5178; lämna dessa portar lediga inför testkörningen. På Linux används `npx playwright install --with-deps chromium` för webbläsarens systemberoenden.

Faktiskt verifierat den 12 december 2026: **30 enhetstestfall, 24 WebApplicationFactory-integrationstestfall, tre API-klienttester och två Chromium-tester passerade**. Testerna omfattar samtliga tre roller, organisationsgränser, otillåtna statusövergångar, överpostning, versionskonflikt, transaktionsrollback, skriptliknande text, mobilvy och återförsök vid nätfel. Backend och React byggdes; formatteringskontrollerna passerade. Integrationstesterna använder SQLite, så detta bevisar inte PostgreSQL-migreringarnas beteende.

Löpande webbläsarbilder sparas under `obj/screenshots/`, felspår under `obj/playwright-results/`. För att avsiktligt uppdatera [dokumentationens sju skärmbilder](docs/screenshots/README.md):

```powershell
$env:SAM_SCREENSHOT_DIR = '../docs/screenshots'
npm run test:browser
Remove-Item Env:SAM_SCREENSHOT_DIR
```

GitHub Actions-konfigurationen i [ci.yml](../.github/workflows/ci.yml) kör kontroller på PR, push till main och manuell start. **Ingen GitHub-körning är ännu verifierad**, eftersom ändringarna inte har pushats.

## Bygga ett gemensamt publiceringspaket

Från `backend/`:

```powershell
npm --prefix ./frontend run build
dotnet publish ./ServiceAdviceManagement.API/ServiceAdviceManagement.API.csproj --configuration Release --output ./obj/publish
./tools/Test-Publish.ps1
```

Paketet innehåller API:t och React under `obj/publish/wwwroot/`. API:t serverar både `/api` och SPA:n från samma adress. Publicering avbryts med ett tydligt fel om frontend inte har byggts. Lokal `appsettings.Development.json` följer inte med paketet. `Test-Publish.ps1` startar tillfälligt det publicerade paketet på port 5210, verifierar index, CSS/JavaScript, SPA-fallback och API:s 401/404/405 samt stänger processen. Det testet ansluter inte till någon databas.

Kör från publiceringskatalogen så att innehållsroten blir rätt. Databasanslutning och JWT-nyckel anges via miljövariabler eller hemlighetshantering. Migrering och syntetisk seed är uttryckliga startflaggor även där. HTTPS måste konfigureras i drift. Någon publik driftadress, driftsatt säkerhetsgenomgång eller v1.0-leverans är ännu inte verifierad.

## Kodens struktur

| Katalog | Ansvar |
| --- | --- |
| `ServiceAdviceManagement.Domain` | Entiteter och regler för datum, rapport och mått |
| `ServiceAdviceManagement.Application` | Commands, queries, separata handlers, DTO:er och åtkomstregler |
| `ServiceAdviceManagement.Infrastructure` | EF Core, PostgreSQL, migreringar, lösenordsverifiering och syntetisk seed |
| `ServiceAdviceManagement.API` | Controllers, JWT, HTTP-fel och sammansättning av beroenden |
| `frontend/src` | React-app, rollvyer, komponenter, hooks och API-klient |
| `tests` | Enhetstester och WebApplicationFactory-integrationstester |
| `tools/SmokeHost` | Isolerad testserver för webbläsarflödet |

Lokal arbets- och testhistorik finns i [PROGRESS.md](../PROGRESS.md). Kod och AI-förslag inväntar studentens granskning; [AI-loggen](../docs/AI-log.md) skiljer faktiskt utfört arbete från studentens egna ändringar.
