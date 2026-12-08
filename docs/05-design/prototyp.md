# Klickbar flödesprototyp

**Aktuell statisk skiss 2026-12-07.** Alla personer, motorer och uppgifter är påhittade. Länkarna simulerar fasta tillstånd; ingen inloggning, lagring, API eller behörighetskontroll sker. [Visuella HTML-prototypen](https://nazarops.github.io/ServiceAdviceManagement/05-design/ServiceAdviceManagement-prototype.html) och [designens spårning](README.md) kompletterar textskissen. Ursprunglig skiss är bevarad sist i filen som historiskt källmaterial.

## V1 – Inloggning

Förberedda konton med exakt en serverstyrd roll i den planerade appen. Rollvalet här är bara navigation.

[Analytiker → V2](#v2--analytikerns-råd) · [Chef → V4](#v4--chefens-inkorg) · [Tekniker → V6](#v6--teknikerns-uppdrag) · [Felaktig inloggning](#fel--inloggning)

## V2 – Analytikerns råd

**Alla serviceråd, även andra analytikers.** Lista med motor, rubrik, typ, prioritet, förfallodatum, skapare, mottagare, tilldelad tekniker och status. [Nytt råd](#v3--nytt-serviceråd) · [Läs råd](#v8--rapport-saknas) · [Läs rapport](#v8--återrapport) · [Mätvärden](#v2--statistikexempel) · [Logga ut](#v1--inloggning).

Must: svarsfrekvens och träffsäkerhet. Mitt målvärde för svarsfrekvens är 95 %, skilt från faktiskt resultat. **Ej mätbart** utan underlag; inga resultat är uppmätta. Should: sortering efter förfallodatum. Could: åtgärdsgrad.

## V3 – Nytt serviceråd

| Fält | Innehåll / regel |
| --- | --- |
| Motor / serienummer | DEMO-ENG-001, vald ur registrerade demomotorer |
| Mottagare | Demoåterförsäljare A, automatiskt härledd och skrivskyddad |
| Rubrik | Separat obligatoriskt fält |
| Typ | Kontroll / Byte / Justering (Inspection / Replacement / Adjustment) |
| Prioritet | Låg / Medel / Hög (Low / Medium / High), obligatoriskt |
| Förfallodatum | Obligatoriskt manuellt val; Low 14, Medium 7, High 3 kalenderdagar från Sent. Tidsfristen är uppfylld om rådet når Reported senast på förfallodatumet. Backend validerar valet. Tilldelning, omtilldelning och start återställer inte tidsfristen. |
| Beskrivning | Vad analytikern ser och vad som behöver göras |

[Skicka → Sent](#v2--råd-skickat) · [Avbryt](#v2--analytikerns-råd) · [Fältfel](#fel--formulär). Samma formulär används för Should-redigering före tilldelning. [Korrigera motorns tillhörighet (Should)](#v3--korrigera-motorns-återförsäljare).

## V2 – Råd skickat

DEMO-R001 · Sent · DEMO-ENG-001 · automatiskt mottagen av Demoåterförsäljare A.

[Visa → V8](#v8--rapport-saknas) · [Fortsätt som chef](#v4--chefens-inkorg) · [Alla råd](#v2--analytikerns-råd)

## V4 – Chefens inkorg

Egen återförsäljares motorer och råd. Ingen annan återförsäljares data eller totalsiffror.

[DEMO-R001 · Sent → tilldelning](#v5--tilldelning) · [Egen motorlista, statiskt demoinnehåll](#v4--motorer) · [Simulera åtkomst till annan återförsäljares råd](#fel--åtkomst) · [Logga ut](#v1--inloggning).

## V4 – Motorer

Demoåterförsäljare A: DEMO-ENG-001, DEMO-MODEL-A, 1200 påhittade drifttimmar. [Till inkorgen](#v4--chefens-inkorg).

## V5 – Tilldelning

Eget Sent-råd. Välj endast en aktiv tekniker hos samma återförsäljare.

[Tilldela A1](#v5--tilldelat-till-a1) · [Tilldela A2](#v5--tilldelat-till-a2) · [Avbryt](#v4--chefens-inkorg) · [Versionskonflikt](#fel--konflikt).

## V5 – Tilldelat till A1

Assigned · A1. [Must: omtilldela före start till A2](#v5--tilldelat-till-a2) · [Fortsätt som A1](#v6--teknikerns-uppdrag).

## V5 – Tilldelat till A2

Assigned · A2. A1 förlorar starträtten men kan fortfarande ha läsrätt enligt regeln för öppna råd. [Omtilldela till A1](#v5--tilldelat-till-a1) · [Teknikerns läsning](#v6--teknikerns-uppdrag).

## V6 – Teknikerns uppdrag

Egna aktuella tilldelningar **och egen återförsäljares öppna råd**. Vilka statusar som ingår i öppna återstår att besluta. Läsning innebär inte rätt att starta eller rapportera.

[Eget Assigned-råd](#v6--uppdragsdetalj) · [Läsbart kollegialt råd, endast läsning](#v6--kollegas-öppna-råd) · [Logga ut](#v1--inloggning).

## V6 – Kollegas öppna råd

Illustrerar legitim läsning inom egen återförsäljare när rådets status omfattas av kommande öppna-definition. Startknapp visas endast vid egen tilldelning. Annan faktisk rapportör är Should och kräver InProgress, samma återförsäljare och att faktiskt utfört arbete kan säkerställas. Kontrollmetoden är öppen. [Till listan](#v6--teknikerns-uppdrag).

## V6 – Uppdragsdetalj

DEMO-R001 · Assigned till A1. [Påbörja kontroll → InProgress](#v6--kontroll-påbörjad). Direkt rapport från Assigned tillåts inte. [Till listan](#v6--teknikerns-uppdrag).

## V6 – Kontroll påbörjad

InProgress · ursprunglig starttid sparas. Påbörjad hantering kan sluta med att fysisk kontroll inte går att genomföra.

[Rapport → V7](#v7--återrapport) · [Should: omtilldela under pågående kontroll](#v5--omtilldelat-under-pågående-kontroll).

## V5 – Omtilldelat under pågående kontroll

InProgress · A2 ersätter A1; ursprunglig starttid och tidsfrist bevaras, ingen ny start. [Fortsätt till rapport som A2](#v7--återrapport) · [Till chef](#v4--chefens-inkorg).

## V7 – Återrapport

| Obligatorisk uppgift | Innehåll |
| --- | --- |
| InspectionOutcome | Bekräftad avvikelse / Ingen avvikelse / Kan inte bedömas / Kunde inte utföra |
| ResolutionOutcome | Åtgärdat / Delvis åtgärdat / Kunde inte åtgärda / Åtgärd behövdes inte / Ingen åtgärd utförd |
| Findings | Vad kontrollen visade |
| ActionsTaken | Vad som gjordes, även att ingen åtgärd utfördes |
| WorkDurationMinutes | Faktisk arbetstid i minuter, manuellt angiven av teknikern; systemtider registreras automatiskt |
| Förklaring vid hinder | Krävs när kontroll/åtgärd inte kunde genomföras eller slutföras |

Två separata valfält. [Enum och preliminär matris](../06-teknisk-plan.md#rapportmodell-och-validering); matrisen är inte slutligt kontrakt. ReportedById kommer från inloggningen, inte ett val av rapportör. Tilldelad tekniker visas separat.

WorkDurationMinutes är ett heltal. Exakta minimi-/maximivärden är öppna; ingen sådan gräns eller nollregel antas i skissen.

[Skicka giltigt exempel → Reported](#v7--rapport-inskickad) · [Ej utförd kontroll](#v7--kan-inte-bedömas) · [Fältfel](#fel--formulär) · [Till uppdrag](#v6--kontroll-påbörjad).

## V7 – Kan inte bedömas

Det bevarade rubrikankaret omfattar nu två **skilda** begrepp: Inconclusive = genomförd kontroll gav inget entydigt resultat; UnableToPerform = kunde inte genomföras. Exempel på ej utförd kontroll: demoutrustningen saknades; InspectionOutcome UnableToPerform, ResolutionOutcome NotPerformed, förklaring krävs.

[Visa ej utförd rapport](#v8--kan-inte-bedömas) · [Till formuläret](#v7--återrapport).

## V7 – Rapport inskickad

Reported, inte Closed. Rapport, rapporttid och status ska i appen sparas i samma transaktion; högst en rapport. [Läs resultat](#v8--återrapport) · [Dubbel sändning](#fel--konflikt).

## V8 – Rapport saknas

Analytiker läser råd från valfri skapare. Sent · Rapport saknas. [Återkalla (Must)](#v8--återkallat) · [Redigera före tilldelning (Should)](#v3--nytt-serviceråd) · [Simulera senare rapport](#v8--återrapport) · [Alla råd](#v2--analytikerns-råd).

## V8 – Återrapport

Reported · skrivskyddad rapport. Exempel: InspectionOutcome Confirmed, ResolutionOutcome UnableToResolve. Fynd: avvikelse upptäckt i demot. Åtgärder: ingen reparation genomförd. Förklaring: demodel saknades. Faktisk rapportör, tilldelad tekniker och ReportedAtUtc visas separat; manuellt angiven WorkDurationMinutes och automatiskt registrerade systemtider.

Must-historik visar skapat, tilldelat, rapporterat, avslutat med användare och tid. Should: redigerat, omtilldelat, påbörjat och återkallat. Could: tidigare/nya värden och kommentarer.

[Avsluta efter läsning (Must)](#v8--avslutat) · [Alla råd](#v2--analytikerns-råd). Ärendet kan avslutas även om problemet kvarstår, utan separat formell godkännandeprocess.

## V8 – Kan inte bedömas

Reported · UnableToPerform + NotPerformed · förklaring: demoutrustningen saknades. Räknas som svar men inte som bekräftad avvikelse. [Avsluta](#v8--avslutat) · [Alla råd](#v2--analytikerns-råd).

## V8 – Avslutat

Closed · rapport och historik bevaras; ingen återöppning eller permanent radering. [Skapa nytt råd vid nytt behov](#v3--nytt-serviceråd) · [Alla råd](#v2--analytikerns-råd).

## V8 – Återkallat

Cancelled · rådet bevaras. Endast från Sent före tilldelning. Hantering i mätvärden är öppen fråga. [Alla råd](#v2--analytikerns-råd).

## V3 – Korrigera motorns återförsäljare

Should: analytikern korrigerar registreringen; exakt en återförsäljare per motor. Nya råd får mottagare från registreringen. Befintliga råds hantering/åtkomst är en öppen verksamhetsfråga; ingen flytt simuleras som beslutad. [Till nytt råd](#v3--nytt-serviceråd).

## V2 – Statistikexempel

Svarsfrekvens och träffsäkerhet är Must för alla analytikers råd. Mitt målvärde för svarsfrekvens är 95 %. **Ej mätbart** i prototypen: inget faktiskt beräknat underlag. Alla kontrollutfall räknas som svar och ingår i träffsäkerhetens nämnare; enbart Confirmed ingår i dess täljare. Closed med rapport räknas fortfarande. ResolutionOutcome påverkar inte träffsäkerheten. [Definitioner och öppna avgränsningar](../06-teknisk-plan.md#två-mätvärden). [Alla råd](#v2--analytikerns-råd).

## Fel – Inloggning

Generiskt inloggningsfel utan skyddad data. [Försök igen](#v1--inloggning).

## Fel – Formulär

Fältfel för obligatoriska/ogiltiga värden; befintlig inmatning bevaras i appen. [Råd](#v3--nytt-serviceråd) · [Rapport](#v7--återrapport).

## Fel – Åtkomst

404 för otillgänglig resurs, 403 för nekad operation på läsbar resurs. Detta är illustration, inte genomfört säkerhetstest. [Rollval](#v1--inloggning).

## Fel – Konflikt

409 vid gammal version, dubblett eller otillåten status. Befintlig data bevaras. [Chef](#v4--chefens-inkorg) · [Rapport](#v8--återrapport).

## Historisk ursprungsskiss före kundsvaren

Följande oförändrade källtext dokumenterar designprocessen. Gamla regler, enum-värden, mätvärdesexempel och prioriteringar i blocket är **ersatta**, inte aktiva krav eller mätresultat. De ska inte användas som byggunderlag.

<details>
<summary>Visa ursprunglig Markdown-skiss som historisk källtext</summary>

````markdown
# Klickbar flödesprototyp

**Statisk Markdown-skiss med enbart påhittad data.** Länkarna simulerar skärmbyten; de skickar eller sparar ingenting. Alla tillstånd finns samtidigt i dokumentet. Prototypens rollval och hopp mellan tidpunkter är demonstrationshjälp, inte avsedd autentisering eller faktisk statusändring. Se [wireframes och begränsningar](README.md).

## V1 – Inloggning

| Fält | Förifyllt demoexempel |
| --- | --- |
| Kontonamn | Välj ett rollflöde nedan |
| Lösenord | Ej funktionellt i skissen |

Simulera lyckad inloggning:

- [Logga in som Analytiker A → V2](#v2--analytikerns-råd)
- [Logga in som Chef A → V4](#v4--chefens-inkorg)
- [Logga in som Tekniker A1 → V6](#v6--teknikerns-uppdrag)
- [Prova felaktig inloggning](#fel--inloggning)

## V2 – Analytikerns råd

**Analytiker A · Mina råd** · [Logga ut](#v1--inloggning)

Inga råd skapade i startläget. [Skapa ett nytt råd → V3](#v3--nytt-serviceråd).

Statistik (Should): Ej mätbart – inga råd i denna startbild. [Visa separat statistikexempel](#v2--statistikexempel).

## V3 – Nytt serviceråd

| Fält | Förifyllt värde |
| --- | --- |
| Motor | DEMO-ENG-001 |
| Modell / drifttimmar | DEMO-MODEL-A / 1200 |
| Mottagare, skrivskyddad | Demoåterförsäljare A |
| Rubrik | Kontrollera kylvätskan |
| Instruktion | Kontrollera nivån och dokumentera observation och åtgärd. |
| Prioritet (Could) | Normal |

[Skicka råd](#v2--råd-skickat) · [Avbryt](#v2--analytikerns-råd) · [Prova valideringsfel](#fel--formulär)

## V2 – Råd skickat

**Rådet har sparats i det simulerade tillståndet.**

| Råd | Motor | Mottagare | Status |
| --- | --- | --- | --- |
| DEMO-R001 | DEMO-ENG-001 | Demoåterförsäljare A | Sent |

[Öppna rådets uppföljning → V8](#v8--rapport-saknas) · [Nytt råd](#v3--nytt-serviceråd) · [Logga ut](#v1--inloggning)

För att följa nästa roll i samma demoberättelse: [byt till chefens flöde](#v4--chefens-inkorg).

## V4 – Chefens inkorg

**Chef A · Demoåterförsäljare A** · [Logga ut](#v1--inloggning)

| Råd | Motor | Status | Tekniker | Handling |
| --- | --- | --- | --- | --- |
| DEMO-R001 | DEMO-ENG-001 | Sent | Saknas | [Öppna → V5](#v5--tilldelning) |

[Prova direktlänk till annan återförsäljares råd](#fel--åtkomst)

## V5 – Tilldelning

**DEMO-R001 · Sent · Demoåterförsäljare A**

Motor: DEMO-ENG-001. Råd: Kontrollera kylvätskan. Instruktion: Kontrollera nivån och dokumentera observation och åtgärd.

Välj en aktiv tekniker hos Demoåterförsäljare A:

- [Välj Tekniker A1 och bekräfta](#v5--tilldelat-till-a1)
- [Välj Tekniker A2 och bekräfta](#v5--tilldelat-till-a2)

[Till inkorgen](#v4--chefens-inkorg) · [Simulera versionskonflikt](#fel--konflikt)

## V5 – Tilldelat till A1

**Kvitto:** DEMO-R001 är `Assigned` till Tekniker A1. I den riktiga appen registreras tilldelningstid av servern.

[Should: omtilldela före start till A2](#v5--tilldelat-till-a2) · [Logga ut](#v1--inloggning) · [Fortsätt som Tekniker A1](#v6--teknikerns-uppdrag)

## V5 – Tilldelat till A2

**Kvitto:** DEMO-R001 är `Assigned` till Tekniker A2. Tekniker A1 ska nu sakna åtkomst.

[Prova A1:s gamla direktlänk](#fel--åtkomst) · [Should: omtilldela tillbaka till A1](#v5--tilldelat-till-a1) · [Logga ut](#v1--inloggning)

## V6 – Teknikerns uppdrag

**Tekniker A1 · förutsätter tilldelning till A1** · [Logga ut](#v1--inloggning)

| Råd | Motor | Status | Handling |
| --- | --- | --- | --- |
| DEMO-R001 | DEMO-ENG-001 | Assigned | [Öppna eget uppdrag](#v6--uppdragsdetalj) |

## V6 – Uppdragsdetalj

**DEMO-R001 · Assigned**

Motor DEMO-ENG-001, 1200 påhittade drifttimmar. Kontrollera kylvätskenivån och dokumentera observation och åtgärd.

[Påbörja kontroll](#v6--kontroll-påbörjad) · [Till mina uppdrag](#v6--teknikerns-uppdrag)

## V6 – Kontroll påbörjad

**DEMO-R001 · InProgress**. Du ansvarar för kontrollen. Starttid registreras av servern i den planerade appen.

[Skriv rapport → V7](#v7--återrapport) · [Prova omtilldelning efter start](#fel--konflikt)

## V7 – Återrapport

**DEMO-R001 · InProgress · Tekniker A1**

| Obligatoriskt fält | Förifyllt exempel |
| --- | --- |
| Fynd | Nivån var under markeringen i demoexemplet. |
| Åtgärd | Nivån justerades enligt en påhittad demoinstruktion. |
| Utfall | Misstanken bekräftad (`Confirmed`) |

[Skicka rapport](#v7--rapport-inskickad) · [Exempel: går inte att bedöma](#v7--kan-inte-bedömas) · [Prova fältfel](#fel--formulär) · [Till uppdraget](#v6--kontroll-påbörjad)

## V7 – Kan inte bedömas

| Fält | Alternativt exempel |
| --- | --- |
| Fynd | Kontrollen kunde inte genomföras eftersom demoutrustningen inte var tillgänglig. |
| Åtgärd | Ingen åtgärd utförd. |
| Utfall | Kan inte bedömas (`UnableToAssess`) |

[Skicka detta alternativa svar](#v8--kan-inte-bedömas) · [Tillbaka till rapporten](#v7--återrapport)

## V7 – Rapport inskickad

**Kvitto:** Rapporten har sparats i demotillståndet och rådet är `Reported`.

[Läs den skrivskyddade rapporten → V8](#v8--återrapport) · [Prova dubbel sändning](#fel--konflikt) · [Logga ut](#v1--inloggning)

## V8 – Rapport saknas

**Analytiker A · DEMO-R001 · Sent**

Råd: Kontrollera kylvätskan. Mottagare: Demoåterförsäljare A. **Rapport saknas.**

[Till mina råd](#v2--råd-skickat) · [Simulera senare tidpunkt när teknikern har rapporterat](#v8--återrapport)

## V8 – Återrapport

**DEMO-R001 · Reported · skrivskyddad**

| Uppgift | Värde |
| --- | --- |
| Ursprungligt råd | Kontrollera kylvätskan på DEMO-ENG-001. |
| Fynd | Nivån var under markeringen i demoexemplet. |
| Åtgärd | Nivån justerades enligt en påhittad demoinstruktion. |
| Utfall | Misstanken bekräftad (`Confirmed`) |
| Rapporterad av | Tekniker A1 |
| Rapporttid | 2026-12-02 12:00 UTC, påhittat exempel |
| Historik (Could) | Skickat → tilldelat → påbörjat → rapporterat, med aktör och tid |

Analytikern kan nu jämföra råd med fynd. Ingen ändrings- eller raderingsknapp finns.

[Analytikerns översikt](#v2--råd-skickat) · [Chefens översikt](#v4--chefens-inkorg) · [Teknikerns översikt](#v6--teknikerns-uppdrag) · [Logga ut](#v1--inloggning)

Översiktslänkarna återgår till statiska startbilder; de återställer inte en verklig databas.

## V8 – Kan inte bedömas

**DEMO-R001 · Reported · alternativt slutläge**

Fynd: Demoutrustningen var inte tillgänglig. Åtgärd: Ingen åtgärd utförd. Utfall: **Kan inte bedömas**. Svaret är återkoppling, inte bekräftelse av ett fel.

[Till analytikerns översikt](#v2--råd-skickat) · [Logga ut](#v1--inloggning)

## V2 – Statistikexempel

**Should, separat syntetiskt dataset** – inte uppmätta verksamhetsresultat.

Perioden innehåller fyra råd från Analytiker A, varav två rapporterats. Svarstider: 2 och 6 timmar. Svarsfrekvens: **50 % (2/4)**. Median svarstid: **4 timmar**. Se [definitionerna](../06-teknisk-plan.md#två-mätvärden).

[Till analytikerns översikt](#v2--analytikerns-råd)

## Fel – Inloggning

”Inloggningen misslyckades.” Ingen skyddad data visas. [Försök igen](#v1--inloggning).

## Fel – Formulär

”Fyll i obligatoriska fält.” I den planerade appen visas felet vid rätt fält och redan inskriven text behålls.

[Till rådformuläret](#v3--nytt-serviceråd) · [Till rapportformuläret](#v7--återrapport)

## Fel – Åtkomst

**404 – Uppgiften kunde inte hittas.** Inga uppgifter från ett otillgängligt råd visas. Detta är en illustration av nekad åtkomst, inte ett genomfört säkerhetstest.

[Till rollval](#v1--inloggning)

## Fel – Konflikt

**409 – Uppgiften har ändrats eller åtgärden är inte tillåten i aktuell status.** Läs om uppgiften innan nästa försök. En redan sparad rapport ska bevaras.

[Till chefens startbild](#v4--chefens-inkorg) · [Till rapportens slutbild](#v8--återrapport)

````

</details>
