# 03 – Use cases

**Status:** Användningsfallen baseras på företagscaset, bekräftade kundkrav K1–K19, designbeslut A1–A7 och D1–D14 samt kundens svar från den 7 december 2026.

Se [företaget och kundens problem](01-foretaget.md) och [kundfrågorna](02-kundfrågor.md).

Alla exempel använder demodata. Egna designbeslut kompletterar kundkraven och ska inte betraktas som uttryckligen bekräftade av kunden.

## Use case-diagram

Mermaid-flödesschemat visar aktörer och användningsfall inom systemgränsen. Ovalerna är use cases; pilarna anger deltagande, inte tidsordning.

```mermaid
flowchart LR
    A[Analytiker]
    C[Återförsäljarchef]
    T[Tekniker]

    subgraph S[ServiceAdviceManagement]
        U1([UC-1 Logga in])
        U2([UC-2 Skapa och skicka serviceråd])
        U3([UC-3 Lista och läsa råd])
        U4([UC-4 Tilldela eller omtilldela tekniker])
        U5([UC-5 Påbörja kontroll])
        U6([UC-6 Återrapportera resultat])
        U7([UC-7 Följa upp och läsa resultat])
        U8([UC-8 Avsluta serviceråd])
        U9([UC-9 Återkalla serviceråd])
        U10([UC-10 Redigera serviceråd])
        U11([UC-11 Korrigera motorns återförsäljartillhörighet])
    end

    A --> U1 & U2 & U3 & U7 & U8 & U9 & U10 & U11
    C --> U1 & U3 & U4
    T --> U1 & U3 & U5 & U6
```

## Översikt över användningsfall

| ID | Användningsfall | Aktör | Prioritering |
| --- | --- | --- | --- |
| UC-1 | Logga in | Samtliga roller | Must |
| UC-2 | Skapa och skicka serviceråd | Analytiker | Must |
| UC-3 | Lista och läsa tillgängliga råd | Samtliga roller | Must |
| UC-4 | Tilldela eller omtilldela tekniker | Återförsäljarchef | Must |
| UC-5 | Påbörja kontroll | Tekniker | Must |
| UC-6 | Återrapportera resultat | Tekniker | Must |
| UC-7 | Följa upp och läsa resultat | Analytiker | Must |
| UC-8 | Avsluta serviceråd | Analytiker | Must |
| UC-9 | Återkalla serviceråd | Analytiker | Must |
| UC-10 | Redigera serviceråd | Analytiker | Should |
| UC-11 | Korrigera motorns återförsäljartillhörighet | Analytiker | Should |

Prioriteringen avser användningsfallets grundfunktionalitet. Enskilda alternativa flöden kan ha lägre prioritering enligt scope i företagsanalysen.

## Statusmodell

Kundens bekräftade huvudflöde:

`Sent` → `Assigned` → `Reported` → `Closed`

Systemets huvudflöde kompletteras med `InProgress` enligt designbeslut D7:

`Sent` → `Assigned` → `InProgress` → `Reported` → `Closed`

Alternativflöde:

`Sent` → `Cancelled`

```mermaid
stateDiagram-v2
    [*] --> Sent: Analytiker skickar

    Sent --> Sent: Analytiker redigerar
    Sent --> Assigned: Chef tilldelar
    Sent --> Cancelled: Analytiker återkallar

    Assigned --> Assigned: Chef omtilldelar
    Assigned --> InProgress: Tekniker påbörjar

    InProgress --> InProgress: Chef omtilldelar
    InProgress --> Reported: Tekniker återrapporterar

    Reported --> Closed: Analytiker avslutar

    Closed --> [*]
    Cancelled --> [*]
```

### Statusar

| Status | Svensk benämning | Beskrivning |
| --- | --- | --- |
| `Sent` | Skickat | Servicerådet har skapats och skickats till ansvarig återförsäljare. |
| `Assigned` | Tilldelat | Återförsäljarchefen har tilldelat servicerådet till en tekniker. |
| `InProgress` | Pågående | Teknikern har påbörjat hanteringen av servicerådet. |
| `Reported` | Rapporterat | Teknikern har återrapporterat kontrollutfall och åtgärdsresultat. |
| `Closed` | Avslutat | Analytikern har läst rapporten och avslutat ärendet. |
| `Cancelled` | Återkallat | Analytikern har återkallat ett ännu inte tilldelat serviceråd. |

### Regler för statusövergångar

- Servern kontrollerar roll, dataåtkomst och aktuell status för varje övergång.
- `InProgress` är ett eget designbeslut och ingår som Must i MVP.
- Samtliga tilldelade serviceråd måste övergå till `InProgress` innan återrapportering får ske.
- Direkt övergång från `Assigned` till `Reported` är inte tillåten.
- `InProgress` innebär att hanteringen av servicerådet har påbörjats, inte nödvändigtvis att en fysisk kontroll har kunnat genomföras.
- `Reported` innebär att rapporten är inskickad, inte att ett motorfel har åtgärdats.
- Analytikern avslutar ärendet efter att ha läst rapporten.
- Ett serviceråd kan avslutas även om det bakomliggande problemet inte har lösts.
- Avslutade och återkallade serviceråd sparas för att bevara historiken.
- Avslutade serviceråd kan inte öppnas igen.
- Ingen separat formell godkännandeprocess ingår.
- Redigering före tilldelning är Should enligt D11.
- Omtilldelning under pågående kontroll är Should enligt D9.
- Omtilldelning förändrar inte servicerådets aktuella status.

### Status vid omtilldelning

Statusen beskriver servicerådets livscykel, inte den enskilda teknikerns arbetsstatus. Om hanteringen redan har påbörjats ska servicerådet därför behålla statusen `InProgress` även om ansvarig tekniker byts ut.

