# Säkerhet – plan och kommande genomgång

**Status:** krav- och testunderlag. Ingen app är byggd eller driftsatt och inga säkerhetstester är genomförda. En färdig säkerhetsgenomgång av den egna driftsatta appen krävs för VG. Uppgiftens `docs/sakerhet` motsvaras här av det befintliga filnamnet `docs/säkerhet.md`.

## Spelregler och tillgångar

- Testa endast den egna lösningen och dess demodata. Testa aldrig företagets riktiga system, sidor eller appar.
- Caset är fiktivt och företaget har inte beställt något. Kontakta inte företaget som uppdragstagare och använd inte logotypen i publicerat material.
- Använd inga riktiga personer, kunder, adresser, personnummer, motorserienummer eller verklig motordata. Använd exempelvis `DEMO-ENG-001` och `Demoåterförsäljare A`.
- Skydda konton, tokens, råd, rapporter och organisationsgränser. Håll riktiga hemligheter utanför Git, loggar och videor.

## Risker och föreslagna skydd

| Risk | Skydd som ska byggas | Bevis |
| --- | --- | --- |
| Chef läser annan återförsäljares data | Serverstyrt organisationsfilter i lista, detalj och rapport; 404 för otillgängligt id | MB-1, integrationstest |
| Tekniker startar utan tilldelning, rapporterar utan rätt eller passerar återförsäljargränsen | Skilj legitim läsning av öppna råd från start och rapportering; aktuell tilldelning eller separat Should-regel för faktisk utförare | MB-2; positiv läskontroll |
| Förfalskad roll eller avsändare | Serververifierad autentisering; inga betrodda roll-/avsändarfält från klienten | MB-3, 401/403 |
| Tilldelning över organisationsgräns | Kontroll av både rådets och teknikerns återförsäljare | MB-4, oförändrad databas |
| Dubbletter och omskrivna resultat | Unik rapport per råd, transaktion och versionskontroll; ingen ändrings-/raderingsfunktion | MB-5, 409 |
| Skript i rapporttext | Text-rendering i React, ingen rå HTML-rendering av användarinnehåll | MB-5, webbläsarkontroll |
| Läckta lösenord/tokens | Identity-hashning, HTTPS, kortlivad token i minnet, skyddad konfiguration | Konfigurations- och logggranskning |
| Många inloggningsförsök | Testbart begränsningsskydd som VG-tillägg | Egen issue, dokumenterat 429-beteende |

Behörighetsmatrisen i [teknikplanen](06-teknisk-plan.md#behörighetsmatris) är kontraktet. Dolda knappar räcker inte. Ett nekande ska även bevisas lämna databasen oförändrad.

## Förbereda egen curl-genomgång

Använd enbart den egna publicerade demoadressen. Förbered två återförsäljare, två analytiker och minst två tekniker per återförsäljare. Skaffa testtokens genom den egna inloggningen och håll dem utanför repot. Exemplen nedan är **mallar som inte har körts**. Ersätt miljövariablerna med din egen app och dina påhittade resurser. På Windows används `curl.exe` för att undvika PowerShells curl-alias.

```powershell
# DEMO_BASE_URL = adressen till din egen driftsatta app, utan avslutande /
# DEMO_CHEF_A_TOKEN = testtoken för Chef A; lagra eller checka inte in värdet
# DEMO_ADVICE_B_ID = id för ett påhittat råd hos Demoåterförsäljare B

# Utan autentisering: förväntat 401, ingen skyddad data
curl.exe -i "$env:DEMO_BASE_URL/api/advice"

# Egen inkorg: förväntat 200 och enbart A:s råd
curl.exe -i "$env:DEMO_BASE_URL/api/advice" -H "Authorization: Bearer $env:DEMO_CHEF_A_TOKEN"

# Annan återförsäljares råd: förväntat 404, inget innehåll
curl.exe -i "$env:DEMO_BASE_URL/api/advice/$env:DEMO_ADVICE_B_ID" -H "Authorization: Bearer $env:DEMO_CHEF_A_TOKEN"
```

Utöka med POST-anrop för fel roll (403), nekad start på läsbar kollegas råd (403), främmande råd (404), tilldelning till främmande tekniker (400), dubblettrapport och gammal version (409). Testa både positiv läsning av kollegors öppna råd och att annan rapportör endast tillåts enligt US-3.6. Testa nekade operationer för alla tre roller, manipulerad mottagare, Assigned → Reported, terminala statusar, samt historik-/rapportfilter. Definitionen av öppna statusar och kontrollen av faktiskt utfört arbete behöver beslutas före dessa tester kan färdigställas. Spara inte token i kopierade kommandoutskrifter. Kontrollera både HTTP-svar och att ingen otillåten ändring skett. Testa skripttext separat i webbläsaren; curl bevisar inte hur React renderar text.

## Resultatlogg – fylls efter faktisk körning

| Datum / egen app-URL / version | Scenario | Förväntat | Faktiskt utfall | Fynd / fix / verifiering |
| --- | --- | --- | --- | --- |
| Ej genomfört | MB-1–MB-5 och autentisering | Enligt kontraktet ovan | Ej testat | Inga fynd eller rättningar kan ännu redovisas. |

Efter rättning: länka riktig issue/PR, kör om berört test och notera faktiskt resultat. Maskera hemligheter i underlag. Använd inte formuleringen ”säker” enbart för att några anrop nekades; beskriv vad som faktiskt kontrollerats och vad som återstår.
