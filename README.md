# Snooker Tournament API

Individuell examination i **Testdriven utveckling (TDD)** – Systemutvecklare .NET, Systementor AB.

Projektet är ett **ASP.NET Core Web API** för att hantera spelare, snookerturneringar och tävlingsanmälningar. Det bygger på det tillhandahållna startprojektet, där saknade affärsregler har utvecklats med testdriven utveckling (TDD) och verifierats med enhetstester och integrationstester.

## Tekniker

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core med SQL Server
- Code First och migrations
- Dependency Injection (DI)
- Controllers, services och repositories
- Swagger för manuell API-testning
- xUnit, Moq, WebApplicationFactory och SQLite in-memory för tester

## Förutsättningar

- .NET 8 SDK och exempelvis Visual Studio
- En lokalt installerad och startad **SQL Server** som kan nås via `localhost`
- Behörighet att skapa databasen med Windows-autentisering

## Kom igång

1. Klona repositoryt:

   ```bash
   git clone https://github.com/cwandersoon/SnookerTournamentAPI.git
   ```

2. Öppna `SnookerTournamentAPI.slnx` i Visual Studio.
3. Kontrollera anslutningssträngen i `SnookerTournamentAPI/appsettings.json`:

   ```text
   Server=localhost;Database=SnookerMatchDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True
   ```

4. Starta **SnookerTournamentAPI** med utvecklingsprofilen `http` eller `https`.
5. Öppna Swagger. Med `http`-profilen är adressen normalt:

   **http://localhost:5233/swagger**

Vid uppstart använder `DataInitializer` Entity Framework Cores `MigrateAsync()` för att applicera befintliga migrations och skapa databasen om den saknas. Därefter läggs grunddata in om respektive tabell är tom. Det behövs därför normalt inte något manuellt `Update-Database` för det medföljande databasschemat.

**Obs:** SQL Server måste vara installerad, igång och tillgänglig. Om din instans inte heter `localhost` behöver anslutningssträngen anpassas.

## Grunddata

Vid första uppstart skapas bland annat turneringen **Karlstad Snooker Open** och nio spelare, exempelvis Ronnie O'Sullivan, Judd Trump och Mark Selby. Spelarna är inte automatiskt anmälda till turneringen.

Grunddata är till för manuell kontroll i Swagger. Automatiserade tester ska skapa och isolera sin egen testdata.

## API-endpoints

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/players` | Hämta alla spelare |
| GET | `/api/players/{id}` | Hämta spelare med ID |
| POST | `/api/players` | Registrera spelare |
| GET | `/api/tournaments` | Hämta turneringar |
| GET | `/api/tournaments/{id}` | Hämta turnering med ID |
| POST | `/api/tournaments/{id}/registrations` | Anmäl en spelare till turneringen |
| GET | `/api/tournaments/{id}/players` | Hämta turneringens deltagare |
| POST | `/api/tournaments/{id}/draw` | Lotta deltagare till matcher |

Vid anmälan tar `POST /api/tournaments/{id}/registrations` emot ett **heltal** (`playerId`) som JSON i request body, till exempel `1` – inte ett objekt som `{ "playerId": 1 }`.

## Implementerade affärsregler

- **KRAV-01:** Samma e-postadress kan inte registreras två gånger (`409 Conflict`).
- **KRAV-04:** En spelare kan inte anmälas två gånger till samma turnering (`409 Conflict`).
- **KRAV-05:** En turnering kan ha max 16 spelare (`409 Conflict`).
- **KRAV-07:** Lottning kräver minst 8 spelare och ett jämnt antal. Spelarna slumpas och paras ihop två och två. Otillåten lottning ger `400 Bad Request`.

## Köra testerna

Testerna ligger i projektet `SnookerTournamentAPI.Tests`:

- `Unit/` – enhetstester av services med xUnit och Moq (repositories mockas, ingen databas behövs).
- `Integration/` – integrationstester med `WebApplicationFactory` och `HttpClient` mot en isolerad **SQLite in-memory**-databas.

Kör alla tester i Visual Studio via **Test → Test Explorer → Run All**, eller från terminalen:

```bash
dotnet test
```

Integrationstesterna använder **inte** `SnookerMatchDb`. Applikationen startas i miljön `Testing`, där `DataInitializer` hoppas över, och databasen byts mot SQLite in-memory. Databasen nollställs före varje test så att testerna kan köras upprepade gånger med samma resultat. SQL Server behöver inte vara igång för att köra testerna.

## Dokumentation

- [Testplan (engelska)](docs/TestPlan.md)
- [Acceptansbedömning](docs/Acceptansbedomning.md)
- [Felrapport](docs/Felrapport.md)
