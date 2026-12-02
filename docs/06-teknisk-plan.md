# 06 – Teknisk plan

**Status:** föreslagen design för Del B, inte implementerad funktionalitet. .NET 10 Web API, EF Core, migreringar och React är uppgiftskrav; övriga teknikval nedan är arbetsförslag. Behörighet och livscykel följer [A1–A7](01-företaget.md#bekräftat-och-preliminärt).

## Arkitektur och planerad struktur

```mermaid
flowchart LR
    R[React: rollvyer, formulär, laddning och fel] -->|HTTPS / DTO / Bearer| API[.NET 10 Web API: autentisering och endpoints]
    API --> APP[Application: användningsfall, åtkomst och transaktioner]
    APP --> D[Domain: råd, rapport och statusregler]
    APP --> I[Infrastruktur via gränssnitt]
    I --> EF[EF Core och migreringar]
    EF --> DB[(PostgreSQL: endast demodata)]
```

Föreslagen placering när bygget börjar:

```text
src/ServiceAdviceManagement.Api/             endpoints, DTO:er, auth, felmappning
src/ServiceAdviceManagement.Application/     tjänster, åtkomstregler, gränssnitt
src/ServiceAdviceManagement.Domain/          entiteter, status och invariants
src/ServiceAdviceManagement.Infrastructure/  EF Core, migreringar, Identity
frontend/                                   React och rollvyer
tests/ServiceAdviceManagement.UnitTests/     enhetstester
tests/ServiceAdviceManagement.IntegrationTests/ WebApplicationFactory
```

Domänen ska inte bero på API eller EF Core. Infrastruktur implementerar applikationens gränssnitt. API:t kopplar beroenden och returnerar DTO:er, aldrig EF-entiteter direkt. En modulär monolit och en databas räcker; separata mikrotjänster ingår inte.

## Domänmodell / ER-diagram

```mermaid
erDiagram
    DEALERSHIP ||--o{ USER : employs
    DEALERSHIP ||--o{ ENGINE : owns_demo
    DEALERSHIP ||--o{ SERVICE_ADVICE : receives
    ENGINE ||--o{ SERVICE_ADVICE : concerns
    USER ||--o{ SERVICE_ADVICE : creates_as_analyst
    USER o|--o{ SERVICE_ADVICE : assigned_as_technician
    SERVICE_ADVICE ||--o| SERVICE_REPORT : has
    USER ||--o{ SERVICE_REPORT : submits
    SERVICE_ADVICE ||--o{ ADVICE_EVENT : optional_history
    USER ||--o{ ADVICE_EVENT : performs
    DEALERSHIP {
        guid Id PK
        string Name
    }
    USER {
        guid Id PK
        string UserName
        string Role
        guid DealershipId FK "nullable for analyst"
        bool IsActive
    }
    ENGINE {
        guid Id PK
        string SerialNumber UK
        string Model
        int OperatingHours
        guid DealershipId FK
    }
    SERVICE_ADVICE {
        guid Id PK
        guid EngineId FK
        guid DealershipId FK
        guid AnalystId FK
        guid AssignedTechnicianId FK "nullable"
        string Title
        string Instruction
        string Status
        datetime CreatedAtUtc
        datetime AssignedAtUtc "nullable"
        datetime StartedAtUtc "nullable"
        guid Version
    }
    SERVICE_REPORT {
        guid Id PK
        guid ServiceAdviceId FK,UK
        guid TechnicianId FK
        string Findings
        string ActionTaken
        string Outcome
        datetime ReportedAtUtc
    }
    ADVICE_EVENT {
        guid Id PK
        guid ServiceAdviceId FK
        guid ActorId FK
        string EventType
        datetime OccurredAtUtc
    }
```

`USER` är en förenklad domänbild; lösenordshash och övrig identitetslagring hanteras av ASP.NET Core Identity. Analytikerns återförsäljare är null; chef och tekniker måste ha en. Relationens anställningskoppling gäller endast dessa två roller. `ADVICE_EVENT` är Could, inte nödvändigt för Must-flödet. Prioritetsfält tillkommer endast om US-1.4 byggs.

## Domänregler och validering

- En motor har en återförsäljare. Mottagaren hämtas från motorn vid skapande och lagras på rådet; byte av motorägare ingår inte.
- Endast analytiker skapar råd. Servern sätter `AnalystId`, mottagare, status och tider. Titeln ska efter trimning vara 1–120 tecken och instruktionen 1–2000 tecken.
- En chef tilldelar endast egen återförsäljares råd till dess aktiva tekniker. `Sent` får tilldelas; `Assigned` får omtilldelas om Should införs.
- Endast tilldelad tekniker kan gå `Assigned` → `InProgress` → `Reported`. Inga godtyckliga statusvärden får skickas till ett generellt ändrings-API.
- Rapport kräver fynd och åtgärd, vardera 1–2000 tecken, samt `Confirmed`, `NotConfirmed` eller `UnableToAssess`. ”Ingen åtgärd utförd” är en giltig beskrivning; tom text är det inte.
- En unik databasregel för rapportens `ServiceAdviceId` förhindrar dubbletter. Rapport + slutstatus skrivs i en transaktion. Ingen rapportuppdatering/radering exponeras.
- `Version` är en EF-konfigurerad concurrency token som servern byter vid ändring; klienten skickar senast läst version för tilldelning, start och rapport. En gammal version ger 409.
- Operativa tider kommer från serverns UTC-klocka, aldrig klienten. Domänregler och tidsberoende tester ska kunna köras med en kontrollerad klocka.

## API-endpoints – förslag

Alla resurser under `/api`. Läsning använder samma serverstyrda dataavgränsning i lista, detalj, kataloger och rapport. Inga endpoints är byggda ännu.

| Metod och sökväg | Roll / innehåll | Framgång |
| --- | --- | --- |
| `POST /api/auth/login` | Publik; kontonamn + lösenord; token och rolluppgifter vid lyckad verifiering | 200 |
| `GET /api/auth/me` | Alla inloggade; det egna kontot | 200 |
| `GET /api/engines` | Analytiker; begränsad demokatalog med mottagare, ingen verklig motordata | 200 |
| `GET /api/technicians` | Chef; endast aktiva tekniker hos egen återförsäljare | 200 |
| `GET /api/advice` | Alla; endast åtkomliga råd, paginerat | 200 |
| `GET /api/advice/{id}` | Alla; endast åtkomligt råd, inklusive version | 200 |
| `POST /api/advice` | Analytiker; `engineId`, `title`, `instruction`; eventuell prioritet Could | 201 |
| `POST /api/advice/{id}/assignment` | Chef; `technicianId`, `version` | 200 |
| `POST /api/advice/{id}/start` | Tilldelad tekniker; `version` | 200 |
| `POST /api/advice/{id}/report` | Tilldelad tekniker; `findings`, `actionTaken`, `outcome`, `version` | 201 |
| `GET /api/advice/{id}/report` | Alla inom rådets datagräns; rapport om den finns | 200 |
| `GET /api/metrics?from=...&to=...` | Analytiker; enbart egna råd, Should | 200 |
| `GET /api/advice/{id}/events` | Alla inom rådets datagräns, Could | 200 |

Felkontrakt: 400 validering, 401 saknad/ogiltig autentisering, 403 fel roll för funktionen, 404 okänd eller otillgänglig resurs, 409 otillåten status/dubblett/konkurrerande ändring. Saknad rapport ger 404; klienten visar ”Rapport saknas” för ett åtkomligt obesvarat råd. Oväntade serverfel ger generiskt 500 med korrelations-id, utan stackspår eller databasdetaljer. Valideringsfel returneras strukturerat per fält med ProblemDetails.

## Behörighetsmatris

| Funktion / data | Analytiker | Återförsäljarchef | Tekniker | Ej inloggad |
| --- | --- | --- | --- | --- |
| Skapa råd | Ja; registreras som egen avsändare | Nej | Nej | Nej |
| Motorlista | Förberedd demokatalog | Ingen separat katalog | Ingen separat katalog | Nej |
| Lista/läsa råd och motordetaljer | Endast egna skapade råd | Endast egen återförsäljares råd | Endast aktuellt tilldelade råd, även efter rapport | Nej |
| Lista tekniker | Nej | Endast aktiva egna tekniker | Nej | Nej |
| Tilldela | Nej | Eget `Sent`-råd till egen tekniker | Nej | Nej |
| Omtilldela (Should) | Nej | Eget `Assigned`-råd före start | Nej | Nej |
| Påbörja och rapportera | Nej | Nej | Endast eget tilldelat råd i rätt status | Nej |
| Läsa rapport/historik | Eget råd | Egen återförsäljares råd | Aktuellt tilldelat råd | Nej |
| Ändra/radera rapport | Nej | Nej | Nej | Nej |
| Mätvärden (Should) | Endast egna råd | Nej i första versionen | Nej | Nej |
| Skapa konton/ändra roller | Ingen publik funktion | Ingen publik funktion | Ingen publik funktion | Nej |

Begränsningarna gäller backend även om en knapp döljs i React. Servern härleder organisation från det autentiserade, aktiva kontot; aldrig från en betrodd query/body-parameter. Omtilldelning ska omedelbart påverka åtkomsten. Ingen implicit administratör eller generell rätt att se andra analytikers råd införs utan kundbeslut.

## Autentisering och konfiguration

Förslag: ASP.NET Core Identity för lösenordshashning och kontoverifiering samt kortlivad signerad bearer-token, preliminärt 15 minuter. React håller token i minnet och skickar den i Authorization-headern, inte i URL eller permanent webbläsarlagring. Utloggning tar bort klientens token; serveråterkallelse före utgång ingår inte och måste omprövas vid andra säkerhetskrav. Aktuellt konto och behörighet kontrolleras vid skyddade operationer. HTTPS och begränsad CORS används.

Hemligheter anges via lokal säker konfiguration och driftplattformens secret store; inga riktiga lösenord, nycklar eller anslutningssträngar får checkas in. Lägg till `.env.example` med enbart platshållare när konfigurationen finns. Seedning ska vara idempotent och bara skapa demodata. Demoidentiteter och lösenord för publicerad utbildningsdemo redovisas i README när de faktiskt är konfigurerade; återanvänd inga personliga lösenord.

VG-förslag: inför och testa ett tak för inloggningsförsök i stället för refresh tokens. Tröskel, tidsfönster, spärrnyckel och återställning ska beslutas och dokumenteras i en egen issue; exempelvis fem misslyckade försök per konto och klient under tio minuter. Nekad trafik ger 429 utan att avslöja om kontot finns.

## Två mätvärden

Måtten stöder återkopplingsproblemet men mäter inte bevisad minskning av motorstillestånd. Kundens nuläge och målnivå är okända tills F10 besvarats. Frys en mättidpunkt `T` och välj en kohort av den inloggade analytikerns råd med `CreatedAtUtc` i intervallet `[from, to)` och `to <= T`.

| Mått | Definition | Tolkning |
| --- | --- | --- |
| Svarsfrekvens | Antal råd i kohorten med rapport registrerad senast T / alla råd i kohorten × 100. Även `UnableToAssess` räknas som svar. | Visar hur stor andel skickade råd som har fått återkoppling. |
| Median tid till svar | Median av `ReportedAtUtc - CreatedAtUtc` för kohortens rapporterade råd senast T, i timmar. Vid jämnt antal används medelvärdet av de två mittersta tiderna. | Visar väntetid bland besvarade råd; ska läsas tillsammans med svarsfrekvensen. |

Visa period, mättidpunkt och antal råd/svar. Noll råd ger ”Ej mätbart” för båda måtten; råd utan svar ger 0 % och ”Ej mätbart” för medianen. Obesvarade råd får inte tappas ur svarsfrekvensens nämnare. En kort ny kohort kan ge låg andel eftersom svar ännu inte hunnit komma.

Verifieringsexempel, inte mätresultat: fyra syntetiska råd, två svar efter 2 respektive 6 timmar → 50 % och median 4 timmar. Vid VG ska den färdiga appen faktiskt räkna på ett dokumenterat dataset; publicera uppmätta resultat, tidsperiod och underlag i README. Inga resultat har mätts ännu.

## Teststrategi

Uppgiften kräver **minst tio enhetstester och fem integrationstester med WebApplicationFactory**. Föreslagen teststack är xUnit och en isolerad relationsdatabas; integrationstester bör använda samma databastyp som drift när databasspecifikt beteende provas. Inga tester finns eller är körda ännu. Inget procentuellt täckningskrav anges i [uppgiftsunderlaget](underlag/inlamningsuppgift-1.md#del-b--implementation-och-leverans).

Planerade enhetstester, namngivna exempelvis `ReportAdvice_WhenAlreadyReported_RejectsChange`:

1. Giltiga råddata accepteras.
2. Tom rubrik nekas.
3. Tom instruktion nekas.
4. För långa texter nekas.
5. `Sent` kan tilldelas.
6. Tilldelning efter start nekas.
7. `Assigned` kan påbörjas.
8. Start från fel status nekas.
9. Giltig rapport kan avsluta `InProgress`.
10. Okänt utfall eller ofullständig rapport nekas.
11. Dubblettrapport nekas.
12. Mätvärden räknas korrekt, inklusive nollunderlag, om US-3.3 byggs.

Planerade integrationstester mot API + databas:

| Testscenario | Krav som bevisas |
| --- | --- |
| Inloggning följt av skyddat anrop; saknad/ogiltig token nekas | US-1.1, MB-3: 200 respektive 401 |
| Hela kedjan analytiker → chef → tekniker → analytiker | US-1.2, US-2.2, US-2.4, US-3.1/2 |
| Chef A kan inte lista/läsa B:s råd eller rapport | US-2.1, MB-1: ingen läcka/404 |
| Tekniker A1 kan inte läsa/starta/rapportera på A2:s uppdrag | MB-2: 404 och oförändrad data |
| Tekniker kan inte skapa råd genom förfalskad roll i body | MB-3: 403 och ingen ny post |
| Tilldelning till främmande tekniker nekas | MB-4: 400 och oförändrat råd |
| Upprepad rapport/konkurrerande statusändring | MB-5 och konflikter: 409, exakt en rapport |
| Annan analytiker saknar åtkomst till råd och statistik | A2, US-1.3 och eventuellt US-3.3 |

Testa även valideringsfel och utebliven databasändring vid nekande. Skripttext i UI kräver separat komponent-/webbläsarkontroll av att texten inte exekveras; ett API-test ensamt bevisar inte detta.

## Leverans och genomförbarhet

Föreslagen ordning för v50: (1) projekt, identitet, databas och CI; (2) skapa/lista råd; (3) tilldelning/start; (4) rapport/uppföljning; (5) återstående integrationstester, drift och demo. Säkerhetstester byggs med respektive story. Anpassa storlek efter kundsvaren; skär bort Could före Must. Bestäm exakta kommandon från de skapade projektfilerna, inte från påhittade sökvägar.

För G: bygg samtliga Must, kör tester i GitHub Actions på varje PR, driftsätt till publik adress, dokumentera lokalkörning/testkonton, tagga `v1.0` och spela in högst fem minuters demo med alla roller och minst ett nekat missbruk. För VG tillkommer Docker + compose, CD från Actions, verkligt uppmätta två mått, inloggningsskydd enligt ovan, egen säkerhetsgenomgång med curl och egen reflektion. [Säkerhetsunderlag](säkerhet.md) och [reflektionsunderlag](reflektion.md) ska fyllas med verkliga observationer i Del B.