| Status före omtilldelning | Status efter omtilldelning |
| --- | --- |
| `Sent` | Ej tillämpligt eftersom ingen tekniker ännu tilldelats. |
| `Assigned` | `Assigned` |
| `InProgress` | `InProgress` |
| `Reported` | Omtilldelning nekas. |
| `Closed` | Omtilldelning nekas. |
| `Cancelled` | Omtilldelning nekas. |

Detta är ett fastställt eget designbeslut som kompletterar D7 och D9.

### Skillnad mellan status och rapportutfall

Servicerådets status beskriver var ärendet befinner sig i arbetsflödet. Rapportutfallen beskriver resultatet av teknikerns arbete.

Rapporten innehåller två separata utfall:

- `InspectionOutcome` – resultatet av kontrollen.
- `ResolutionOutcome` – resultatet av eventuella åtgärder.

En tekniker kan exempelvis bekräfta en misstänkt avvikelse utan att lyckas åtgärda problemet. Servicerådet kan då ha följande värden:

| Egenskap | Värde |
| --- | --- |
| Status | `Reported` |
| InspectionOutcome | `Confirmed` |
| ResolutionOutcome | `UnableToResolve` |

Analytikern kan därefter läsa rapporten och avsluta servicerådet. Vid behov skapas ett nytt serviceråd.

## UC-1 – Logga in

- **Aktör:** analytiker, återförsäljarchef eller tekniker.
- **Prioritering:** Must.
- **Förvillkor:** ett förberett aktivt demokonto finns.

### Huvudflöde

1. Användaren öppnar inloggningssidan V1.
2. Användaren anger sina inloggningsuppgifter.
3. Servern verifierar kontot.
4. Servern identifierar användarens roll och eventuella återförsäljartillhörighet.
5. Rätt startsida visas utifrån användarens roll.

### Alternativflöden

- Användaren loggar ut och loggar in med ett annat förberett demokonto.

### Felflöden

- Felaktiga inloggningsuppgifter ger ett generiskt felmeddelande.
- Utgången eller ogiltig autentisering ger HTTP 401.
- Skyddad information visas inte för oautentiserade användare.
- Nätverksfel visas utan att användaren felaktigt betraktas som inloggad.

### Eftervillkor

Användaren har en autentiserad session med serverstyrd identitet, roll och eventuell återförsäljartillhörighet.

**Spårning:** US-1.1; V1; MB-3; K1; A1; F1.

## UC-2 – Skapa och skicka serviceråd

- **Aktör:** analytiker.
- **Prioritering:** Must.
- **Förvillkor:** analytikern är inloggad och motorn finns i demokatalogen med en giltig återförsäljartillhörighet.

### Huvudflöde

1. Analytikern öppnar formuläret för ett nytt serviceråd i V3.
2. Analytikern väljer en motor utifrån dess serienummer.
3. Systemet identifierar automatiskt motorns återförsäljare.
4. Analytikern anger rubrik.
5. Analytikern väljer servicerådstyp: Kontroll, Byte eller Justering.
6. Analytikern väljer prioritet: Låg, Medel eller Hög.
7. Analytikern anger förfallodatum.
8. Analytikern beskriver vad som observerats i motordatan och vad som behöver kontrolleras eller utföras.
9. Analytikern skickar servicerådet.
10. Servern validerar uppgifterna, inklusive förfallodatum i förhållande till prioriteten.
11. Servern sparar servicerådet med skapande analytiker, mottagande återförsäljare, status `Sent` och tidpunkt.
12. Skapandet registreras i händelsehistoriken.
13. Servicerådet visas i analytikerns och återförsäljarens tillgängliga ärendelistor.

### Alternativflöden

- Analytikern avbryter utan att spara.
- Om motorns återförsäljartillhörighet är felaktig kan analytikern korrigera den genom UC-11, om funktionen implementerats.

### Felflöden

- Obligatoriska eller ogiltiga fält ger HTTP 400 och tydliga valideringsfel.
- Ogiltig servicerådstyp eller prioritet ger HTTP 400.
- Ett högprioriterat serviceråd med förfallodatum utanför den tillåtna tredagarsgränsen avvisas.
- Okänd motor ger HTTP 404.
- Motor utan giltig återförsäljare ger HTTP 409.
- Obehörig roll ger HTTP 403.
- Nätverksfel visar osäker sändningsstatus och uppmanar användaren att kontrollera ärendelistan innan ett nytt försök.

### Eftervillkor

Ett serviceråd har skapats med status `Sent` och är tillgängligt för analytiker och behöriga användare hos mottagande återförsäljare.

**Spårning:** US-1.2, US-1.4; V3; K5–K7, K9–K10, K17; D3, D5, D8; F2/F3/F5/F9.

## UC-3 – Lista och läsa tillgängliga råd

- **Aktör:** samtliga tre roller.
- **Prioritering:** Must.
- **Förvillkor:** användaren är autentiserad.

### Huvudflöde

1. Användaren öppnar sin rollbaserade ärendelista i V2, V4 eller V6.
2. Servern identifierar användarens roll och återförsäljartillhörighet.
3. Servern avgränsar vilka serviceråd användaren får läsa.
4. Användaren öppnar ett tillgängligt serviceråd.
5. Systemet visar motor, rubrik, typ, beskrivning, prioritet, förfallodatum, aktuell status och eventuell rapport.
6. Om en rapport finns visas kontrollutfall och åtgärdsresultat separat.
7. Behörig användare kan läsa tillgänglig händelsehistorik.

### Dataåtkomst

| Roll | Tillgängliga serviceråd |
| --- | --- |
| Analytiker | Samtliga serviceråd i systemet. |
| Återförsäljarchef | Serviceråd som tillhör den egna återförsäljaren. |
| Tekniker | Egna tilldelade serviceråd samt öppna serviceråd inom den egna återförsäljaren. |

