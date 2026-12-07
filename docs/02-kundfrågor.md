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

| Fråga | Kundens svar / datum | Tidigare antagande | Påverkan på systemet |
| --- | --- | --- | --- |
| F1 | Analytiker (skapar råd, ser allt), återförsäljarchef (ser sina motorer och råd, fördelar), tekniker (ser sina tilldelade råd och sin återförsäljares öppna, rapporterar). En person har en roll i första versionen. 2026-12-07 | A1–A2: en roll per konto och avgränsad data. | Antagandet om en roll per användare bekräftas. Backend behöver kontrollera både användarens roll och återförsäljartillhörighet eftersom flera användare kan ha samma roll men olika dataåtkomst. Tekniker ska kunna läsa sina tilldelade råd och öppna råd inom sin egen återförsäljare. Som eget designbeslut ska en tekniker som har genomfört kontrollen kunna återrapportera även om rådet ursprungligen tilldelades en annan tekniker inom samma återförsäljare. Systemet behöver därför skilja mellan tilldelad och rapporterande tekniker. |
| F2 | Motor (serienummer), typ (Kontroll, Byte, Justering), prioritet, förfallodatum och en beskrivning av vad vi ser i motordatan. 2026-12-07 | A5: motor, rubrik och instruktion. | Servicerådets datamodell behöver utökas med typ, prioritet och förfallodatum. En separat rubrik behålls som eget designbeslut för att göra det enklare för användarna att identifiera serviceråd utan att behöva läsa hela beskrivningen. Formulär, DTO:er, validering och databasmodell behöver anpassas. |
| F3 | En motor hör till exakt en återförsäljare. Flera återförsäljare på samma motor finns inte i första versionen. 2026-12-07 | A3: en återförsäljare per motor och tekniker. | Antagandet om att varje motor tillhör exakt en återförsäljare bekräftas. Som eget designbeslut ska även varje tekniker tillhöra exakt en återförsäljare. Systemet identifierar automatiskt återförsäljaren utifrån den valda motorns registrerade tillhörighet. Om informationen är felaktig ska analytikern kunna korrigera motorns återförsäljartillhörighet. Databasrelationer, behörighetskontroller och formulär behöver anpassas. |
| F4 | Skickat (analytiker) → Tilldelat (återförsäljarchef) → Rapporterat (tekniker) → Avslutat (analytiker, när utfallet är läst). 2026-12-07 | A4: fyra statusar med tydlig ansvarig. | Kunden har fastställt fyra huvudsakliga statusar och vilken roll som ansvarar för respektive statusövergång. Som eget designbeslut läggs statusen Pågående (InProgress) till för att analytikern och återförsäljarchefen ska kunna se om teknikern har påbörjat kontrollen. Statusmodellen, use cases, user stories, prototypen och behörighetskontrollerna behöver anpassas. |
| F5 | Ja: Låg, Medel, Hög, och förfallodatumet styrs av prioriteten. Hög ska vara klar inom 3 dagar. 2026-12-07 | Prioritet Could; tidsfrister utanför första versionen. | Prioritet ändras från Could till Must och förfallodatum införs som ett obligatoriskt krav. Som eget designbeslut ska analytikern själv välja förfallodatum, medan systemet validerar att datumet följer tidsgränsen för vald prioritet. Serviceråd med hög prioritet ska vara klara inom tre dagar. Databasmodellen, API-valideringen, prototypen och berörda user stories behöver uppdateras. |
| F6 | Återförsäljarchefen kan tilldela om rådet till en annan tekniker. Kan ingen göra det rapporterar man "Kunde inte utföra" med en förklaring. 2026-12-07 | Omtilldelning före start är Should; ”kan inte bedömas” tillåts som rapportutfall. | Omtilldelning ändras från Should till Must. Som eget designbeslut ska återförsäljarchefen kunna omtilldela ett serviceråd även efter att kontrollen har påbörjats. Om ingen tekniker kan genomföra kontrollen ska det vara möjligt att återrapportera med utfallet ”Kunde inte utföra” tillsammans med en obligatorisk förklaring. Behörighetskontroller, statusövergångar, rapportmodellen och berörda user stories behöver uppdateras. |
| F7 | Utfall, vad som gjordes och tid. Analytikern läser och avslutar, ingen formell granskning utöver det. 2026-12-07 | A5: fynd, åtgärd och utfall; rapport avslutar. | Återrapporteringen ska innehålla utfall, genomförda åtgärder och tid. Som eget designbeslut används fyra strukturerade rapportutfall: Bekräftad avvikelse, Ingen avvikelse, Kan inte bedömas och Kunde inte utföra. Teknikerns återrapportering avslutar inte längre servicerådet automatiskt. Analytikern ansvarar för att läsa rapporten och avsluta ärendet utan någon formell granskningsprocess. Rapportmodellen, statusövergångarna, prototypen och berörda use cases behöver uppdateras. |
| F8 | Analytikern kan återkalla ett råd som inte är tilldelat än. Ett avslutat råd öppnas inte igen: man skapar ett nytt råd, så historiken blir rätt. 2026-12-07 | A6: inga ändringar efter rapport, ingen radering. | Analytikern ska kunna återkalla ett serviceråd innan det har tilldelats. Som eget designbeslut ska analytikern även kunna redigera servicerådet under samma förutsättning. Avslutade serviceråd får inte återöppnas. Vid behov skapas istället ett nytt serviceråd. Återkallade serviceråd bevaras i systemet för historik och spårbarhet. Statusmodellen, API-endpoints, behörighetskontroller och berörda user stories behöver uppdateras. |
| F9 | Ja, vi vill se vem som skapade, tilldelade, rapporterade och avslutade, och när. 2026-12-07 | Grundläggande aktörer/tider Must; full historik Could. | Grundläggande spårbarhet bekräftas som ett obligatoriskt kundkrav. Systemet ska dokumentera vem som skapade, tilldelade, rapporterade och avslutade ett serviceråd samt när respektive händelse inträffade. Som eget designbeslut avgränsas MVP till grundläggande historik utan detaljerad dokumentation av tidigare och nya fältvärden. Databasmodellen, den tekniska planen och berörda user stories behöver anpassas. |
| F10 | Skapa råd, fördela, rapportera utfall och se träffsäkerheten. Lyckat = att vi får svar på nästan alla råd, inte vart tredje. 2026-12-07 | Åtta Must-stories för hela återkopplingskedjan. | Kunden har förtydligat att skapande, tilldelning, återrapportering och uppföljning av träffsäkerhet är centrala funktioner i första versionen. Systemets framgång ska kunna följas upp genom svarsfrekvens och träffsäkerhet. Som eget designbeslut beräknas svarsfrekvensen utifrån andelen skickade råd som har återrapporterats, medan träffsäkerheten beräknas utifrån andelen bekräftade avvikelser bland samtliga återrapporterade råd. Samtliga rapportutfall ingår i beräkningen. MoSCoW-prioriteringen, den tekniska planen, prototypen och berörda user stories behöver uppdateras. |

