# 04 – User stories och acceptanskriterier

**Status:** backlogförslag baserat på caset och [arbetsantagandena](01-företaget.md#bekräftat-och-preliminärt), inte bekräftad kundprioritering. Kriterierna finns som checkrutor i de skapade GitHub-ärendena och har stabila AK-/MB-id:n. Se issue-länkarna nedan och [Project-planen](07-github-project.md).

## Epics och spårning

| Epic | Story | Priority | Size | Roll | Use case | Vy | Issue |
| --- | --- | --- | --- | --- | --- | --- | --- |
| [E1 – Skicka och skydda serviceråd](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | US-1.1 Inloggning | Must | M | Alla | [UC-1](03-use-cases.md#uc-1--logga-in) | [V1](05-design/prototyp.md#v1--inloggning) | [#4](https://github.com/NazarOps/ServiceAdviceManagement/issues/4) |
| [E1](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | US-1.2 Skicka råd | Must | M | Analytiker | [UC-2](03-use-cases.md#uc-2--skapa-och-skicka-serviceråd) | [V3](05-design/prototyp.md#v3--nytt-serviceråd) | [#5](https://github.com/NazarOps/ServiceAdviceManagement/issues/5) |
| [E1](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | US-1.3 Egna råd | Must | S | Analytiker | [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd) | [V2](05-design/prototyp.md#v2--analytikerns-råd) / [V8](05-design/prototyp.md#v8--rapport-saknas) | [#6](https://github.com/NazarOps/ServiceAdviceManagement/issues/6) |
| [E1](https://github.com/NazarOps/ServiceAdviceManagement/issues/1) | US-1.4 Prioritet | Could | S | Analytiker | [UC-2](03-use-cases.md#uc-2--skapa-och-skicka-serviceråd) | [V3](05-design/prototyp.md#v3--nytt-serviceråd) | [#7](https://github.com/NazarOps/ServiceAdviceManagement/issues/7) |
| [E2 – Fördela och utför kontroll](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | US-2.1 Återförsäljarens inkorg | Must | S | Chef | [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd) | [V4](05-design/prototyp.md#v4--chefens-inkorg) / [V5](05-design/prototyp.md#v5--tilldelning) | [#8](https://github.com/NazarOps/ServiceAdviceManagement/issues/8) |
| [E2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | US-2.2 Tilldela | Must | M | Chef | [UC-4](03-use-cases.md#uc-4--tilldela-eller-omtilldela-tekniker) | [V5](05-design/prototyp.md#v5--tilldelning) | [#9](https://github.com/NazarOps/ServiceAdviceManagement/issues/9) |
| [E2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | US-2.3 Omtilldela | Should | S | Chef | [UC-4](03-use-cases.md#uc-4--tilldela-eller-omtilldela-tekniker) | [V5](05-design/prototyp.md#v5--tilldelning) | [#10](https://github.com/NazarOps/ServiceAdviceManagement/issues/10) |
| [E2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2) | US-2.4 Egna uppdrag och start | Must | M | Tekniker | [UC-5](03-use-cases.md#uc-5--påbörja-kontroll) | [V6](05-design/prototyp.md#v6--teknikerns-uppdrag) / [V7](05-design/prototyp.md#v7--återrapport) | [#11](https://github.com/NazarOps/ServiceAdviceManagement/issues/11) |
| [E3 – Återrapport och uppföljning](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | US-3.1 Rapportera | Must | M | Tekniker | [UC-6](03-use-cases.md#uc-6--återrapportera-resultat) | [V7](05-design/prototyp.md#v7--återrapport) | [#12](https://github.com/NazarOps/ServiceAdviceManagement/issues/12) |
| [E3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | US-3.2 Läsa återrapport | Must | S | Analytiker | [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V8](05-design/prototyp.md#v8--återrapport) | [#13](https://github.com/NazarOps/ServiceAdviceManagement/issues/13) |
| [E3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | US-3.3 Mätvärden | Should | M | Analytiker | [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V2](05-design/prototyp.md#v2--analytikerns-råd) | [#14](https://github.com/NazarOps/ServiceAdviceManagement/issues/14) |
| [E3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3) | US-3.4 Händelsehistorik | Could | M | Alla inom sin åtkomst | [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V8](05-design/prototyp.md#v8--återrapport) | [#15](https://github.com/NazarOps/ServiceAdviceManagement/issues/15) |

Alla vyer finns i [designen](05-design/README.md) och [prototypen](05-design/prototyp.md). Åtta Must-stories utgör en sammanhängande kedja. Won't: integrationer, notiser, administration, återöppning och ändring efter rapport enligt scope. US-3.3 krävs om VG eftersträvas; höj då dess prioritet i den faktiska planen.

## E1 – Skicka och skydda serviceråd

### US-1.1 – Inloggning

Som användare vill jag logga in med mitt demokonto så att jag når funktioner för min roll.

- [ ] **AK-1.1.1** **Givet** ett giltigt konto, **När** jag loggar in, **Så** visas rätt rollvy och servern fastställer identitet, roll och återförsäljare.
- [ ] **AK-1.1.2** **Givet** ogiltiga uppgifter, **När** jag försöker logga in, **Så** visas ett generiskt fel och ingen autentisering skapas.
- [ ] **AK-1.1.3** **Givet** ingen eller utgången autentisering, **När** ett skyddat API anropas, **Så** returneras 401 utan skyddad data.

### US-1.2 – Skicka råd

Som analytiker vill jag skicka ett råd för en demomotor så att rätt återförsäljare kan hantera det.

- [ ] **AK-1.2.1** **Givet** en motor med återförsäljare, **När** jag skickar rubrik och instruktion, **Så** sparas rådet som `Sent` med mottagare härledd från motorn samt min identitet och serverns UTC-tid.
- [ ] **AK-1.2.2** **Givet** saknad rubrik/instruktion eller ogiltig motor, **När** jag skickar, **Så** nekas begäran och inget råd skapas.
- [ ] **AK-1.2.3** **Givet** ett skickat råd, **När** mottagarens chef öppnar inkorgen, **Så** finns rådet där.

### US-1.3 – Egna råd

Som analytiker vill jag se mina skickade råd och deras status så att jag vet vilka som väntar på svar.

- [ ] **AK-1.3.1** **Givet** råd från två analytiker, **När** jag listar råden, **Så** visas endast mina egna.
- [ ] **AK-1.3.2** **Givet** ett eget råd, **När** jag öppnar det, **Så** visas motor, instruktion, mottagare, status och tillgängliga tidsstämplar.
- [ ] **AK-1.3.3** **Givet** laddning, tom lista eller nätfel, **När** listvyn visas, **Så** visas ett tydligt motsvarande tillstånd med möjlighet att försöka igen vid fel.

### US-1.4 – Prioritet

Som analytiker vill jag ange prioritet så att återförsäljaren kan skilja viktiga råd från övriga.

- [ ] **AK-1.4.1** **Givet** att tillägget införts, **När** jag väljer `Normal` eller `High` vid skapande, **Så** sparas och visas valet för behöriga roller.
- [ ] **AK-1.4.2** **Givet** ingen vald prioritet, **När** jag skickar, **Så** används `Normal`; okända värden nekas med 400.

## E2 – Fördela och utför kontroll

### US-2.1 – Återförsäljarens inkorg

Som chef vill jag se råd till min återförsäljare så att jag kan planera arbetet.

- [ ] **AK-2.1.1** **Givet** råd till två återförsäljare, **När** jag öppnar inkorgen, **Så** visas endast min återförsäljares råd.
- [ ] **AK-2.1.2** **Givet** ett otilldelat råd, **När** jag öppnar detaljen, **Så** visas instruktion, motor och att tekniker saknas.
- [ ] **AK-2.1.3** **Givet** tom inkorg eller API-fel, **När** vyn visas, **Så** visas tomläge respektive ett fel med nytt försök.

### US-2.2 – Tilldela tekniker

Som chef vill jag tilldela ett råd till en tekniker hos min återförsäljare så att ansvaret blir tydligt.

- [ ] **AK-2.2.1** **Givet** eget `Sent`-råd och aktiv egen tekniker, **När** jag bekräftar tilldelning, **Så** sparas tekniker, tilldelningstid och `Assigned` tillsammans.
- [ ] **AK-2.2.2** **Givet** tekniker hos en annan återförsäljare, **När** jag manipulerar anropet, **Så** nekas tilldelningen utan att rådet ändras.
- [ ] **AK-2.2.3** **Givet** att rådet ändrats sedan det lästes, **När** jag skickar en gammal version, **Så** returneras 409 och vyn ber om omladdning.

### US-2.3 – Omtilldela före start

Som chef vill jag byta tekniker före start så att frånvaro kan hanteras.

- [ ] **AK-2.3.1** **Givet** eget råd med `Assigned`, **När** jag väljer en annan aktiv egen tekniker, **Så** får den nya teknikern åtkomst och den tidigare förlorar den.
- [ ] **AK-2.3.2** **Givet** `InProgress` eller `Reported`, **När** jag försöker omtilldela, **Så** returneras 409 och tilldelningen behålls.

### US-2.4 – Se och påbörja eget uppdrag

Som tekniker vill jag se mina tilldelade uppdrag och påbörja en kontroll så att jag kan utföra rätt arbete.

- [ ] **AK-2.4.1** **Givet** uppdrag till flera tekniker, **När** jag listar dem, **Så** visas bara mina egna aktuella tilldelningar.
- [ ] **AK-2.4.2** **Givet** eget `Assigned`-råd, **När** jag väljer Påbörja, **Så** sparas `InProgress` och starttid samt visas rapportformuläret.
- [ ] **AK-2.4.3** **Givet** fel status eller gammal version, **När** jag påbörjar, **Så** returneras 409 utan ytterligare statusändring.

## E3 – Återrapport och uppföljning

### US-3.1 – Återrapportera

Som tekniker vill jag lämna fynd, åtgärd och utfall så att analytikern får ett användbart svar.

- [ ] **AK-3.1.1** **Givet** eget `InProgress`-råd, **När** jag lämnar giltig rapport, **Så** sparas exakt en rapport med min identitet, serverns UTC-tid och `Reported` i samma transaktion.
- [ ] **AK-3.1.2** **Givet** saknat fynd, saknad åtgärd eller ogiltigt utfall, **När** jag skickar, **Så** visas fältfel och rådet förblir `InProgress`.
- [ ] **AK-3.1.3** **Givet** att kontrollen inte kan bedömas, **När** jag anger `UnableToAssess` med förklaring, **Så** sparas svaret utan att märkas som bekräftat fel.
- [ ] **AK-3.1.4** **Givet** en redan sparad rapport, **När** begäran skickas igen eller ändring försöks, **Så** skapas ingen dubblett och rapporten ändras inte.

### US-3.2 – Läsa återrapport

Som analytiker vill jag läsa återrapporten på mitt råd så att jag kan jämföra misstanken med verkligt fynd i demon.

- [ ] **AK-3.2.1** **Givet** ett eget rapporterat råd, **När** jag öppnar det, **Så** visas ursprungsinstruktion, fynd, åtgärd, utfall och rapporttid.
- [ ] **AK-3.2.2** **Givet** ett eget obesvarat råd, **När** jag öppnar resultatdelen, **Så** visas ”Rapport saknas”.
- [ ] **AK-3.2.3** **Givet** någon annans råd, **När** jag anropar rapportens adress direkt, **Så** returneras 404 utan innehåll.

### US-3.3 – Mäta återkoppling

Som analytiker vill jag se svarsfrekvens och tid till svar så att jag kan följa om återkopplingsflödet används.

- [ ] **AK-3.3.1** **Givet** egna råd skapade i vald UTC-period, **När** statistiken hämtas, **Så** beräknas rapportandel och median svarstid enligt teknikplanen och endast över mina råd.
- [ ] **AK-3.3.2** **Givet** inga råd eller inga rapporter, **När** måtten visas, **Så** skiljs ”Ej mätbart” från ett verkligt nollvärde och underlagets antal visas.
- [ ] **AK-3.3.3** **Givet** ett reproducerbart demounderlag, **När** måtten verifieras, **Så** redovisas dataset, beräkning och faktiska resultat i README utan påstående om verklig verksamhetseffekt.

### US-3.4 – Utökad händelsehistorik

Som behörig användare vill jag se rådets händelser så att jag kan följa ansvar och ändringar.

- [ ] **AK-3.4.1** **Givet** att tillägget införts, **När** rådet skickas, tilldelas, påbörjas eller rapporteras, **Så** sparas händelse, aktör och UTC-tid i samma transaktion som ändringen.
- [ ] **AK-3.4.2** **Givet** åtkomst till rådet, **När** jag öppnar historiken, **Så** visas dess händelser i tidsordning; utan åtkomst returneras 404.

## Missbruksberättelser – etikett `security`

### MB-1 – Läsa en annan återförsäljares råd

**GitHub-issue:** [#16](https://github.com/NazarOps/ServiceAdviceManagement/issues/16).

Som obehörig chef försöker jag byta råd-id för att läsa en annan återförsäljares uppgifter. Koppling: UC-3, V4/V5, E2.

- [ ] **MB-1.1** **Givet** chef A och råd hos B, **När** A anropar detalj eller rapport med B:s id, **Så** returneras 404 utan innehåll.
- [ ] **MB-1.2** **Givet** en manipulerad listfråga, **När** A begär B:s data, **Så** finns inga B-poster eller B:s totalsiffror i svaret.

### MB-2 – Rapportera på en annan teknikers uppdrag

**GitHub-issue:** [#17](https://github.com/NazarOps/ServiceAdviceManagement/issues/17).

Som tekniker försöker jag rapportera på en kollegas råd. Koppling: UC-5/6, V6/V7, E3.

- [ ] **MB-2.1** **Givet** tekniker A1 och råd till A2, **När** A1 försöker läsa, starta eller rapportera, **Så** returneras 404 och råd/rapport förblir oförändrade.
- [ ] **MB-2.2** **Givet** en omtilldelning, **När** den tidigare teknikern använder en gammal adress, **Så** gäller samma nekande.

### MB-3 – Manipulera roll eller avsändare

**GitHub-issue:** [#18](https://github.com/NazarOps/ServiceAdviceManagement/issues/18).

Som tekniker försöker jag utge mig för att vara analytiker genom att ändra klientdata. Koppling: UC-1/2, V1/V3, E1.

- [ ] **MB-3.1** **Givet** teknikerautentisering, **När** jag skapar råd med falsk `role` eller `createdBy`, **Så** returneras 403 och inget råd skapas.
- [ ] **MB-3.2** **Givet** förfalskad eller saknad autentisering, **När** jag anropar API:t, **Så** returneras 401; identitet hämtas aldrig från formuläret.

### MB-4 – Tilldela över organisationsgränsen

**GitHub-issue:** [#19](https://github.com/NazarOps/ServiceAdviceManagement/issues/19).

Som chef försöker jag koppla mitt råd till en tekniker hos en annan återförsäljare. Koppling: UC-4, V5, E2.

- [ ] **MB-4.1** **Givet** eget råd och främmande tekniker-id, **När** tilldelning begärs, **Så** returneras 400 utan att avslöja den främmande teknikerns uppgifter eller ändra rådet.

### MB-5 – Skriva över en rapport eller injicera skript

**GitHub-issue:** [#20](https://github.com/NazarOps/ServiceAdviceManagement/issues/20).

Som användare försöker jag ändra historiskt resultat eller köra skript via rapporttext. Koppling: UC-6/7, V7/V8, E3.

- [ ] **MB-5.1** **Givet** en sparad rapport, **När** jag skickar en ny rapport för samma råd, **Så** returneras 409 och originalet bevaras; ingen ändrings-/raderingsoperation erbjuds.
- [ ] **MB-5.2** **Givet** text med HTML/skript i ett tillåtet textfält, **När** en behörig användare läser rapporten, **Så** visas den som text utan exekvering.