Öppna serviceråd avser preliminärt statusarna `Sent`, `Assigned` och `InProgress`.

Läsbehörighet innebär inte automatiskt rätt att ändra, tilldela, påbörja eller återrapportera ett serviceråd.

### Alternativflöden

- En tom ärendelista visar ett tydligt tomläge.
- Laddning av data visar ett laddningstillstånd.
- Användaren kan sortera serviceråd efter förfallodatum om funktionen implementerats.
- Teknikern kan läsa andra öppna serviceråd inom samma återförsäljare utan att automatiskt överta tilldelningen.

### Felflöden

- Okänt eller otillgängligt serviceråd ger HTTP 404.
- Ogiltig autentisering ger HTTP 401.
- Server- eller nätverksfel visar ett felmeddelande och möjlighet att försöka igen.
- Information eller aggregerade värden från andra återförsäljare får inte exponeras för obehöriga användare.

### Eftervillkor

Användaren har kunnat läsa tillgängliga serviceråd utan att någon verksamhetsdata ändrats.

**Spårning:** US-1.3, US-2.1, US-2.4; V2/V4/V5/V6; MB-1/MB-2; K2–K4; A2; F1.

## UC-4 – Tilldela eller omtilldela tekniker

- **Aktör:** återförsäljarchef.
- **Prioritering:** Must.
- **Förvillkor:** återförsäljarchefen är inloggad, servicerådet tillhör den egna återförsäljaren och mottagande tekniker är aktiv samt tillhör samma återförsäljare.

### Huvudflöde

1. Återförsäljarchefen öppnar ett serviceråd med status `Sent` i V5.
2. Återförsäljarchefen granskar beskrivning, prioritet och förfallodatum.
3. Systemet visar tillgängliga tekniker inom den egna återförsäljaren.
4. Återförsäljarchefen väljer en tekniker.
5. Återförsäljarchefen bekräftar tilldelningen.
6. Servern kontrollerar behörighet, återförsäljartillhörighet och aktuell status.
7. Servern sparar tilldelad tekniker, tilldelande chef, tidpunkt och status `Assigned` atomärt.
8. Tilldelningen registreras i händelsehistoriken.

### Alternativflöden

- Ett serviceråd med status `Assigned` kan omtilldelas till en annan tekniker inom samma återförsäljare. Statusen förblir `Assigned`.
- Ett serviceråd med status `InProgress` kan omtilldelas enligt D9 om funktionen implementerats.
- Vid omtilldelning av en pågående kontroll behålls statusen `InProgress`.
- Den nya teknikern fortsätter hanteringen av det redan påbörjade servicerådet utan att behöva påbörja ärendet på nytt.
- Den ursprungliga starttiden för servicerådet behålls.
- Tidigare tekniker förlorar sin aktuella tilldelning men kan fortfarande läsa öppna råd inom samma återförsäljare.
- Om en tilldelad tekniker inte kan genomföra kontrollen kan teknikern rapportera `UnableToPerform` som kontrollutfall och `NotPerformed` som åtgärdsresultat enligt UC-6.
- Om ingen tekniker över huvud taget kan tilldelas ärendet behöver ansvarig rapportör och hanteringen av detta scenario fastställas.

### Felflöden

- En tekniker från en annan återförsäljare får inte tilldelas.
- En inaktiv eller ogiltig tekniker ger HTTP 400.
- Obehörig roll ger HTTP 403.
- Serviceråd som tillhör en annan återförsäljare ger HTTP 404.
- Ogiltig status eller versionskonflikt ger HTTP 409.
- Rapporterade, avslutade och återkallade serviceråd får inte omtilldelas.

### Eftervillkor

Servicerådet har en aktuell tilldelad tekniker inom rätt återförsäljare. Tilldelningens aktör och tidpunkt har registrerats.

Vid omtilldelning behålls servicerådets befintliga status.

**Spårning:** US-2.2, US-2.3; V5; MB-4; K7–K8, K11–K12, K17; D7, D9; F3/F4/F6/F9.

## UC-5 – Påbörja kontroll

- **Aktör:** tilldelad tekniker.
- **Prioritering:** Must.
- **Förvillkor:** teknikern är autentiserad och servicerådet har status `Assigned` samt är tilldelat den inloggade teknikern.

### Huvudflöde

1. Teknikern öppnar sitt tilldelade serviceråd i V6.
2. Teknikern läser beskrivning, prioritet och förfallodatum.
3. Teknikern väljer att påbörja kontrollen.
4. Servern kontrollerar teknikerns behörighet, tilldelning och aktuell status.
5. Servern ändrar status till `InProgress` och sparar starttid.
6. Systemet visar att hanteringen av servicerådet har påbörjats.
7. Teknikern får möjlighet att öppna rapportformuläret.

### Alternativflöden

- Teknikern läser servicerådet och återkommer senare utan statusändring.
- Återförsäljarchefen kan omtilldela en påbörjad kontroll enligt UC-4 om funktionen implementerats.
- Vid omtilldelning behålls `InProgress`. Den nya teknikern behöver inte påbörja kontrollen på nytt.
- Om teknikern efter påbörjad hantering upptäcker att kontrollen inte kan genomföras kan detta dokumenteras genom UC-6.

### Felflöden

- Serviceråd utanför teknikerns återförsäljare ger HTTP 404.
- En tekniker som saknar aktuell tilldelning får inte påbörja kontrollen och får HTTP 403 om rådet är läsbart.
- Ett redan påbörjat serviceråd får inte påbörjas på nytt.
- Felaktig status eller versionskonflikt ger HTTP 409.
- Nätverksfel får inte resultera i en falsk bekräftelse på att kontrollen har påbörjats.