## Egna designbeslut

Följande designbeslut har tagits efter analys av kundens svar. Dessa kompletterar kundkraven men ska inte betraktas som uttryckligen bekräftade krav från kunden.

| ID | Fråga | Designbeslut | Motivering |
| --- | --- | --- | --- |
| D1 | F1 | En tekniker får återrapportera på ett öppet, tilldelat serviceråd inom sin egen återförsäljare även om en annan tekniker är registrerad som tilldelad. | Den tekniker som faktiskt genomfört kontrollen ska kunna ansvara för återrapporteringen. |
| D2 | F1, F9 | Systemet skiljer mellan tilldelad och rapporterande tekniker. | För att kunna identifiera vem som tilldelades arbetet och vem som faktiskt rapporterade resultatet. |
| D3 | F2 | Serviceråd innehåller en separat rubrik. | För att snabbt kunna identifiera serviceråd i listor och översikter. |
| D4 | F3 | Varje tekniker tillhör exakt en återförsäljare. | För att förenkla organisationstillhörighet, tilldelning och behörighetskontroller. |
| D5 | F3 | Återförsäljaren identifieras automatiskt utifrån motorns registrerade tillhörighet. | För att minska risken att serviceråd skickas till fel återförsäljare. |
| D6 | F3 | Analytikern kan korrigera en motors registrerade återförsäljartillhörighet. | För att kunna hantera felaktig information utan att skapa motstridiga relationer mellan motor och serviceråd. |
| D7 | F4 | Statusen Pågående (InProgress) införs. | För att kunna skilja mellan tilldelade råd och råd där kontrollen har påbörjats. |
| D8 | F5 | Analytikern väljer förfallodatum manuellt inom tillåtna tidsgränser. | För att ge analytikern flexibilitet samtidigt som kundens tidskrav följs. |
| D9 | F6 | Omtilldelning tillåts även när kontrollen har påbörjats. | För att arbetet ska kunna fortsätta om den ursprungliga teknikern blir otillgänglig. |
| D10 | F7 | Fyra strukturerade rapportutfall används. | För att kunna kategorisera resultat och följa upp träffsäkerheten. |
| D11 | F8 | Analytikern kan redigera skickade råd innan de tilldelats. | För att kunna korrigera information innan teknikern påbörjar arbetet. |
| D12 | F8 | Återkallade råd bevaras med statusen Återkallat (Cancelled). | För att bevara historiken och undvika permanent radering. |
| D13 | F9 | MVP innehåller grundläggande historik utan detaljerad ändringshistorik. | För att uppfylla kundens krav på spårbarhet utan att göra första versionen onödigt komplex. |
| D14 | F10 | Samtliga rapportutfall inkluderas i beräkningen av träffsäkerhet. | För att mätvärdet ska visa andelen bekräftade avvikelser bland alla återrapporterade råd. |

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

