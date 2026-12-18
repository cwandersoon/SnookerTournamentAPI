# Acceptansbedömning – Snooker Tournament API

Bedömningen bygger på resultatet av de automatiserade testerna. Samtliga 37 tester (27 enhetstester och 10 integrationstester) passerar.

| Krav | Resultat | Kommentar | Underlag (tester) |
|---|---|---|---|
| KRAV-01 Registrera spelare | Godkänd | Spelare kan registreras och samma e-post nekas med 409 Conflict | `CreateAsync_NewEmail_SavesAndReturnsPlayer`, `CreateAsync_EmailAlreadyExists_ReturnsNullAndDoesNotSave`, `PostPlayer_ValidPlayer_ReturnsCreatedAndPlayerCanBeFetched`, `PostPlayer_DuplicateEmail_ReturnsConflict` |
| KRAV-02 Visa spelare | Godkänd | Alla spelare och en specifik spelare kan hämtas, okänt id ger 404 | `GetAllAsync_PlayersExist_ReturnsAllPlayers`, `GetByIdAsync_PlayerExists_ReturnsPlayer`, `GetByIdAsync_PlayerDoesNotExist_ReturnsNull`, `GetPlayers_TwoPlayersCreated_ReturnsBothPlayers`, `GetPlayerById_UnknownId_ReturnsNotFound` |
| KRAV-03 Anmälan till turnering | Godkänd | Endast registrerade spelare kan anmälas, okänd spelare ger 404 | `RegisterPlayerAsync_RegisteredPlayer_ReturnsSuccessAndSavesRegistration`, `RegisterPlayerAsync_PlayerNotFound_ReturnsPlayerNotFound`, `RegisterPlayer_RegisteredPlayer_PlayerAppearsInParticipantList`, `RegisterPlayer_UnknownPlayer_ReturnsNotFound` |
| KRAV-04 Dubbelanmälan | Godkänd | Andra anmälan av samma spelare nekas med 409 Conflict | `RegisterPlayerAsync_PlayerAlreadyRegistered_ReturnsAlreadyRegistered`, `RegisterPlayer_SamePlayerTwice_ReturnsConflict` |
| KRAV-05 Max 16 deltagare | Godkänd | Anmälan godkänns upp till 15 anmälda, den 17:e spelaren nekas | `RegisterPlayerAsync_TournamentNotFull_ReturnsSuccess` (0, 8, 15), `RegisterPlayerAsync_TournamentFull_ReturnsTournamentFull` (16, 17), `RegisterPlayer_TournamentHas16Players_ReturnsConflict` |
| KRAV-06 Visa deltagare | Godkänd | Anmälda spelare visas i deltagarlistan | `GetPlayersAsync_PlayersRegistered_ReturnsRegisteredPlayers`, `GetPlayersAsync_NoPlayersRegistered_ReturnsEmptyList`, `RegisterPlayer_RegisteredPlayer_PlayerAppearsInParticipantList` |
| KRAV-07 Lottning | Godkänd | Lottning med minst 8 och jämnt antal ger spelare/2 matcher, varje spelare förekommer en gång, färre än 8 eller udda antal nekas med 400 | `DrawMatchesAsync_ValidPlayerCount_CreatesHalfAsManyMatches` (8, 10, 16), `DrawMatchesAsync_EightPlayers_EachPlayerAppearsExactlyOnce`, `DrawMatchesAsync_InvalidPlayerCount_ThrowsAndDoesNotSave` (0, 6, 7, 9), `Draw_EightPlayersRegistered_ReturnsFourMatches`, `Draw_SevenPlayersRegistered_ReturnsBadRequest` |

## API-test kopplat till krav
`RegisterPlayer_RegisteredPlayer_PlayerAppearsInParticipantList` verifierar KRAV-03 och KRAV-06. Testet skapar en spelare via `POST /api/players`, anmäler spelaren via `POST /api/tournaments/{id}/registrations` och kontrollerar via `GET /api/tournaments/{id}/players` att spelaren finns i deltagarlistan. Det motsvarar acceptanskriteriet: *"En registrerad spelare ska kunna anmälas till en turnering och visas i deltagarlistan."*

## Sammanfattande bedömning
Samtliga krav KRAV-01 – KRAV-07 är uppfyllda och verifierade med både enhetstester och integrationstester. Det fel som hittades under arbetet (se `Felrapport.md`) är åtgärdat och verifierat med tester. Inga kända blockerande fel återstår.

Systemet bedöms därför som **godkänt** utifrån kravspecifikationen.

Att alla tester är gröna betyder inte att systemet är felfritt. Integrationstesterna körs mot SQLite och inte SQL Server, och därför har API:t även testats manuellt i Swagger mot `SnookerMatchDb`.