### Eftervillkor

Servicerådet har status `InProgress` och väntar på återrapportering.

Samtliga tilldelade serviceråd måste genomgå detta steg innan en rapport får skickas.

**Spårning:** US-2.4; V6/V7; D7, D9; A4; F4/F6.

## UC-6 – Återrapportera resultat

- **Aktör:** tekniker.
- **Prioritering:** Must.
- **Förvillkor:** teknikern är autentiserad, servicerådet tillhör den egna återförsäljaren, har status `InProgress` och saknar tidigare kontrollrapport.

Grundflödet avser tilldelad tekniker. Återrapportering av en annan tekniker inom samma återförsäljare är Should enligt D1–D2.

### Huvudflöde

1. Teknikern öppnar rapportformuläret i V7.
2. Teknikern beskriver vad som observerades under kontrollen.
3. Teknikern väljer kontrollutfall (`InspectionOutcome`).
4. Teknikern beskriver vad som gjordes och vilka eventuella åtgärder som genomfördes.
5. Teknikern väljer åtgärdsresultat (`ResolutionOutcome`).
6. Teknikern anger den tidsinformation som krävs för rapporten.
7. Teknikern anger eventuella förklaringar till varför kontrollen eller åtgärden inte kunde genomföras eller slutföras.
8. Teknikern skickar rapporten.
9. Servern kontrollerar behörighet, återförsäljartillhörighet, aktuell status och rapportens innehåll.
10. Servern validerar kontrollutfall och åtgärdsresultat.
11. Servern sparar rapporten med rapporterande teknikers identitet och rapporttid.
12. Servern ändrar servicerådets status till `Reported` i samma transaktion.
13. Rapporteringen registreras i händelsehistoriken.
14. Teknikern får en bekräftelse på att rapporten har skickats.

### Rapportens innehåll

Rapporten innehåller följande information:

| Information | Beskrivning | Prioritering |
| --- | --- | --- |
| Kontrollutfall | Resultatet av kontrollen. | Must |
| Åtgärdsresultat | Resultatet av eventuella åtgärder. | Must |
| Fynd | Beskrivning av vad teknikern observerade. | Must |
| Utförda åtgärder | Beskrivning av vad teknikern gjorde. | Must |
| Förklaring | Motivering när kontrollen eller åtgärden inte kunde genomföras eller slutföras. | Must när tillämpligt |
| Tidsinformation | Tidsuppgifter enligt kundens krav. Exakt betydelse behöver fastställas. | Must |
| Rapporterande tekniker | Identifieras av servern utifrån autentiserad användare. | Must |
| Rapporttid | Tidpunkt då rapporten registrerades. | Must |

### Kontrollutfall – InspectionOutcome

Kontrollutfallet beskriver vad teknikern kom fram till under kontrollen.

| Tekniskt namn | Svensk benämning | Beskrivning |
| --- | --- | --- |
| `Confirmed` | Bekräftad avvikelse | Den misstänkta avvikelsen bekräftades. |
| `NotConfirmed` | Ingen avvikelse | Den misstänkta avvikelsen bekräftades inte vid genomförd kontroll. |
| `Inconclusive` | Kan inte bedömas | Kontrollen gav inte tillräckligt underlag för en bedömning. |
| `UnableToPerform` | Kunde inte utföra | Kontrollen kunde inte genomföras. En förklaring krävs. |

### Åtgärdsresultat – ResolutionOutcome

Åtgärdsresultatet beskriver vad teknikern lyckades åstadkomma genom sina åtgärder.

| Tekniskt namn | Svensk benämning | Beskrivning |
| --- | --- | --- |
| `Resolved` | Åtgärdat | Problemet har åtgärdats helt. |
| `PartiallyResolved` | Delvis åtgärdat | Problemet har delvis åtgärdats men kvarstående arbete finns. |
| `UnableToResolve` | Kunde inte åtgärda | Problemet kunde inte lösas. En förklaring krävs. |
| `NotRequired` | Åtgärd behövdes inte | Ingen åtgärd bedömdes vara nödvändig. |
| `NotPerformed` | Ingen åtgärd utförd | Ingen åtgärd genomfördes. |

Kontrollutfall och åtgärdsresultat är separata och obligatoriska delar av rapporten enligt det uppdaterade designbeslutet D10.

### Exempel på rapportkombinationer

| Scenario | InspectionOutcome | ResolutionOutcome |
| --- | --- | --- |
| Avvikelsen bekräftades och åtgärdades. | `Confirmed` | `Resolved` |
| Avvikelsen bekräftades men åtgärdades endast delvis. | `Confirmed` | `PartiallyResolved` |
| Avvikelsen bekräftades men kunde inte åtgärdas. | `Confirmed` | `UnableToResolve` |
| Avvikelsen bekräftades men ingen åtgärd genomfördes. | `Confirmed` | `NotPerformed` |
| Den misstänkta avvikelsen bekräftades inte och ingen åtgärd behövdes. | `NotConfirmed` | `NotRequired` |
| Kontrollen gav inget entydigt resultat och ingen åtgärd genomfördes. | `Inconclusive` | `NotPerformed` |
| Kontrollen kunde inte genomföras och ingen åtgärd utfördes. | `UnableToPerform` | `NotPerformed` |

### Preliminär valideringsmatris

Följande matris beskriver föreslagna tillåtna kombinationer för kontrollbaserade serviceråd.

| InspectionOutcome | Resolved | PartiallyResolved | UnableToResolve | NotRequired | NotPerformed |
| --- | --- | --- | --- | --- | --- |
| Confirmed | Ja | Ja | Ja | Nej | Ja |
| NotConfirmed | Nej | Nej | Nej | Ja | Ja |
| Inconclusive | Nej | Nej | Nej | Nej | Ja |
| UnableToPerform | Nej | Nej | Nej | Nej | Ja |

