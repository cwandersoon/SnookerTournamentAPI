# Test Plan – Snooker Tournament API

## 1. Purpose and scope
The purpose of testing is to verify that the Snooker Tournament API fulfils requirements KRAV-01 to KRAV-07.

**In scope**
- Existing functionality: get players, get a player by id, register a player for a tournament, get tournament participants.
- New business rules developed with TDD: unique player email (KRAV-01), no duplicate registrations (KRAV-04), max 16 players per tournament (KRAV-05) and the tournament draw (KRAV-07).

**Out of scope**
- Frontend, authentication, performance and security testing.

## 2. Test objects
| Test object | Description |
|---|---|
| `PlayerService` | Create and get players, unique email rule |
| `TournamentService` | Registration rules and the draw |
| `PlayersController`, `TournamentsController` | HTTP endpoints and status codes |
| Repositories + EF Core | Saving and reading data from the database |

## 3. Test levels
| Level | Tools | What is tested |
|---|---|---|
| Unit tests | xUnit, Moq | Business logic in the services. Repositories are mocked so no database is needed. Fast and isolated. |
| Integration tests | xUnit, WebApplicationFactory, HttpClient, SQLite in-memory | Real HTTP calls through controller → service → repository → EF Core → database. Status codes and response content. |
| Acceptance assessment | Test results | Each requirement is assessed as passed or failed based on the automated tests (see `Acceptansbedomning.md`). |

New business rules were developed with Red → Green → Refactor. Boundary value analysis and equivalence partitioning were used to choose test data (e.g. 15/16 registered players, 7/8 and 9/10 players in a draw).

## 4. Test environment
- Windows, Visual Studio, .NET 8 SDK
- xUnit test project `SnookerTournamentAPI.Tests`
- Unit tests: no database (Moq)
- Integration tests: SQLite in-memory database, created empty before every test. The application database `SnookerMatchDb` is never used by the tests.
- Manual testing: Swagger against `SnookerMatchDb` on local SQL Server

## 5. Test cases
| ID | Requirement | Test case | Expected result | Level |
|---|---|---|---|---|
| TC-01 | KRAV-01 | Register a new player | 201 Created, player is saved | Unit + Integration |
| TC-02 | KRAV-01 | Register a player with an existing email | 409 Conflict, nothing is saved | Unit + Integration |
| TC-03 | KRAV-02 | Get all players | 200 OK, all players returned | Unit + Integration |
| TC-04 | KRAV-02 | Get player by id (exists / does not exist) | 200 OK / 404 Not Found | Unit + Integration |
| TC-05 | KRAV-03 | Register a registered player for a tournament | 200 OK, registration saved | Unit + Integration |
| TC-06 | KRAV-03 | Register a player that does not exist | 404 Not Found | Unit + Integration |
| TC-07 | KRAV-04 | Register the same player twice | 409 Conflict | Unit + Integration |
| TC-08 | KRAV-05 | Register when 0, 8 or 15 players are registered | Registration accepted | Unit |
| TC-09 | KRAV-05 | Register when 16 players are registered | 409 Conflict | Unit + Integration |
| TC-10 | KRAV-06 | Get tournament participants | Registered player is in the list | Unit + Integration |
| TC-11 | KRAV-07 | Draw with 8, 10 or 16 players | Players / 2 matches | Unit + Integration |
| TC-12 | KRAV-07 | Each player appears exactly once in the draw | All players appear once | Unit |
| TC-13 | KRAV-07 | Draw with 0, 6, 7 or 9 players | Draw rejected (400 Bad Request), nothing saved | Unit + Integration |

## 6. Test data
- The tests create all data they need. They do not depend on the seed data (Karlstad Snooker Open etc.).
- Unit tests: players and tournaments are created in memory and returned by the mocks.
- Integration tests: a tournament is created in the test database, players are created and registered through the API. The database is reset before each test, so the tests can be run repeatedly with the same result.

## 7. Risks
| Risk | Impact | Mitigation |
|---|---|---|
| SQLite does not behave exactly like SQL Server | A test can pass in SQLite but fail in SQL Server | Manual testing in Swagger against SQL Server |
| The draw is random | Hard to test the exact result | Test properties instead: number of matches and that each player appears once |
| Tests affect each other through shared data | Unreliable results | Database is reset before every integration test |
| Unit tests with mocks can be green while the system does not work | Integration errors are missed | Integration tests cover the main API flows |

## 8. Acceptance criteria
The system is accepted when:
- All automated tests pass (unit and integration).
- Every requirement KRAV-01 to KRAV-07 is covered by at least one test and assessed as passed.
- No known blocking bugs remain.
- The application can be started and the tests can be run without changing any code.
