# 01 – Företaget och kundens problem

**Status:** Kundanalysen baseras på företagscaset, min egen analys och kundens svar från den 7 december 2026. Bekräftade kundkrav skiljs från egna designbeslut och antaganden. Se [kundfrågorna](02-kundfrågor.md).

## Företaget med egna ord

Volvo Penta ingår i Volvokoncernen och har huvudkontor i Göteborg. Företaget utvecklar motorer och drivsystem för marina och industriella tillämpningar, exempelvis båtar, maskiner och kraftgenerering. Återförsäljare och verkstäder är viktiga för att kunderna ska kunna hålla utrustningen i drift. Se [kurscasets företagsbeskrivning](underlag/case-volvo-penta.md#företaget).

Uppkoppling gör det möjligt att använda information från motorer som underlag för service. I det fiktiva caset upptäcker analytiker tecken på kommande fel och skickar råd till återförsäljare. Problemet uppstår när återkopplingen uteblir: analytikern vet inte om kontrollen genomfördes eller vad teknikern hittade. Lösningen ska stödja kommunikationen och återrapporteringen; den ska inte själv förutsäga motorfel. En kortfattad beskrivning av systemet:

- Systemet fungerar som ett ärendehanteringssystem för serviceråd.
- Analytikern ska kunna spåra ett serviceråd från start till slut.
- Systemet hanterar ärenden och återkoppling, inte själva motordiagnostiken.

## Problemet i en mening

Analytikern saknar återkoppling på skickade serviceråd och vet därför inte om kontrollerna har genomförts eller om några avvikelser har upptäckts.

### Varför återkoppling är viktig

- Analytikern vill veta om ett ärende har hanterats och få snabb återkoppling för att undvika tidsförlust och effektivisera hela processen från skickat serviceråd till återkoppling.
- Minska fördröjning och förbättra ärendehanteringen.
- Säkerställa att serviceråden har hanterats.
- Förbättra framtida analyser genom att jämföra misstänkta motorfel med teknikernas faktiska fynd.    

## Intressenter

| Intressent | Behov och ansvar i caset |
| --- | --- |
| Analytiker | Skicka serviceråd till rätt återförsäljare, följa ärendestatus, ta emot resultat, avsluta ärenden och följa upp träffsäkerheten. |
| Återförsäljarchef | Överblicka mottagna serviceråd, prioritera arbetet samt tilldela och omtilldela ärenden till tekniker. |
| Tekniker | Förstå uppdraget, genomföra kontroller och rapportera utfall, åtgärder och tid. |
| Motoranvändare | Indirekt intressent: bättre service kan minska avbrott; ingen inloggningsroll i denna version. |
| Nemanja | Spelar kunden, besvarar kravfrågor och förtydligar prioriteringar. |
| Studenten/läraren | Studenten ansvarar för analys och leverans; läraren bedömer uppgiften. |

## Personas – fiktiva användare

| Persona / roll | Situation | Mål | Hinder | Viktigaste flöde |
| --- | --- | --- | --- | --- |
| Analytiker | Analyserar motordata och upptäcker misstänkta motorfel. | Få konkret återkoppling om genomförda kontroller och upptäckta avvikelser samt kunna bedöma träffsäkerheten i tidigare analyser. | Återkoppling uteblir och det är svårt att följa skickade serviceråd. | Skapa råd → Följ status → Läs återrapport → Avsluta ärende. |
| Återförsäljarchef | Tar emot serviceråd från analytiker och ansvarar för att fördela arbetet. | Säkerställa att serviceråden tilldelas lämpliga tekniker och hanteras i tid. | Svårt att hålla reda på inkommande ärenden, ansvariga tekniker och förfallodatum. | Ta emot råd → Granska prioritet och förfallodatum → Tilldela tekniker → Följ status. |
| Tekniker | Tar emot tilldelade serviceråd och genomför kontroller av motorer. | Genomföra kontroller, åtgärda eventuella problem och rapportera resultat. | Risk för otydliga instruktioner eller att kontrollen inte går att genomföra. | Läs serviceråd → Genomför kontroll → Rapportera utfall, åtgärd och tid. |

Personas beskriver föreslagna behov, inte intervjuer med riktiga anställda.

## Bekräftade kundkrav och egna antaganden

**Bekräftat i casebeskrivningen:** tre användarroller, råd från analytiker, fördelning hos återförsäljare, återrapport om faktiskt fynd och förbud mot riktiga motorintegrationer.

Följande kundkrav baseras på Sams svar från den 7 december 2026 och ligger till grund för systemets user stories, use cases, design och tekniska plan:

| ID | Bekräftat kundkrav | Kundfråga |
|---|---|---|
| K1 | Systemet har tre användarroller. Varje användare har exakt en roll. | F1 |
| K2 | Analytikern ser alla serviceråd. | F1 |
| K3 | Återförsäljarchefen ser sin återförsäljares motorer och serviceråd. | F1 |
| K4 | Teknikern ser sina tilldelade serviceråd och sin återförsäljares öppna råd. | F1 |
| K5 | Ett serviceråd innehåller motorns serienummer, typ, prioritet, förfallodatum och beskrivning. | F2 |
| K6 | Servicerådstyper är Kontroll, Byte och Justering. | F2 |
| K7 | Varje motor tillhör exakt en återförsäljare. | F3 |
| K8 | Ärendeflödet är `Sent` → `Assigned` → `Reported` → `Closed`. | F4 |
| K9 | Prioritet anges som Låg, Medel eller Hög. | F5 |
| K10 | Förfallodatum styrs av prioriteten. Högprioriterade råd ska vara klara inom tre dagar. | F5 |
| K11 | Återförsäljarchefen kan tilldela om ett serviceråd till en annan tekniker. | F6 |
| K12 | Om kontrollen inte kan utföras ska detta rapporteras med en förklaring. | F6 |
| K13 | Kontrollrapporten innehåller utfall, vad som gjordes och tid. | F7 |
| K14 | Analytikern läser kontrollrapporten och avslutar ärendet utan ytterligare formell granskning. | F7 |
| K15 | Analytikern kan återkalla ett serviceråd som ännu inte tilldelats. | F8 |
| K16 | Ett avslutat serviceråd kan inte öppnas igen. | F8 |
| K17 | Systemet registrerar vem som skapade, tilldelade, rapporterade och avslutade ärendet samt när. | F9 |
| K18 | Systemet ska ge möjlighet att följa upp träffsäkerheten. | F10 |
| K19 | Verksamhetens mål är att få återkoppling på nästan alla serviceråd. | F10 |

### Tidigare antaganden och designbeslut (historik)

A1–A7 beskriver tidigare planering. Aktuella designbeslut D1–D21 dokumenteras i [kundfrågorna](02-kundfrågor.md) och har företräde där tidigare antaganden har ersatts.

| ID | Kundkrav och designbeslut | Berörda frågor |
| --- | --- | --- |
| A1 | Varje användare har exakt en av tre roller. Demokonton förbereds i förväg utan självregistrering. | F1, F10 |
| A2 | Analytikern ser alla serviceråd. Återförsäljarchefen ser sin återförsäljares motorer och råd. Teknikern ser sina tilldelade råd och sin återförsäljares öppna råd. | F1 |
| A3 | Varje motor tillhör exakt en återförsäljare. Återförsäljarchefer och tekniker tillhör vardera en återförsäljare. | F1, F3 |
| A4 | Huvudflöde: `Sent` → `Assigned` → `Reported` → `Closed`. Alternativflöde: `Sent` → `Cancelled`. Analytikern läser rapporten och avslutar ärendet utan ytterligare formell granskning. Återkallade serviceråd sparas för att bevara historiken. | F4, F7, F8 |
| A5 | Serviceråd kräver motor, typ (Kontroll, Byte, Justering), prioritet, förfallodatum och beskrivning. Kontrollrapporten kräver utfall, vad som gjordes och tid. | F2, F7 |
| A6 | Återförsäljarchefen kan tilldela om råd. Analytikern kan återkalla råd som ännu inte tilldelats. Avslutade råd kan inte öppnas igen. Om kontrollen inte kan utföras ska detta rapporteras med en förklaring. | F6, F8 |
| A7 | Must omfattar grundflödet, behörighet, prioritet, förfallodatum, händelsehistorik och uppföljning av träffsäkerheten. Prioritetsnivåerna är Låg, Medel och Hög. Högprioriterade råd ska vara klara inom tre dagar. | F5, F9, F10 |

K1–K19: Bekräftade kundkrav.
A1–A7: Tillämpning av kundkraven och egna designbeslut.

## Scope och prioritering

| **Funktion** | **Prioritering** | **Motivering** |
| --- | --- | --- |
| Förberedda demokonton | Must | A1 |
| Förberedda demomotorer | Must | Casets avgränsning |
| Självregistrering | Won't | A1 |
| Flera roller per användare | Won't | F1 |
| Omtilldelning före påbörjad kontroll | Must | F6, D9 |
| Omtilldelning under pågående kontroll | Should | D9 |
| Prioritering på serviceråd | Must | F5 |
| Förfallodatum | Must | F5 |
| Händelsehistorik | Must | F9 |
| Uppföljning av träffsäkerhet | Must | F10 |
| Återkallning av serviceråd | Must | F8 |
| Rapportering av ej utförd kontroll | Must | F6 |
| Inloggning | Must | Säker åtkomst till systemet |
| Rollbaserad behörighet | Must | F1 |
| Dataavgränsning | Must | F1, F3 |
| Skapa och skicka serviceråd | Must | F1, F2, F10 |
| Uppföljning av ärendestatus | Must | F4 |
| Strukturerad återrapportering | Must | F7 |
| Uppföljning av svarsfrekvens | Must | F10, D17, D21 |
| Sortering efter förfallodatum | Should | Underlättar prioritering |
| Integration med riktiga motorer | Won't | Case avgränsning |
| Automatisk motordiagnostik | Won't | Utanför scope |
| Formell godkännandeprocess för kontrollrapport | Won't | F7 |
| Återöppning av avslutade ärenden | Won't | F8 |
| Permanent radering av serviceråd | Won't | Bevara historiken |
| Separat status för påbörjad kontroll | Must | D7 |
| Kommentarer inom ärenden | Could | Eget designbeslut |
| Tilldelning av tekniker | Must | F1, F4 |
| Avslutning av serviceråd | Must | F4, F7 |
| Separat rubrik för serviceråd | Must | D3 |
| Automatisk identifiering av återförsäljare | Must | D5 |
| Korrigering av motorns återförsäljartillhörighet | Should | D6 |
| Manuellt förfallodatum med prioritetsvalidering | Must | D8, D15 |
| Separata kontroll- och åtgärdsutfall | Must | D10 |
| Redigering före tilldelning | Should | D11 |
| Utökad grundhistorik | Should | D13 |
| Detaljerad ändringshistorik | Could | D13 |
| Återrapportering av annan faktisk tekniker | Should | D1, D2 |
| Manuell registrering av faktisk arbetstid | Must | D16 |
| Uppföljning av åtgärdsgrad | Could | D21 |

## Källor och källkritik

1. [Kurscaset: Volvo Penta](underlag/case-volvo-penta.md). Primärt underlag för det fiktiva behovet; bevisar inget om företagets interna arbetssätt.
2. [Inlämningsuppgiften](underlag/inlamningsuppgift-1.md). Källa till leveranskrav och spelregler.
3. [Volvokoncernen: About us](https://www.volvogroup.com/en/about-us.html), läst 2026-12-02. Offentlig bakgrund om koncernen och marina/industriella kraftlösningar; ingen källa till systembehörigheter.
4. [Volvo Penta: arbetet med industriell uppkoppling](https://www.volvopenta.com/about-us/news-page/2022/apr/volvo-pentas-work-with-industrial-connectivity/), källänk i caset. Sidans brödtext kunde inte läsas i denna genomgång; uppgifter om uppkoppling ovan stöds därför av kurscaset.
5. [Power Progress: Volvo Penta strengthens dealer, OEM partnerships](https://www.powerprogress.com/news/volvo-penta-strengthens-dealer-oem-partnerships/8055064.article), 2025-04-08, läst 2026-12-02. Kompletterande branschkälla om återförsäljarnät och service; inte en kravbeställning.
6. [Kundsvar från Sam](02-kundfrågor.md), 2026-12-07. Primär källa för bekräftade kundkrav och arbetsflöden i det fiktiva caset.