Matrisen är ett preliminärt designförslag. Reglerna behöver även prövas mot servicerådstyperna Byte och Justering innan de fastställs.

Servern ska kontrollera att rapportens utfall är giltiga och att kombinationen är förenlig med de verksamhetsregler som slutligen fastställs.

### Alternativflöden

- Teknikern rapporterar `NotConfirmed` om den misstänkta avvikelsen inte bekräftades.
- Teknikern rapporterar `Inconclusive` om kontrollen inte gav ett bedömbart resultat.
- Teknikern rapporterar `UnableToPerform` om kontrollen inte kunde genomföras och anger en förklaring.
- Teknikern rapporterar `Resolved` om problemet har åtgärdats helt.
- Teknikern rapporterar `PartiallyResolved` om problemet endast har åtgärdats delvis och beskriver vad som återstår.
- Teknikern rapporterar `UnableToResolve` om problemet inte kunde åtgärdas och anger en förklaring.
- Teknikern rapporterar `NotRequired` om ingen åtgärd behövdes.
- Teknikern rapporterar `NotPerformed` om ingen åtgärd genomfördes.
- Om kontrollen eller åtgärden inte genomfördes anges detta uttryckligen. Inga fynd eller åtgärder får fabriceras.
- En annan tekniker inom samma återförsäljare som faktiskt genomfört kontrollen får återrapportera enligt D1 om funktionen implementerats.
- Systemet skiljer då mellan tilldelad tekniker och faktisk rapportör enligt D2.
- En tekniker som övertagit ett pågående serviceråd kan fortsätta hanteringen och återrapportera utan att först ändra status.

### Felflöden

- Ofullständiga eller ogiltiga rapportfält ger HTTP 400.
- Saknat kontrollutfall eller åtgärdsresultat ger HTTP 400.
- Ogiltiga värden för `InspectionOutcome` eller `ResolutionOutcome` ger HTTP 400.
- Kombinationer som strider mot fastställda verksamhetsregler ger HTTP 400.
- Saknad förklaring för `UnableToPerform` eller `UnableToResolve` ger HTTP 400.
- Obehörig roll eller otillåten rapportering av ett läsbart råd ger HTTP 403.
- Serviceråd från en annan återförsäljare ger HTTP 404.
- Återrapportering från status `Assigned` nekas med HTTP 409.
- Återrapportering från annan status än `InProgress` nekas med HTTP 409.
- Befintlig rapport eller versionskonflikt ger HTTP 409.
- Formulärdata behålls vid valideringsfel.
- Nätverksfel visar osäker sändningsstatus och uppmanar teknikern att kontrollera ärendet innan ett nytt försök.

### Eftervillkor

En kontrollrapport med både kontrollutfall och åtgärdsresultat har sparats och servicerådet har status `Reported`.

Rapporten är tillgänglig för behöriga användare och kan läsas av analytikern inför avslutning.

Samtliga kontrollutfall räknas som återkoppling. Endast `InspectionOutcome.Confirmed` räknas som en bekräftad avvikelse vid beräkning av träffsäkerheten.

Åtgärdsresultatet påverkar inte om den ursprungliga misstanken räknas som bekräftad.

**Spårning:** US-3.1; V7/V8; MB-2/MB-5; K12–K13, K17; D1–D2, D7, D9, D10, D14; F1/F6/F7/F9/F10.

## UC-7 – Följa upp och läsa resultat

- **Aktör:** analytiker.
- **Prioritering:** Must.
- **Förvillkor:** analytikern är autentiserad.

Återförsäljarchef och tekniker får läsa rapporter inom sina respektive datagränser genom UC-3.

### Huvudflöde

1. Analytikern öppnar ärendeöversikten i V2.
2. Systemet visar samtliga serviceråd och deras aktuella status.
3. Analytikern väljer ett serviceråd.
4. Systemet visar servicerådets innehåll, prioritet, förfallodatum och status.
5. Analytikern öppnar kontrollrapporten i V8 om en rapport finns.
6. Analytikern läser kontrollutfallet.
7. Analytikern läser åtgärdsresultatet.
8. Analytikern läser fynd, utförda åtgärder, förklaringar, tidsinformation och rapporterande tekniker.
9. Analytikern jämför den ursprungliga misstanken med kontrollutfallet.
10. Analytikern bedömer utifrån rapporten om problemet har åtgärdats helt, delvis eller inte alls.
11. Analytikern kan läsa den grundläggande händelsehistoriken.
12. Analytikern kan följa upp svarsfrekvens och träffsäkerhet.
13. Analytikern kan avsluta ett rapporterat serviceråd genom UC-8.

### Mätvärden

#### Svarsfrekvens – Must

Andelen skickade serviceråd som har fått en kontrollrapport.

`Svarsfrekvens = Antal rapporterade serviceråd / Antal skickade serviceråd × 100`

Samtliga kontrollutfall räknas som återkoppling, inklusive kontroller som inte kunde genomföras.

#### Träffsäkerhet – Must

Andelen rapporterade serviceråd där den misstänkta avvikelsen bekräftades.

`Träffsäkerhet = Antal rapporter med InspectionOutcome.Confirmed / Antal rapporterade serviceråd × 100`

Samtliga fyra kontrollutfall ingår i nämnaren:

- `Confirmed`
- `NotConfirmed`
- `Inconclusive`
- `UnableToPerform`

Åtgärdsresultatet påverkar inte träffsäkerheten. En bekräftad avvikelse räknas som en bekräftad misstanke även om teknikern inte lyckades lösa problemet.

#### Åtgärdsgrad – Could

Andelen rapporterade och bekräftade avvikelser som har åtgärdats helt.

