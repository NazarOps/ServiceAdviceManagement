# Reflektion – underlag för Del B

**Status:** innehåller studentens uppgift om utebliven kundåterkoppling. Övriga avsnitt är stöd för den fortsatta egna reflektionen, inte en färdig personlig redogörelse. Inga kundsvar, implementeringserfarenheter, uppmätta effekter eller driftsättningsresultat finns ännu. Reflektionen är ett VG-krav och ska fyllas med egna beslut och verkliga observationer.

## Föreslagna beslut att utvärdera

| Designförslag | Motiv i utkastet | Avvägning att själv bedöma |
| --- | --- | --- |
| Tre roller med separata datagränser | Matchar casets analytiker, chef och tekniker. | Egna analytikerråd är en försiktig avgränsning som kunden kan behöva ändra. |
| Fyra statusar och en rapport per råd | Gör huvudflödet begripligt och möjligt att bygga på en vecka. | Hanterar inte återöppning, rättningar eller separat godkännande. |
| Mottagare härleds från demomotorn | Minskar risken att rådet skickas till fel återförsäljare. | Förutsätter en ansvarig återförsäljare per motor. |
| Strukturerat utfall plus fri fynd-/åtgärdstext | Gör svaret jämförbart och förklarar vad som faktiskt hände. | Rapporterad misstanke är inte samma sak som bevisat reparerat fel. |
| Tydliga lager i en monolit | Gör API, regler och dataåtkomst möjliga att testa och ändra separat. | Fler projekt innebär viss strukturkostnad för en liten lösning. |
| Token i minnet och kort giltighet | Undviker permanent tokenlagring i webbläsaren. | Ny inloggning behövs efter omladdning/utgång; ingen omedelbar serveråterkallelse planeras. |
| Svarsfrekvens och median svarstid | Mäts direkt i återkopplingsflödet. | Visar inte verkligt undvikna driftstopp; medianen bortser från obesvarade råd. |

## Egen reflektion att skriva efter arbetet

1. **Viktigaste designbesluten:** vilka förslag valdes, ändrades eller avvisades, och varför? Hänvisa till faktisk kod, issue eller PR.
2. **Kundens påverkan:** vilka verkliga svar ändrade roller, statusar, rapportinnehåll eller scope? Ange fråge-id och före/efter. Om inget ändrades, förklara det sakligt.
3. **Avvägningar:** vad prioriterades bort för att Must-flödet skulle bli färdigt? Vilka konsekvenser fick det för användare och säkerhet?
4. **Verifiering:** vilka tester och säkerhetskontroller hittade problem, vilka rättningar gjordes och hur verifierades de?
5. **Mätvärden:** vad visade appens faktiska demomätningar? Vad går och går inte att dra för slutsatser av underlaget?
6. **Nästa version:** välj konkreta förbättringar utifrån kundsvar och erfarenhet, exempelvis kontrollerad rättning av rapport eller påminnelser. Presentera inte önskemål som beställda funktioner.
7. **Eget lärande och AI:** beskriv vad du nu kan förklara själv och vilka AI-förslag du bearbetade. Synka med [AI-loggen](AI-log.md).

## Faktiska observationer

### Kundens påverkan – 2026-12-06

Kunden har ännu inte återkopplat på mina frågor. Därför har kundens svar hittills inte påverkat lösningen. Jag inväntar fortfarande svar.

Övriga observationer fylls efter genomförandet. Skriv inte ”jag upptäckte”, ”kunden önskade” eller ”testerna visade” utan en verklig händelse att hänvisa till.
