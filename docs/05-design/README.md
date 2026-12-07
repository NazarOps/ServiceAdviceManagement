# 05 – Design och prototyp

**Status:** Lågupplösta wireframes, en navigerbar Markdown-prototyp och en visuell HTML-prototyp. Designen bygger på kundkraven K1–K19 och mina designbeslut D1–D21 i [kundfrågorna](../02-kundfrågor.md). Prototyperna illustrerar den planerade lösningen och är inte en fungerande applikation.

## Klickbar prototyp

[Öppna den visuella HTML-prototypen](ServiceAdviceManagement-prototype.html).

[Klickbar prototyp – GitHub Pages](https://nazarops.github.io/ServiceAdviceManagement/05-design/ServiceAdviceManagement-prototype.html).

Prototyperna använder navigation mellan fasta tillstånd, utan faktisk inloggning, lagring, API eller behörighetskontroll. Alla uppgifter är påhittade.

HTML-prototypen ska publiceras via GitHub Pages så att läraren kan öppna och klicka igenom huvudflödet för varje roll. Den publika länken läggs till här och i projektets huvudsakliga README efter genomförd publicering.

| Roll | Klickbart huvudflöde |
| --- | --- |
| Analytiker | V1 → V2 → V3 → Sent → V8 → läsa rapport → Closed. |
| Chef | V1 → V4 → V5 → välj tekniker → Assigned. |
| Tekniker | V1 → V6 → Assigned → InProgress → V7 → Reported. |

Rollvalet i prototypen är en navigationshjälp. I applikationen ska servern bestämma rollen från kontot; användaren ska inte kunna välja behörighet i gränssnittet.

## Vyöversikt och spårning

| Vy | Syfte och åtkomst | Use cases | Stories |
| --- | --- | --- | --- |
| V1 | Inloggning för alla roller | UC-1 | US-1.1 |
| V2 | Analytikerns samtliga råd, sortering och mätvärden | UC-3/7 | US-1.3, US-1.8, US-3.3, US-3.10 |
| V3 | Skapa och redigera råd, prioritet, förfallodatum och motortillhörighet | UC-2/10/11 | US-1.2, US-1.4, US-1.6, US-1.7 |
| V4 | Chefens inkorg och motorlista för egen återförsäljare | UC-3 | US-2.1 |
| V5 | Tilldelning och omtilldelning inom egen återförsäljare | UC-3/4 | US-2.1, US-2.2, US-2.3, US-2.5 |
| V6 | Teknikerns egna tilldelade råd och återförsäljarens öppna råd | UC-3/5 | US-2.4 |
| V7 | Återrapportering med separata utfall och manuell arbetstid | UC-6 | US-3.1, US-3.6 |
| V8 | Uppföljning, återkallning, avslut, historik och rapporter inom användarens datagräns | UC-3/7/8/9/10 | US-1.3, US-1.5, US-1.6, US-3.2, US-3.4, US-3.5, US-3.6, US-3.7, US-3.8, US-3.9 |

## Wireframes

Skisserna beskriver innehåll och handlingar. Samtliga åtta wireframes finns direkt i detta dokument. Knappar i kodblock är illustrationer; motsvarande huvudflöden finns i [Markdown-prototypen](prototyp.md) och den [visuella HTML-prototypen](ServiceAdviceManagement-prototype.html).

### V1 – Inloggning

```text
+-------------------------------------------------------+
| ServiceAdviceManagement – utbildningsdemo             |
|                                                       |
| Kontonamn [                                         ] |
| Lösenord  [                                         ] |
|                                                       |
| [Logga in]                                            |
|                                                       |
| Fel: Inloggningen misslyckades.                       |
+-------------------------------------------------------+
```

Lösenord maskeras vid inmatning och får inte exponeras i loggar. Formuläret har synliga etiketter, tangentbordsstöd och generiskt felmeddelande.

### V2 – Analytikerns översikt

```text
+-------------------------------------------------------+
| Alla serviceråd                            [Logga ut] |
|                                                       |
| [Nytt råd]                                            |
|                                                       |
| Råd        Motor         Prioritet  Datum    Status   |
| DEMO-R001  DEMO-ENG-001   High       10 dec   Reported |
| DEMO-R002  DEMO-ENG-002   Medium     14 dec   Sent     |
|                                                       |
| Svarsfrekvens (Must): Ej mätbart                       |
| Träffsäkerhet (Must): Ej mätbart                       |
| Målvärde för svarsfrekvens: 95 %                       |
|                                                       |
| [Sortera efter förfallodatum] (Should)                 |
+-------------------------------------------------------+
```

Analytikern ser samtliga serviceråd, även andra analytikers. Svarsfrekvens och träffsäkerhet är Must. Ett omätbart värde visas som ”Ej mätbart”. Mitt målvärde för svarsfrekvens är 95 %. Sortering efter förfallodatum är Should och åtgärdsgrad är Could.

### V3 – Skapa serviceråd

```text
+-------------------------------------------------------+
| Nytt serviceråd                                       |
|                                                       |
| Demomotor [DEMO-ENG-001                            v] |
| Mottagare: Demoåterförsäljare A (skrivskyddad)          |
|                                                       |
| Rubrik [Kontrollera kylvätska                       ] |
| Typ [Kontroll / Byte / Justering                   v] |
| Prioritet [Låg / Medel / Hög                       v] |
| Förfallodatum [ÅÅÅÅ-MM-DD]                             |
|                                                       |
| Beskrivning [                                      ] |
|             [                                      ] |
|                                                       |
| [Avbryt]                                    [Skicka] |
+-------------------------------------------------------+
```

Rubrik, typ, prioritet, förfallodatum och beskrivning är obligatoriska. Analytikern väljer förfallodatum manuellt. Backend validerar maximalt 14 kalenderdagar för Low, 7 för Medium och 3 för High från Sent.

Tidsfristen är uppfylld om rådet når Reported senast på förfallodatumet. Tilldelning, omtilldelning och start återställer inte tidsfristen.

Fältfel visas vid respektive fält. Analytikern kan inte ange avsändar-id eller välja en mottagare som strider mot motorns koppling.

Redigering av ett Sent-råd före tilldelning och korrigering av motorns återförsäljartillhörighet är Should. Hanteringen av befintliga råd vid ändrad motortillhörighet återstår att besluta.

### V4 – Återförsäljarens inkorg

```text
+-------------------------------------------------------+
| Demoåterförsäljare A – inkorg              [Logga ut] |
|                                                       |
| [Visa återförsäljarens motorer]                       |
|                                                       |
| Råd        Motor         Status     Tekniker          |
| DEMO-R001  DEMO-ENG-001   Sent       Saknas            |
|                                                       |
| [Öppna råd]                                           |
+-------------------------------------------------------+
```

Återförsäljarchefen kan läsa den egna återförsäljarens motorer och serviceråd. Ingen annan återförsäljares råd, användare eller totalsiffror visas.

### V5 – Tilldela tekniker

```text
+-------------------------------------------------------+
| DEMO-R001 | DEMO-ENG-001 | Sent                        |
|                                                       |
| Råd: Kontrollera kylvätskenivån                        |
| Instruktion: dokumentera observationen                 |
|                                                       |
| Tekniker [Tekniker A1                              v] |
|                                                       |
| [Tilldela]                             [Till inkorg] |
|                                                       |
| Kvitto: Tilldelat till Tekniker A1                     |
| Status: Assigned                                      |
+-------------------------------------------------------+
```

Endast aktiva tekniker hos egen återförsäljare är valbara. Vid konflikt visas uppmaning att ladda om.

Omtilldelning före start är Must. Omtilldelning under pågående kontroll är Should. Vid omtilldelning bevaras aktuell status, ursprunglig starttid och tidsfrist.

### V6 – Teknikerns uppdrag

```text
+-------------------------------------------------------+
| Teknikerns uppdrag – Tekniker A1                      |
|                                                       |
| Mina tilldelade råd                                   |
| DEMO-R001 | Assigned | [Öppna]                        |
|                                                       |
| Återförsäljarens öppna råd                             |
| DEMO-R002 | Assigned | [Visa]                         |
|                                                       |
| Motor: DEMO-ENG-001 | Drifttimmar: 1200 (demo)         |
| Instruktion: Kontrollera kylvätskenivån                |
|                                                       |
| [Påbörja kontroll]                                    |
| Efter start: InProgress | [Skriv rapport]             |
+-------------------------------------------------------+
```

Teknikern kan läsa sina tilldelade råd och den egna återförsäljarens öppna råd. Exakt vilka statusar som räknas som öppna återstår att besluta.

Uppdraget kan bara påbörjas av den aktuellt tilldelade teknikern. InProgress är obligatoriskt före rapportering.

Annan faktisk rapportör inom samma återförsäljare är Should. Det förutsätter att rådet har status InProgress och att faktiskt utfört arbete kan säkerställas. Kontrollmetoden återstår att besluta.

Drifttimmarna är ett statiskt demofält, inte telemetri.

### V7 – Återrapportera

```text
+-------------------------------------------------------+
| Rapport för DEMO-R001 | InProgress                    |
|                                                       |
| Fynd [                                             ] |
| Åtgärd [                                           ] |
|                                                       |
| Kontrollutfall [Välj utfall                        v] |
| Åtgärdsutfall [Välj utfall                         v] |
|                                                       |
| Faktisk arbetstid i minuter [                      ] |
| Förklaring vid hinder [                            ] |
|                                                       |
| [Till uppdrag]                      [Skicka rapport] |
|                                                       |
| Vid fel: formuläret behålls, fältfel visas             |
+-------------------------------------------------------+
```

Kontrollutfall (InspectionOutcome) och åtgärdsutfall (ResolutionOutcome) är separata obligatoriska fält.

#### Kontrollutfall

| Kodvärde | Visningsnamn |
| --- | --- |
| Confirmed | Bekräftad avvikelse |
| NotConfirmed | Ingen avvikelse |
| Inconclusive | Kan inte bedömas |
| UnableToPerform | Kunde inte utföra |

#### Åtgärdsutfall

| Kodvärde | Visningsnamn |
| --- | --- |
| Resolved | Åtgärdat |
| PartiallyResolved | Delvis åtgärdat |
| UnableToResolve | Kunde inte åtgärda |
| NotRequired | Åtgärd behövdes inte |
| NotPerformed | Ingen åtgärd utförd |

Teknikern anger faktisk arbetstid manuellt i minuter (WorkDurationMinutes). Systemets tidsstämplar registreras automatiskt.

Förklarande text krävs när kontroll eller åtgärd inte kunde genomföras eller slutföras.

Tillåtna kombinationer av rapportutfall och arbetstidens numeriska gränser återstår att besluta.

Rapportören identifieras genom det inloggade kontot och kan inte väljas manuellt i formuläret.

### V8 – Återrapport och uppföljning

```text
+-------------------------------------------------------+
| DEMO-R001 | Reported                                  |
|                                                       |
| Ursprungligt råd: Kontrollera kylvätskan              |
| Fynd: Nivån var under markeringen (demo)               |
| Åtgärd: Justerad enligt demoinstruktion                |
|                                                       |
| Kontrollutfall: Confirmed                             |
| Åtgärdsutfall: Resolved                               |
| Faktisk arbetstid: 45 minuter (demo)                  |
|                                                       |
| Tilldelad tekniker: Tekniker A1                       |
| Rapporterad av: Tekniker A1                           |
| Rapporttid: UTC                                       |
|                                                       |
| Grundläggande händelsehistorik (Must)                 |
| Skapat | Tilldelat | Rapporterat                      |
| Avslutat: Väntar                                      |
|                                                       |
| [Till översikt]                     [Avsluta råd]     |
+-------------------------------------------------------+
```

Återrapporten är skrivskyddad. Om svar saknas visas ”Rapport saknas” tillsammans med aktuell status, utan påhittade resultat.

Analytikern kan avsluta rådet efter att rapporten har lästs, även om problemet kvarstår. Ett avslutat råd kan inte öppnas igen.

Ett Sent-råd kan återkallas (Must) eller redigeras före tilldelning (Should). Ett återkallat råd får status Cancelled och bevaras i systemet.

Grundläggande händelsehistorik är Must och visar vem som skapade, tilldelade, rapporterade och avslutade rådet samt när respektive händelse inträffade.

Utökad grundhistorik för redigering, omtilldelning, påbörjad kontroll och återkallning är Should. Detaljerad ändringshistorik och kommentarer är Could.

## Gemensamma tillstånd och tillgänglighet

- Listor: laddning, tomt resultat och fel med nytt försök. Detaljer: 404 utan läckande uppgifter.
- Formulär: synliga etiketter, obligatoriska fält, fältfel och bevarad text vid valideringsfel. Skickaknapp spärras medan anrop pågår; servern skyddar ändå mot dubbletter.
- Nätfel vid skrivning: visa att sändningen är osäker och låt användaren kontrollera rådets aktuella tillstånd innan omförsök.
- Status förmedlas med text, inte enbart färg. Fokus och tangentbordsordning ska fungera.
- 401 leder till ny inloggning; 403 visar nekad funktion; 409 visar att uppgiften ändrats och behöver läsas om.
- Svenska etiketter och engelska kodvärden. Neutral formgivning utan företagets logotyp.

## Publicering via GitHub Pages – förberedda instruktioner

1. Committa och pusha den uppdaterade dokumentationen och HTML-prototypen.
2. Öppna repots Settings → Pages.
3. Välj Deploy from a branch.
4. Välj main och /docs som publiceringskälla.
5. Vänta tills publiceringen har slutförts.
6. Öppna den publicerade HTML-prototypen och kontrollera att navigationen fungerar.
7. Lägg till den verifierade publika länken i detta dokument och projektets huvudsakliga README.
8. Klicka personligen igenom huvudflödet för samtliga tre roller.

Publiceringen och den personliga genomgången är ännu inte genomförda.

## Designgranskning före inlämning

- [ ] Jag har provat hela huvudflödet för analytikern.
- [ ] Jag har provat hela huvudflödet för återförsäljarchefen.
- [ ] Jag har provat hela huvudflödet för teknikern.
- [x] Kundens svar om roller, statusar och rapportfält har dokumenterats.
- [ ] Prototypen överensstämmer med kundkraven och mina designbeslut.
- [ ] HTML-prototypen är publicerad via GitHub Pages.
- [ ] Den publika länken fungerar.
- [ ] Alla stories länkar till rätt vy och issue.
