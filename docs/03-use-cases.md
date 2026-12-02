# 03 – Use cases

**Status:** föreslaget flöde enligt [A1–A7](01-företaget.md#bekräftat-och-preliminärt). Behörighetsgränser och statusar måste prövas mot kundsvaren. Alla exempel använder demodata.

## Use case-diagram

Mermaid-flödesschemat visar aktörer och användningsfall inom systemgränsen. Ovalerna är use cases; pilarna anger deltagande, inte tidsordning.

```mermaid
flowchart LR
    A[Analytiker]
    C[Återförsäljarchef]
    T[Tekniker]
    subgraph S[ServiceAdviceManagement]
        U1([UC-1 Logga in])
        U2([UC-2 Skicka serviceråd])
        U3([UC-3 Lista och läsa råd])
        U4([UC-4 Tilldela tekniker])
        U5([UC-5 Påbörja kontroll])
        U6([UC-6 Återrapportera])
        U7([UC-7 Följa upp och läsa resultat])
    end
    A --> U1 & U2 & U3 & U7
    C --> U1 & U3 & U4
    T --> U1 & U3 & U5 & U6
```

## Statusmodell

```mermaid
stateDiagram-v2
    [*] --> Sent: Analytiker skickar
    Sent --> Assigned: Chef tilldelar
    Assigned --> Assigned: Chef omtilldelar före start / Should
    Assigned --> InProgress: Tilldelad tekniker börjar
    InProgress --> Reported: Tilldelad tekniker lämnar rapport
    Reported --> [*]
```

Servern kontrollerar roll, dataåtkomst och aktuell status för varje övergång. `Reported` innebär att rapporten är inskickad, inte att ett motorfel bevisligen har åtgärdats. Ingen separat godkännanderoll eller återöppning antas.

## UC-1 – Logga in

- **Aktör:** analytiker, chef eller tekniker.
- **Förvillkor:** ett förberett aktivt demokonto finns.
- **Huvudflöde:** 1. Öppna V1. 2. Ange uppgifter. 3. Servern verifierar kontot. 4. Rätt startsida visas utifrån serverns roll.
- **Alternativ:** användaren loggar ut och loggar in med ett annat förberett demokonto.
- **Felflöden:** felaktiga uppgifter ger generiskt fel; utgången/ogiltig autentisering ger 401 och nytt inloggningsbehov utan exponering av skyddad data.
- **Eftervillkor:** autentiserad session med serverstyrd identitet, roll och eventuell återförsäljare.
- **Spårning:** US-1.1; V1; MB-3.

## UC-2 – Skapa och skicka serviceråd

- **Aktör:** analytiker.
- **Förvillkor:** inloggad som analytiker; motorn finns i demokatalogen med aktiv återförsäljare.
- **Huvudflöde:** 1. Öppna V3. 2. Välj demomotor. 3. Läs automatiskt härledd mottagare. 4. Ange rubrik och instruktion. 5. Skicka. 6. Servern sparar med analytikerns id, mottagare, `Sent` och UTC-tid. 7. V2 visar rådet.
- **Alternativ:** avbryt utan att spara; välj prioritet om US-1.4 införs.
- **Felflöden:** tomma/ogiltiga fält ger 400 och fältfel; okänd motor ger 404; motor utan giltig mottagare ger 409; obehörig roll ger 403; nätfel visar att resultatet är osäkert och uppmanar till kontroll av listan före nytt försök.
- **Eftervillkor:** ett sparat råd kan ses av skapande analytiker och mottagande chef.
- **Spårning:** US-1.2, US-1.4; V3; F2/F3/F5.

## UC-3 – Lista och läsa tillgängliga råd

- **Aktör:** alla tre roller.
- **Förvillkor:** giltig inloggning.
- **Huvudflöde:** 1. Öppna rollens lista (V2, V4 eller V6). 2. Servern avgränsar data. 3. Öppna ett råd. 4. Läs motor, instruktion, status och eventuell rapport.
- **Alternativ:** tom lista visar ett tydligt tomläge; laddning visar laddningstillstånd. Teknikerns lista innehåller enbart den egna aktuella tilldelningen, inklusive egna rapporterade uppdrag.
- **Felflöden:** okänt eller otillgängligt råd-id ger 404; server/nätfel visar fel och försök igen; ingen annan organisations poster eller totalsiffror läcker.
- **Eftervillkor:** ingen data ändras.
- **Spårning:** US-1.3, US-2.1, US-2.4; V2/V4/V5/V6; MB-1/MB-2.

## UC-4 – Tilldela eller omtilldela tekniker

- **Aktör:** återförsäljarchef.
- **Förvillkor:** rådet tillhör chefens återförsäljare och har `Sent`; mottagande tekniker är aktiv och tillhör samma återförsäljare.
- **Huvudflöde:** 1. Öppna V5. 2. Välj tekniker ur den egna återförsäljarens lista. 3. Bekräfta. 4. Servern sparar tilldelning, tid och `Assigned` atomärt.
- **Alternativ:** US-2.3 (Should) tillåter ny tilldelning från `Assigned` före start; tidigare tekniker förlorar åtkomst omedelbart. Ingen tillgänglig tekniker: lämna rådet otilldelat.
- **Felflöden:** annan återförsäljares tekniker eller inaktiv tekniker ger 400 utan ändring; fel chefsroll ger 403; otillgängligt råd ger 404; inaktuellt versionsnummer eller påbörjat råd ger 409 och omladdning.
- **Eftervillkor:** endast vald tekniker får se och hantera uppdraget utöver behörig chef och analytiker.
- **Spårning:** US-2.2, US-2.3; V5; MB-4; F3/F6.

## UC-5 – Påbörja kontroll

- **Aktör:** tilldelad tekniker.
- **Förvillkor:** rådet är `Assigned` till den inloggade teknikern.
- **Huvudflöde:** 1. Öppna eget uppdrag i V6. 2. Läs instruktion. 3. Välj Påbörja. 4. Servern sparar `InProgress` och starttid. 5. Rapportlänk visas.
- **Alternativ:** läs uppdraget och återkom senare utan statusändring.
- **Felflöden:** annans/omtilldelat råd ger 404; tillåten användare med fel status eller gammal version får 409; nätfel ska inte ge en falsk bekräftelse.
- **Eftervillkor:** uppdraget väntar på teknikerns rapport.
- **Spårning:** US-2.4; V6/V7; F4.

## UC-6 – Återrapportera resultat

- **Aktör:** tilldelad tekniker.
- **Förvillkor:** eget råd med `InProgress`, ingen tidigare rapport.
- **Huvudflöde:** 1. Öppna V7. 2. Beskriv fynd och åtgärd. 3. Välj utfall. 4. Skicka. 5. Servern sparar rapport, rapporttid och `Reported` i samma transaktion. 6. Visa kvitto.
- **Alternativ:** välj `NotConfirmed` om misstanken inte bekräftades eller `UnableToAssess` om kontrollen inte kunde bedömas; ange skäl i fynd och exempelvis ”Ingen åtgärd utförd” i åtgärd. Inget fynd får fabriceras.
- **Felflöden:** ofullständig text/okänt utfall ger 400 och behåller formulärdata; fel status, dubblett eller versionskonflikt ger 409 utan extra rapport; annans råd ger 404; nätfel visar osäker sändningsstatus och uppmanar till kontroll före nytt försök.
- **Eftervillkor:** en oföränderlig rapport är tillgänglig för behöriga roller. `UnableToAssess` räknas som svar, men inte som bekräftat fel.
- **Spårning:** US-3.1; V7/V8; MB-2/MB-5; F7/F8.

## UC-7 – Följa upp och läsa resultat

- **Aktör:** analytiker; chef och tekniker får läsa rapporter inom sin datagräns via UC-3.
- **Förvillkor:** analytikern har skapat rådet.
- **Huvudflöde:** 1. Öppna V2. 2. Välj råd. 3. Läs aktuell status. 4. Öppna V8 när rapport finns. 5. Jämför instruktion med fynd, åtgärd och utfall.
- **Alternativ:** obesvarat råd visar ”Rapport saknas”; Should US-3.3 visar två aggregerade mått över egna råd; Could US-3.4 visar extra historik för behöriga användare.
- **Felflöden:** annan analytikers råd ger 404; ingen rapport ger saknas-läge utan påhittat resultat; inga mätbara data ger ”Ej mätbart”, inte noll.
- **Eftervillkor:** analytikern kan avgöra vad teknikern rapporterat, utan att systemet påstår att felet är verifierat av en oberoende granskare.
- **Spårning:** US-3.2–US-3.4; V2/V8; F9/F10.
