# Säkerhet – plan och kommande genomgång

**Status:** lokalt API och React har byggts och automatiska säkerhetsrelaterade tester har körts enligt resultatet nedan. Ingen publik drift eller egen curl-genomgång mot drift är verifierad. En färdig säkerhetsgenomgång av den egna driftsatta appen krävs för VG. Uppgiftens `docs/sakerhet` motsvaras här av det befintliga filnamnet `docs/säkerhet.md`.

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
| Publik drift/curl, ej genomfört | MB-1–MB-5 och autentisering mot egen driftadress | Enligt kontraktet ovan | Ej testat i drift | Lokal verifiering redovisas separat nedan. |

Efter rättning: länka riktig issue/PR, kör om berört test och notera faktiskt resultat. Maskera hemligheter i underlag. Använd inte formuleringen ”säker” enbart för att några anrop nekades; beskriv vad som faktiskt kontrollerats och vad som återstår.

## Faktiska lokala kontroller 2026-12-12 (#27, #26)

30 enhetstestfall, 24 WebApplicationFactory-integrationstestfall och två Chromium-tester passerade mot den egna koden med påhittad data. Integrationstesterna använde SQLite i minnet. De ersätter inte PostgreSQL-verifiering eller kursens curl-genomgång mot publik drift.

| Kontroll | Faktiskt resultat | Underlag |
| --- | --- | --- |
| Saknad eller förfalskad token | 401 | `AuthTests` |
| Fel roll för var och en av de tre rollerna | 403; rådets status och version oförändrade | `WorkflowTests` |
| Annan återförsäljares råd, rapport och historik | 404; främmande råd saknas i lista | `WorkflowTests`, `AdviceReadTests`, `DealerAccessTests` |
| Inaktiv eller främmande tekniker vid tilldelning | 400; ingen tilldelning eller extra händelse | `WorkflowTests` |
| Manipulerad avsändare/mottagare och okända JSON-fält | 400; ingen accepterad överpostning | `CreateAdviceTests` |
| Rapport utan start, dubblett, terminala statusar och gammal version | Nekade operationer; befintlig rapport bevaras | `WorkflowTests` |
| Verklig EF-versionskonflikt och injicerat databasfel | 409 respektive 500; rollback bevarar status/version utan rapport eller rapporthändelse | `WorkflowTests` |
| Skriptliknande rådrubrik i React | Visas som text utan injicerad bild eller exekverat `window.xss` | Chromium-testet `workflow.spec.js` |
| Publicerat API/React-paket | Index, JavaScript/CSS och SPA-fallback ger 200; okänd API-route 404, skyddad route 401 och fel HTTP-metod 405 | `tools/Test-Publish.ps1` |

Testfilerna finns i [integrationstester](../backend/tests/ServiceAdviceManagement.IntegrationTests), [enhetstester](../backend/tests/ServiceAdviceManagement.UnitTests) och [webbläsartester](../backend/frontend/tests/browser/workflow.spec.js). [Körinstruktionerna](../backend/README.md) beskriver reproduktion. Ingen riktig persondata eller riktig motordata används.

Tidigare lokala fynd: SPA-fallback gav 404 i stället för 405 för fel HTTP-metod; rättningen finns i lokal commit `ee9eec0` (#27) och omtest passerade. NuGet-kontrollen i föregående session upptäckte ett sårbart indirekt Microsoft.Bcl.Cryptography; den rättade referensen 10.0.16 infördes i samma commit. Denna sessions npm-installation rapporterade 0 kända sårbarheter. Någon ny fullständig NuGet-kontroll har inte genomförts denna session. Föregående sessions krav på uppdaterad .NET-runtime före drift kvarstår; aktuell lokal runtime har inte säkerhetsgodkänts här.

Inloggningsbegränsning, HTTPS i faktisk drift och egen curl-genomgång mot publik adress är ännu inte verifierade. Riktiga PR-länkar och GitHub-grönt resultat förs in först efter godkänd push och faktisk körning. Studentens egen säkerhetsbedömning och reflektion har inte fabricerats.
