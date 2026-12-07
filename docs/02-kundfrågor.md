# 02 – Kundfrågor, svar och påverkan

## Ursprung och arbetssätt

Frågorna nedan är **Nazar K:s tio redan publicerade frågor** i casets Learnpoint-tråd, dokumenterade i underlaget från 2 december 2026. Se [kurscasets kunddialog](underlag/case-volvo-penta.md#dokumenterad-kunddialog). Kunddialogen genomförs inom ramen för ett fiktivt företagscase där Nemanja representerar kunden, inte Volvo Penta.

Den ursprungliga planeringen baserades på casebeskrivningen och egna arbetsantaganden eftersom kundsvaren ännu inte hade kommit inför den första inlämningen av Del A.

Den 7 december 2026 mottogs svar från Sam på samtliga tio kundfrågor. Svaren används för att uppdatera kundanalysen, systemkraven, use cases, user stories, prototypen och den tekniska planen.

Bekräftade kundkrav skiljs från egna antaganden och designbeslut. Tidigare antaganden dokumenteras för att visa hur kundens återkoppling har påverkat systemets utformning.

## De tio publicerade frågorna

1. Vilka behörigheter och ansvarsområden ska analytiker, återförsäljarchefer och tekniker ha? Ska en användare kunna ha flera roller?
2. Vilken information måste ett serviceråd innehålla för att återförsäljaren och teknikern ska kunna genomföra arbetet?
3. Hur är motorer, återförsäljare och tekniker kopplade till varandra i verksamheten? Kan exempelvis flera återförsäljare ansvara för samma motor?
4. Vilka steg ska ett serviceråd genomgå från att det skapas tills det avslutas, och vem ansvarar för respektive steg?
5. Ska serviceråd kunna ha olika prioritetsnivåer eller tidsfrister beroende på hur allvarligt det potentiella motorfelet är?
6. Hur ska ett serviceråd hanteras om den tilldelade teknikern är otillgänglig, saknar rätt kompetens eller inte kan genomföra kontrollen?
7. Vilken information ska teknikern dokumentera vid återrapportering, och behöver resultatet granskas eller godkännas innan servicerådet avslutas?
8. Ska det vara möjligt att ändra, återkalla eller återöppna ett serviceråd efter att det har skickats eller avslutats, och vem ska i så fall få göra det?
9. Finns det krav på spårbarhet, exempelvis att kunna se vem som har skapat, ändrat, tilldelat eller avslutat ett serviceråd och när detta skedde?
10. Vilka funktioner är absolut nödvändiga i den första versionen av systemet, och vilka kriterier behöver uppfyllas för att ni ska betrakta systemet som framgångsrikt?

## Svar och konsekvenser

Samtliga kundsvar nedan mottogs från Sam den 7 december 2026 via Learnpoint. Tidigare arbetsantaganden jämförs med kundens faktiska svar för att dokumentera vilka krav som bekräftats, förändrats eller tillkommit och hur dessa påverkar systemets utformning.

Kolumnen **Tidigare antagande** avser planeringen före kundens återkoppling. Kolumnen **Påverkan på systemet** innehåller både konsekvenser av kundkraven och egna designbeslut.

### Sams svar ordagrant

Kundsvarskolumnen nedan bevaras ordagrant från origin/main. Påverkanskolumnen är min analys och mina designbeslut, inte ytterligare kundsvar.

| Fråga | Kundens svar / datum | Tidigare antagande | Påverkan på systemet |
| --- | --- | --- | --- |
| F1 | Analytiker (skapar råd, ser allt), återförsäljarchef (ser sina motorer och råd, fördelar), tekniker (ser sina tilldelade råd och sin återförsäljares öppna, rapporterar). En person har en roll i första versionen. 2026-12-07 | A1–A2: en roll per konto och avgränsad data. | Antagandet om en roll per användare bekräftas. Backend behöver kontrollera både användarens roll och återförsäljartillhörighet eftersom flera användare kan ha samma roll men olika dataåtkomst. Tekniker ska kunna läsa sina tilldelade råd och öppna råd inom sin egen återförsäljare. Som eget designbeslut ska en tekniker som har genomfört kontrollen kunna återrapportera även om rådet ursprungligen tilldelades en annan tekniker inom samma återförsäljare. Systemet behöver därför skilja mellan tilldelad och rapporterande tekniker. |
| F2 | Motor (serienummer), typ (Kontroll, Byte, Justering), prioritet, förfallodatum och en beskrivning av vad vi ser i motordatan. 2026-12-07 | A5: motor, rubrik och instruktion. | Servicerådets datamodell behöver utökas med typ, prioritet och förfallodatum. En separat rubrik behålls som eget designbeslut för att göra det enklare för användarna att identifiera serviceråd utan att behöva läsa hela beskrivningen. Formulär, DTO:er, validering och databasmodell behöver anpassas. |
| F3 | En motor hör till exakt en återförsäljare. Flera återförsäljare på samma motor finns inte i första versionen. 2026-12-07 | A3: en återförsäljare per motor och tekniker. | Antagandet om att varje motor tillhör exakt en återförsäljare bekräftas. Som eget designbeslut ska även varje tekniker tillhöra exakt en återförsäljare. Systemet identifierar automatiskt återförsäljaren utifrån den valda motorns registrerade tillhörighet. Om informationen är felaktig ska analytikern kunna korrigera motorns återförsäljartillhörighet. Databasrelationer, behörighetskontroller och formulär behöver anpassas. |
| F4 | Skickat (analytiker) → Tilldelat (återförsäljarchef) → Rapporterat (tekniker) → Avslutat (analytiker, när utfallet är läst). 2026-12-07 | A4: fyra statusar med tydlig ansvarig. | Kunden har fastställt fyra huvudsakliga statusar och vilken roll som ansvarar för respektive statusövergång. Som eget designbeslut läggs statusen Pågående (InProgress) till för att analytikern och återförsäljarchefen ska kunna se om teknikern har påbörjat kontrollen. Statusmodellen, use cases, user stories, prototypen och behörighetskontrollerna behöver anpassas. |
| F5 | Ja: Låg, Medel, Hög, och förfallodatumet styrs av prioriteten. Hög ska vara klar inom 3 dagar. 2026-12-07 | Prioritet Could; tidsfrister utanför första versionen. | Prioritet ändras från Could till Must och förfallodatum införs som ett obligatoriskt krav. Som eget designbeslut ska analytikern själv välja förfallodatum, medan systemet validerar att datumet följer tidsgränsen för vald prioritet. Serviceråd med hög prioritet ska vara klara inom tre dagar enligt kunden. Mina preciseringar i D15 är 14/7/3 kalenderdagar för Low/Medium/High, räknat från Sent till Reported utan återställning vid tilldelning, omtilldelning eller start. Databasmodellen, API-valideringen, prototypen och berörda user stories behöver uppdateras. |
| F6 | Återförsäljarchefen kan tilldela om rådet till en annan tekniker. Kan ingen göra det rapporterar man "Kunde inte utföra" med en förklaring. 2026-12-07 | Omtilldelning före start är Should; ”kan inte bedömas” tillåts som rapportutfall. | Omtilldelning före start ändras från Should till Must; omtilldelning under InProgress är Should. Som eget designbeslut ska återförsäljarchefen kunna omtilldela ett serviceråd även efter att kontrollen har påbörjats. Om ingen tekniker kan genomföra kontrollen ska det vara möjligt att återrapportera med utfallet ”Kunde inte utföra” tillsammans med en obligatorisk förklaring. Behörighetskontroller, statusövergångar, rapportmodellen och berörda user stories behöver uppdateras. |
| F7 | Utfall, vad som gjordes och tid. Analytikern läser och avslutar, ingen formell granskning utöver det. 2026-12-07 | A5: fynd, åtgärd och utfall; rapport avslutar. | Återrapporteringen ska innehålla utfall, genomförda åtgärder och tid. Mitt beslut D10 använder fyra kontrollutfall i InspectionOutcome och fem separata åtgärdsresultat i ResolutionOutcome. Arbetstiden anges manuellt som WorkDurationMinutes enligt D16. Teknikerns återrapportering avslutar inte längre servicerådet automatiskt. Analytikern ansvarar för att läsa rapporten och avsluta ärendet utan någon formell granskningsprocess. Rapportmodellen, statusövergångarna, prototypen och berörda use cases behöver uppdateras. |
| F8 | Analytikern kan återkalla ett råd som inte är tilldelat än. Ett avslutat råd öppnas inte igen: man skapar ett nytt råd, så historiken blir rätt. 2026-12-07 | A6: inga ändringar efter rapport, ingen radering. | Analytikern ska kunna återkalla ett serviceråd innan det har tilldelats. Som eget designbeslut ska analytikern även kunna redigera servicerådet under samma förutsättning. Avslutade serviceråd får inte återöppnas. Vid behov skapas istället ett nytt serviceråd. Återkallade serviceråd bevaras i systemet för historik och spårbarhet. Statusmodellen, API-endpoints, behörighetskontroller och berörda user stories behöver uppdateras. |
| F9 | Ja, vi vill se vem som skapade, tilldelade, rapporterade och avslutade, och när. 2026-12-07 | Grundläggande aktörer/tider Must; full historik Could. | Grundläggande spårbarhet bekräftas som ett obligatoriskt kundkrav. Systemet ska dokumentera vem som skapade, tilldelade, rapporterade och avslutade ett serviceråd samt när respektive händelse inträffade. Som eget designbeslut avgränsas MVP till grundläggande historik utan detaljerad dokumentation av tidigare och nya fältvärden. Databasmodellen, den tekniska planen och berörda user stories behöver anpassas. |
| F10 | Skapa råd, fördela, rapportera utfall och se träffsäkerheten. Lyckat = att vi får svar på nästan alla råd, inte vart tredje. 2026-12-07 | Åtta Must-stories för hela återkopplingskedjan. | Kunden har förtydligat att skapande, tilldelning, återrapportering och uppföljning av träffsäkerhet är centrala funktioner i första versionen. Systemets framgång ska kunna följas upp genom svarsfrekvens och träffsäkerhet. Som eget designbeslut beräknas svarsfrekvensen utifrån andelen skickade råd som har återrapporterats, medan träffsäkerheten beräknas utifrån andelen bekräftade avvikelser bland samtliga återrapporterade råd. Samtliga rapportutfall ingår i beräkningen. Mitt målvärde för svarsfrekvens är 95 % enligt D17. MoSCoW-prioriteringen, den tekniska planen, prototypen och berörda user stories behöver uppdateras. |

<a id="fastställda-designbeslut-d1d14"></a>

## Egna designbeslut

Följande är mina designbeslut efter analys av kundens svar. D1–D14 använder numreringen från origin/main (5ebf521); ursprungliga motiveringar är bevarade. D15–D21 kompletterar registret utan att återanvända befintliga ID:n för andra ämnen. Dessa kompletterar kundkraven men ska inte betraktas som uttryckligen bekräftade krav från kunden.

| ID | Fråga | Designbeslut | Motivering |
| --- | --- | --- | --- |
| D1 | F1 | Som Should får en tekniker som faktiskt utfört arbetet återrapportera ett InProgress-råd inom sin egen återförsäljare även om en annan tekniker är tilldelad. Hur faktiskt utfört arbete styrks är fortfarande öppet. | Den tekniker som faktiskt genomfört kontrollen ska kunna ansvara för återrapporteringen. |
| D2 | F1, F9 | Systemet skiljer mellan AssignedTechnicianId och ServiceReport.ReportedById. Separat identifiering och visning av annan faktisk rapportör hör till Should-funktionen i D1. | För att kunna identifiera vem som tilldelades arbetet och vem som faktiskt rapporterade resultatet. |
| D3 | F2 | Serviceråd innehåller en separat obligatorisk rubrik (Must). | För att snabbt kunna identifiera serviceråd i listor och översikter. |
| D4 | F3 | Varje tekniker tillhör exakt en återförsäljare. | För att förenkla organisationstillhörighet, tilldelning och behörighetskontroller. |
| D5 | F3 | Återförsäljaren identifieras automatiskt utifrån motorns registrerade tillhörighet (Must); analytikern kan inte välja en motstridig mottagare. | För att minska risken att serviceråd skickas till fel återförsäljare. |
| D6 | F3 | Analytikern kan korrigera en motors registrerade återförsäljartillhörighet (Should). Hanteringen av befintliga råd är fortfarande öppen. | För att kunna hantera felaktig information utan att skapa motstridiga relationer mellan motor och serviceråd. |
| D7 | F4 | Pågående (InProgress) är Must och obligatoriskt mellan Assigned och Reported. Assigned → Reported är förbjudet. Hanteringen påbörjas även om fysisk kontroll senare visar sig omöjlig. | För att kunna skilja mellan tilldelade råd och råd där kontrollen har påbörjats. |
| D8 | F5 | Analytikern väljer förfallodatum manuellt inom tillåtna tidsgränser; backend validerar valet (Must). Tidsgränserna preciseras i D15. | För att ge analytikern flexibilitet samtidigt som kundens tidskrav följs. |
| D9 | F6 | Omtilldelning före start i Assigned är Must; under InProgress Should. Aktuell status och ursprunglig starttid behålls och den nya teknikern behöver inte starta igen. Reported, Closed och Cancelled kan inte omtilldelas. | För att arbetet ska kunna fortsätta om den ursprungliga teknikern blir otillgänglig. |
| D10 | F7 | Två obligatoriska egenskaper används: InspectionOutcome med Confirmed, NotConfirmed, Inconclusive, UnableToPerform och ResolutionOutcome med Resolved, PartiallyResolved, UnableToResolve, NotRequired, NotPerformed. De fyra kontrollutfallen från det tidigare beslutet bevaras; åtgärdsresultatet hålls separat. | För att kunna kategorisera resultat och följa upp träffsäkerheten. |
| D11 | F8 | Analytikern kan redigera skickade råd endast före tilldelning, i Sent (Should). | För att kunna korrigera information innan teknikern påbörjar arbetet. |
| D12 | F8 | Återkallade råd bevaras med status Cancelled. Ingen permanent radering av serviceråd; avslutade råd återöppnas inte och nytt behov hanteras med nytt råd enligt K16. | För att bevara historiken och undvika permanent radering. |
| D13 | F9 | Grundhistorik är Must för skapat, tilldelat, rapporterat och avslutat med ansvarig användare och tid. Utökad grundhistorik är Should för redigerat, omtilldelat, påbörjat och återkallat. Tidigare/nya fältvärden är Could. | För att uppfylla kundens krav på spårbarhet utan att göra första versionen onödigt komplex. |
| D14 | F10 | Samtliga InspectionOutcome ingår i träffsäkerhetens nämnare. Täljaren är rapporter med Confirmed. ResolutionOutcome påverkar inte måttet. Reported och Closed med rapport räknas som återrapporterade. Måtten följer samtliga analytikers råd; ogiltig nämnare visas som Ej mätbart. | För att mätvärdet ska visa andelen bekräftade avvikelser bland alla återrapporterade råd. |
| D15 | F5 | Low har högst 14 kalenderdagar, Medium 7 och High 3. Tidsfristen räknas från Sent och uppfylls vid Reported, inte Closed. Tilldelning, omtilldelning och start återställer inte tidsfristen. | För att ge teknikerna tillräckligt med tid att hantera serviceråden utan att arbetet drar ut på tiden i onödan. High inom tre dagar är kundkrav K10; tidsgränserna för Low och Medium samt övriga preciseringar är mina egna designbeslut. |
| D16 | F7 | Teknikern anger faktisk arbetstid manuellt som heltal i minuter i WorkDurationMinutes. Systemets tidsstämplar registreras automatiskt. Exakta minimi- och maximigränser är fortfarande öppna. | Mitt beslut preciserar kundens tidsinformation K13 och skiljer arbetstid från förfluten kalendertid och registreringstidpunkter. |
| D17 | F10 | Målvärdet för svarsfrekvens är 95 %. | Mitt målvärde preciserar nästan alla i K19; kunden har inte angett en exakt procentsats. |
| D18 | F1, F3, F10 | Förberedda demokonton/demomotorer, ingen självregistrering och serverkontroll av identitet, roll, återförsäljartillhörighet och resurs. Chefer och tekniker har exakt en återförsäljare; analytiker behöver ingen. | Befintliga lokala säkerhets- och demoavgränsningar dokumenteras separat från kundens uttryckliga krav och från D1–D14. |
| D19 | F7, F9 | Högst en ServiceReport per råd; rapport, status Reported och grundhändelse sparas i samma transaktion med versionskontroll. Ingen rapportändrings- eller raderingsoperation planeras. | Befintligt tekniskt beslut skyddar mot dubbla rapporter, partiella skrivningar och omskrivna resultat. |
| D20 | F7 | Kombinationsmatrisen för InspectionOutcome och ResolutionOutcome är preliminär för kontrollbaserade råd och behöver granskas för samtliga typer. | Matrisen får inte bli ett slutligt kundkrav eller valideringskontrakt innan kombinationerna fastställts. |
| D21 | F10 | Svarsfrekvens = återrapporterade/skickade × 100. Åtgärdsgrad = Confirmed och Resolved / alla Confirmed × 100 är Could. Period och återkallade råds behandling är öppna. | Befintliga egna mätdefinitioner hålls åtskilda från kundens behov K18–K19; träffsäkerhetens nämnare regleras av D14. |

### Mappning av tidigare lokala K- och D-hänvisningar

Tabellerna visar hur hänvisningar från den tidigare lokala synkroniseringen har rättats mot det publicerade registret på origin/main (5ebf521). Det dåvarande lokala 02-dokumentet hade redan main-numreringen, medan flera hänvisningar i 01, 03 och 04 fortfarande använde den äldre lokala tolkningen. Tabellerna nedan är historik, inte alternativa aktiva ID-definitioner.

| Tidigare lokal hänvisning | Tidigare lokalt ämne | Nuvarande hänvisning |
| --- | --- | --- |
| Tidigare K1 och K2 | Tre roller respektive en roll per användare | K1 |
| Tidigare K3 | Analytikerns globala åtkomst | K2 |
| Tidigare K4 | Återförsäljarchefens åtkomst | K3 |
| Tidigare K5 | Teknikerns åtkomst | K4 |
| Tidigare K6 | Rådets information inklusive typer | K5 för information och K6 för typer |
| Tidigare K9 | Prioritet och dess styrning av datum | K9 för nivåer och K10 för datum/tidskrav |
| Tidigare K7–K8 och K10–K19 | Motorrelation, flöde, tidskrav, rapport, avslut, återkallning, historik och mått | Samma publicerade ID:n; kundkravens ordalydelse från main används. K18 avser träffsäkerhet; övrigt kärnflöde spåras även till F10 och caset. |

| Tidigare lokal hänvisning | Tidigare lokalt ämne | Nuvarande hänvisning |
| --- | --- | --- |
| Tidigare D1 | Förberedda konton | D18 |
| Tidigare D2 | Serverstyrd behörighet och tillhörighet | D18 |
| Tidigare D3 | Automatisk mottagare | D5 |
| Tidigare D4 | Separat rubrik och typer | D3 och kundkrav K6 |
| Tidigare D5 | Manuellt datum och prioritetsvalidering | D8 och D15 |
| Tidigare D6 | Terminala ärenden, bevarande och rapportskydd | D12, K16 och D19 |
| Tidigare D7 | InProgress | D7 |
| Tidigare D8 | Redigering och motorkorrigering | D11 respektive D6 |
| Tidigare D9 | Omtilldelning och bibehållen status | D9 |
| Tidigare D10 | Två rapportutfall och atomär rapportering | D10 och D19 |
| Tidigare D11 | Annan faktisk rapportör | D1–D2 |
| Tidigare D12 | Historiknivåer | D13 |
| Tidigare D13 | Preliminär kombinationsmatris | D20 |
| Tidigare D14 | Samlade mätdefinitioner | D14 för träffsäkerhet och D21 för svarsfrekvens/åtgärdsgrad; nytt målvärde i D17 |

## Uppdaterad livscykel

Kundens bekräftade huvudflöde:

```text
Skickat → Tilldelat → Rapporterat → Avslutat
```

Systemets planerade huvudflöde efter egna designbeslut:

```text
Skickat → Tilldelat → Pågående → Rapporterat → Avslutat
```

Alternativt flöde för återkallning:

```text
Skickat → Återkallat
```

| Status | Engelskt namn | Ansvarig roll | Ursprung |
| --- | --- | --- | --- |
| Skickat | Sent | Analytiker | Kundkrav |
| Tilldelat | Assigned | Återförsäljarchef | Kundkrav |
| Pågående | InProgress | Tekniker | Eget designbeslut |
| Rapporterat | Reported | Tekniker | Kundkrav |
| Avslutat | Closed | Analytiker | Kundkrav |
| Återkallat | Cancelled | Analytiker | Eget designbeslut för att uppfylla kundens krav på återkallning |

Omtilldelning före start är Must och under InProgress Should. Status och ursprunglig starttid behålls; ny start krävs inte. InProgress är Must och Assigned → Reported är förbjudet. Reported kan avslutas till Closed även med olöst motorproblem, utan separat godkännandeprocess. Avslutade serviceråd får inte återöppnas.

Low: högst 14 kalenderdagar; Medium: högst 7 kalenderdagar; High: högst 3 kalenderdagar. Analytikern väljer förfallodatum manuellt inom gränsen. Tidsfristen räknas från Sent och uppfylls vid Reported; tilldelning, omtilldelning och start återställer den inte.

## Rapportutfall

InspectionOutcome är obligatoriskt och beskriver kontrollen. De fyra värdena behålls från det ursprungliga D10.

| Utfall | Tekniskt namn | Beskrivning |
| --- | --- | --- |
| Bekräftad avvikelse | Confirmed | Kontrollen bekräftar analytikerns misstanke. |
| Ingen avvikelse | NotConfirmed | Kontrollen bekräftar inte analytikerns misstanke. |
| Kan inte bedömas | Inconclusive | Kontrollen har genomförts men resultatet är osäkert. |
| Kunde inte utföra | UnableToPerform | Kontrollen kunde inte genomföras. En förklaring är obligatorisk. |

Utfallet Kunde inte utföra är ett uttryckligt kundkrav enligt F6. Övriga rapportutfall är egna designbeslut.

ResolutionOutcome är separat och obligatoriskt: Resolved (Åtgärdat), PartiallyResolved (Delvis åtgärdat), UnableToResolve (Kunde inte åtgärda), NotRequired (Åtgärd behövdes inte), NotPerformed (Ingen åtgärd utförd). UnableToPerform gäller kontrollen och UnableToResolve åtgärden. Confirmed + UnableToResolve kan rapporteras och därefter avslutas. [Kombinationsmatrisen](06-teknisk-plan.md#preliminär-valideringsmatris) är fortfarande preliminär enligt D20.

WorkDurationMinutes anger faktisk arbetstid som teknikern fyller i manuellt. ReportedAtUtc och andra systemtider sätts automatiskt av servern och ersätter inte arbetstiden (D16).

## Mätvärden och framgångskriterier

### Svarsfrekvens (Response Rate)

Svarsfrekvensen visar hur stor andel av skickade serviceråd som har fått återrapportering.

**Beräkning:**

```text
Svarsfrekvens (%) =
(Antal återrapporterade råd / Antal skickade råd) × 100
```

Syftet är att kunna följa upp om återkopplingen förbättras jämfört med den nuvarande situationen.

### Träffsäkerhet (Accuracy)

Träffsäkerheten visar hur stor andel av samtliga återrapporterade serviceråd som resulterar i en bekräftad avvikelse.

**Beräkning:**

```text
Träffsäkerhet (%) =
(Antal bekräftade avvikelser / Antal återrapporterade råd) × 100
```

Samtliga fyra InspectionOutcome ingår i nämnaren, även UnableToPerform. Enbart Confirmed ingår i täljaren. ResolutionOutcome påverkar inte träffsäkerheten; Closed med rapport räknas fortfarande som återrapporterat. Måtten avser alla analytikers råd. Ogiltig nämnare visas som Ej mätbart. Svarsfrekvens och träffsäkerhet är Must.

### Exempel med fiktiva uppgifter

| Uppgift | Antal |
| --- | ---: |
| Skickade serviceråd | 100 |
| Bekräftad avvikelse | 50 |
| Ingen avvikelse | 20 |
| Kan inte bedömas | 5 |
| Kunde inte utföra | 5 |
| Totalt återrapporterade serviceråd | 80 |

```text
Svarsfrekvens = (80 / 100) × 100 = 80 %

Träffsäkerhet = (50 / 80) × 100 = 62,5 %
```

Beräkningsmodellerna är mina designbeslut. Kunden har inte angett någon exakt formel eller procentuell målsättning; mitt fastställda målvärde för svarsfrekvens är 95 % (D17). Exempelvärdena ovan är enbart syntetiska räkneexempel, inte mätresultat. Mätperiod och återkallade råds behandling är fortfarande öppna.

En begränsning med beräkningen av träffsäkerhet är att även kontroller som inte kunnat genomföras påverkar resultatet negativt, trots att analytikerns misstanke inte nödvändigtvis varit felaktig. Mätvärdet beskriver därför andelen bekräftade misstankar bland samtliga återrapporterade råd.

## Beslutslogg

Följande beslut dokumenterades efter genomgång av kundens svar den 7 december 2026.

Kolumnen **Berörda delar** beskriver vilka dokument och funktioner som behöver granskas och uppdateras. Tabellen innebär inte att samtliga ändringar redan har genomförts eller implementerats.

| Datum | Fråga | Beslut | Berörda delar |
| --- | --- | --- | --- |
| 2026-12-07 | F1 | En roll per användare. Dataåtkomst baseras på roll och återförsäljartillhörighet. Tilldelad och rapporterande tekniker skiljs åt. | Behörighetsmatris, US-1.1, missbruksberättelser, domänmodell och samtliga vyer. |
| 2026-12-07 | F2 | Typ, prioritet och förfallodatum införs. Separat rubrik behålls. | Råd-DTO, validering, UC-2, databasmodell och prototyp. |
| 2026-12-07 | F3 | En återförsäljare per motor och tekniker. Automatisk identifiering samt möjlighet att korrigera motorns tillhörighet. | ER-relationer, behörighetsmatris, mottagarval och tilldelningskontroller. |
| 2026-12-07 | F4 | Kundens statusflöde kompletteras med Pågående. Analytikern avslutar efter återrapportering. | Statusmodell, UC-2, UC-4, UC-5, UC-6, prototyp och tester. |
| 2026-12-07 | F5 | Prioritet och förfallodatum blir Must. Low har en maximal tidsfrist på 14 kalenderdagar, Medium 7 och High 3. Analytikern väljer datum manuellt. Tidsgränserna för Low och Medium har reviderats efter egen bedömning, medan High följer kundens uttryckliga krav. | US-1.4, API-fält, validering, scope och prototyp. |
| 2026-12-07 | F6 | Omtilldelning före start är Must och under pågående kontroll Should med bibehållen status/starttid. Kunde inte utföra införs som rapportutfall. | US-2.3, UC-4, UC-6, rapportmodell och behörighetskontroller. |
| 2026-12-07 | F7 | Fyra kontrollutfall och fem separata åtgärdsresultat dokumenteras; faktisk WorkDurationMinutes anges manuellt. Teknikern rapporterar och analytikern avslutar. Ingen formell granskningsprocess. | UC-6, US-3.1, rapportmodell, prototyp och statusmodell. |
| 2026-12-07 | F8 | Redigering och återkallning tillåts innan tilldelning. Ingen återöppning eller permanent radering av återkallade råd. | Livscykel, scope, API-endpoints, behörigheter och historik. |
| 2026-12-07 | F9 | Grundläggande historik blir obligatorisk. Detaljerad ändringshistorik ingår inte i MVP. | US-3.4, databasmodell, teknisk plan och historikvy. |
| 2026-12-07 | F10 | Svarsfrekvens och träffsäkerhet används som mätvärden. Alla rapportutfall ingår i träffsäkerheten. | MoSCoW, mätvärden, teknisk plan, prototyp och GitHub Project. |

<a id="återstående-oklarheter"></a>

## Återstående verksamhetsfrågor

Samtliga tio kundfrågor har besvarats. Följande sju frågor är fortfarande öppna och löses inte genom nya antaganden:

1. **O5:** Hur hanteras befintliga råd vid ändrad återförsäljartillhörighet?
2. **O8:** Vem rapporterar om ingen tekniker kan tilldelas?
3. **O9, återkallning:** Hur påverkar återkallade råd mätvärdena, särskilt svarsfrekvensens nämnare?
4. **O9, mätperiod:** Vilken exakt mätperiod ska användas?
5. **O12:** Vilka kombinationer av InspectionOutcome och ResolutionOutcome tillåts för Kontroll, Byte och Justering?
6. **O13:** Vilka statusar räknas som öppna för teknikerns läsning?
7. **O14:** Hur styrks att annan rapporterande tekniker faktiskt utfört arbetet?

O9 behåller sitt ursprungliga ämne från main: både återkallning och mätperiod. O12–O14 är nya fråge-ID:n. Inga ytterligare verksamhetsbeslut fattas i denna synkronisering.

### Tidigare öppna frågor som nu är beslutade

| ID | Ursprunglig fråga | Fastställt beslut |
| --- | --- | --- |
| O1 | Maximal tidsfrist för Low | 14 kalenderdagar, mitt beslut D15. |
| O2 | Maximal tidsfrist för Medium | 7 kalenderdagar, mitt beslut D15. |
| O3 | Rapportens tidsinformation | Faktisk arbetstid manuellt i WorkDurationMinutes; systemtider automatiskt, D16. |
| O4 | Exakt målvärde för svarsfrekvens | 95 %, mitt beslut D17. |
| O6 | Ytterligare grundhändelser | Redigerat, omtilldelat, påbörjat och återkallat är Should; detaljerade fältvärden Could, D13. |
| O7 | Status vid omtilldelning i InProgress | InProgress och ursprunglig starttid behålls, D9. |
| O10 | Rapport utan InProgress | Inte tillåtet; obligatorisk start även vid senare UnableToPerform, D7. |
| O11 | Kalenderdagar eller arbetsdagar för High | Kalenderdagar enligt mitt D15; kundkravet är High inom tre dagar. |

Tidsfristen räknas från Sent och uppfylls vid Reported. Tilldelning, omtilldelning och påbörjande återställer den inte. Dessa preciseringar tillhör D15 och är mina beslut, inte nya kundcitat.

### Ytterligare oklarheter som upptäckts vid slutgranskningen

| ID | Öppen fråga | Avgränsning |
| --- | --- | --- |
| O15 | Vilka exakta minimi-/maximivärden gäller för WorkDurationMinutes, inklusive om noll minuter är tillåtet när kontrollen inte kunde utföras? | Heltal och manuell inmatning är beslutade. Inga ytterligare numeriska gränser fastställs här. |
| O16 | Vilken tidszon och dygnsgräns används för kalenderdatum och bedömning av Reported mot förfallodatum? | Kalenderdagar, Sent som start och Reported som målhändelse är beslutade. UTC-namn på systemtider utgör inte ett nytt beslut om verksamhetens kalenderdatum. |
| O17 | Vilka fält får ändras före tilldelning, särskilt prioritet och förfallodatum, och vilka regler gäller då? | Redigering i Sent är Should. Ingen ytterligare ändringspolicy eller återställning av tidsfristen införs här. |

## Fortsatt arbete

Kundens svar och de egna designbesluten behöver återspeglas i projektets övriga dokumentation och implementation.

- [ ] Uppdatera [företagsanalysen och scope](01-företaget.md).
- [ ] Uppdatera [use cases](03-use-cases.md).
- [ ] Uppdatera [user stories, acceptanskriterier och MoSCoW](04-user-stories.md).
- [ ] Uppdatera [wireframes och klickbar prototyp](05-design/).
- [ ] Uppdatera [teknisk plan, domänmodell och behörighetsmatris](06-teknisk-plan.md).
- [ ] Uppdatera berörda GitHub-issues.
- [ ] Uppdatera prioriteringar och arbetsplan i GitHub Project.
- [ ] Dokumentera genomförda ändringar i commits och pull requests.
- [X] Uppdatera AI-loggen med vilka förslag som behållits, ändrats eller tagits bort och varför.

## Källor

- [Kurscasets dokumenterade kunddialog](underlag/case-volvo-penta.md#dokumenterad-kunddialog), 2 december 2026.
- Sams svar på de tio kundfrågorna via Learnpoint, 7 december 2026.
- Egna analyser och designbeslut efter genomgång av kundsvaren, 7 december 2026.
