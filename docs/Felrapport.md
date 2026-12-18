# Felrapport

## Titel
Lottning av turnering ger 500 Internal Server Error

## Beskrivning
`POST /api/tournaments/{id}/draw` kraschar alltid med 500 Internal Server Error. Det går inte att lotta en turnering, oavsett antal anmälda spelare. Felet gör att KRAV-07 inte är uppfyllt. När för få spelare är anmälda får användaren dessutom inget begripligt felmeddelande.

## Förutsättningar
- Startprojektet (före implementationen av KRAV-07)
- Databasen `SnookerMatchDb` med startdata

## Steg för att återskapa
1. Starta API:t och öppna Swagger.
2. Anmäl 8 spelare till turnering 1 via `POST /api/tournaments/1/registrations` (body: `1`, `2` ... `8`).
3. Anropa `POST /api/tournaments/1/draw`.

## Förväntat beteende
- Med 8 anmälda spelare: `200 OK` och 4 matcher där varje spelare förekommer en gång.
- Med färre än 8 eller ett udda antal spelare: lottningen nekas med ett tydligt felmeddelande (`400 Bad Request`).

## Faktiskt beteende
`500 Internal Server Error` i båda fallen. Loggen visar:
```
System.NotImplementedException: The method or operation is not implemented.
   at SnookerTournamentAPI.Services.TournamentService.CreateDraw(...)
```

## Frekvens
Alltid.

## Allvarlighetsgrad och prioritet
- Severity: Hög – en hel funktion (lottning) fungerar inte.
- Priority: Hög – lottningen krävs för att en turnering ska kunna genomföras.

## Systeminformation
- Windows, Visual Studio, .NET 8
- ASP.NET Core Web API, Entity Framework Core 8, SQL Server (localhost)
- Testat via Swagger (Development-profil)

## Status
Åtgärdat. `CreateDraw` är implementerad och kontrollerar minst 8 spelare och jämnt antal. Controllern returnerar `400 Bad Request` vid otillåten lottning. Verifierat med testerna `DrawMatchesAsync_*` (enhetstester) och `Draw_EightPlayersRegistered_ReturnsFourMatches` / `Draw_SevenPlayersRegistered_ReturnsBadRequest` (integrationstester).
