# 03 – Use cases

**Status 2026-12-07:** planerade beteenden efter [kundsvar och mina beslut](02-kundfrågor.md). Ingen applikation är implementerad. UC-1–UC-7 bevaras och UC-8–UC-11 läggs till. Alla exempel avser demodata.

## Use case-diagram

Ovaler anger användningsfall, pilar deltagande. Samtliga skyddade operationer kräver inloggning även där pilar till UC-1 inte upprepas.

```mermaid
flowchart LR
    A[Analytiker]
    C[Återförsäljarchef]
    T[Tekniker]
    subgraph S[ServiceAdviceManagement]
        U1([UC-1 Logga in])
        U2([UC-2 Skicka serviceråd])
        U3([UC-3 Lista och läsa råd])
        U4([UC-4 Tilldela och omtilldela])
        U5([UC-5 Påbörja kontroll])
        U6([UC-6 Återrapportera])
        U7([UC-7 Följa upp resultat])
        U8([UC-8 Avsluta])
        U9([UC-9 Återkalla])
        U10([UC-10 Redigera])
        U11([UC-11 Korrigera motortillhörighet])
    end
    A --> U1 & U2 & U3 & U7 & U8 & U9 & U10 & U11
    C --> U1 & U3 & U4 & U7
    T --> U1 & U3 & U5 & U6 & U7
```

## Statusmodell

Kundens grundflöde K8: Sent → Assigned → Reported → Closed. Mitt beslut D7 lägger till obligatoriskt InProgress. Återkallning gäller endast före tilldelning.

```mermaid
stateDiagram-v2
    [*] --> Sent: Analytiker skickar
    Sent --> Sent: Analytiker redigerar / Should
    Sent --> Assigned: Chef tilldelar
    Assigned --> Assigned: Chef omtilldelar / Must
    Assigned --> InProgress: Tilldelad tekniker börjar / Must
    InProgress --> InProgress: Chef omtilldelar / Should
    InProgress --> Reported: Behörig tekniker rapporterar
    Reported --> Closed: Analytiker läser och avslutar
    Sent --> Cancelled: Analytiker återkallar
    Closed --> [*]
    Cancelled --> [*]
```

| Status | Svensk benämning |
| --- | --- |
| Sent | Skickat |
| Assigned | Tilldelat |
| InProgress | Pågående |
| Reported | Rapporterat |
| Closed | Avslutat |
| Cancelled | Återkallat |

Assigned → Reported är förbjudet. InProgress betyder påbörjad hantering, även om fysisk kontroll senare visar sig omöjlig. Omtilldelning behåller aktuell status och ursprunglig starttid; en ny tekniker behöver inte börja igen. Ingen omtilldelning från Reported, Closed eller Cancelled. Reported betyder inskickad rapport, inte åtgärdat motorfel eller avslutat ärende. Closed/Cancelled bevaras i databasen; inga råd raderas permanent och Closed återöppnas inte.

Tidsfrist: Low: högst 14 kalenderdagar; Medium: högst 7 kalenderdagar; High: högst 3 kalenderdagar. Analytikern väljer förfallodatum manuellt inom gränsen. Tidsfristen räknas från Sent och är uppfylld om servicerådet når Reported senast på förfallodatumet. Tilldelning, omtilldelning och start återställer inte tidsfristen.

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

