# 06 – Teknisk plan

**Status 2026-12-07:** plan för Del B, inte implementerat. Befintliga teknikval behålls: .NET 10 Web API, Application/Domain/Infrastructure-lager, EF Core med migreringar, PostgreSQL, React, ASP.NET Core Identity och signerad bearer-token. ID-typen är fortsatt Guid, även för concurrency token Version. [Kundkrav och egna beslut](02-kundfrågor.md) styr beteendet; öppna frågor är uttryckliga implementeringsberoenden.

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
    DEALERSHIP o|--o{ USER : employs_if_dealer_role
    DEALERSHIP ||--o{ ENGINE : owns_demo
    DEALERSHIP ||--o{ SERVICE_ADVICE : receives
    ENGINE ||--o{ SERVICE_ADVICE : concerns
    USER ||--o{ SERVICE_ADVICE : creates_as_analyst
    USER o|--o{ SERVICE_ADVICE : assigned_as_technician
    USER o|--o{ SERVICE_ADVICE : closes_as_analyst
    SERVICE_ADVICE ||--o| SERVICE_REPORT : has_at_most_one
    USER ||--o{ SERVICE_REPORT : reports_as_technician
    SERVICE_ADVICE ||--o{ ADVICE_EVENT : records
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
        guid Version
    }
    SERVICE_ADVICE {
        guid Id PK
        guid EngineId FK
        guid DealershipId FK
        guid AnalystId FK
        guid AssignedTechnicianId FK "nullable"
        guid ClosedById FK "nullable"
        string Title
        string Instruction
        string Type
        string Priority
        date DueDate
        string Status
        datetime CreatedAtUtc
        datetime AssignedAtUtc "nullable"
        datetime StartedAtUtc "nullable"
        datetime ReportedAtUtc "nullable"
        datetime ClosedAtUtc "nullable"
        datetime CancelledAtUtc "nullable"
        guid Version
    }
    SERVICE_REPORT {
        guid Id PK
        guid ServiceAdviceId FK,UK
        guid ReportedById FK
        string InspectionOutcome
        string ResolutionOutcome
        string Findings
        string ActionsTaken
        int WorkDurationMinutes
        string Explanation "required when unable or incomplete"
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

USER är en domänbild; lösenordshash lagras av Identity. Chef och tekniker har obligatorisk DealershipId; analytiker behöver ingen. Motorn har exakt en återförsäljare. ServiceAdvice lagrar den automatiskt härledda mottagaren; hantering av befintliga råd vid motorkorrigering är ännu inte beslutad. AssignedTechnicianId och ServiceReport.ReportedById har skilda betydelser. Analytikern som avslutar behöver inte vara skaparen.

ServiceReport har unik ServiceAdviceId och högst en rad per råd. ReportedById krävs redan för Must-spårningen av vem som rapporterade. Should US-3.6 tillför annan faktisk rapportör och separat jämförelse mot AssignedTechnicianId (D1–D2). Rapportens tidsinformation K13 preciseras genom mitt D16: faktisk arbetstid anges manuellt i WorkDurationMinutes, som ett obligatoriskt heltal i minuter. Exakta minimi-/maximigränser och hantering av noll minuter är öppna (O15), inte färdiga valideringsregler. Systemets CreatedAtUtc, AssignedAtUtc, StartedAtUtc, ReportedAtUtc, ClosedAtUtc, CancelledAtUtc och händelsetider sätts automatiskt. WorkDurationMinutes beräknas inte från skillnaden mellan två tidsstämplar, eftersom intervallet kan innehålla väntetid.

Instruction behålls som befintligt tekniskt namn för rådets beskrivning. ActionsTaken och ReportedById ersätter tidigare planerade ActionTaken och TechnicianId i rapporten. Inga ID-typer eller arkitekturval ändras.

## Enum-värden

| Typ | Tekniskt värde | Svensk benämning |
| --- | --- | --- |
| UserRole | Analyst / DealerManager / Technician | Analytiker / Återförsäljarchef / Tekniker |
| ServiceAdviceType | Inspection / Replacement / Adjustment | Kontroll / Byte / Justering |
| Priority | Low / Medium / High | Låg / Medel / Hög |
| ServiceAdviceStatus | Sent / Assigned / InProgress / Reported / Closed / Cancelled | Skickat / Tilldelat / Pågående / Rapporterat / Avslutat / Återkallat |
| InspectionOutcome | Confirmed | Bekräftad avvikelse: misstanken bekräftades |
| InspectionOutcome | NotConfirmed | Ingen avvikelse: misstanken bekräftades inte |
| InspectionOutcome | Inconclusive | Kan inte bedömas: kontrollen gav inget entydigt resultat |
| InspectionOutcome | UnableToPerform | Kunde inte utföra: kontrollen kunde inte genomföras |
| ResolutionOutcome | Resolved | Åtgärdat: problemet helt åtgärdat |
| ResolutionOutcome | PartiallyResolved | Delvis åtgärdat |
| ResolutionOutcome | UnableToResolve | Kunde inte åtgärda: problemet kunde inte lösas |
| ResolutionOutcome | NotRequired | Åtgärd behövdes inte |
| ResolutionOutcome | NotPerformed | Ingen åtgärd utförd |

## Domänregler och validering

- En användare har exakt en roll; en chef/tekniker exakt en återförsäljare. Servern avgör identitet, roll och organisation samt kontrollerar resursåtkomst i varje operation. Analytikern kan läsa alla råd/rapporter, inte bara egna.
- Endast analytiker skapar/skickar. Servern sätter AnalystId, mottagare, status och tider. Titeln ska efter trimning vara 1–120 tecken och Instruction 1–2000 tecken enligt befintligt tekniskt valideringsförslag, inte ett uttryckligt kundkrav. Typ, prioritet, manuellt förfallodatum och beskrivning är obligatoriska; saknade eller okända värden nekas.
- Backend ska validera förfallodatum mot prioritet. Low: högst 14 kalenderdagar; Medium: högst 7 kalenderdagar; High: högst 3 kalenderdagar. Analytikern väljer förfallodatum manuellt inom gränsen. Tidsfristen räknas från Sent och är uppfylld om servicerådet når Reported senast på förfallodatumet. Tilldelning, omtilldelning och start återställer inte tidsfristen. Kundkravet K10 är High inom tre dagar. Kalenderdagar, Low/Medium-gränser, startpunkt och målhändelse är mina preciseringar D15; manuellt datumval är D8.
- I denna plan skapas och skickas rådet i samma operation; CreatedAtUtc motsvarar Sent-tidpunkten. Validering vid redigering använder den ursprungliga Sent-tidpunkten, inte redigeringstiden. Datumrepresentation och presentation ska följa denna kalenderdagsregel; ingen ny tidszonspolicy fastställs här.
- Mottagare härleds från motorn; klienten får inte välja en motstridig organisation. Korrigering av motortillhörighet är separat Should-operation. Befintliga råds mottagare/åtkomst får inte ändras på en antagen regel.
- Sent → Assigned via chef och aktiv egen tekniker. Omtilldelning i Assigned Must behåller Assigned. I InProgress Should bevaras InProgress och ursprunglig StartedAtUtc; den nya teknikern ska inte starta igen. Reported, Closed och Cancelled kan inte omtilldelas.
- Assigned → InProgress kräver aktuell tilldelad tekniker. InProgress är obligatoriskt före rapportering även om hanteringen slutar med UnableToPerform. Assigned → Reported är förbjudet.
- InProgress → Reported kräver tilldelad tekniker i Must. Should US-3.6 tillåter annan tekniker inom samma återförsäljare som faktiskt utfört arbetet; sättet att säkerställa detta behöver beslutas. Klientens rapportörs-id är aldrig betrott.
- Reported → Closed görs av analytiker efter läst rapport, utan formell godkännandeprocess och oavsett om felet lösts. Closed kan inte återöppnas. Sent → Cancelled endast av analytiker innan tilldelning. Sent kan redigeras enligt Should, med samma fältvalidering som nytt råd och bevarad skapare/skapandetid.
- Ingen permanent radering av råd. Closed/Cancelled och deras relationer bevaras. Ingen rapportändrings- eller raderingsoperation planeras.
- Operativa tider sätts av serverns UTC-klocka och testas med kontrollerad klocka. DueDate är planerat datumfält och valideras enligt D8 och D15. Faktisk arbetstid anges av teknikern i WorkDurationMinutes, åtskilt från serverns tidsstämplar.

High-exempel enligt mitt beslut: skickat den 7 december ger senast förfallodatum den 10 december. Exakt tidszon/dygnsgräns för kalenderdatum (O16), numeriska gränser för WorkDurationMinutes (O15) och ytterligare regler för att ändra prioritet/förfallodatum före tilldelning (O17) är öppna. Inga sådana regler fastställs av datatyperna eller av de automatiska UTC-stämplarna.

## Rapportmodell och validering

ServiceReport innehåller minst Id, ServiceAdviceId, ReportedById, InspectionOutcome, ResolutionOutcome, Findings, ActionsTaken, ReportedAtUtc, förklaring vid hinder samt obligatorisk manuellt angiven WorkDurationMinutes enligt mitt D16 som precisering av K13. Findings och ActionsTaken är obligatoriska, 1–2000 tecken vardera enligt befintligt tekniskt förslag. Att ingen åtgärd utfördes får dokumenteras som Ingen åtgärd utförd; tom text ersätter inte beskrivning. Explanation krävs när kontroll eller åtgärd inte kunde genomföras eller slutföras, inklusive partiellt slutförande; detaljerad koppling till slutliga kombinationer granskas med matrisen.

InspectionOutcome och ResolutionOutcome är två obligatoriska, skilda egenskaper (D10). UnableToPerform gäller kontrollen; UnableToResolve gäller åtgärden. Exempel: Confirmed + UnableToResolve → Reported, därefter kan analytikern avsluta till Closed trots kvarstående problem. Inconclusive betyder utförd men ej entydig kontroll, inte att kontrollen uteblev.

### Preliminär valideringsmatris

Mitt preliminära förslag för kontrollbaserade råd, **inte slutgiltigt kundkrav eller färdigt backendkontrakt**. Granska för Inspection, Replacement och Adjustment innan kombinationer görs till slutliga acceptans-/nekanderegler.

| InspectionOutcome | Resolved | PartiallyResolved | UnableToResolve | NotRequired | NotPerformed |
| --- | --- | --- | --- | --- | --- |
| Confirmed | Ja | Ja | Ja | Nej | Ja |
| NotConfirmed | Nej | Nej | Nej | Ja | Ja |
| Inconclusive | Nej | Nej | Nej | Nej | Ja |
| UnableToPerform | Nej | Nej | Nej | Nej | Ja |

## Samtidighet och transaktioner

Version är fortsatt Guid och EF Core concurrency token. Servern byter den vid varje ändring. Klienten skickar senast läst version för redigering, tilldelning/omtilldelning, start, rapport, avslut och återkallning. Engine får egen Guid Version för korrigeringsoperationen. Alla muterande operationer verifierar åtkomst och status mot aktuellt databasläge och sparar atomärt med versionskontroll.

Rapport + status Reported + grundhändelse sparas i samma transaktion. Unikt index på ServiceReport.ServiceAdviceId skyddar även parallella rapportanrop. Motsvarande grundhändelser för skapande/tilldelning/avslut ingår i respektive transaktion. Två samtidiga skrivningar från samma version kan inte båda lyckas; konflikter eller unikhetsbrott mappas till 409 efter rollback. Databasdata får inte delvis sparas. Testa särskilt tilldelning mot återkallning, start mot omtilldelning, rapport mot omtilldelning samt två rapporter och två avslut. Eventuell speglad ReportedAtUtc på rådet ska alltid vara identisk med rapportens tid och skrivas i samma transaktion.

## DTO-planering

| DTO | Planerat innehåll |
| --- | --- |
| CreateAdviceRequest | engineId, title, type, priority, dueDate, instruction |
| UpdateAdviceRequest | Rådets redigerbara innehåll och version; exakt behandling av prioritet/förfallodatum är öppen i O17. Aldrig status, AnalystId eller fria mottagar-/tidsfält |
| AssignAdviceRequest / ReassignAdviceRequest | technicianId, version |
| StartAdviceRequest / CloseAdviceRequest / CancelAdviceRequest | version; operationen bestämmer övergången |
| CreateServiceReportRequest | inspectionOutcome, resolutionOutcome, findings, actionsTaken, workDurationMinutes, explanation när det behövs, version; ReportedById och ReportedAtUtc sätts av servern |
| CorrectEngineDealershipRequest | dealershipId, version; regler för befintliga råd måste först beslutas |
| AdviceListItemDto / AdviceDetailDto | Obligatorisk rådinformation, skapare, mottagare, tilldelning, status, tider och version inom resursåtkomst |
| ServiceReportDto | Id, relation, faktisk rapportör, båda utfall, fynd/åtgärder/förklaring, WorkDurationMinutes och ReportedAtUtc |
| AdviceEventDto | eventType, actorId, occurredAtUtc; tidigare/nya fältvärden endast för Could |
| MetricsDto | Svarsfrekvens/träffsäkerhet med täljare/nämnare och beslutad avgränsning, eller Ej mätbart; åtgärdsgrad Could |

## API-endpoints – förslag

Alla under /api; inga är implementerade. Roll och resursåtkomst kontrolleras även för rapport/historik. Tilldelning och omtilldelning planeras som separata kommandon. Inget generellt API accepterar godtyckliga statusvärden.

| Metod och sökväg | Roll / innehåll | Framgång |
| --- | --- | --- |
| POST /api/auth/login | Publik; förberett aktivt konto | 200 |
| GET /api/auth/me | Alla autentiserade; eget konto | 200 |
| GET /api/engines | Analytiker alla demomotorer; chef endast egen återförsäljare | 200 |
| GET /api/technicians | Chef; endast aktiva egna tekniker | 200 |
| GET /api/advice | Alla enligt behörighetsmatris, paginerat | 200 |
| GET /api/advice/{id} | Åtkomligt råd inklusive version | 200 |
| POST /api/advice | Analyst; CreateAdviceRequest, Sent | 201 |
| PUT /api/advice/{id} | Analyst; endast Sent, Should | 200 |
| POST /api/advice/{id}/assignment | Chef; Sent → Assigned | 200 |
| POST /api/advice/{id}/reassignment | Chef; Assigned Must, InProgress Should | 200 |
| POST /api/advice/{id}/start | Tilldelad tekniker; Assigned → InProgress | 200 |
| POST /api/advice/{id}/report | Behörig tekniker; InProgress → Reported | 201 |
| POST /api/advice/{id}/close | Analyst; Reported → Closed | 200 |
| POST /api/advice/{id}/cancel | Analyst; Sent → Cancelled | 200 |
| PUT /api/engines/{id}/dealership | Analyst; Should, verksamhetsregel för befintliga råd återstår | 200 |
| GET /api/advice/{id}/report | Alla med resursåtkomst | 200 |
| GET /api/advice/{id}/events | Alla med resursåtkomst; grundhistorik Must | 200 |
| GET /api/metrics | Analyst; alla råd, periodkontrakt återstår | 200 |

Kommentarer (Could) får eget kontrakt om de prioriteras; endpoints specificeras först då. Detaljerad historik och åtgärdsgrad utökar befintliga läsmodeller vid genomförande.

Felkontrakt: 400 validering; 401 saknad/ogiltig autentisering; 403 fel roll eller nekad operation på i övrigt läsbar resurs; 404 okänd/otillgänglig resurs; 409 fel status, dubblett eller konkurrerande ändring. Saknad rapport ger 404 och Rapport saknas i vyn för ett åtkomligt råd. Oväntade serverfel ger generiskt 500 med korrelations-id utan databasdetaljer. ProblemDetails används för strukturerade fältfel. Avsiktliga nekanden ska lämna data oförändrade.

## Behörighetsmatris

| Funktion / data | Analyst | DealerManager | Technician |
| --- | --- | --- | --- |
| Läsa råd, rapport och historik | Samtliga råd, oberoende av skapare | Egen återförsäljares råd | Egna aktuella tilldelningar samt egen återförsäljares öppna råd; statusdefinition öppen |
| Läsa motorer | Demokatalogen | Egen återförsäljares motorer | Motorinformation inom åtkomliga råd |
| Skapa/skicka | Ja | Nej | Nej |
| Redigera / återkalla | Endast Sent; redigering Should, återkallning Must | Nej | Nej |
| Korrigera motorns återförsäljare | Should; befintliga råds hantering måste beslutas | Nej | Nej |
| Tilldela / omtilldela | Nej | Eget Sent / Assigned; InProgress Should. Endast aktiva egna tekniker | Nej |
| Påbörja | Nej | Nej | Endast eget Assigned-råd |
| Återrapportera | Nej | Nej | Eget InProgress-råd; annan faktisk utförare inom samma återförsäljare Should enligt US-3.6 |
| Avsluta | Reported efter läst rapport, även olöst problem | Nej | Nej |
| Mätvärden | Samtliga råd | Nej | Nej |
| Återöppna / permanent radera råd | Nej | Nej | Nej |
| Ändra / radera rapport | Ingen operation planerad | Ingen operation planerad | Ingen operation planerad |

Ej inloggad får inte läsa eller ändra skyddad data. Samma resursfilter gäller listor, detaljer, rapporter och händelser. Dolda knappar räcker inte. Aktuell tilldelning styr start; läsning av öppna råd är en separat regel och annan rapportör en separat Should-regel. Exakt vilka statusar som är öppna och hur faktisk annan utförare säkerställs måste beslutas före dessa delar färdigställs.

## Autentisering och konfiguration

Förslag: ASP.NET Core Identity för lösenordshashning och kontoverifiering samt kortlivad signerad bearer-token, preliminärt 15 minuter. React håller token i minnet och skickar den i Authorization-headern, inte i URL eller permanent webbläsarlagring. Utloggning tar bort klientens token; serveråterkallelse före utgång ingår inte och måste omprövas vid andra säkerhetskrav. Aktuellt konto och behörighet kontrolleras vid skyddade operationer. HTTPS och begränsad CORS används.

Hemligheter anges via lokal säker konfiguration och driftplattformens secret store; inga riktiga lösenord, nycklar eller anslutningssträngar får checkas in. Lägg till `.env.example` med enbart platshållare när konfigurationen finns. Seedning ska vara idempotent och bara skapa demodata. Demoidentiteter och lösenord för publicerad utbildningsdemo redovisas i README när de faktiskt är konfigurerade; återanvänd inga personliga lösenord.

VG-förslag: inför och testa ett tak för inloggningsförsök i stället för refresh tokens. Tröskel, tidsfönster, spärrnyckel och återställning ska beslutas och dokumenteras i en egen issue; exempelvis fem misslyckade försök per konto och klient under tio minuter. Nekad trafik ger 429 utan att avslöja om kontot finns.

## Händelsehistorik

| Nivå | EventType | Innehåll |
| --- | --- | --- |
| Must | Created, Assigned, Reported, Closed | Råd, ansvarig användare och serverns UTC-tid |
| Should | Edited, Reassigned, Started, Cancelled | Samma grunduppgifter |
| Could | Detaljer för ändrade fält | Tidigare/nya fältvärden som tillägg till relevanta händelser |

AdviceEvent är därmed en Must-entitet. Händelser skrivs med operationen i samma transaktion. Grundhistorikens avgränsning innebär inte att operativa tider såsom StartedAtUtc kan utelämnas. Läsning följer samma åtkomst som rådet; inga främmande aktörer eller värden får läcka via historik-API:t.

## Två mätvärden

Svarsfrekvens och träffsäkerhet är Must, även vid G. Träffsäkerheten följer D14, svarsfrekvens och Could-måttet åtgärdsgrad följer D21 och målvärdet 95 % följer D17. Kundens uttryckliga behov är återkoppling på nästan alla råd och uppföljning av träffsäkerhet (K18–K19). Måtten gäller **samtliga analytikers råd**, inte endast den inloggades egna.

| Mått | Formel | Prioritet |
| --- | --- | --- |
| Svarsfrekvens | Antal återrapporterade serviceråd / Antal skickade serviceråd × 100 | Must |
| Träffsäkerhet | Antal rapporter med InspectionOutcome.Confirmed / Antal återrapporterade serviceråd × 100 | Must |
| Åtgärdsgrad | Antal rapporter med Confirmed och Resolved / Antal rapporter med Confirmed × 100 | Could, eget designbeslut |

Samtliga kontrollutfall, även UnableToPerform och Inconclusive, räknas som återkoppling och ingår i träffsäkerhetens nämnare. Closed med rapport är fortfarande återrapporterat. Åtgärdsresultat påverkar inte träffsäkerhet: Confirmed + UnableToResolve är en bekräftad misstanke. Träffsäkerhet beskriver andelen bekräftade misstankar bland återrapporterade råd, inte en fullständig statistisk utvärdering av diagnostiken.

Visa täljare/nämnare och beslutad avgränsning. Saknad eller ogiltig nämnare ger Ej mätbart; giltig nämnare och noll täljare ger 0 %. Exakt mätperiod och återkallade råds behandling i svarsfrekvensens nämnare är ännu inte beslutade. Mitt fastställda målvärde är 95 % (D17), inte ett kundcitat eller mätresultat. Ingen kohortregel eller ytterligare procentgräns införs. Median tid till svar är inte längre ett av de två obligatoriska huvudmåtten.

Inga mätresultat finns ännu. Prototypen visar Ej mätbart, aldrig påhittade utfall. Vid faktisk verifiering ska den byggda appens demounderlag, formler och resultat dokumenteras; verklig verksamhetseffekt får inte hävdas utifrån syntetisk data.

## Teststrategi

Minst **tio enhetstester och fem integrationstester med WebApplicationFactory** krävs; planen nedan täcker mer än minimikraven. Behåll xUnit och en isolerad relationsdatabas, helst PostgreSQL vid databasberoende samtidighets-/transaktionstester. Inga applikationstester finns eller har körts i denna uppdatering. Knyt framtida tester till verkliga AK-/MB-ID:n.

### Planerade enhetstester

1. Fullständigt råd med separat rubrik, typ, prioritet och datum accepteras (AK-1.2.1).
2. Tom rubrik/beskrivning och för långa texter nekas (AK-1.2.2).
3. Okänd typ/prioritet och saknat datum nekas (AK-1.4.2).
4. Manuellt datum på respektive maximal kalenderdagsgräns 14/7/3 från Sent accepteras och datum bortom gränsen nekas. Tilldelning, omtilldelning och start återställer inte tidsfristen. Rapportering senast på förfallodatumet uppfyller tidsfristen, medan senare rapportering innebär att tidsfristen har överskridits. Closed påverkar inte bedömningen (AK-1.4.3–4).
5. Sent kan tilldelas aktiv egen tekniker (AK-2.2.1).
6. Assigned kan omtilldelas med bibehållen status (AK-2.3.1).
7. InProgress kan omtilldelas med bibehållen starttid om Should byggs (AK-2.5.1).
8. Egen tilldelning krävs för Assigned → InProgress (AK-2.4.2/4).
9. Direkt Assigned → Reported nekas även för UnableToPerform (AK-3.1.6).
10. Båda utfallen och nödvändiga text-/förklaringsfält krävs (AK-3.1.2/7).
11. Confirmed + UnableToResolve rapporteras och kan avslutas (AK-3.1.5, AK-3.5.2).
12. UnableToPerform och Inconclusive hålls isär; alla räknas som svar (AK-3.1.3, AK-3.3.4).
13. Endast Reported kan avslutas; ingen återöppning (AK-3.5.1/3).
14. Endast Sent kan återkallas/redigeras (AK-1.5.1/2, AK-1.6.1/2).
15. Slutliga kombinationsregler per typ testas när matrisen fastställts; preliminära Nej behandlas inte som beslutade regler.
16. Mätvärden för alla analytiker, Closed-rapporter, samtliga utfall, nollnämnare och svarsmålet 95 % (AK-3.3.1/2/4/5); period/återkallningsfall tillkommer efter beslut.
17. Obligatorisk manuell WorkDurationMinutes sparas separat från automatiska tidsstämplar och härleds inte från kalendertid (AK-3.1.1/2/8).

### Planerade integrationstester

| Scenario | Krav och kontroll |
| --- | --- |
| Inloggning samt saknad/ogiltig token | US-1.1, MB-3: 200 respektive 401 |
| Hel kedja Sent → Assigned → InProgress → Reported → Closed | AK-1.2.1, AK-2.2.1, AK-2.4.2, AK-3.1.1, AK-3.5.1; rapport och fyra grundhändelser |
| Analytiker A läser B:s råd/rapport och globala mått | AK-1.3.1, AK-3.2.3, AK-3.3.1; positiv behörighet |
| Chef och tekniker A får inte B:s råd, motorinformation, rapporter eller historik | MB-1, MB-2.3; listfilter, 404 och oförändrad databas |
| Tekniker läser kollegas öppna råd men får inte starta det | AK-2.4.1/4, MB-2.1; positiv läsning efter statusbeslut samt 403 vid start |
| Nekad operation för alla tre roller | Analyst får inte tilldela/rapportera; DealerManager får inte skapa/avsluta; Technician får inte skapa/tilldela. 403 och oförändrad databas |
| Främmande/inaktiv tekniker vid tilldelning och omtilldelning | AK-2.2.2, MB-4; 400 utan läcka |
| Direkt rapport från Assigned | AK-3.1.6; 409 utan rapport/händelse |
| Parallella rapporter, gammal version och rollback vid lagringsfel | AK-3.1.1/4, MB-5.1; exakt en rapport och en Reported-händelse, annars ingen partiell ändring |
| Samtidig återkallning/tilldelning och rapport/omtilldelning | Versionskontroll; högst en skrivning från samma version lyckas |
| Avslut vid olöst problem, terminala statusar och bevarade råd | AK-3.5.2/3, AK-1.5.1/2 |
| Should: annan faktisk rapportör | AK-3.6.1/2; tilldelad och rapportör skiljs, kontrollmetod måste beslutas |
| WorkDurationMinutes och datumregler via API | AK-1.4.3/4, AK-3.1.8: manuell arbetstid bevaras, servern sätter systemtider och inga hanteringssteg återställer fristen |
| Mätvärden inklusive alla kontrollutfall och avslutade rapporterade råd | AK-3.3.1/2/4; inga egna-råd-filter, faktiska förväntningar från testdataset |

Säkerhetskontroller omfattar även falsk roll/avsändare, manipulerad mottagare, direkta objekt-id:n, skript i textfält och otillåten rapportändring. API-test bevisar inte säker textrendering; gör komponent-/webbläsarkontroll av texten. Historik och statistik får inte kringgå resursgränser. Dokumentera bara genomförda tester i [säkerhet.md](säkerhet.md).

## Leverans och genomförbarhet

Den utökade Must-omfattningen är större än den ursprungliga åtta-story-planen. [Daterad genomförandeplan och externa ändringar](07-github-project.md) visar beroenden och risk inför 13 december 2026. Could och Should får inte tränga undan Must. Öppna verksamhetsregler behöver lösas tidigt utan att prioriteringar sänks i tysthet.

För G: godkänd Del A enligt kursbesked, samtliga Must, minst tio enhets-/fem integrationstester, grön PR-CI, publik drift, lokala körinstruktioner och demokonton, v1.0 och högst fem minuters roll-/missbruksdemo. För VG tillkommer Docker/compose, CD, faktiska mätresultat för båda huvudmåtten, säkerhetstillägg, egen curl-genomgång och egen reflektion. Exakta körkommandon dokumenteras först när projektfiler skapats. Ingen app byggs i dokumentationsuppgiften.
