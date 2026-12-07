# Kurscase – Volvo Penta

Sammanställning av kursens casebeskrivning i **Objektorienterad programmering, avancerad (NET25GB_OPAV)**, tillgänglig 2026-12-02. Detta är uppdragsunderlag, åtskilt från min egen kundanalys. Lösningsförslag och antaganden dokumenteras separat i [företagsanalysen](../01-företaget.md).

## Ursprung och status

Kursens original finns på [Learnpoint: Case Volvo Penta](https://nbi-handelsakademin.learnpoint.se/GroupForms/Group_LearningContent_Item.aspx?Id=5945&ItemId=26130), vilket kan kräva inloggning. Kontrollera senare förtydliganden och kundsvar där. [De generella uppgiftskraven](inlamningsuppgift-1.md) gäller också.

**Caset är fiktivt och inspirerat av offentlig företagsinformation.** Företaget har inte beställt någon lösning. Det fiktiva problemet är inte ett påstående om hur Volvo Penta faktiskt arbetar.

## Företaget

Volvo Penta tillhör Volvokoncernen och har huvudkontor i Göteborg. Verksamheten omfattar motorer och drivsystem för fritidsbåtar, kommersiella båtar, industriella maskiner och kraftgenerering. Service utförs genom återförsäljare och verkstäder.

Casebeskrivningen lyfter uppkopplade motorer som ett sätt att upptäcka potentiella problem tidigt och omsätta motordata i serviceinformation. Den nämner också .NET-utveckling inom koncernens arbete med drifttid och service. Detta är bakgrund; ingen verklig integration eller rekryteringsundersökning ingår i uppgiften.

## Kundens problem och önskemål

Den påhittade analytikern **Sam** beskriver att analytiker upptäcker tecken på möjliga fel i motordata och skickar ett serviceråd, till exempel en uppmaning att kontrollera kylvätskan på en motor. Därefter saknar de ofta information om kontrollen genomfördes, vad som hittades och om rådet stämde.

Kunden vill samla kedjan i ett system:

1. Rådet skickas till rätt återförsäljare.
2. Återförsäljaren fördelar det till en tekniker.
3. Teknikern återrapporterar vad som faktiskt hittades.
4. Analytikern får återkoppling som kan stödja förbättring av framtida råd.

Caset beställer inte en algoritm som förutsäger motorfel. Fokus är spårbar hantering och återkoppling kring serviceråden.

## Användarroller

- Analytiker på Volvo Penta.
- Chefer hos återförsäljarna.
- Återförsäljarnas tekniker.

Den ursprungliga casebeskrivningen specificerade inte exakta rättigheter. Aktuella svar från 7 december och mina kompletteringar finns i [02](../02-kundfrågor.md). Casebeskrivningen här behålls som ursprungligt underlag.

## Avgränsningar och spelregler

- Ingen koppling till riktiga motorer eller verklig motordata.
- Serienummer och drifttimmar ska vara påhittade.
- Kontakta inte företaget som om det fanns ett beställt uppdrag.
- Använd inte företagets logotyp i publicerat material.
- Testa aldrig företagets riktiga system, sidor eller appar.
- Nemanja spelar kunden; frågor ställs via kursens kanaler.

## Frågor som behöver klarläggas

Kunden har avsiktligt lämnat detaljer öppna: vem får göra vad, hur fel och hinder hanteras, vilket arbetsflöde som önskas, vilka uppgifter som måste dokumenteras och vad första versionen ska omfatta. Svaren ska påverka lösningen och redovisas med spårbara ändringar.

## Dokumenterad kunddialog

Nazar K har valt caset och publicerat tio numrerade frågor i Learnpoint-tråden. Frågorna finns återgivna i [02 – Kundfrågor](../02-kundfrågor.md#de-tio-publicerade-frågorna). Andra studenters frågor räknas inte som våra egna och ska inte dubbelpubliceras.

**Historiskt läge 2026-12-02:** inga kundsvar fanns då i det dokumenterade underlaget. Kundfrågornas deadline är 2 december kl. 23:59, svar väntas 3 december och följdfrågor kan ställas live 4 december. Jag har den 7 december tillfört [Sams svar ordagrant och deras konsekvenser](../02-kundfrågor.md#sams-svar-ordagrant). Originalets sammanfattning ovan skrivs inte om till ett nytt kundmejl.

## Offentliga bakgrundskällor från kurscaset

- [Volvo Penta: arbetet med industriell uppkoppling](https://www.volvopenta.com/about-us/news-page/2022/apr/volvo-pentas-work-with-industrial-connectivity/).
- [Power Progress: Volvo Penta strengthens dealer, OEM partnerships](https://www.powerprogress.com/news/volvo-penta-strengthens-dealer-oem-partnerships/8055064.article).
- [Volvokoncernen: About us](https://www.volvogroup.com/en/about-us.html).

Källorna ger verksamhetsbakgrund. De fastställer inte behörigheter, API-design eller andra krav på den fiktiva lösningen.