Alla användare har exakt en roll. Chef/tekniker har exakt en återförsäljare; analytiker behöver ingen. Rollkontroll kompletteras alltid med serverkontroll av organisation, resurs och operation. Omtilldelning flyttar starträtten men upphäver inte legitim läsning av öppna råd. Ej autentiserad nekas samtliga skyddade funktioner. [Tekniskt felkontrakt](06-teknisk-plan.md#api-endpoints--förslag).

## UC-1 – Logga in

- **Aktör:** Alla tre roller.
- **Prioritering:** Must.
- **Förvillkor:** Aktivt förberett demokonto finns.
- **Huvudflöde:** Öppna V1; ange uppgifter; servern verifierar aktivt konto, exakt en roll och eventuell återförsäljare; visa rollens startsida.
- **Alternativflöden:** Logga ut och logga in med annat demokonto.
- **Felflöden:** Fel uppgifter ger generiskt fel; ogiltig/utgången autentisering ger 401 utan skyddad data.
- **Eftervillkor:** Autentiserad identitet och serverstyrd roll/datagräns.
- **Spårning:** [US-1.1](04-user-stories.md#us-11--inloggning) ([#4](https://github.com/NazarOps/ServiceAdviceManagement/issues/4)); vyer V1 i [prototypen](05-design/prototyp.md); K1; D18.

## UC-2 – Skapa och skicka serviceråd

- **Aktör:** Analyst.
- **Prioritering:** Must.
- **Förvillkor:** Analytiker inloggad; demomotor har registrerad återförsäljare. Tidsgränserna är Low 14, Medium 7 och High 3 kalenderdagar från Sent enligt D15.
- **Huvudflöde:** Öppna V3; välj motor via serienummer; visa automatiskt härledd skrivskyddad mottagare; ange separat rubrik, Inspection/Replacement/Adjustment, Low/Medium/High, manuellt förfallodatum inom vald tidsgräns och beskrivning; backend validerar; spara Sent, AnalystId, mottagare, tider och skapandehändelse atomärt.
- **Alternativflöden:** Avbryt utan att spara. Korrigera felaktig motortillhörighet via separat UC-11 när dess öppna fråga är löst.
- **Felflöden:** Saknade/ogiltiga fält ger 400; okänd motor 404; motor utan giltig mottagare eller samtidighetskonflikt 409; fel roll 403. Nätfel visar osäker sändningsstatus och uppmanar till kontroll före omförsök.
- **Eftervillkor:** Rådet kan läsas av alla analytiker, mottagarens chef och tekniker enligt öppen-statuspolicyn.
- **Spårning:** [US-1.2](04-user-stories.md#us-12--skicka-råd) ([#5](https://github.com/NazarOps/ServiceAdviceManagement/issues/5)), [US-1.4](04-user-stories.md#us-14--prioritet-och-förfallodatum) ([#7](https://github.com/NazarOps/ServiceAdviceManagement/issues/7)); vyer V3 i [prototypen](05-design/prototyp.md); K2, K5–K7, K9–K10, K17; D3, D5, D8, D15, D18.

## UC-3 – Lista och läsa tillgängliga råd

- **Aktör:** Alla tre roller.
- **Prioritering:** Must; datumsortering Should.
- **Förvillkor:** Giltig autentisering; statusdefinitionen öppna behöver beslutas för fullständig teknikerpolicy.
- **Huvudflöde:** Öppna V2, V4 eller V6; servern filtrerar enligt matrisen; välj råd; läs motor och rådinnehåll med status, tilldelning och eventuell rapport/historik. Chef kan även läsa egen återförsäljares motorlista.
- **Alternativflöden:** Tom lista och laddning har egna tillstånd. Tekniker läser även kollegors öppna råd inom egen återförsäljare. Sortera efter förfallodatum enligt US-1.8 om tillägget byggs.
- **Felflöden:** Otillgängligt/okänt id ger 404; inga främmande organisationsposter eller totalsiffror läcker. Nätfel ger möjlighet till nytt försök.
- **Eftervillkor:** Ingen verksamhetsdata ändras; läsrätt innebär inte rätt att starta eller rapportera.
- **Spårning:** [US-1.3](04-user-stories.md#us-13--alla-råd-och-status) ([#6](https://github.com/NazarOps/ServiceAdviceManagement/issues/6)), [US-2.1](04-user-stories.md#us-21--återförsäljarens-motorer-och-inkorg) ([#8](https://github.com/NazarOps/ServiceAdviceManagement/issues/8)), [US-2.4](04-user-stories.md#us-24--läsa-tillgängliga-råd-och-påbörja-eget) ([#11](https://github.com/NazarOps/ServiceAdviceManagement/issues/11)), [US-1.8](04-user-stories.md#us-18--sortera-efter-förfallodatum) ([#50](https://github.com/NazarOps/ServiceAdviceManagement/issues/50)), [US-3.9](04-user-stories.md#us-39--kommentarer-inom-råd) ([#56](https://github.com/NazarOps/ServiceAdviceManagement/issues/56)); vyer V2, V4, V5, V6, V7, V8 i [prototypen](05-design/prototyp.md); K2–K4; D18.

## UC-4 – Tilldela eller omtilldela tekniker

- **Aktör:** DealerManager.
- **Prioritering:** Must för tilldelning och omtilldelning i Assigned; Should i InProgress.
- **Förvillkor:** Eget råd i Sent/Assigned eller InProgress för Should; vald tekniker aktiv inom samma återförsäljare.
- **Huvudflöde:** Öppna V5; välj aktiv egen tekniker; skicka aktuell version; servern kontrollerar råd/tekniker och sparar tilldelning atomärt. Sent blir Assigned; Assigned förblir Assigned. Grundhändelse för tilldelning sparas.
- **Alternativflöden:** InProgress omtilldelas utan ändrad status eller ursprunglig StartedAtUtc; ny start krävs inte. Ingen möjlig tekniker: lämna otilldelat; rapportör när ingen alls kan tilldelas är en öppen verksamhetsfråga.
- **Felflöden:** Främmande/inaktiv tekniker ger 400; fel roll 403; otillgängligt råd 404; Reported/Closed/Cancelled eller gammal version ger 409 utan ändring.
- **Eftervillkor:** Ny aktuell tilldelning och oförändrad starttid vid pågående hantering; tidigare teknikers läsrätt omprövas mot policyn för öppna råd.
- **Spårning:** [US-2.2](04-user-stories.md#us-22--tilldela-tekniker) ([#9](https://github.com/NazarOps/ServiceAdviceManagement/issues/9)), [US-2.3](04-user-stories.md#us-23--omtilldela-före-start) ([#10](https://github.com/NazarOps/ServiceAdviceManagement/issues/10)), [US-2.5](04-user-stories.md#us-25--omtilldela-under-pågående-kontroll) ([#51](https://github.com/NazarOps/ServiceAdviceManagement/issues/51)); vyer V5 i [prototypen](05-design/prototyp.md); K3, K7, K11, K17; D4, D9, D13, D15, D18.

## UC-5 – Påbörja kontroll

- **Aktör:** Tilldelad Technician.
- **Prioritering:** Must.
- **Förvillkor:** Eget Assigned-råd, aktuell version.
- **Huvudflöde:** Öppna V6; läs instruktionen; välj Påbörja kontroll; backend verifierar tilldelning och sparar InProgress med ursprunglig StartedAtUtc; visa V7.
- **Alternativflöden:** Kontrollen kan senare vara omöjlig; hanteringen ska ändå påbörjas före rapport UnableToPerform. Ny tilldelad tekniker i redan pågående råd fortsätter utan ny start.
- **Felflöden:** Läsbart kollegialt råd får inte startas (403); otillgängligt råd 404; fel status/gammal version 409 utan ny starttid.
- **Eftervillkor:** Pågående råd som kan återrapporteras av behörig tekniker.
- **Spårning:** [US-2.4](04-user-stories.md#us-24--läsa-tillgängliga-råd-och-påbörja-eget) ([#11](https://github.com/NazarOps/ServiceAdviceManagement/issues/11)); vyer V6, V7 i [prototypen](05-design/prototyp.md); K4, K8; D7, D9, D15.

## UC-6 – Återrapportera resultat

- **Aktör:** Tilldelad Technician; annan faktisk tekniker enligt Should.
- **Prioritering:** Must; annan faktisk rapportör Should.
- **Förvillkor:** InProgress, ingen tidigare rapport och aktuell version. Annan rapportör kräver samma återförsäljare och att faktiskt utfört arbete kan säkerställas enligt kommande beslut.
- **Huvudflöde:** Öppna V7; välj obligatoriskt InspectionOutcome och ResolutionOutcome; ange Findings, ActionsTaken, faktisk arbetstid manuellt i WorkDurationMinutes och förklaring vid hinder; backend verifierar enum-värden, fält, status och åtkomst; spara ServiceReport, ReportedAtUtc, Reported och rapporteringshändelse i samma transaktion. ReportedById hämtas från autentisering.
- **Alternativflöden:** Confirmed + UnableToResolve beskriver bekräftat fel som inte löstes. UnableToPerform + NotPerformed med förklaring beskriver ej utförd kontroll. Inconclusive skiljer utförd men otydlig kontroll från ej utförd kontroll. Should tillåter faktisk annan utförare utan att ändra tilldelad tekniker.
- **Felflöden:** Saknat utfall/text/tidsinformation eller nödvändig förklaring och okänt enum-värde ger 400. Assigned utan start, dubblett och versionskonflikt ger 409 utan extra rapport. Fel roll 403, främmande resurs 404. Preliminär kombinationsmatris är inte ett slutligt nekandekontrakt.
- **Eftervillkor:** Högst en oföränderlig rapport; Reported och rapporten antingen sparas båda eller inte alls. Samtliga kontrollutfall räknas som svar. Tidsfristen är uppfylld om servicerådet når Reported senast på förfallodatumet. Closed används inte för att avgöra om tidsfristen har uppfyllts.
- **Spårning:** [US-3.1](04-user-stories.md#us-31--återrapportera-två-utfall) ([#12](https://github.com/NazarOps/ServiceAdviceManagement/issues/12)), [US-3.6](04-user-stories.md#us-36--annan-faktisk-rapportör) ([#53](https://github.com/NazarOps/ServiceAdviceManagement/issues/53)); vyer V7, V8 i [prototypen](05-design/prototyp.md); K4, K12–K13, K17; D1–D2, D7, D10, D16, D19–D20.

## UC-7 – Följa upp och läsa resultat

- **Aktör:** Analyst för global uppföljning/mätvärden; chef och tekniker för läsning inom resursåtkomst.
- **Prioritering:** Must; utökad grundhistorik Should; detaljerad historik och åtgärdsgrad Could.
- **Förvillkor:** Giltig autentisering och resursåtkomst; analytiker behöver inte ha skapat rådet.
- **Huvudflöde:** Öppna rådets V8; läs ursprungsråd, båda rapportutfallen, fynd, åtgärder, förklaring, WorkDurationMinutes, automatiska tidsstämplar, tilldelad tekniker och faktisk rapportör; läs grundhistorik. Analytikern följer samtliga råd och ser svarsfrekvens samt träffsäkerhet i V2, med mitt svarsmål 95 % tydligt skilt från mätresultaten.
- **Alternativflöden:** Ingen rapport: visa Rapport saknas. Inga giltiga nämnare: Ej mätbart. Should/Could-historik enligt prioritering; kommentarer och åtgärdsgrad enligt Could-stories. Avsluta via UC-8.
- **Felflöden:** Otillgänglig resurs ger 404. Mätperiod och återkallade råds behandling måste beslutas; visa inga fabricerade mätresultat. Annan analytikers råd är legitim åtkomst, inte 404-fall.
- **Eftervillkor:** Skrivskyddad uppföljning. Reported/Closed med rapport och UnableToPerform räknas som svar. Träffsäkerhet = Confirmed / alla återrapporterade × 100; ResolutionOutcome påverkar inte måttet. Svarsfrekvens = återrapporterade / skickade × 100.
- **Spårning:** [US-3.2](04-user-stories.md#us-32--läsa-alla-tillgängliga-rapporter) ([#13](https://github.com/NazarOps/ServiceAdviceManagement/issues/13)), [US-3.3](04-user-stories.md#us-33--svarsfrekvens-och-träffsäkerhet) ([#14](https://github.com/NazarOps/ServiceAdviceManagement/issues/14)), [US-3.4](04-user-stories.md#us-34--grundläggande-händelsehistorik) ([#15](https://github.com/NazarOps/ServiceAdviceManagement/issues/15)), [US-3.7](04-user-stories.md#us-37--utökad-grundhistorik) ([#54](https://github.com/NazarOps/ServiceAdviceManagement/issues/54)), [US-3.8](04-user-stories.md#us-38--detaljerad-ändringshistorik) ([#55](https://github.com/NazarOps/ServiceAdviceManagement/issues/55)), [US-3.9](04-user-stories.md#us-39--kommentarer-inom-råd) ([#56](https://github.com/NazarOps/ServiceAdviceManagement/issues/56)), [US-3.10](04-user-stories.md#us-310--åtgärdsgrad) ([#57](https://github.com/NazarOps/ServiceAdviceManagement/issues/57)); vyer V2, V8 i [prototypen](05-design/prototyp.md); K2–K4, K13–K14, K17–K19; D2, D10, D13–D14, D16–D17, D21.

## UC-8 – Avsluta serviceråd

- **Aktör:** Analyst.
- **Prioritering:** Must.
- **Förvillkor:** Reported-råd med rapport; analytikern har läst utfallet.
- **Huvudflöde:** Öppna V8; läs rapport; välj Avsluta; backend kontrollerar roll, status och version; spara Closed, avslutande analytiker, tid och avslutshändelse atomärt.
- **Alternativflöden:** Avsluta även vid UnableToResolve eller annat olöst problem. Nytt behov hanteras genom ett nytt råd. Ingen separat formell attest krävs.
- **Felflöden:** Fel roll 403; fel status eller gammal version 409 utan ändring. Closed kan inte återöppnas eller avslutas på nytt.
- **Eftervillkor:** Rådet är terminalt Closed; rapport och historik bevaras och ingår fortsatt i återkopplingsmåtten.
- **Spårning:** [US-3.5](04-user-stories.md#us-35--avsluta-serviceråd) ([#52](https://github.com/NazarOps/ServiceAdviceManagement/issues/52)); vyer V8 i [prototypen](05-design/prototyp.md); K14, K16–K17; D18.

## UC-9 – Återkalla serviceråd

- **Aktör:** Analyst.
- **Prioritering:** Must.
- **Förvillkor:** Sent-råd som aldrig tilldelats, aktuell version.
- **Huvudflöde:** Öppna V8; välj Återkalla; backend kontrollerar att tilldelning inte har skett; spara Cancelled och återkallningstid.
- **Alternativflöden:** Avbryt och behåll Sent. Återkallningshändelse är utökad grundhistorik Should.
- **Felflöden:** Samtidig tilldelning, annan status eller gammal version ger 409; fel roll 403. Ingen delvis återkallad resurs.
- **Eftervillkor:** Rådet finns kvar som Cancelled. Hur återkallat påverkar mätvärden är fortfarande öppet.
- **Spårning:** [US-1.5](04-user-stories.md#us-15--återkalla-före-tilldelning) ([#47](https://github.com/NazarOps/ServiceAdviceManagement/issues/47)); vyer V8 i [prototypen](05-design/prototyp.md); K15–K16; D12–D13.

## UC-10 – Redigera serviceråd

- **Aktör:** Analyst.
- **Prioritering:** Should.
- **Förvillkor:** Sent-råd före tilldelning, aktuell version.
- **Huvudflöde:** Öppna V8 och Redigera till V3; redigera rådets tillåtna innehåll; validera obligatoriska fält, typer och mottagarkoppling samt tillämpliga datumregler enligt UC-2; spara med fortsatt Sent. Exakta regler för att ändra prioritet och förfallodatum är fortfarande öppna i O17.
- **Alternativflöden:** Avbryt utan ändring. Motorns registrerade tillhörighet korrigeras separat via UC-11. Redigeringshändelse enligt US-3.7 när den byggs.
- **Felflöden:** Tilldelning sedan läsning, annan status eller gammal version ger 409; fältfel 400; fel roll 403. Klienten får inte ändra skapande analytiker, status eller serverstämplar.
- **Eftervillkor:** Rådet är rättat före tilldelning; ursprunglig skapare och skapandetid bevaras.
- **Spårning:** [US-1.4](04-user-stories.md#us-14--prioritet-och-förfallodatum) ([#7](https://github.com/NazarOps/ServiceAdviceManagement/issues/7)), [US-1.6](04-user-stories.md#us-16--redigera-före-tilldelning) ([#48](https://github.com/NazarOps/ServiceAdviceManagement/issues/48)); vyer V3, V8 i [prototypen](05-design/prototyp.md); K5–K6, K9–K10; D8, D11, D15.

## UC-11 – Korrigera motorns återförsäljartillhörighet

- **Aktör:** Analyst.
- **Prioritering:** Should.
- **Förvillkor:** Registrerad demomotor; giltig återförsäljare; verksamhetsbeslut om befintliga råd och deras åtkomst finns innan funktionen färdigställs.
- **Huvudflöde:** Öppna korrigeringsdelen i V3; välj motor och korrekt registrerad återförsäljare; backend validerar behörighet, version och en-tillhörighetsregeln; spara enligt kommande regel för befintliga råd.
- **Alternativflöden:** Avbryt. Befintliga råd får inte flyttas automatiskt utifrån ett uppfunnet antagande.
- **Felflöden:** Okänd motor/återförsäljare nekas; fel roll 403 och versionskonflikt 409 utan partiell flytt. Ofastställd regel för befintliga råd är ett implementeringsberoende.
- **Eftervillkor:** Motorn har exakt en återförsäljare; nya råd härleder mottagare från den korrigerade registreringen.
- **Spårning:** [US-1.7](04-user-stories.md#us-17--korrigera-motorns-återförsäljare) ([#49](https://github.com/NazarOps/ServiceAdviceManagement/issues/49)); vyer V3 i [prototypen](05-design/prototyp.md); K7; D5–D6, D18.
