# Rapport: Tomtens automagiska chatbox

**Grupp:** Grupp 3 Chatbox
**Repo:** clo26-chatbox-grupp3
**Datum:**

---

## 1. Sammanfattning

Tre till fem meningar om vad vi bygger, vad som fungerar
och vad som inte fungerar ännu.

## 2. Testrapport

| Område | Antal tester | Vad de bevisar | Mock, fake eller sparat svar |
|--------|--------------|----------------|-------------------------------|
| Parser (OpenRouter) | | | |
| ChatSession (historik) | | | |
| ChatSession (inbakade fakta och tomteprompt) | | | |
| Fel (nyckel, kredit, gräns, tomt svar) | | | |
| Egna tester | | | |

- **Kör `dotnet test`. Resultat:** Antal gröna, röda och hoppade över.
- **Vad testar vi inte, och varför?**
- **Ett test som hittade ett fel:** Vad var felet och när hittade vi det?

## 3. Testtäckning (VG)

- **Kommando och resultat:** `dotnet test --collect:"XPlat Code Coverage"`
- **Vad såg vi och vad ändrade vi efter det?**

## 4. Automatisering (VG)

Länk till körningen i GitHub Actions och vad som händer
när ett test misslyckas.

## 5. Scrum och Git

Detaljer finns i `SCRUM.md`. Här sammanfattar vi arbetet.

**Roller:** Vem hade vilken roll i sprint 1 och sprint 2?

| Sprint | Mål | Klart | Estimerat mot faktiskt | Det vi ändrade efteråt |
|--------|-----|-------|------------------------|------------------------|
| 1 | | | | |
| 2 | | | | |

- **Daily scrum:** Hur ofta höll vi den, vad hjälpte den med och vilka hinder kom fram?
- **Git:** Hur fungerade feature-brancher och PR:er? Hur snabbt mergades de? Hände det att en branch blev gammal och vad gjorde vi då?
- **Hur fungerade Scrum jämfört med hur vi brukar arbeta?**
- **Vad hjälpte och vad var bara administration?**
- **Vad hade vi gjort annorlunda? (VG)** Vad hade kunnat göras effektivare?

## 6. Beslut

Minst tre beslut vi tog tillsammans och varför.

| Beslut | Alternativ | Varför |
|--------|------------|--------|
| | | |
| | | |
| | | |

## 7. Data och GDPR

Vi har valt OpenRouter som AI-leverantör. Eftersom vi använder
en extern tjänst behöver vi tänka på vilken information som
skickas och hur den hanteras.

### Vad skickas till leverantören?

När användaren skickar en fråga till tomten skickas meddelandet
tillsammans med tidigare konversationshistorik till OpenRouter.
OpenRouter skickar sedan informationen vidare till en
modellleverantör som genererar ett svar.

Informationen som skickas består av:

- Användarens aktuella meddelande.
- Upp till fem tidigare avslutade frågepar.
- Meddelandenas roller, exempelvis user och assistant.
- Information om vilken AI-modell som används.
- Systemprompten och tomtens fakta när dessa är implementerade.

### Vad sparas och var?

Konversationshistoriken hanteras i klassen ChatSession och
lagras i programmets arbetsminne under samtalet.

Historiken begränsas till de fem senaste avslutade frågeparen.
Det minskar mängden information som skickas vid varje anrop
och begränsar samtidigt kostnaden.

Om en fråga misslyckas sparas den inte i historiken.
På så sätt skickas inga ofullständiga frågepar med vid
nästa anrop.

I nuvarande version sparas inga samtal automatiskt på datorn.
Historiken i arbetsminnet försvinner när programmet avslutas.

API-nyckeln hanteras genom User Secrets eller miljövariabler.
Den används för autentisering mot OpenRouter och ska aldrig
publiceras i källkoden, på GitHub eller i inlämningens zip-fil.

### Vårt resonemang kring GDPR

Vi har utgått från principen om uppgiftsminimering i GDPR.
Det innebär att mängden personuppgifter som behandlas ska
begränsas till vad som behövs för ändamålet.

Chatboxen behöver inga verkliga personuppgifter för att
fungera. Vi kan därför använda påhittade namn och uppgifter
när vi demonstrerar och testar programmet.

Genom att begränsa historiken och undvika verkliga
personuppgifter minskar vi risken för att personlig
information sprids till externa tjänster.

Eftersom vi använder en extern AI-leverantör har vi inte
full kontroll över hur informationen behandlas efter att
den skickats. OpenRouter och dess modellleverantörer kan
ha olika regler för lagring och användning av information.

Att historiken försvinner från programmets arbetsminne
innebär därför inte att informationen har raderats hos
leverantören.

### Vad hade varit fel att skicka?

Det hade varit olämpligt att skicka information som inte
behövs för att chatboxen ska fungera, exempelvis:

- Personnummer och privata kontaktuppgifter.
- Lösenord och API-nycklar i chattmeddelanden.
- Bankuppgifter och kortnummer.
- Medicinsk information.
- Andra personers privata uppgifter.
- Konfidentiell information från företag eller organisationer.

### Hur hanterar vi data vid testning?

Våra automatiska tester använder mockar med NSubstitute,
FakeChatClient och sparade testsvar i JSON-format.

Det gör att vi kan testa programmets funktioner utan att
skicka information till en extern AI-tjänst eller använda
en riktig API-nyckel.

Det gör också testerna mer förutsägbara eftersom de inte
är beroende av nätverk eller varierande svar från en AI.

### Källor

- [IMY – Grundläggande principer enligt GDPR](https://www.imy.se/verksamhet/dataskydd/det-har-galler-enligt-gdpr/grundlaggande-principer/)
- [OpenRouter – Data Collection](https://openrouter.ai/docs/guides/privacy/data-collection)
- [OpenRouter – Provider Logging](https://openrouter.ai/docs/guides/privacy/provider-logging)

## 8. Vem gjorde vad

Se `GRUPP.md`.

Här kompletterar vi med sådant som inte syns i Git-historiken.

## 9. AI-deklaration

| Verktyg | Del av arbetet | Vad ändrades av oss |
|---------|----------------|---------------------|
| | | |