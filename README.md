# Tomtens automagiska chatbox

> **Börja med `START_HAR.md`.** Där står vad uppgiften är och exakt vad ni ska göra och lämna in.

Det här är startrepot. Läs `START_HAR.md` först, och `UPPGIFT.md` för kraven.
Den här filen är er README. Byt ut texten under "Er README" när ni är igång.

## Kom igång

Kräver .NET 10 SDK.

```bash
dotnet build
dotnet test
dotnet run --project src/Chatbox
```

Appen startar med `FakeChatClient`, som svarar med färdiga texter.
Ingen nyckel och inget nätverk behövs.

## Välj leverantör

Se `LEVERANTORER.md` för hur ni registrerar er, hittar gratismodeller och får mer tokens.

Styrs av `CHAT_PROVIDER` (miljövariabel eller user-secret):
`fake` (standard), `ollama`, `openrouter` eller `1minai`.

Modellen styrs av `CHAT_MODEL`.

### Nyckeln (OpenRouter och 1minAI)

Nyckeln får aldrig stå i koden, i repot eller i zippen.

Använd user-secrets:

```bash
dotnet user-secrets set "OPENROUTER_API_KEY" "<nyckeln>" --project src/Chatbox
dotnet user-secrets set "CHAT_PROVIDER" "openrouter" --project src/Chatbox
```

Eller en miljövariabel för en körning:

```bash
CHAT_PROVIDER=openrouter OPENROUTER_API_KEY=... dotnet run --project src/Chatbox
```

För 1minAI heter nyckeln `ONEMINAI_API_KEY`.

Läckte nyckeln ska Marcus kontaktas direkt så att den kan spärras och bytas.

### OpenRouter

Standardmodell: `openrouter/free`, som väljer en gratismodell åt er.
Gratis har en gräns per minut, så ni får ibland felkod 429.
Nyckeln har en kreditgräns och slutar gälla torsdag 7 jan.

### Ollama (lokalt, gratis)

Installera Ollama (https://ollama.com), kör `ollama pull llama3.2`
och sedan `CHAT_PROVIDER=ollama`.

Första svaret kan ta en stund.

### 1minAI

Standardmodell: `gpt-4o-mini`.

Klienten är provkörd mot den riktiga tjänsten 2026-12-13.
1minAI tar en enda text, så historiken plattas ut (`OneMinAiPrompt`).

Alla modeller finns inte för chatten.
Till exempel gav `gpt-5.1-nano` felet `UNSUPPORTED_MODEL`.
`gpt-4.1-mini` är provat och fungerar.

Flera andra id:n, exempelvis `deepseek-chat`, `gemini-2.5-flash`
och `gpt-5-nano`, stöds inte.

Får ni det felet, prova `gpt-4o-mini`.

En modell kan också svara med HTTP 200 men `status: FAILURE`,
så kontrollera alltid status och inte bara statuskoden.

Felsvaret ser ut så här:

```json
{"errorCode":"...","message":"..."}
```

## Så ser koden ut

```mermaid
classDiagram
    class IChatClient {
        <<interface>>
        +SendAsync(history) ChatReply
    }
    class ChatSession {
        +AskAsync(text) ChatReply
    }
    class OpenRouterChatClient
    class OneMinAiChatClient
    class OllamaChatClient
    class FakeChatClient

    ChatSession --> IChatClient
    IChatClient <|.. OpenRouterChatClient
    IChatClient <|.. OneMinAiChatClient
    IChatClient <|.. OllamaChatClient
    IChatClient <|.. FakeChatClient
```

`ChatSession` känner bara till `IChatClient`.
Därför kan den testas med en mock utan nätverk.

## Det som ska bort när ni är klara

Alla `TODO` och `Skip` i koden och testerna, och den här texten.

---

## Er README

*Byt ut allt ovanför den här raden mot er egen README.
Den ska innehålla följande delar.*

## 1. Vad appen gör och hur man startar den

Steg för steg, för någon som aldrig sett den.

## 2. Klassdiagram

Mermaid, valfritt. Det behövs inte i den här kursen,
men det kan hjälpa er att förklara.

## 3. Beslut

Minst tre beslut ni tog och varför, till exempel vad som
händer när svaret slutar mitt i och hur lång historiken får vara.

## 4. Data och GDPR

Vi använder OpenRouter som AI-leverantör. När användaren
skriver ett meddelande skickas frågan tillsammans med
tidigare konversationshistorik till OpenRouter, som skickar
informationen vidare till en AI-modell.

### Vad skickas?

- Användarens aktuella meddelande.
- Upp till fem tidigare avslutade frågepar.
- Systemprompten och tomtens förberedda fakta när dessa är implementerade.
- Information om vilken AI-modell som används.

### Vad sparas?

Konversationshistoriken lagras i programmets arbetsminne
under samtalet. I nuvarande version sparas inga samtal
automatiskt på datorn.

API-nyckeln hanteras genom User Secrets eller miljövariabler
och ska aldrig sparas i källkoden eller på GitHub.

OpenRouter och dess modellleverantörer kan ha olika regler
för hur information behandlas och lagras.

### Vad bör användaren undvika att skicka?

- Personnummer och kontaktuppgifter.
- Lösenord och API-nycklar.
- Bankuppgifter.
- Känsliga personuppgifter, exempelvis medicinsk information.
- Privat information om andra personer.

Vi rekommenderar att användaren använder påhittade uppgifter
eftersom chatboxen är ett utbildningsprojekt.

Med FakeChatClient sker inga externa AI-anrop.

### Varför hanterar vi data på detta sätt?

Vi utgår från principen om uppgiftsminimering genom att
begränsa samtalshistoriken till högst fem frågepar.
Det minskar mängden information som skickas till
AI-leverantören.

Applikationen behöver inga verkliga personuppgifter för
att fungera. Genom att använda påhittade uppgifter och
begränsa historiken minskar vi risken för att personlig
information sprids.

## 5. Testning

Vad ni testar, vad ni inte testar och varför
(AI:ns svar), och hur mocken används.

## 6. Refaktorering (VG)

Minst två exempel med före och efter.

## 7. Testtäckning och automatisering (VG)

Resultat, tolkning och vad ni ändrade.

## 8. Vem gjorde vad

Se `GRUPP.md`.

## 9. AI-deklaration

Tabell med verktyg, berörda delar och vad som ändrats.
Använde ni ingen AI, skriv det.