`Åtgärdsgrad = Antal rapporter med Confirmed och Resolved / Antal rapporter med Confirmed × 100`

Åtgärdsgrad är ett eget designförslag och inte ett uttryckligt kundkrav.

### Exempel på beräkning av mätvärden

Antag att systemet innehåller 100 skickade serviceråd, varav 80 har återrapporterats.

Kontrollutfallen för de 80 rapporterna är:

| InspectionOutcome | Antal |
| --- | --- |
| Confirmed | 50 |
| NotConfirmed | 20 |
| Inconclusive | 5 |
| UnableToPerform | 5 |
| Totalt | 80 |

Åtgärdsresultaten för de 50 bekräftade avvikelserna är:

| ResolutionOutcome | Antal |
| --- | --- |
| Resolved | 30 |
| PartiallyResolved | 10 |
| UnableToResolve | 5 |
| NotPerformed | 5 |
| Totalt | 50 |

Det ger följande mätvärden:

| Mätvärde | Beräkning | Resultat |
| --- | --- | --- |
| Svarsfrekvens | 80 / 100 × 100 | 80 % |
| Träffsäkerhet | 50 / 80 × 100 | 62,5 % |
| Åtgärdsgrad | 30 / 50 × 100 | 60 % |

Exemplet använder fiktiva värden och förutsätter att inga återkallade serviceråd ingår.

Serviceråd med status `Closed` som har en kontrollrapport ska fortfarande räknas som rapporterade.

Mätvärdena är egna tillämpningar av kundens verksamhetsmål. Träffsäkerheten beskriver andelen bekräftade misstankar bland rapporterade råd, inte en fullständig statistisk utvärdering av motordiagnostiken.

### Grundläggande händelsehistorik

| Händelse | Information |
| --- | --- |
| Skapat | Skapande analytiker och tidpunkt. |
| Tilldelat | Tilldelande återförsäljarchef, tilldelad tekniker och tidpunkt. |
| Rapporterat | Rapporterande tekniker och tidpunkt. |
| Avslutat | Avslutande analytiker och tidpunkt. |

Utökad historik för redigering, omtilldelning, påbörjad kontroll och återkallning är Should.

### Alternativflöden

- Ett obesvarat serviceråd visar att rapport saknas.
- Analytikern kan följa upp serviceråd även om de skapats av en annan analytiker.
- Ett serviceråd med status `InProgress` visar att hanteringen har påbörjats men ännu inte återrapporterats.
- En rapport med `UnableToPerform` visar att kontrollen inte kunde genomföras samt teknikerns förklaring.
- En rapport med `UnableToResolve` visar att problemet inte kunde åtgärdas samt teknikerns förklaring.
- En rapport med `PartiallyResolved` visar att problemet endast har åtgärdats delvis.
- Analytikern kan avsluta ett rapporterat serviceråd även om problemet inte har lösts.
- Analytikern kan skapa ett nytt serviceråd om ytterligare kontroll eller åtgärd behövs.
- Om inga rapporter finns visas att träffsäkerheten ännu inte kan beräknas.
- Om inga skickade råd finns visas att svarsfrekvensen ännu inte kan beräknas.
- Om inga bekräftade avvikelser finns visas att åtgärdsgraden ännu inte kan beräknas, om funktionen implementerats.

### Felflöden

- Ogiltig autentisering ger HTTP 401.
- Obehörig roll ger HTTP 403 vid åtkomst till analytikerns uppföljningsfunktion.
- Okänt serviceråd ger HTTP 404.
- Saknade rapporter får inte ersättas med påhittade resultat.
- Kontrollutfall och åtgärdsresultat får inte sammanblandas vid presentation eller beräkning av mätvärden.
- Mätvärden utan giltigt beräkningsunderlag visas som ”Ej mätbart”, inte som noll.
- Server- eller nätverksfel visas tydligt.

### Eftervillkor

Analytikern kan följa ärendets livscykel, läsa kontrollutfall och åtgärdsresultat separat samt följa upp verksamhetens mätvärden.

**Spårning:** US-3.2–US-3.4; V2/V8; K2, K14, K17–K19; D7, D10, D13–D14; F1/F4/F7/F9/F10.

## UC-8 – Avsluta serviceråd

- **Aktör:** analytiker.
- **Prioritering:** Must.
- **Förvillkor:** analytikern är autentiserad och servicerådet har status `Reported` samt en sparad kontrollrapport.

### Huvudflöde

1. Analytikern öppnar ett rapporterat serviceråd.
2. Analytikern läser kontrollutfallet.
3. Analytikern läser åtgärdsresultatet.
4. Analytikern läser fynd, utförda åtgärder och eventuella förklaringar.
5. Analytikern väljer att avsluta servicerådet.
6. Servern kontrollerar analytikerns roll och servicerådets aktuella status.
7. Servern ändrar status till `Closed`.
8. Systemet registrerar avslutande analytiker och tidpunkt i händelsehistoriken.
9. Systemet visar att ärendet är avslutat.

### Alternativflöden

- Analytikern läser rapporten men väljer att avsluta ärendet senare.
- Analytikern kan avsluta servicerådet oavsett kontrollutfall och åtgärdsresultat.
- Om ytterligare kontroll eller åtgärd behövs efter avslutning skapar analytikern ett nytt serviceråd genom UC-2.

### Felflöden

- Ett serviceråd utan kontrollrapport får inte avslutas.
- Ett serviceråd med status `Sent`, `Assigned` eller `InProgress` får inte avslutas.
- Ogiltig status eller versionskonflikt ger HTTP 409.
- Obehörig roll ger HTTP 403.
- Okänt serviceråd ger HTTP 404.
- Avslutade eller återkallade serviceråd får inte öppnas igen.

