# 01 – Företaget och kundens problem

**Status:** AI-assisterat analysutkast att bearbeta med egna ord. Kundfakta nedan kommer från caset; lösningsregler är förslag i väntan på svar. Se [kundfrågorna](02-kundfrågor.md).

## Företaget med egna ord – utkast

Volvo Penta ingår i Volvokoncernen och har huvudkontor i Göteborg. Företaget utvecklar motorer och drivsystem för marina och industriella tillämpningar, exempelvis båtar, maskiner och kraftgenerering. Återförsäljare och verkstäder är viktiga för att kunderna ska kunna hålla utrustningen i drift. Se [kurscasets företagsbeskrivning](underlag/case-volvo-penta.md#företaget).

Uppkoppling gör det möjligt att använda information från motorer som underlag för service. I det fiktiva caset upptäcker analytiker tecken på kommande fel och skickar råd till återförsäljare. Problemet uppstår när återkopplingen uteblir: analytikern vet inte om kontrollen genomfördes eller vad teknikern hittade. Lösningen ska stödja kommunikationen och återrapporteringen; den ska inte själv förutsäga motorfel.

## Problemet i en mening

Analytiker saknar spårbar återkoppling på skickade serviceråd och kan därför inte avgöra om råden har hanterats eller hur väl de stämde med teknikerns fynd.

## Intressenter

| Intressent | Behov och ansvar i caset |
| --- | --- |
| Analytiker | Skicka råd till rätt återförsäljare och få tillbaka resultat. |
| Återförsäljarchef | Överblicka mottagna råd och fördela dem till tekniker. |
| Tekniker | Förstå uppdraget och dokumentera vad kontrollen visade. |
| Motoranvändare | Indirekt intressent: bättre service kan minska avbrott; ingen inloggningsroll i denna version. |
| Nemanja | Spelar kunden, besvarar kravfrågor och förtydligar prioriteringar. |
| Studenten/läraren | Studenten ansvarar för analys och leverans; läraren bedömer uppgiften. |

## Personas – helt påhittade

| Persona / roll | Situation | Mål | Hinder | Viktigaste flöde |
| --- | --- | --- | --- | --- |
| Analytiker A | Arbetar med syntetiska observationer för flera demoverkstäder. | Veta vad ett skickat råd ledde till. | Råd och svar är svåra att koppla ihop. | Skapa råd → följ status → läs återrapport. |
| Chef A hos Demoåterförsäljare A | Fördelar dagens serviceuppdrag. | Ge varje råd till rätt tillgängliga tekniker. | Otydligt vem som ansvarar för nästa steg. | Se inkorg → läs råd → tilldela tekniker. |
| Tekniker A1 | Utför kontroller i demoverkstaden. | Se vad som ska kontrolleras och lämna ett användbart svar. | Saknat underlag eller otydligt rapportkrav. | Se egna uppdrag → påbörja → återrapportera. |

Personas beskriver föreslagna behov, inte intervjuer med riktiga anställda.

## Bekräftat och preliminärt

**Bekräftat i casebeskrivningen:** tre användarroller, råd från analytiker, fördelning hos återförsäljare, återrapport om faktiskt fynd och förbud mot riktiga motorintegrationer.

Följande antaganden används konsekvent i stories, design och teknikplan. De är inte kundsvar:

| ID | Arbetsantagande | Berörda frågor |
| --- | --- | --- |
| A1 | Ett demokonto har exakt en av tre roller; konton förbereds, ingen självregistrering. | F1, F10 |
| A2 | Analytiker ser endast egna råd; chef ser sin återförsäljares råd; tekniker ser endast tilldelade råd. | F1 |
| A3 | Varje demomotor tillhör en återförsäljare; chef och tekniker tillhör varsin återförsäljare. | F3 |
| A4 | Status: `Sent` → `Assigned` → `InProgress` → `Reported`. Rapporten avslutar flödet utan separat godkännande. | F4, F7 |
| A5 | Råd kräver motor, rubrik och instruktion; rapport kräver fynd, åtgärd och utfall. | F2, F7 |
| A6 | Omtilldelning före start är Should. Ingen återöppning, återkallelse, radering eller rapportändring i första versionen. | F6, F8 |
| A7 | Must omfattar grundflödet, behörighet och tidsstämplar. Prioritet, full historik och statistik är tillägg. | F5, F9, F10 |

## Scope och prioritering

**Must:** inloggning för alla tre roller, skapa och skicka råd till motorns återförsäljare, listor och detaljvyer med dataavgränsning, tilldelning, påbörjande, strukturerad återrapport och analytikerns läsning av den. Använd en förberedd katalog med demomotorer och demokonton. Servern avgör identitet, roll och organisation.

**Should:** omtilldelning före start och två uppmätta verksamhetsmått, särskilt vid VG-ambition. **Could:** prioriterade råd och utökad händelsehistorik.

**Won't i denna version:** riktiga motorer/motordata, prediktionsmodell, integration med externa servicesystem, reservdelslager, fakturering, e-post/SMS, SLA/påminnelser, bilagor, flerroller, användaradministration och ändringar efter återrapport. Detta är föreslagna avgränsningar; kunden behöver bekräfta dem.

## Källor och källkritik

1. [Kurscaset: Volvo Penta](underlag/case-volvo-penta.md). Primärt underlag för det fiktiva behovet; bevisar inget om företagets interna arbetssätt.
2. [Inlämningsuppgiften](underlag/inlamningsuppgift-1.md). Källa till leveranskrav och spelregler.
3. [Volvokoncernen: About us](https://www.volvogroup.com/en/about-us.html), läst 2026-12-02. Offentlig bakgrund om koncernen och marina/industriella kraftlösningar; ingen källa till systembehörigheter.
4. [Volvo Penta: arbetet med industriell uppkoppling](https://www.volvopenta.com/about-us/news-page/2022/apr/volvo-pentas-work-with-industrial-connectivity/), källänk i caset. Sidans brödtext kunde inte läsas i denna genomgång; uppgifter om uppkoppling ovan stöds därför av kurscaset.
5. [Power Progress: Volvo Penta strengthens dealer, OEM partnerships](https://www.powerprogress.com/news/volvo-penta-strengthens-dealer-oem-partnerships/8055064.article), 2025-04-08, läst 2026-12-02. Kompletterande branschkälla om återförsäljarnät och service; inte en kravbeställning.
