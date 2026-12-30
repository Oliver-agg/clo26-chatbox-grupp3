# Scrum: roller, daily scrum och sprintar

Gruppens Scrum-logg. Marcus är Product Owner. De andra rollerna byter vi mellan sprint 1 och sprint 2.

## Sprintarna

| Sprint | Datum | Sprintreview |
|--------|-------|--------------|
| 1 | mån 14 dec till fre 18 dec | Fre 18 dec 09-11, handledning online |
| 2 | mån 21 dec till sön 3 jan (tenta ons 23 dec, jul däremellan) | Mån 4 jan, som en del av presentationen, tillsammans med retrospektiven |

## Kanban-tavlan och Scrum

Sprintens stories ligger på vår kanbantavla (länk i `GRUPP.md`), i kolumnerna `Backlog`, `Sprint`, `Pågår`, `Granskning` och `Klart`. Daily scrum utgår från tavlan:
vad flyttades, vad fastnar, och vilken PR väntar på en granskare?

## Roller (rapporteras här, och i `GRUPP.md`)

Varje person har **en roll per sprint**, och ingen har samma roll i båda sprintarna.

| Roll | Vad rollen gör |
|------|----------------|
| **Scrum Master** | Ser till att mötena sker och att vi följer arbetssättet. Tar bort hinder. Håller daily scrum. Skriver sprintens rader här. |
| **Testansvarig** | Ser till att varje slice har tester först, och att `dotnet test` är grönt på `main`. |
| **Git-ansvarig** | Ser till att feature-brancher, PR:er och merge följer reglerna (se `START_HAR.md`). Städar gamla brancher. |
| **Dokumentationsansvarig** | Ser till att `README.md`, `RAPPORT.md` och `BACKLOG.md` hålls aktuella. |

Alla utvecklar kod oavsett roll, och alla committar.

| Namn | Roll sprint 1 | Roll sprint 2 |
|--------|--------------|--------------|
| Oliver | Scrum Master | Git-ansvarig |
| Philip | Git-ansvarig | Dokumentationsansvarig |
| David  | Dokumentationsansvarig | Testansvarig |
| Murtaza | Testansvarig | Scrum Master |

## Daily scrum: planeringen

Bestäm **innan** sprint 1 börjar, och skriv ner det:

- **Tid:** (samma tid varje dag, till exempel 09:15)
- **Hur:** samtal i Discord
- **Längd:** högst 15 minuter
- **Tre frågor, var och en:** Vad gjorde jag sedan sist? Vad gör jag idag? Vad hindrar mig?
- **Under jul (24 dec till 3 jan):** ni behöver inte ses varje dag, men bestäm hur ofta, och skriv det här. En skriftlig daily i en tråd räknas.

## Daily scrum: loggen

En rad per möte, kort. Hindren är det viktigaste. Fyll i varje gång, inte i efterhand.

| Datum | Vilka var med | Hinder | Beslut |
|-------|---------------|--------|--------|
| 14–18 dec | Alla fyra | Vi skrev inte ner mötena, så datum och hinder saknas för sprint 1 | Från sprint 2 skriver vi en rad samma dag som mötet |

## Sprintplanering

**Sprint 1** (mån 14 dec)
- Mål: tomten minns samtalet, och fel från OpenRouter blir begripliga meddelanden.
- Stories vi tar (se `BACKLOG.md`): US-1 (6 h) och US-2 (5 h). US-1 delades i tre delar: US-1a Murtaza, US-1b Philip och US-1c David. Oliver tog US-2.
- Estimat totalt: 11 h

**Sprint 2** (mån 21 dec)
- Mål:
- Stories vi tar:
- Estimat totalt:

## Sprintreview och retrospektiv

| Sprint | Vad blev klart (visade vi Marcus) | Vad blev inte klart, och varför | Vad gjorde vi bra | Vad ändrar vi till nästa sprint |
|--------|-----------------------------------|---------------------------------|-------------------|---------------------------------|
| 1 | Backloggen med fem user stories (PR #35). Första versionen av US-2, tomten minns samtalet, låg som PR #36. | US-1 var inte klar. US-2 väntade på granskning och mergades först 30 dec, i sprint 2. | US-2 gjordes med TDD: testet skrevs först och var rött, sedan koden. Arbetet var uppdelat så att alla hade en egen del. | Vi granskar och mergar en PR inom ett dygn. Granskaren kommenterar i PR:en, och rättningen görs som en ny commit i samma PR. |
| 2 | | | | |