### Eftervillkor

Servicerådet har status `Closed`. Kontrollrapporten och händelsehistoriken bevaras.

Statusen `Closed` innebär att ärendet är administrativt avslutat, inte att det bakomliggande motorproblemet nödvändigtvis har lösts.

Ingen separat formell godkännandeprocess krävs.

**Spårning:** ny user story behöver kopplas; K8, K14, K16–K17; A4; D10; F4/F7/F8/F9.

## UC-9 – Återkalla serviceråd

- **Aktör:** analytiker.
- **Prioritering:** Must.
- **Förvillkor:** analytikern är autentiserad och servicerådet har status `Sent` samt har ännu inte tilldelats.

### Huvudflöde

1. Analytikern öppnar ett ännu inte tilldelat serviceråd.
2. Analytikern väljer att återkalla servicerådet.
3. Systemet visar en bekräftelsedialog.
4. Analytikern bekräftar återkallningen.
5. Servern kontrollerar behörighet och aktuell status.
6. Servern ändrar status till `Cancelled`.
7. Servicerådet sparas för att bevara historiken.
8. Systemet visar att servicerådet har återkallats.

### Alternativflöden

- Analytikern avbryter återkallningen utan statusändring.
- Analytikern skapar vid behov ett nytt serviceråd med korrigerad information.
- Återkallningens aktör och tidpunkt registreras i utökad historik om funktionen implementerats.

### Felflöden

- Ett redan tilldelat eller påbörjat serviceråd får inte återkallas.
- Rapporterade och avslutade serviceråd får inte återkallas.
- Ogiltig status eller versionskonflikt ger HTTP 409.
- Obehörig roll ger HTTP 403.
- Okänt serviceråd ger HTTP 404.

### Eftervillkor

Servicerådet har status `Cancelled` och får inte längre tilldelas eller hanteras som ett aktivt ärende. Servicerådet raderas inte permanent.

**Spårning:** ny user story behöver kopplas; K15; D12; A4/A6; F8.

## UC-10 – Redigera serviceråd

- **Aktör:** analytiker.
- **Prioritering:** Should.
- **Förvillkor:** analytikern är autentiserad och servicerådet har status `Sent` samt har ännu inte tilldelats.

### Huvudflöde

1. Analytikern öppnar ett ännu inte tilldelat serviceråd.
2. Analytikern väljer att redigera servicerådet.
3. Systemet visar befintliga uppgifter.
4. Analytikern uppdaterar rubrik, typ, beskrivning, prioritet eller förfallodatum.
5. Analytikern sparar ändringarna.
6. Servern validerar behörighet, status och uppdaterade uppgifter.
7. Servern sparar ändringarna.
8. Servicerådet behåller status `Sent`.

### Alternativflöden

- Analytikern avbryter redigeringen utan att spara.
- Analytikern väljer att återkalla servicerådet genom UC-9.
- Redigerande analytiker och tidpunkt registreras i utökad historik om funktionen implementerats.

### Felflöden

- Ogiltiga eller ofullständiga fält ger HTTP 400.
- Ogiltigt förfallodatum i förhållande till prioriteten ger HTTP 400.
- Ett redan tilldelat, påbörjat, rapporterat, avslutat eller återkallat serviceråd får inte redigeras.
- Ogiltig status eller versionskonflikt ger HTTP 409.
- Obehörig roll ger HTTP 403.
- Okänt serviceråd ger HTTP 404.

### Eftervillkor

Servicerådets information har uppdaterats utan att ett nytt serviceråd skapats eller dess status ändrats.

**Spårning:** ny user story behöver kopplas; D11; A6; F8.

## UC-11 – Korrigera motorns återförsäljartillhörighet

- **Aktör:** analytiker.
- **Prioritering:** Should.
- **Förvillkor:** analytikern är autentiserad och motorn finns i demokatalogen.

### Huvudflöde

1. Analytikern identifierar att en motor har felaktig återförsäljartillhörighet.
2. Analytikern öppnar motorns information.
3. Systemet visar motorns serienummer och nuvarande återförsäljare.
4. Analytikern väljer en korrekt återförsäljare.
5. Analytikern bekräftar ändringen.
6. Servern kontrollerar behörighet och att den nya återförsäljaren är giltig.
7. Servern uppdaterar motorns återförsäljartillhörighet.
8. Nya serviceråd använder den uppdaterade återförsäljartillhörigheten.

### Alternativflöden

- Analytikern avbryter utan att ändra motorns information.
- Analytikern återgår till skapandet av servicerådet genom UC-2.

### Felflöden

- Okänd motor ger HTTP 404.
- Ogiltig eller inaktiv återförsäljare ger HTTP 400.
- Obehörig roll ger HTTP 403.
- Ändringen får inte orsaka att en motor saknar återförsäljare eller tillhör flera återförsäljare.
- Befintliga serviceråd får inte automatiskt exponeras för obehöriga användare till följd av ändringen.

### Eftervillkor

Motorn har exakt en giltig återförsäljare. Nya serviceråd kan skickas till rätt mottagare.

Hanteringen av redan skapade serviceråd vid ändrad återförsäljartillhörighet behöver fastställas innan funktionen implementeras.

**Spårning:** ny user story behöver kopplas; K7; D5–D6; A3; F3.

## Sammanfattning av behörigheter

