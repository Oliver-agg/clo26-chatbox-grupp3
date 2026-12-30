# Problemlogg

> Allt som krånglar ska in här, även det som verkar litet: fel, glitchar, konstiga saker och verktygsproblem som tog tid att lösa.
> Den som hittar något skriver in det. Den som fixar det skriver in hur det löstes, och i vilken commit eller PR. Ingen fix är klar förrän den står här.
> Filen ligger i repots rot, heter `PROBLEMLOGG.md` och följer med i zippen. Ett kort svar är bättre än ingen logg.

## Typer

- **Bugg:** något som är fel enligt kraven.
- **Glitch:** något som bara händer ibland (till exempel att OpenRouters gratismodell ibland ger 429).
- **Quirk:** något som fungerar men oväntat.
- **Krångel:** verktyg, installation, nyckel, Git, miljö. Även sådant som inte är kodens fel men tog tid.

## Ärenden

Numrera i ordning: `P1`, `P2`, `P3`.

| ID | Datum | Typ | Vem hittade | Vad hände (steg för steg) | Förväntat | Status | Hur löstes det (commit eller PR) | Test som skyddar |
|----|-------|-----|-------------|---------------------------|-----------|--------|----------------------------------|------------------|
| P1 | 2026-12-25 | Bugg | Oliver | En fråga som gav fel (till exempel 429) låg kvar i historiken utan svar och skickades med i nästa fråga | Den misslyckade frågan ska inte följa med | löst | Frågan sparas först när svaret kommit (PR #36) | AskAsync_AfterFailedQuestion_LeavesFailedQuestionOutOfHistory |
| P2 | 2026-12-25 | Krångel | Oliver | PR #36 för feature/us2-minne öppnades 18 dec men granskades inte, och branchen blev äldre än två dagar | En PR mergas inom ett dygn | löst | main mergades in i branchen 25 dec och PR:en uppdaterades och skickades för granskning igen | Inget test, det gäller arbetssättet |

**Test som skyddar:** när ni fixat en bugg ska ett test bevisa att den inte kommer tillbaka. Skriv testets namn här.

## Sammanfattning (fylls i på slutet)

- Antal ärenden totalt, och hur många lösta:
- Vilka accepterade ni, och varför?
- Vad tog längst tid, och vad skulle ni göra annorlunda nästa gång?
