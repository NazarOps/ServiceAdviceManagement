# Backendens arkitektur

Arbetsversion enligt #68. .NET 10 Web API använder controllers och en explicit `Program.Main`.

Application har skilda `ICommand<TResult>` och `IQuery<TResult>` med separata handlergränssnitt. Commands ändrar tillstånd; queries returnerar DTO:er. Controllers översätter transportens requests till dessa kontrakt. DI kopplar varje kontrakt till en handler. MediatR krävs inte för denna uppdelning.

```text
POST /api/advice
  AdviceController.Create → CreateAdviceCommand → CreateAdviceHandler
  → domänvalidering → IStore → EF Core: råd + händelse i samma transaktion

GET /api/advice
  AdviceController → ListAdviceQuery → ListAdviceQueryHandler
  → AdviceReadModel → DTO med resursfilter och sidindelning
```

Domain saknar beroenden på andra lager. Application beror på Domain och innehåller abstraktioner, commands, queries och DTO:er. Infrastructure implementerar datalagring och lösenordsverifiering. API är composition root och ansvarar för HTTP, JWT-validering och controllers. React använder enbart API-kontraktet.

Varje ändring kontrollerar roll, återförsäljare, status och version. Rådets version, rapport och historik sparas med en enda `SaveChangesAsync`; EF Core kontrollerar versionen även vid samtidiga skrivningar. Query-handlers anropar inga skrivoperationer.

Öppna verksamhetsregler i `BusinessRules` har inga tysta standardvärden. Testernas särskilda konfiguration är syntetiskt testunderlag och innebär inga nya kundbeslut.
