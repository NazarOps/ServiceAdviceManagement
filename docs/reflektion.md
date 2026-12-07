# Reflektion – underlag för Del B

**Status 2026-12-07:** min historiska uppgift från 6 december bevaras nedan. Jag har tillfört Sams svar och dokumentationen har uppdaterats; jag behöver själv skriva den fortsatta reflektionen. Inga implementeringserfarenheter, uppmätta effekter eller driftsättningsresultat finns. Reflektionen är ett VG-krav och ska fyllas med egna beslut och verkliga observationer.

## Föreslagna beslut att utvärdera

| Designförslag | Motiv i utkastet | Avvägning att själv bedöma |
| --- | --- | --- |
| Tre roller med separata datagränser | Matchar casets analytiker, chef och tekniker. | Analytikern ser alla råd; teknikerns öppna statusar och faktisk annan utförare behöver preciseras. |
| InProgress före rapport, Closed efter läsning och högst en rapport | Mina fastställda statusbeslut kompletterar kundflödet. | Ursprunglig starttid bevaras vid omtilldelning; tidsrisk i den utökade leveransen behöver jag bedöma. |
| Mottagare härleds från demomotorn | Minskar risken att rådet skickas till fel återförsäljare. | Förutsätter en ansvarig återförsäljare per motor. |
| Separata InspectionOutcome och ResolutionOutcome | Mitt val skiljer bekräftad misstanke från löst problem. | Kombinationsmatrisen är preliminär för Byte och Justering; jag skriver min motivering. |
| Tydliga lager i en monolit | Gör API, regler och dataåtkomst möjliga att testa och ändra separat. | Fler projekt innebär viss strukturkostnad för en liten lösning. |
| Token i minnet och kort giltighet | Undviker permanent tokenlagring i webbläsaren. | Ny inloggning behövs efter omladdning/utgång; ingen omedelbar serveråterkallelse planeras. |
| Svarsfrekvens och träffsäkerhet för samtliga råd | Mina beslut anger hur alla kontrollutfall räknas. | Mätperiod och återkallade råds behandling återstår; diagnostisk statistisk kvalitet kan inte hävdas. |

## Egen reflektion att skriva efter arbetet

1. **Viktigaste designbesluten:** vilka förslag valdes, ändrades eller avvisades, och varför? Hänvisa till faktisk kod, issue eller PR.
2. **Kundens påverkan:** vilka verkliga svar ändrade roller, statusar, rapportinnehåll eller scope? Ange fråge-id och före/efter. Om inget ändrades, förklara det sakligt.
3. **Avvägningar:** vad prioriterades bort för att Must-flödet skulle bli färdigt? Vilka konsekvenser fick det för användare och säkerhet?
4. **Verifiering:** vilka tester och säkerhetskontroller hittade problem, vilka rättningar gjordes och hur verifierades de?
5. **Mätvärden:** vad visade appens faktiska demomätningar? Vad går och går inte att dra för slutsatser av underlaget?
6. **Nästa version:** välj konkreta förbättringar utifrån kundsvar och erfarenhet, exempelvis kontrollerad rättning av rapport eller påminnelser. Presentera inte önskemål som beställda funktioner.
7. **Eget lärande och AI:** beskriv vad du nu kan förklara själv och vilka AI-förslag du bearbetade. Synka med [AI-loggen](AI-log.md).

## Faktiska observationer

### Kundens påverkan – 2026-12-06 (historisk observation, ersatt som nuläge)

> Mitt historiska citat från den 6 december, inte aktuellt vänteläge:

Kunden har ännu inte återkopplat på mina frågor. Därför har kundens svar hittills inte påverkat lösningen. Jag inväntar fortfarande svar.

Aktuellt underlag finns i [kundsvar och beslut](02-kundfrågor.md) och [AI-loggen](AI-log.md). Ingen ny personlig reflektion är skriven av AI. Jag behöver själv beskriva svarens påverkan och mina motiveringar.

Övriga observationer fylls efter genomförandet. Skriv inte ”jag upptäckte”, ”kunden önskade” eller ”testerna visade” utan en verklig händelse att hänvisa till.
