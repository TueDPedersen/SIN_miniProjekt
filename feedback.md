# Feedback på Lufthavns Informationssystem - Tue

Godt arbejde med dit mini-projekt! Du har fået de vigtigste komponenter til at spille sammen, og din struktur er logisk og let at følge.

## 1. ASP.NET Core Web API
- **Endpoints:** Rigtig flot brug af HTTP-verber (POST, PUT, DELETE) og korrekte statuskoder. Det følger REST-principperne godt.
- **Service-lag:** Det er super godt, at du har trukket logikken ud i `Flight_Service` i stedet for at have det hele i controlleren. Det gør koden testbar.
- **Navngivning:** I C# bruger vi normalt `PascalCase` til metoder (f.eks. `CreateFlight` i stedet for `createFlight`). Jeg har rettet et par af disse som eksempler.

## 2. RabbitMQ Integration
- **Struktur:** Din `RabbitMQ_Service` er simpel og effektiv.
- **Forbindelseshåndtering:** Lige nu er servicen registreret som `Scoped`. For RabbitMQ-forbindelser er det ofte bedre at bruge `Singleton`, da det er dyrt at åbne/lukke forbindelser for hvert request.
- **Blocking Calls:** Du bruger `.Result` og `.Wait()` i din constructor. Det kan i nogle tilfælde skabe "deadlocks". Det er bedre at bruge asynkron initialisering eller lade RabbitMQ håndtere det "lazy".

## 3. Konsol Applikation (Flight Info Screen)
- **Modtagelse:** Den modtager beskeder korrekt via Fanout.
- **Logik-optimering:** Jeg lagde mærke til, at hver gang der kommer en opdatering, tilføjer du flyet til listen. Hvis et fly bliver opdateret i API'et, vil det fremstå to gange på skærmen. Jeg har rettet logikken, så den kigger efter eksisterende flynumre.

## 4. Generel Kodekvalitet
- **Enum:** Din `Status` enum bruger camelCase (`onTime`). Standard i C# er PascalCase (`OnTime`).
- **Clean Architecture:** Du er godt på vej med adskillelse af Models, Services og Controllers.

Rigtig flot indsats! Systemet fungerer præcis som det skal i forhold til opgaven.