Omtilldelning ska vara möjlig både innan och efter att kontrollen har påbörjats. Avslutade serviceråd får inte återöppnas.

## Rapportutfall

| Utfall | Föreslaget tekniskt namn | Beskrivning |
| --- | --- | --- |
| Bekräftad avvikelse | Confirmed | Kontrollen bekräftar analytikerns misstanke. |
| Ingen avvikelse | NotConfirmed | Kontrollen bekräftar inte analytikerns misstanke. |
| Kan inte bedömas | Inconclusive | Kontrollen har genomförts men resultatet är osäkert. |
| Kunde inte utföra | UnableToPerform | Kontrollen kunde inte genomföras. En förklaring är obligatorisk. |

Utfallet Kunde inte utföra är ett uttryckligt kundkrav enligt F6. Övriga rapportutfall är egna designbeslut.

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

Samtliga fyra rapportutfall ingår i beräkningen.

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

Beräkningsmodellerna är egna designbeslut. Kunden har inte angett någon exakt formel eller procentuell målsättning.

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
| 2026-12-07 | F5 | Prioritet och förfallodatum blir Must. Hög prioritet har en tidsgräns på tre dagar. Analytikern väljer datum manuellt. | US-1.4, API-fält, validering, scope och prototyp. |
| 2026-12-07 | F6 | Omtilldelning blir Must och tillåts även under pågående kontroll. Kunde inte utföra införs som rapportutfall. | US-2.3, UC-4, UC-6, rapportmodell och behörighetskontroller. |
| 2026-12-07 | F7 | Fyra rapportutfall införs. Teknikern rapporterar och analytikern avslutar. Ingen formell granskningsprocess. | UC-6, US-3.1, rapportmodell, prototyp och statusmodell. |
| 2026-12-07 | F8 | Redigering och återkallning tillåts innan tilldelning. Ingen återöppning eller permanent radering av återkallade råd. | Livscykel, scope, API-endpoints, behörigheter och historik. |
| 2026-12-07 | F9 | Grundläggande historik blir obligatorisk. Detaljerad ändringshistorik ingår inte i MVP. | US-3.4, databasmodell, teknisk plan och historikvy. |
| 2026-12-07 | F10 | Svarsfrekvens och träffsäkerhet används som mätvärden. Alla rapportutfall ingår i träffsäkerheten. | MoSCoW, mätvärden, teknisk plan, prototyp och GitHub Project. |

