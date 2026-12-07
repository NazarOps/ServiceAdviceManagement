# 04 – User stories och acceptanskriterier

**Status 2026-12-07:** uppdaterad lokal backlog enligt Sams svar och mina fastställda beslut. Stories och prioriteringar är godkända av mig. Funktionerna är ännu inte implementerade. Gamla US-, AK- och MB-ID:n bevaras; kriteriernas innehåll uppdateras utan omnumrering. Befintliga issues har uppdaterats och de elva nya stories har fått issue-nummer #47–#57. Projektfält och länkar behöver slutkontrolleras. [Extern ändringslista](07-github-project.md#externa-ändringar-att-godkänna).

## Epics och spårning

E1 [#1](https://github.com/NazarOps/ServiceAdviceManagement/issues/1): Skicka och skydda serviceråd. E2 [#2](https://github.com/NazarOps/ServiceAdviceManagement/issues/2): Fördela och utför kontroll. E3 [#3](https://github.com/NazarOps/ServiceAdviceManagement/issues/3): Återrapport och uppföljning. Alla storlekar är relativa planeringsbedömningar.

| Epic | Story | Priority | Size | Roll | Use case | Vy | Issue |
| --- | --- | --- | --- | --- | --- | --- | --- |
| E1 | [US-1.1 Inloggning](#us-11--inloggning) | Must | M | Alla | [UC-1](03-use-cases.md#uc-1--logga-in) | [V1](05-design/prototyp.md#v1--inloggning) | [#4](https://github.com/NazarOps/ServiceAdviceManagement/issues/4) |
| E1 | [US-1.2 Skicka råd](#us-12--skicka-råd) | Must | M | Analytiker | [UC-2](03-use-cases.md#uc-2--skapa-och-skicka-serviceråd) | [V3](05-design/prototyp.md#v3--nytt-serviceråd) | [#5](https://github.com/NazarOps/ServiceAdviceManagement/issues/5) |
| E1 | [US-1.3 Alla råd och status](#us-13--alla-råd-och-status) | Must | S | Analytiker | [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd) | [V2](05-design/prototyp.md#v2--analytikerns-råd), [V8](05-design/prototyp.md#v8--återrapport) | [#6](https://github.com/NazarOps/ServiceAdviceManagement/issues/6) |
| E1 | [US-1.4 Prioritet och förfallodatum](#us-14--prioritet-och-förfallodatum) | Must | M | Analytiker | [UC-2](03-use-cases.md#uc-2--skapa-och-skicka-serviceråd), [UC-10](03-use-cases.md#uc-10--redigera-serviceråd) | [V3](05-design/prototyp.md#v3--nytt-serviceråd) | [#7](https://github.com/NazarOps/ServiceAdviceManagement/issues/7) |
| E1 | [US-1.5 Återkalla före tilldelning](#us-15--återkalla-före-tilldelning) | Must | S | Analytiker | [UC-9](03-use-cases.md#uc-9--återkalla-serviceråd) | [V8](05-design/prototyp.md#v8--återrapport) | [#47](https://github.com/NazarOps/ServiceAdviceManagement/issues/47) |
| E1 | [US-1.6 Redigera före tilldelning](#us-16--redigera-före-tilldelning) | Should | M | Analytiker | [UC-10](03-use-cases.md#uc-10--redigera-serviceråd) | [V3](05-design/prototyp.md#v3--nytt-serviceråd), [V8](05-design/prototyp.md#v8--återrapport) | [#48](https://github.com/NazarOps/ServiceAdviceManagement/issues/48) |
| E1 | [US-1.7 Korrigera motorns återförsäljare](#us-17--korrigera-motorns-återförsäljare) | Should | M | Analytiker | [UC-11](03-use-cases.md#uc-11--korrigera-motorns-återförsäljartillhörighet) | [V3](05-design/prototyp.md#v3--nytt-serviceråd) | [#49](https://github.com/NazarOps/ServiceAdviceManagement/issues/49) |
| E1 | [US-1.8 Sortera efter förfallodatum](#us-18--sortera-efter-förfallodatum) | Should | S | Analytiker | [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd) | [V2](05-design/prototyp.md#v2--analytikerns-råd) | [#50](https://github.com/NazarOps/ServiceAdviceManagement/issues/50) |
| E2 | [US-2.1 Återförsäljarens motorer och inkorg](#us-21--återförsäljarens-motorer-och-inkorg) | Must | M | Återförsäljarchef | [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd) | [V4](05-design/prototyp.md#v4--chefens-inkorg), [V5](05-design/prototyp.md#v5--tilldelning) | [#8](https://github.com/NazarOps/ServiceAdviceManagement/issues/8) |
| E2 | [US-2.2 Tilldela tekniker](#us-22--tilldela-tekniker) | Must | M | Återförsäljarchef | [UC-4](03-use-cases.md#uc-4--tilldela-eller-omtilldela-tekniker) | [V5](05-design/prototyp.md#v5--tilldelning) | [#9](https://github.com/NazarOps/ServiceAdviceManagement/issues/9) |
| E2 | [US-2.3 Omtilldela före start](#us-23--omtilldela-före-start) | Must | S | Återförsäljarchef | [UC-4](03-use-cases.md#uc-4--tilldela-eller-omtilldela-tekniker) | [V5](05-design/prototyp.md#v5--tilldelning) | [#10](https://github.com/NazarOps/ServiceAdviceManagement/issues/10) |
| E2 | [US-2.4 Läsa tillgängliga råd och påbörja eget](#us-24--läsa-tillgängliga-råd-och-påbörja-eget) | Must | M | Tekniker | [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd), [UC-5](03-use-cases.md#uc-5--påbörja-kontroll) | [V6](05-design/prototyp.md#v6--teknikerns-uppdrag), [V7](05-design/prototyp.md#v7--återrapport) | [#11](https://github.com/NazarOps/ServiceAdviceManagement/issues/11) |
| E2 | [US-2.5 Omtilldela under pågående kontroll](#us-25--omtilldela-under-pågående-kontroll) | Should | M | Återförsäljarchef | [UC-4](03-use-cases.md#uc-4--tilldela-eller-omtilldela-tekniker) | [V5](05-design/prototyp.md#v5--tilldelning) | [#51](https://github.com/NazarOps/ServiceAdviceManagement/issues/51) |
| E3 | [US-3.1 Återrapportera två utfall](#us-31--återrapportera-två-utfall) | Must | L | Tekniker | [UC-6](03-use-cases.md#uc-6--återrapportera-resultat) | [V7](05-design/prototyp.md#v7--återrapport) | [#12](https://github.com/NazarOps/ServiceAdviceManagement/issues/12) |
| E3 | [US-3.2 Läsa alla tillgängliga rapporter](#us-32--läsa-alla-tillgängliga-rapporter) | Must | S | Analytiker | [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V8](05-design/prototyp.md#v8--återrapport) | [#13](https://github.com/NazarOps/ServiceAdviceManagement/issues/13) |
| E3 | [US-3.3 Svarsfrekvens och träffsäkerhet](#us-33--svarsfrekvens-och-träffsäkerhet) | Must | M | Analytiker | [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V2](05-design/prototyp.md#v2--analytikerns-råd) | [#14](https://github.com/NazarOps/ServiceAdviceManagement/issues/14) |
| E3 | [US-3.4 Grundläggande händelsehistorik](#us-34--grundläggande-händelsehistorik) | Must | M | Alla | [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V8](05-design/prototyp.md#v8--återrapport) | [#15](https://github.com/NazarOps/ServiceAdviceManagement/issues/15) |
| E3 | [US-3.5 Avsluta serviceråd](#us-35--avsluta-serviceråd) | Must | S | Analytiker | [UC-8](03-use-cases.md#uc-8--avsluta-serviceråd) | [V8](05-design/prototyp.md#v8--återrapport) | [#52](https://github.com/NazarOps/ServiceAdviceManagement/issues/52) |
| E3 | [US-3.6 Annan faktisk rapportör](#us-36--annan-faktisk-rapportör) | Should | M | Tekniker | [UC-6](03-use-cases.md#uc-6--återrapportera-resultat) | [V7](05-design/prototyp.md#v7--återrapport), [V8](05-design/prototyp.md#v8--återrapport) | [#53](https://github.com/NazarOps/ServiceAdviceManagement/issues/53) |
| E3 | [US-3.7 Utökad grundhistorik](#us-37--utökad-grundhistorik) | Should | S | Alla | [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V8](05-design/prototyp.md#v8--återrapport) | [#54](https://github.com/NazarOps/ServiceAdviceManagement/issues/54) |
| E3 | [US-3.8 Detaljerad ändringshistorik](#us-38--detaljerad-ändringshistorik) | Could | M | Alla | [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V8](05-design/prototyp.md#v8--återrapport) | [#55](https://github.com/NazarOps/ServiceAdviceManagement/issues/55) |
| E3 | [US-3.9 Kommentarer inom råd](#us-39--kommentarer-inom-råd) | Could | M | Alla | [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd), [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V8](05-design/prototyp.md#v8--återrapport) | [#56](https://github.com/NazarOps/ServiceAdviceManagement/issues/56) |
| E3 | [US-3.10 Åtgärdsgrad](#us-310--åtgärdsgrad) | Could | S | Analytiker | [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat) | [V2](05-design/prototyp.md#v2--analytikerns-råd) | [#57](https://github.com/NazarOps/ServiceAdviceManagement/issues/57) |

De 14 Must-stories löser hela kedjan inklusive återkallning, avslut, mätvärden och grundhistorik. Must-/Should-delarna i omtilldelning, rapportör och historik ligger i separata stories. Öppna beslut i [02](02-kundfrågor.md#återstående-verksamhetsfrågor) är beroenden för berörda kriterier, inte bevis på att kriterierna är uppfyllda.

### Nya kriterie-ID:n i uppdateringen

Samtliga 43 tidigare AK-/MB-ID:n är kvar med uppdaterad ordalydelse. Vid föregående uppdatering fanns 59 AK och 10 MB-kriterier; nu finns 62 AK och 10 MB-kriterier. Tabellen nedan visar de 25 AK och ett MB-kriterium som tillkom då. I denna synkronisering tillkommer dessutom AK-1.4.4 (tidsfrist utan återställning och Reported som målhändelse), AK-3.1.8 (manuell faktisk arbetstid) och AK-3.3.5 (målvärdet 95 %).

| Berörd story / missbruksberättelse | Nya kriterier | Innehåll |
| --- | --- | --- |
| US-1.2 | AK-1.2.4 | Ingen mottagare som strider mot motorregistreringen |
| US-1.4 | AK-1.4.3 | Datumvalidering med beslutade tidsregler |
| US-1.5 | AK-1.5.1–2 | Återkallning före tilldelning, bevarat råd och nekande efter tilldelning |
| US-1.6 | AK-1.6.1–2 | Redigering i Sent och samtidighetskontroll |
| US-1.7 | AK-1.7.1–2 | Korrigerad motortillhörighet och uttryckligt beroende för befintliga råd |
| US-1.8 | AK-1.8.1 | Sortering efter förfallodatum |
| US-2.4 | AK-2.4.4 | Läsrätt till kollegas råd ger inte starträtt |
| US-2.5 | AK-2.5.1–2 | Omtilldelning bevarar InProgress/starttid och nekas i terminala statusar |
| US-3.1 | AK-3.1.5–7 | Bekräftat men olöst fel, förbjuden rapport utan start och förklaring vid hinder |
| US-3.3 | AK-3.3.4 | Closed och UnableToPerform räknas som svar; åtgärdsresultat påverkar inte träffsäkerhet |
| US-3.5 | AK-3.5.1–3 | Avslut efter läsning även vid olöst problem, ingen återöppning |
| US-3.6 | AK-3.6.1–2 | Faktisk annan rapportör och nekande utanför dess villkor |
| US-3.7 | AK-3.7.1 | Utökade grundhändelser |
| US-3.8 | AK-3.8.1 | Tidigare/nya fältvärden |
| US-3.9 | AK-3.9.1 | Kommentarer inom samma resursåtkomst |
| US-3.10 | AK-3.10.1 | Åtgärdsgrad och Ej mätbart |
| MB-2 | MB-2.3 | Ingen teknikeråtkomst över återförsäljargränsen |

## E1 – Skicka och skydda serviceråd

### US-1.1 – Inloggning

**Must · M · [#4](https://github.com/NazarOps/ServiceAdviceManagement/issues/4).** Spårning: [UC-1](03-use-cases.md#uc-1--logga-in); [V1](05-design/prototyp.md#v1--inloggning); K1; D18.

Som användare vill jag logga in med mitt förberedda demokonto så att jag når funktioner för min enda roll.

- [ ] **AK-1.1.1** **Givet** ett giltigt aktivt demokonto, **När** jag loggar in, **Så** fastställer servern identitet, exakt en roll och eventuell återförsäljare och visar rätt vy.
- [ ] **AK-1.1.2** **Givet** ogiltiga uppgifter, **När** jag loggar in, **Så** visas ett generiskt fel och ingen autentisering skapas.
- [ ] **AK-1.1.3** **Givet** saknad eller utgången autentisering, **När** ett skyddat API anropas, **Så** returneras 401 utan skyddad data.

### US-1.2 – Skicka råd

**Must · M · [#5](https://github.com/NazarOps/ServiceAdviceManagement/issues/5).** Spårning: [UC-2](03-use-cases.md#uc-2--skapa-och-skicka-serviceråd); [V3](05-design/prototyp.md#v3--nytt-serviceråd); K2, K5–K7, K9–K10, K17; D3, D5, D8, D15, D18.

Som analytiker vill jag skapa och skicka ett fullständigt råd för en demomotor så att rätt återförsäljare kan hantera det.

- [ ] **AK-1.2.1** **Givet** en registrerad demomotor och fullständiga fält, **När** jag skickar, **Så** sparas motor, separat rubrik, typ, prioritet, förfallodatum, beskrivning, AnalystId, automatiskt härledd mottagare, Sent och serverns UTC-tid.
- [ ] **AK-1.2.2** **Givet** saknad rubrik/beskrivning, okänd typ eller ogiltig motor, **När** jag skickar, **Så** nekas begäran och inget råd skapas.
- [ ] **AK-1.2.3** **Givet** ett skickat råd, **När** mottagarens chef öppnar inkorgen, **Så** finns rådet där.
- [ ] **AK-1.2.4** **Givet** manipulerad mottagare, **När** jag försöker välja annan återförsäljare än motorns registrerade, **Så** nekas avvikande mottagarval på servern.

### US-1.3 – Alla råd och status

**Must · S · [#6](https://github.com/NazarOps/ServiceAdviceManagement/issues/6).** Spårning: [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd); [V2](05-design/prototyp.md#v2--analytikerns-råd), [V8](05-design/prototyp.md#v8--återrapport); K2; D18.

Som analytiker vill jag se samtliga serviceråd och deras status så att jag kan följa hela återkopplingsflödet.

- [ ] **AK-1.3.1** **Givet** råd från två analytiker, **När** jag listar råden, **Så** visas bådas råd inom analytikerns globala läsåtkomst.
- [ ] **AK-1.3.2** **Givet** ett råd skapat av valfri analytiker, **När** jag öppnar det, **Så** visas motor, rubrik, typ, prioritet, förfallodatum, beskrivning, mottagare, tilldelning, status och relevanta tider.
- [ ] **AK-1.3.3** **Givet** laddning, tom lista eller nätfel, **När** listvyn visas, **Så** visas motsvarande tillstånd med nytt försök vid fel.

### US-1.4 – Prioritet och förfallodatum

**Must · M · [#7](https://github.com/NazarOps/ServiceAdviceManagement/issues/7).** Spårning: [UC-2](03-use-cases.md#uc-2--skapa-och-skicka-serviceråd), [UC-10](03-use-cases.md#uc-10--redigera-serviceråd); [V3](05-design/prototyp.md#v3--nytt-serviceråd); K9–K10; D8, D15.

Som analytiker vill jag ange prioritet och förfallodatum så att rådet följer beslutade tidsgränser.

- [ ] **AK-1.4.1** **Givet** ett nytt eller redigerbart råd, **När** jag anger Low, Medium eller High och ett manuellt förfallodatum, **Så** sparas och visas båda obligatoriska värdena.
- [ ] **AK-1.4.2** **Givet** saknad prioritet/datum eller okänt prioritetsvärde, **När** jag skickar, **Så** returneras 400 utan att ett standardvärde sätts eller ett nytt råd skapas.
- [ ] **AK-1.4.3** **Givet** Low 14, Medium 7 eller High 3 kalenderdagar från Sent, **När** manuellt förfallodatum överskrider vald prioritets gräns, **Så** nekar backend med fältfel utan att spara rådet.
- [ ] **AK-1.4.4** **Givet** ett skickat råd med förfallodatum, **När** det tilldelas, omtilldelas eller påbörjas, **Så** behålls tidsfristens startpunkt Sent och förfallodatumet. Tidsfristen är uppfylld om rådet når Reported senast på förfallodatumet, oberoende av när det når Closed.

### US-1.5 – Återkalla före tilldelning

**Must · S · [#47](https://github.com/NazarOps/ServiceAdviceManagement/issues/47).** Spårning: [UC-9](03-use-cases.md#uc-9--återkalla-serviceråd); [V8](05-design/prototyp.md#v8--återrapport); K15–K16; D12.

Som analytiker vill jag återkalla ett ännu otilldelat råd så att det inte går vidare till kontroll.

- [ ] **AK-1.5.1** **Givet** ett Sent-råd, **När** jag återkallar, **Så** sparas Cancelled med återkallningstid och rådet bevaras i databasen.
- [ ] **AK-1.5.2** **Givet** ett redan tilldelat eller terminalt råd, **När** jag återkallar, **Så** nekas begäran med 409 utan ändring.

### US-1.6 – Redigera före tilldelning

**Should · M · [#48](https://github.com/NazarOps/ServiceAdviceManagement/issues/48).** Spårning: [UC-10](03-use-cases.md#uc-10--redigera-serviceråd); [V3](05-design/prototyp.md#v3--nytt-serviceråd), [V8](05-design/prototyp.md#v8--återrapport); K5–K6, K9–K10; D8, D11, D15.

Som analytiker vill jag redigera ett råd före tilldelning så att instruktionen kan rättas.

Öppet beroende O17: exakt vilka fält som får ändras och hur ändring av prioritet/förfallodatum hanteras behöver preciseras. Ingen ny sådan policy beslutas i denna story.

- [ ] **AK-1.6.1** **Givet** ett Sent-råd, **När** jag redigerar rådets innehåll, **Så** valideras samma fält och tidsregler som vid skapande, status förblir Sent och serverstyrda fält kan inte skrivas över.
- [ ] **AK-1.6.2** **Givet** rådet tilldelats eller versionen ändrats, **När** jag sparar, **Så** returneras 409 utan att andras ändringar skrivs över.

### US-1.7 – Korrigera motorns återförsäljare

**Should · M · [#49](https://github.com/NazarOps/ServiceAdviceManagement/issues/49).** Spårning: [UC-11](03-use-cases.md#uc-11--korrigera-motorns-återförsäljartillhörighet); [V3](05-design/prototyp.md#v3--nytt-serviceråd); K7; D5–D6.

Som analytiker vill jag korrigera motorns registrerade återförsäljare så att nya råd når rätt mottagare.

- [ ] **AK-1.7.1** **Givet** en motor och ett beslutat sätt att hantera dess befintliga råd, **När** jag korrigerar återförsäljaren, **Så** har motorn fortfarande exakt en registrerad återförsäljare och nya råd får den automatiska mottagaren.
- [ ] **AK-1.7.2** **Givet** fel roll, okänd återförsäljare eller versionskonflikt, **När** jag korrigerar, **Så** nekas operationen utan partiell flytt; funktionen färdigställs först efter verksamhetsbeslut om befintliga råd.

### US-1.8 – Sortera efter förfallodatum

**Should · S · [#50](https://github.com/NazarOps/ServiceAdviceManagement/issues/50).** Spårning: [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd); [V2](05-design/prototyp.md#v2--analytikerns-råd); K10; D8.

Som analytiker vill jag sortera råden efter förfallodatum så att jag kan se vilka som förfaller först.

- [ ] **AK-1.8.1** **Givet** en tillgänglig rådslista, **När** jag sorterar efter förfallodatum, **Så** visas råd i vald datumordning utan ändrad dataåtkomst.

## E2 – Fördela och utför kontroll

### US-2.1 – Återförsäljarens motorer och inkorg

**Must · M · [#8](https://github.com/NazarOps/ServiceAdviceManagement/issues/8).** Spårning: [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd); [V4](05-design/prototyp.md#v4--chefens-inkorg), [V5](05-design/prototyp.md#v5--tilldelning); K3; D18.

Som återförsäljarchef vill jag läsa min återförsäljares motorer och råd så att jag kan planera arbetet.

- [ ] **AK-2.1.1** **Givet** motorer och råd hos två återförsäljare, **När** jag öppnar listorna, **Så** visas endast min återförsäljares data.
- [ ] **AK-2.1.2** **Givet** ett eget otilldelat råd, **När** jag öppnar det, **Så** visas rådets information och att tekniker saknas.
- [ ] **AK-2.1.3** **Givet** tom inkorg eller API-fel, **När** vyn visas, **Så** visas tomläge respektive fel med nytt försök.

### US-2.2 – Tilldela tekniker

**Must · M · [#9](https://github.com/NazarOps/ServiceAdviceManagement/issues/9).** Spårning: [UC-4](03-use-cases.md#uc-4--tilldela-eller-omtilldela-tekniker); [V5](05-design/prototyp.md#v5--tilldelning); K3, K7, K11, K17; D4, D13, D18.

Som chef vill jag tilldela ett råd till en aktiv tekniker hos min återförsäljare så att ansvaret blir tydligt.

- [ ] **AK-2.2.1** **Givet** eget Sent-råd och aktiv egen tekniker, **När** jag tilldelar, **Så** sparas tekniker, tilldelningstid, Assigned och grundhändelse atomärt.
- [ ] **AK-2.2.2** **Givet** främmande eller inaktiv tekniker, **När** jag manipulerar anropet, **Så** nekas det utan ändring.
- [ ] **AK-2.2.3** **Givet** ändrat råd sedan läsning, **När** jag skickar gammal version, **Så** returneras 409 och vyn ber om omladdning.

### US-2.3 – Omtilldela före start

**Must · S · [#10](https://github.com/NazarOps/ServiceAdviceManagement/issues/10).** Spårning: [UC-4](03-use-cases.md#uc-4--tilldela-eller-omtilldela-tekniker); [V5](05-design/prototyp.md#v5--tilldelning); K11; D9, D15.

Som chef vill jag byta tekniker före start så att frånvaro kan hanteras.

- [ ] **AK-2.3.1** **Givet** eget Assigned-råd, **När** jag väljer annan aktiv egen tekniker, **Så** ändras tilldelningen, status förblir Assigned och starträtten övergår till den nya teknikern; läsåtkomst följer separat policyn för öppna råd.
- [ ] **AK-2.3.2** **Givet** Reported, Closed eller Cancelled, **När** jag försöker omtilldela, **Så** returneras 409 utan ändring; InProgress hanteras separat i US-2.5.

### US-2.4 – Läsa tillgängliga råd och påbörja eget

**Must · M · [#11](https://github.com/NazarOps/ServiceAdviceManagement/issues/11).** Spårning: [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd), [UC-5](03-use-cases.md#uc-5--påbörja-kontroll); [V6](05-design/prototyp.md#v6--teknikerns-uppdrag), [V7](05-design/prototyp.md#v7--återrapport); K4, K8; D7, D15, D18.

Som tekniker vill jag läsa egna tilldelade råd och min återförsäljares öppna råd samt påbörja egna uppdrag så att jag kan hantera arbetet.

- [ ] **AK-2.4.1** **Givet** råd till flera tekniker och återförsäljare, **När** jag listar tillgängliga råd, **Så** visas egna aktuella tilldelningar samt egen återförsäljares öppna råd enligt kommande statusdefinition, utan främmande återförsäljares data.
- [ ] **AK-2.4.2** **Givet** eget Assigned-råd, **När** jag väljer Påbörja, **Så** sparas obligatoriskt InProgress och ursprunglig starttid innan rapportering kan ske.
- [ ] **AK-2.4.3** **Givet** fel status eller gammal version, **När** jag försöker starta, **Så** returneras 409 utan ny starttid.
- [ ] **AK-2.4.4** **Givet** en kollegas läsbara öppna råd, **När** jag försöker påbörja det, **Så** nekas ändringen på servern; läsbehörighet ger inte starträtt.

### US-2.5 – Omtilldela under pågående kontroll

**Should · M · [#51](https://github.com/NazarOps/ServiceAdviceManagement/issues/51).** Spårning: [UC-4](03-use-cases.md#uc-4--tilldela-eller-omtilldela-tekniker); [V5](05-design/prototyp.md#v5--tilldelning); K11; D9, D15.

Som chef vill jag byta tekniker under pågående hantering så att arbetet kan fortsätta.

- [ ] **AK-2.5.1** **Givet** eget InProgress-råd och annan aktiv egen tekniker, **När** jag omtilldelar, **Så** byts tilldelningen medan InProgress och ursprunglig StartedAtUtc bevaras; ingen ny start krävs.
- [ ] **AK-2.5.2** **Givet** Reported, Closed, Cancelled eller gammal version, **När** jag omtilldelar, **Så** returneras 409 utan ändring.

## E3 – Återrapport och uppföljning

### US-3.1 – Återrapportera två utfall

**Must · L · [#12](https://github.com/NazarOps/ServiceAdviceManagement/issues/12).** Spårning: [UC-6](03-use-cases.md#uc-6--återrapportera-resultat); [V7](05-design/prototyp.md#v7--återrapport); K12–K13, K17; D7, D10, D16, D19–D20.

Som tekniker vill jag rapportera kontrollutfall och åtgärdsresultat separat med fynd, åtgärder och faktisk arbetstid i minuter så att analytikern får ett användbart svar.

- [ ] **AK-3.1.1** **Givet** eget InProgress-råd utan rapport, **När** jag lämnar giltig rapport, **Så** sparas exakt en ServiceReport med ReportedById, båda obligatoriska utfallen, Findings, ActionsTaken, manuellt angiven WorkDurationMinutes och automatisk ReportedAtUtc samt status Reported i samma transaktion.
- [ ] **AK-3.1.2** **Givet** saknade obligatoriska uppgifter eller okänt enum-värde, **När** jag skickar, **Så** visas fältfel och rådet förblir InProgress.
- [ ] **AK-3.1.3** **Givet** kontrollen inte kunde genomföras, **När** jag väljer UnableToPerform och NotPerformed samt förklarar hindret, **Så** sparas återkoppling utan bekräftad avvikelse; Inconclusive används separat när utförd kontroll inte gav entydigt resultat.
- [ ] **AK-3.1.4** **Givet** en redan sparad rapport, **När** jag skickar igen eller försöker ändra den, **Så** skapas ingen dubblett och originalet bevaras.
- [ ] **AK-3.1.5** **Givet** bekräftat fel som inte kunde repareras, **När** jag anger Confirmed och UnableToResolve med fynd, åtgärdsbeskrivning och förklaring, **Så** sparas rapporten som Reported utan att påstå att felet lösts.
- [ ] **AK-3.1.6** **Givet** Assigned utan start, **När** jag försöker rapportera, **Så** returneras 409 utan rapport eller statusändring.
- [ ] **AK-3.1.7** **Givet** ej genomförd/slutförd kontroll eller åtgärd, **När** förklaring saknas, **Så** nekas rapporten; slutliga kombinationsregler per typ återstår att besluta.

- [ ] **AK-3.1.8** **Givet** utfört arbete på ett InProgress-råd, **När** jag återrapporterar, **Så** anger jag faktisk arbetstid manuellt i WorkDurationMinutes medan servern sätter ReportedAtUtc; arbetstid härleds inte från skillnaden mellan start- och rapporttid.

### US-3.2 – Läsa alla tillgängliga rapporter

**Must · S · [#13](https://github.com/NazarOps/ServiceAdviceManagement/issues/13).** Spårning: [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat); [V8](05-design/prototyp.md#v8--återrapport); K2, K13–K14; D2, D10, D16.

Som analytiker vill jag läsa rapporter på samtliga råd så att jag kan jämföra misstanken med fynd och åtgärdsresultat.

- [ ] **AK-3.2.1** **Givet** ett rapporterat råd från valfri analytiker, **När** jag öppnar resultatet, **Så** visas ursprungsråd, InspectionOutcome, ResolutionOutcome, fynd, åtgärder, förklaring, WorkDurationMinutes och automatisk rapporttid samt rapportör; separat visning av annan faktisk rapportör mot tilldelad tekniker hör till Should US-3.6.
- [ ] **AK-3.2.2** **Givet** ett obesvarat råd, **När** jag öppnar resultatdelen, **Så** visas Rapport saknas utan fabricerat innehåll.
- [ ] **AK-3.2.3** **Givet** en rapport på en annan analytikers råd, **När** jag anropar rapportadressen direkt som analytiker, **Så** tillåts läsning; andra rollers dataavgränsning gäller separat.

### US-3.3 – Svarsfrekvens och träffsäkerhet

**Must · M · [#14](https://github.com/NazarOps/ServiceAdviceManagement/issues/14).** Spårning: [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat); [V2](05-design/prototyp.md#v2--analytikerns-råd); K18–K19; D14, D17, D21.

Som analytiker vill jag se svarsfrekvens och träffsäkerhet för samtliga råd så att jag kan följa återkoppling och andelen bekräftade misstankar.

- [ ] **AK-3.3.1** **Givet** ett underlag för alla analytiker enligt beslutad period och återkallningsregel, **När** måtten hämtas, **Så** visas återrapporterade/skickade × 100 samt Confirmed/återrapporterade × 100, med alla kontrollutfall i nämnaren för träffsäkerhet.
- [ ] **AK-3.3.2** **Givet** ogiltig eller tom nämnare, **När** måttet visas, **Så** står Ej mätbart; giltig nämnare och noll täljare ger 0 procent.
- [ ] **AK-3.3.3** **Givet** ett faktiskt reproducerbart demounderlag i byggd app, **När** måtten verifieras, **Så** redovisas dataset och faktiskt resultat i README utan påstående om verklig motordiagnostik.
- [ ] **AK-3.3.4** **Givet** Closed-råd med rapport och UnableToPerform-rapporter, **När** underlaget beräknas, **Så** räknas dessa som återrapporterade; ResolutionOutcome påverkar inte träffsäkerheten.

- [ ] **AK-3.3.5** **Givet** uppföljning av svarsfrekvens, **När** framgångskriteriet visas eller dokumenteras, **Så** anges mitt målvärde 95 % åtskilt från faktiskt uppmätt värde och från kundens ord nästan alla.

### US-3.4 – Grundläggande händelsehistorik

**Must · M · [#15](https://github.com/NazarOps/ServiceAdviceManagement/issues/15).** Spårning: [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat); [V8](05-design/prototyp.md#v8--återrapport); K17; D13.

Som behörig användare vill jag se grundhändelser så att jag kan följa vem som skapade, tilldelade, rapporterade och avslutade rådet.

- [ ] **AK-3.4.1** **Givet** ett råd, **När** det skapas, tilldelas, rapporteras eller avslutas, **Så** sparas händelse, ansvarig användare och UTC-tid i samma transaktion som operationen.
- [ ] **AK-3.4.2** **Givet** åtkomst till rådet, **När** jag öppnar historiken, **Så** visas händelser i tidsordning; utan resursåtkomst returneras 404.

### US-3.5 – Avsluta serviceråd

**Must · S · [#52](https://github.com/NazarOps/ServiceAdviceManagement/issues/52).** Spårning: [UC-8](03-use-cases.md#uc-8--avsluta-serviceråd); [V8](05-design/prototyp.md#v8--återrapport); K14, K16–K17; D18.

Som analytiker vill jag läsa och avsluta ett rapporterat råd så att ärendet är färdighanterat.

- [ ] **AK-3.5.1** **Givet** ett Reported-råd vars rapport jag läst, **När** jag avslutar, **Så** sparas Closed, avslutande analytiker, UTC-tid och grundhändelse utan separat godkännandeprocess.
- [ ] **AK-3.5.2** **Givet** Confirmed och UnableToResolve, **När** jag avslutar efter läsning, **Så** kan rådet bli Closed trots kvarstående motorproblem och rapporten bevaras.
- [ ] **AK-3.5.3** **Givet** Closed eller annan status än Reported, **När** jag försöker återöppna eller avsluta på nytt, **Så** nekas otillåten övergång och nytt behov hanteras med nytt råd.

### US-3.6 – Annan faktisk rapportör

**Should · M · [#53](https://github.com/NazarOps/ServiceAdviceManagement/issues/53).** Spårning: [UC-6](03-use-cases.md#uc-6--återrapportera-resultat); [V7](05-design/prototyp.md#v7--återrapport), [V8](05-design/prototyp.md#v8--återrapport); K4, K13; D1–D2, D16.

Som tekniker vill jag rapportera ett pågående råd som en kollega tilldelats när jag faktiskt har utfört arbetet så att återkopplingen blir korrekt.

- [ ] **AK-3.6.1** **Givet** InProgress inom egen återförsäljare och att faktiskt utfört arbete kan säkerställas enligt kommande beslut, **När** jag rapporterar, **Så** sparas mitt autentiserade id som ReportedById och kollegan kvarstår som AssignedTechnicianId.
- [ ] **AK-3.6.2** **Givet** annat återförsäljarområde eller att villkoret om faktiskt arbete inte uppfylls, **När** jag rapporterar, **Så** nekas ändringen; klienten får inte välja godtycklig rapportör.

### US-3.7 – Utökad grundhistorik

**Should · S · [#54](https://github.com/NazarOps/ServiceAdviceManagement/issues/54).** Spårning: [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat); [V8](05-design/prototyp.md#v8--återrapport); K17; D13.

Som behörig användare vill jag se fler grundhändelser så att även ändringar i hanteringen går att följa.

- [ ] **AK-3.7.1** **Givet** åtkomligt råd och genomförd redigering, omtilldelning, start eller återkallning, **När** historiken läses, **Så** visas respektive händelse med användare och UTC-tid; sparande sker med operationen.

### US-3.8 – Detaljerad ändringshistorik

**Could · M · [#55](https://github.com/NazarOps/ServiceAdviceManagement/issues/55).** Spårning: [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat); [V8](05-design/prototyp.md#v8--återrapport); K17; D13.

Som behörig användare vill jag se tidigare och nya fältvärden så att en ändring kan förstås.

- [ ] **AK-3.8.1** **Givet** en tillåten fältändring, **När** den detaljerade historiken visas, **Så** syns tidigare och nytt värde inom samma resursåtkomst som rådet.

### US-3.9 – Kommentarer inom råd

**Could · M · [#56](https://github.com/NazarOps/ServiceAdviceManagement/issues/56).** Spårning: [UC-3](03-use-cases.md#uc-3--lista-och-läsa-tillgängliga-råd), [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat); [V8](05-design/prototyp.md#v8--återrapport); —; Mitt Could-scope.

Som behörig användare vill jag kommentera inom ett serviceråd så att information kan knytas till ärendet.

- [ ] **AK-3.9.1** **Givet** åtkomst till rådet och tillägget införts, **När** jag skriver eller läser en kommentar, **Så** hålls kommentaren inom samma dataavgränsning; detaljerat kommentarskontrakt återstår innan implementation.

### US-3.10 – Åtgärdsgrad

**Could · S · [#57](https://github.com/NazarOps/ServiceAdviceManagement/issues/57).** Spårning: [UC-7](03-use-cases.md#uc-7--följa-upp-och-läsa-resultat); [V2](05-design/prototyp.md#v2--analytikerns-råd); —; D21.

Som analytiker vill jag se åtgärdsgrad så att jag kan följa hur stor del av bekräftade problem som helt åtgärdats.

- [ ] **AK-3.10.1** **Givet** rapporter i beslutat underlag, **När** åtgärdsgraden visas, **Så** beräknas Confirmed och Resolved / alla Confirmed × 100; noll bekräftade ger Ej mätbart.

## Missbruksberättelser – etikett `security`

Alla fem är Must. Nekande får inte ändra databasen. Teknikerns legitima läsning av egen återförsäljares öppna råd är ett positivt fall, inte missbruk.

### MB-1 – Läsa en annan återförsäljares råd

**Must · [#16](https://github.com/NazarOps/ServiceAdviceManagement/issues/16).** Som chef eller tekniker försöker jag läsa data hos en annan återförsäljare. Spårning: UC-3/7, V4–V8, E2, K3–K4, D18.

- [ ] **MB-1.1** **Givet** chef eller tekniker hos A och råd hos B, **När** A begär detalj, rapport eller historik, **Så** returneras 404 utan innehåll.
- [ ] **MB-1.2** **Givet** manipulerad listfråga, **När** A begär B:s data, **Så** läcker inga B-poster eller B:s totalsiffror.

### MB-2 – Otillåten start eller rapportering

**Must · [#17](https://github.com/NazarOps/ServiceAdviceManagement/issues/17).** Som tekniker försöker jag ändra råd utan rätt till just operationen. Spårning: UC-3/5/6, V6/V7, E3, K4, D1, D7, D18.

- [ ] **MB-2.1** **Givet** ett läsbart öppet råd till en kollega inom egen återförsäljare, **När** jag försöker starta det, **Så** nekas ändringen även om läsning är tillåten; rapportering kan endast tillåtas enligt US-3.6.
- [ ] **MB-2.2** **Givet** omtilldelat råd, **När** tidigare tekniker använder gammal version för start eller rapport, **Så** avvisas den gamla skrivningen; läsning följer policyn för öppna råd och rapportering kräver US-3.6 om annan tekniker är tilldelad.
- [ ] **MB-2.3** **Givet** råd hos annan återförsäljare, **När** jag läser eller ändrar det, **Så** returneras 404 utan databasändring.

### MB-3 – Manipulera roll eller avsändare

**Must · [#18](https://github.com/NazarOps/ServiceAdviceManagement/issues/18).** Som tekniker försöker jag utge mig för att vara analytiker. Spårning: UC-1/2/8/9/10/11, V1/V3/V8, E1, K1–K2, D18.

- [ ] **MB-3.1** **Givet** teknikerautentisering, **När** jag skapar råd med falsk role eller createdBy, **Så** returneras 403 och inget råd skapas.
- [ ] **MB-3.2** **Givet** förfalskad eller saknad autentisering, **När** jag anropar API:t, **Så** returneras 401; identitet hämtas aldrig från formuläret.

### MB-4 – Tilldela över organisationsgränsen

**Must · [#19](https://github.com/NazarOps/ServiceAdviceManagement/issues/19).** Som chef försöker jag koppla mitt råd till en främmande tekniker. Spårning: UC-4, V5, E2, K3, K7, K11, D4, D9, D18.

- [ ] **MB-4.1** **Givet** eget råd och främmande eller inaktiv tekniker, **När** jag tilldelar eller omtilldelar, **Så** returneras 400 utan uppgiftsläcka eller ändring.

### MB-5 – Skriva över rapport eller injicera skript

**Must · [#20](https://github.com/NazarOps/ServiceAdviceManagement/issues/20).** Som användare försöker jag ändra historiskt resultat eller köra skript via rapporttext. Spårning: UC-6/7/8, V7/V8, E3, D10, D19.

- [ ] **MB-5.1** **Givet** sparad rapport, **När** jag skickar ny rapport för samma råd, **Så** returneras 409 och originalet bevaras; ingen rapportändrings- eller raderingsoperation erbjuds.
- [ ] **MB-5.2** **Givet** HTML eller skript i ett tillåtet textfält, **När** behörig användare läser rapporten, **Så** renderas innehållet som text utan exekvering.
