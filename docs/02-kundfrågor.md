# 02 – Kundfrågor, svar och påverkan

## Ursprung och arbetssätt

Frågorna nedan är **Nazar K:s tio redan publicerade frågor** i casets Learnpoint-tråd, dokumenterade i underlaget från 2 december 2026. Se [kurscasets kunddialog](underlag/case-volvo-penta.md#dokumenterad-kunddialog). De är inte nygenererade frågor och ska inte publiceras en gång till. Andra studenters frågor räknas inte som våra egna.

Kunden är **Nemanja**, inte företaget. Högst tio numrerade frågor får ställas på casets Learnpoint-sida senast 2 december kl. 23:59. Läs andra studenters frågor och gemensamma svar först. Svar väntas 3 december, med möjlighet till följdfrågor 4 december. Inga kundsvar finns i det dokumenterade underlaget.

## De tio publicerade frågorna

1. Vilka behörigheter och ansvarsområden ska analytiker, återförsäljarchefer och tekniker ha? Ska en användare kunna ha flera roller?
2. Vilken information måste ett serviceråd innehålla för att återförsäljaren och teknikern ska kunna genomföra arbetet?
3. Hur är motorer, återförsäljare och tekniker kopplade till varandra i verksamheten? Kan exempelvis flera återförsäljare ansvara för samma motor?
4. Vilka steg ska ett serviceråd genomgå från att det skapas tills det avslutas, och vem ansvarar för respektive steg?
5. Ska serviceråd kunna ha olika prioritetsnivåer eller tidsfrister beroende på hur allvarligt det potentiella motorfelet är?
6. Hur ska ett serviceråd hanteras om den tilldelade teknikern är otillgänglig, saknar rätt kompetens eller inte kan genomföra kontrollen?
7. Vilken information ska teknikern dokumentera vid återrapportering, och behöver resultatet granskas eller godkännas innan servicerådet avslutas?
8. Ska det vara möjligt att ändra, återkalla eller återöppna ett serviceråd efter att det har skickats eller avslutats, och vem ska i så fall få göra det?
9. Finns det krav på spårbarhet, exempelvis att kunna se vem som har skapat, ändrat, tilldelat eller avslutat ett serviceråd och när detta skedde?
10. Vilka funktioner är absolut nödvändiga i den första versionen av systemet, och vilka kriterier behöver uppfyllas för att ni ska betrakta systemet som framgångsrikt?

## Svar och konsekvenser

”Inväntas” betyder att inget faktiskt svar är dokumenterat. Kolumnen om påverkan visar vad som behöver granskas när svar kommer, inte vad kunden redan har beslutat.

| Fråga | Kundens svar / datum | Preliminärt förslag | Granska efter svaret |
| --- | --- | --- | --- |
| F1 | Inväntas | A1–A2: en roll per konto och avgränsad data. | Behörighetsmatris, US-1.1, MB-1–MB-4 och samtliga vyer. |
| F2 | Inväntas | A5: motor, rubrik och instruktion. | Råd-DTO, validering, UC-2 och V3. |
| F3 | Inväntas | A3: en återförsäljare per motor och tekniker. | ER-relationer, mottagarval och tilldelningskontroll. |
| F4 | Inväntas | A4: fyra statusar med tydlig ansvarig. | Statusmodell, UC-2/4/5/6 och konflikttester. |
| F5 | Inväntas | Prioritet Could; tidsfrister utanför första versionen. | US-1.4, API-fält, sortering och scope. |
| F6 | Inväntas | Omtilldelning före start är Should; ”kan inte bedömas” tillåts som rapportutfall. | US-2.3, fel/alternativ i UC-4 och UC-6. |
| F7 | Inväntas | A5: fynd, åtgärd och utfall; rapport avslutar. | UC-6, rapportmodell, V7 och US-3.1. |
| F8 | Inväntas | A6: inga ändringar efter rapport, ingen radering. | Saknade livscykelövergångar, scope och auditbehov. |
| F9 | Inväntas | Grundläggande aktörer/tider Must; full historik Could. | US-3.4, händelsemodell och synlig historik. |
| F10 | Inväntas | Åtta Must-stories för hela återkopplingskedjan. | MoSCoW, mätvärden, storlek och enveckasplan. |

## När kunden har svarat

1. Återge svaret sakligt, med datum och hänvisning till tråd eller mötesanteckning.
2. Skriv vad svaret faktiskt ändrar, eller varför inget ändras.
3. Uppdatera berörda antaganden, use cases, stories, vyer, teknikplan och issues tillsammans.
4. Spara beslutet i en riktig commit/PR. Ange inte retroaktivt att ett antagande var bekräftat.

| Datum | Fråga | Bekräftat beslut | Ändrade dokument/issues |
| --- | --- | --- | --- |
| — | — | Inga kundsvar ännu införda. | — |

## Oklarheter och utebliven kundåterkoppling

Kunden har ännu inte återkopplat på mina 10 frågor. Därför kvarstår oklarheter kring bland annat behörigheter, statusövergångar, rapportinnehåll och prioriteringar.

Planeringen utgår tills vidare från casebeskrivningen och de uttryckliga arbetsantagandena A1–A7. Antagandena är inte bekräftade kundkrav. Några ändringar utifrån kundsvar har därför ännu inte kunnat göras.

Jag inväntar fortfarande svar. När återkoppling kommer behöver jag granska och vid behov uppdatera berörda use cases, stories, prototyp och teknisk plan.