## Återstående oklarheter

Samtliga tio kundfrågor har besvarats. Det finns däremot vissa detaljer som kunden inte har specificerat eller som behöver fastställas innan implementationen.

| ID | Fråga | Återstående oklarhet | Hantering |
| --- | --- | --- | --- |
| O1 | F5 | Vilken maximal tidsfrist gäller för låg prioritet? | Inte specificerat av kunden. Behöver fastställas innan fullständig prioritetsvalidering implementeras. |
| O2 | F5 | Vilken maximal tidsfrist gäller för medelhög prioritet? | Inte specificerat av kunden. Behöver fastställas innan fullständig prioritetsvalidering implementeras. |
| O3 | F7 | Avser tid arbetets tidsåtgång, tidpunkten för kontrollen eller båda? | Behöver förtydligas. |
| O4 | F10 | Vilken exakt svarsfrekvens ska betraktas som ett framgångsrikt resultat? | Kunden anger nästan alla råd men ingen exakt procentsats. |
| O5 | F3 | Hur påverkas tidigare och pågående serviceråd om en motors återförsäljartillhörighet korrigeras? | Behöver fastställas för att säkerställa historik och korrekt dataåtkomst. |
| O6 | F9 | Vilka ytterligare händelser utöver skapande, tilldelning, återrapportering och avslutning ska ingå i den grundläggande historiken? | Redigering, omtilldelning, påbörjad kontroll och återkallning behöver bedömas. |
| O7 | F6 | Ska statusen Pågående behållas eller återgå till Tilldelat vid omtilldelning? | Behöver fastställas i statusmodellen. |
| O8 | F1, F6 | Vilken roll ska registrera utfallet Kunde inte utföra om ingen tekniker kan genomföra kontrollen? | Behöver förtydligas i behörighetsmatrisen. |
| O9 | F10 | Ska återkallade råd ingå i svarsfrekvensens nämnare och vilken tidsperiod ska mätvärdena omfatta? | Behöver fastställas innan mätvärdena implementeras. |
| O10 | F4, F6 | Ska ett råd kunna rapporteras som Kunde inte utföra utan att först övergå till Pågående? | Behöver fastställas i statusmodellen. |
| O11 | F5 | Ska tidsgränsen på tre dagar avse kalenderdagar eller arbetsdagar? | Inte specificerat av kunden. |

Dessa oklarheter ska inte betraktas som bekräftade kundkrav. Om ytterligare kundåterkoppling inte är möjlig behöver eventuella lösningar dokumenteras som egna designbeslut.

## Fortsatt arbete

Kundens svar och de egna designbesluten behöver återspeglas i projektets övriga dokumentation och implementation.

- [ ] Uppdatera [företagsanalysen och scope](01-foretaget.md).
- [ ] Uppdatera [use cases](03-use-cases.md).
- [ ] Uppdatera [user stories, acceptanskriterier och MoSCoW](04-user-stories.md).
- [ ] Uppdatera [wireframes och klickbar prototyp](05-design/).
- [ ] Uppdatera [teknisk plan, domänmodell och behörighetsmatris](06-teknisk-plan.md).
- [ ] Uppdatera berörda GitHub-issues.
- [ ] Uppdatera prioriteringar och arbetsplan i GitHub Project.
- [ ] Dokumentera genomförda ändringar i commits och pull requests.
- [ ] Uppdatera AI-loggen med vilka förslag som behållits, ändrats eller tagits bort och varför.

## Källor

- [Kurscasets dokumenterade kunddialog](underlag/case-volvo-penta.md#dokumenterad-kunddialog), 2 december 2026.
- Sams svar på de tio kundfrågorna via Learnpoint, 7 december 2026.
- Egna analyser och designbeslut efter genomgång av kundsvaren, 7 december 2026.
