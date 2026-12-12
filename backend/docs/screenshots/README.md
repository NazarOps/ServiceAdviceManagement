# Skärmbilder från den egna applikationen

Bilderna skapades av en faktisk Chromium/Playwright-körning den 12 december 2026 mot den egna isolerade SQLite-testservern. All data är påhittad. Skriptliknande text i rubrik och fynd används för att verifiera att React visar texten utan att exekvera den.

| Bild | Vy |
| --- | --- |
| [01](01-inloggning.png) | Inloggning |
| [02](02-nytt-servicerad.png) | Analytikerns nya serviceråd |
| [03](03-chefens-tilldelning.png) | Chefens tilldelning |
| [04](04-teknikerns-aterrapport.png) | Teknikerns återrapport |
| [05](05-avslutat-rad.png) | Analytikerns avslutade råd |
| [06](06-uppfoljning.png) | Mått för en syntetisk rapport i testmiljön |
| [07](07-mobil-inkorg.png) | Mobil inkorg efter återförsök vid nätfel |

Testmiljöns verksamhetsinställningar är testvärden; de avgör inte öppna kundfrågor. Måttbilden visar testdatasetet, inte verkliga verksamhetsresultat. Bilderna ersätter inte kurskravets separata GitHub Project-bilder i [docs/board](../../../docs/board/README.md).

[Körinstruktionerna](../../README.md#tester-och-formattering) beskriver hur bilderna uppdateras uttryckligen. Löpande testkörningar skriver till `backend/obj/screenshots/` och ändrar inte dessa dokumentationsbilder.