| Funktion | Analytiker | Återförsäljarchef | Tekniker |
| --- | --- | --- | --- |
| Logga in | Ja | Ja | Ja |
| Skapa serviceråd | Ja | Nej | Nej |
| Läsa serviceråd | Alla | Egen återförsäljare | Egna tilldelade och återförsäljarens öppna råd |
| Tilldela tekniker | Nej | Egen återförsäljare | Nej |
| Omtilldela tekniker | Nej | Egen återförsäljare | Nej |
| Påbörja kontroll | Nej | Nej | Egen aktuell tilldelning |
| Fortsätta omtilldelad pågående kontroll | Nej | Nej | Egen aktuell tilldelning |
| Återrapportera kontrollutfall | Nej | Nej i grundflödet | Enligt UC-6 |
| Återrapportera åtgärdsresultat | Nej | Nej i grundflödet | Enligt UC-6 |
| Läsa kontrollrapport | Alla | Egen återförsäljare | Enligt tillåten dataåtkomst |
| Avsluta serviceråd | Ja | Nej | Nej |
| Återkalla serviceråd | Före tilldelning | Nej | Nej |
| Redigera serviceråd | Före tilldelning | Nej | Nej |
| Korrigera motorns återförsäljartillhörighet | Ja | Nej | Nej |
| Följa upp globala mätvärden | Ja | Nej | Nej |
| Läsa händelsehistorik | Alla råd | Egen återförsäljare | Enligt tillåten dataåtkomst |

Samtliga behörigheter ska kontrolleras på serversidan. Frontendens synlighet av knappar och funktioner ersätter inte serverns behörighetskontroller.

## Sammanfattning av fastställda designbeslut

| Designbeslut | Beskrivning | Prioritering |
| --- | --- | --- |
| D7 | `InProgress` är en obligatorisk status före återrapportering. | Must |
| D9 | Omtilldelning av en pågående kontroll behåller statusen `InProgress`. | Should |
| D10 | Kontrollutfall och åtgärdsresultat dokumenteras separat. | Must |
| D10 | Kontrollutfallet innehåller fyra strukturerade värden. | Must |
| D10 | Åtgärdsresultatet innehåller fem strukturerade värden. | Must |
| D14 | Samtliga kontrollutfall räknas som återkoppling. | Must |
| D14 | Träffsäkerheten beräknas utifrån kontrollutfallet, oberoende av åtgärdsresultatet. | Must |

Åtgärdsgrad är ett kompletterande designförslag med prioriteringen Could.

## Återstående verksamhetsregler

| ID | Fråga | Status |
| --- | --- | --- |
| O1 | Maximal tidsfrist för lågprioriterade serviceråd. | Ej specificerat av kunden. |
| O2 | Maximal tidsfrist för medelprioriterade serviceråd. | Ej specificerat av kunden. |
| O3 | Om rapportens tidsinformation avser arbetstid, kontrolltid eller annan tidpunkt. | Ej specificerat av kunden. |
| O4 | Exakt målvärde för svarsfrekvens. | Ej specificerat av kunden. |
| O5 | Hantering av befintliga serviceråd när en motors återförsäljartillhörighet korrigeras. | Återstår. |
| O6 | Vilka ytterligare händelser som ska registreras utöver kundens fyra obligatoriska händelser. | Should, omfattning återstår. |
| O7 | Status vid omtilldelning av pågående kontroll. | Beslutad 2026-12-07: `InProgress` behålls. |
| O8 | Vem som återrapporterar `UnableToPerform` när ingen tekniker kan tilldelas eller utföra kontrollen. | Återstår. |
| O9 | Om återkallade serviceråd ska ingå i svarsfrekvensens nämnare samt vilken tidsperiod mätvärdena avser. | Återstår. |
| O10 | Om återrapportering får ske utan att servicerådet först har påbörjats. | Beslutad 2026-12-07: nej, `InProgress` är obligatorisk. |
| O11 | Om tredagarsgränsen avser kalenderdagar eller arbetsdagar, från vilken tidpunkt den räknas och vilken händelse som uppfyller tidsfristen. | Återstår. |
| O12 | Om kontrollutfall och åtgärdsresultat ska dokumenteras separat. | Beslutad 2026-12-07: ja, båda är obligatoriska. |
| O13 | Vilka kombinationer av kontrollutfall och åtgärdsresultat som ska tillåtas för respektive servicerådstyp. | Preliminär valideringsmatris finns i UC-6. |
| O14 | Exakt vilka statusar som ska räknas som öppna vid teknikerns dataåtkomst. | Preliminärt `Sent`, `Assigned` och `InProgress`. |

## Spårbarhet och fortsatt arbete

Användningsfallen ska kopplas till user stories, acceptanskriterier, prototypvyer, GitHub-issues och tekniska krav.

- [ ] Synkronisera företagsanalysen med separata kontrollutfall och åtgärdsresultat.
- [ ] Uppdatera D10 och D14 i kundfrågorna.
- [ ] Dokumentera beslutet att `InProgress` är obligatoriskt före återrapportering.
- [ ] Dokumentera beslutet att `InProgress` behålls vid omtilldelning.
- [ ] Uppdatera befintliga user stories enligt UC-1–UC-7.
- [ ] Skapa eller komplettera user stories för UC-8–UC-11.
- [ ] Lägg till acceptanskriterier för kontrollutfall och åtgärdsresultat.
- [ ] Lägg till acceptanskriterier för otillåtna statusövergångar.
- [ ] Uppdatera missbruksberättelser enligt nya behörighetsregler.
- [ ] Uppdatera prototypens vyer och navigation.
- [ ] Lägg till separata valfält för kontrollutfall och åtgärdsresultat i rapportformuläret.
- [ ] Uppdatera analytikerns resultatvy med båda rapportutfallen.
- [ ] Uppdatera domänmodell och statusmodell.
- [ ] Uppdatera rapportmodell och valideringsregler.
- [ ] Uppdatera API-endpoints och behörighetsmatris.
- [ ] Uppdatera GitHub-issues och GitHub Project.
- [ ] Dokumentera återstående verksamhetsbeslut.
- [ ] Dokumentera AI-stöd och egen granskning i AI-loggen.
