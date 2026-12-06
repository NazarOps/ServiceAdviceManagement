# 05 – Design och prototyp

**Status 2026-12-06:** visuella wireframes och en klickbar HTML-prototyp med nio grundvyer samt två extra tillstånd för teknikern. Förslagen bygger på [A1–A7](../01-företaget.md#bekräftat-och-preliminärt). De är inte ett godkänt kundgränssnitt eller en fungerande applikation. [Till dokumentationsindex](../../README.md).

## Klickbar prototyp

[Hämta den klickbara HTML-prototypen](ServiceAdviceManagement-prototype.html). Ladda ner filen och öppna den i en webbläsare med internetanslutning; visaren hämtas från diagrams.net. Börja på **V01 Inloggning** och välj ett demoflöde. Knapparna länkar mellan fasta skärmtillstånd utan verklig inloggning, lagring eller API. Alla verksamhetsuppgifter är påhittade.

Den tidigare [Markdown-skissen](prototyp.md#v1--inloggning) finns kvar som textunderlag och mål för befintliga storylänkar. HTML-prototypen är det visuella flödesunderlaget. Källans sidlänkar har kontrollerats, men klickflödena har inte verifierats i webbläsare i denna dokumentationskontroll. Lärarens godkännande av formatet är inte dokumenterat.

| Roll | Klickbart huvudflöde |
| --- | --- |
| Analytiker | V01 → V02 Översikt → V03 Skapa serviceråd → V04 Detaljer → Visa exempel på resultat → V09 Resultat. |
| Chef | V01 → V05 Översikt → V06 Tilldela tekniker → Tilldela → V05. |
| Tekniker | V01 → V07 Översikt → Påbörja kontroll → V07b Pågående → Återrapportera → V08 → Skicka återrapport → V07c Rapporterat. |

Flödena visar olika tidpunkter i en statisk demoberättelse. Exempelvis återgår chefens tilldelningsknapp till en fast översikt; den ändrar ingen data. Analytikerns resultat visas genom ett separat exempel, inte genom att teknikerns inskickning sparas mellan rollerna.

Rollvalet i prototypen är en navigationshjälp. I applikationen ska servern bestämma rollen från kontot; användaren ska inte kunna välja behörighet i gränssnittet.

## Vyöversikt och spårning

Dokumentens **V1–V8** behålls för spårning från use cases, stories och issues. HTML-prototypen har egna sidnummer enligt tabellen; exempelvis motsvarar dokumentens V4 sidan V05 i HTML-filen.

| Dokumentets vy | Syfte och åtkomst | Sida i HTML-prototypen | Use cases | Stories |
| --- | --- | --- | --- | --- |
| V1 | Inloggning för alla roller | V01 Inloggning | UC-1 | US-1.1 |
| V2 | Analytikerns egna råd och föreslagna mätvärden | V02 Analytiker – Översikt | UC-3/7 | US-1.3, US-3.3 |
| V3 | Skapa råd för demomotor | V03 Skapa serviceråd | UC-2 | US-1.2, US-1.4 |
| V4 | Chefens inkorg för egen återförsäljare | V05 Återförsäljarchef – Översikt | UC-3 | US-2.1 |
| V5 | Råddetalj och tilldelning hos egen återförsäljare | V06 Tilldela tekniker | UC-3/4 | US-2.1–US-2.3 |
| V6 | Teknikerns egna uppdrag med start och status | V07 Översikt, V07b Pågående, V07c Rapporterat | UC-3/5 | US-2.4 |
| V7 | Rapportformulär för tilldelad tekniker | V08 Återrapportering | UC-6 | US-3.1 |
| V8 | Rådets uppföljning och resultat | V04 Servicerådets detaljer, V09 Analytiker – Resultat | UC-3/7 | US-1.3, US-3.2, US-3.4 |

Tabellen visar kopplingen till planerade stories. Mätvärden, prioritet, omtilldelning och utökad historik är tillägg enligt backloggen och har inte egna klickbara tillstånd i HTML-prototypen.

## Wireframes

De visuella wireframesen finns i [HTML-prototypen](ServiceAdviceManagement-prototype.html). Textskisserna nedan behåller dokumentens V1–V8 och beskriver planerat innehåll och handlingar, inklusive tillägg och feltillstånd. Knappar i kodblock är illustrationer. [Markdown-skissen](prototyp.md) visar ytterligare textexempel.

### V1 – Inloggning

```text
+-----------------------------------------------+
| ServiceAdviceManagement – utbildningsdemo      |
| Kontonamn [                                 ] |
| Lösenord  [                                 ] |
| [Logga in]                                    |
| Fel: Inloggningen misslyckades.                |
+-----------------------------------------------+
```

Kontolösenord visas aldrig i UI eller loggar. Formuläret har synliga etiketter, tangentbordsstöd och generiskt felmeddelande.

### V2 – Analytikerns översikt

```text
+-----------------------------------------------+
| Mina serviceråd                  [Logga ut]   |
| [Nytt råd]                                    |
| Råd        Motor         Status     Öppna     |
| DEMO-R001  DEMO-ENG-001   Reported   [Visa]    |
| DEMO-R002  DEMO-ENG-002   Sent       [Visa]    |
| Statistik (Should): period, antal, andel, tid  |
+-----------------------------------------------+
```

Enbart egna råd. Statistik är ett tillägg; ett omätbart värde ska visas som ”Ej mätbart”.

### V3 – Skapa serviceråd

```text
+-----------------------------------------------+
| Nytt serviceråd                               |
| Demomotor [DEMO-ENG-001                    v]  |
| Mottagare: Demoåterförsäljare A (skrivskyddad)  |
| Rubrik    [Kontrollera kylvätska             ] |
| Instruktion [Beskriv kontrollen...           ] |
| Prioritet [Normal v] (Could)                  |
| [Avbryt]                           [Skicka]   |
+-----------------------------------------------+
```

Fältfel visas vid respektive fält. Analytikern kan inte ange avsändar-id eller välja en mottagare som strider mot motorns koppling.

### V4 – Återförsäljarens inkorg

```text
+-----------------------------------------------+
| Demoåterförsäljare A – inkorg     [Logga ut]   |
| Råd        Motor         Status     Tekniker  |
| DEMO-R001  DEMO-ENG-001   Sent       Saknas    |
| [Öppna råd]                                  |
+-----------------------------------------------+
```

Ingen annan återförsäljares råd, användare eller totalsiffror visas.

### V5 – Tilldela tekniker

```text
+-----------------------------------------------+
| DEMO-R001 | DEMO-ENG-001 | Sent                |
| Råd: Kontrollera kylvätskenivån                |
| Instruktion: dokumentera observationen        |
| Tekniker [Tekniker A1                      v]  |
| [Tilldela]                     [Till inkorg]  |
| Kvitto: Tilldelat till Tekniker A1             |
+-----------------------------------------------+
```

Endast aktiva tekniker hos egen återförsäljare är valbara. Vid konflikt visas uppmaning att ladda om. Omtilldelning före start är Should och får en separat bekräftelse.

### V6 – Teknikerns uppdrag

```text
+-----------------------------------------------+
| Mina uppdrag – Tekniker A1                    |
| DEMO-R001 | Assigned | [Öppna]                |
| Motor: DEMO-ENG-001 | Drifttimmar: 1200 (demo) |
| Instruktion: Kontrollera kylvätskenivån        |
| [Påbörja kontroll]                            |
| Efter start: InProgress | [Skriv rapport]     |
+-----------------------------------------------+
```

Uppdraget kan bara påbörjas av den aktuellt tilldelade teknikern. Drifttimmarna är ett statiskt demofält, inte telemetri.

### V7 – Återrapportera

```text
+-----------------------------------------------+
| Rapport för DEMO-R001                         |
| Fynd    [                                  ] |
| Åtgärd  [                                  ] |
| Utfall  [Confirmed / NotConfirmed /            |
|          UnableToAssess                    v] |
| [Till uppdrag]              [Skicka rapport] |
| Vid fel: formuläret behålls, fältfel visas     |
+-----------------------------------------------+
```

Utfallen visas för användaren som ”Misstanken bekräftad”, ”Misstanken inte bekräftad” och ”Kan inte bedömas”. Förklarande text krävs även när kontrollen inte kunde genomföras.

### V8 – Återrapport och uppföljning

```text
+-----------------------------------------------+
| DEMO-R001 | Reported                          |
| Ursprungligt råd: Kontrollera kylvätskan      |
| Fynd: Nivån var under markeringen (demo)      |
| Åtgärd: Justerad enligt demoinstruktion       |
| Utfall: Misstanken bekräftad                  |
| Rapporterad av Tekniker A1 | Tid: UTC         |
| Händelsehistorik (Could)                      |
| [Till rollens översikt]                       |
+-----------------------------------------------+
```

Återrapporten är skrivskyddad. Om svar saknas visas ”Rapport saknas” tillsammans med aktuell status, utan påhittade resultat.

## Gemensamma tillstånd och tillgänglighet

Följande är planerade krav för appen i Del B. De är inte genomförda tillgänglighets- eller funktionstester av HTML-prototypen.

- Listor: laddning, tomt resultat och fel med nytt försök. Detaljer: 404 utan läckande uppgifter.
- Formulär: synliga etiketter, obligatoriska fält, fältfel och bevarad text vid valideringsfel. Skickaknapp spärras medan anrop pågår; servern skyddar ändå mot dubbletter.
- Nätfel vid skrivning: visa att sändningen är osäker och låt användaren kontrollera rådets aktuella tillstånd innan omförsök.
- Status förmedlas med text, inte enbart färg. Fokus och tangentbordsordning ska fungera.
- 401 leder till ny inloggning; 403 visar nekad funktion; 409 visar att uppgiften ändrats och behöver läsas om.
- Svenska etiketter och engelska kodvärden. Neutral formgivning utan företagets logotyp.

## Designgranskning före inlämning

- [ ] Studenten har provat hela huvudflödet för varje roll.
- [ ] Kunden har bekräftat eller korrigerat roller, statusar och rapportfält.
- [ ] Prototypformatet är accepterat, alternativt finns en verklig delningslänk till en kompletterande prototyp.
- [ ] Alla stories länkar till rätt vy och issue; även tillägg har synlig designmarkering.
