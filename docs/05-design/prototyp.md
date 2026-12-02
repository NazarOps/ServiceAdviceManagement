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
