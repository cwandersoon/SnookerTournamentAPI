using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using Match = SnookerTournamentAPI.Models.Match;

namespace SnookerTournamentAPI.Tests.Unit
{
    public class TournamentServiceTests
    {
        private const int TournamentId = 1;
        private const int PlayerId = 1;

        private readonly Mock<ITournamentRepository> _tournamentRepositoryMock = new();
        private readonly Mock<IPlayerRepository> _playerRepositoryMock = new();
        private readonly TournamentService _tournamentService;

        public TournamentServiceTests()
        {
            _tournamentService = new TournamentService(_tournamentRepositoryMock.Object, _playerRepositoryMock.Object);
        }

        private void SetupTournamentAndPlayer(int registrationCount = 0, bool alreadyRegistered = false)
        {
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(TournamentId))
                .ReturnsAsync(new Tournament { Id = TournamentId, Name = "Test Open" });
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(PlayerId))
                .ReturnsAsync(new Player { Id = PlayerId, FirstName = "Anna", LastName = "Svensson", Email = "anna@test.se" });
            _tournamentRepositoryMock.Setup(r => r.IsPlayerRegisteredAsync(TournamentId, PlayerId))
                .ReturnsAsync(alreadyRegistered);
            _tournamentRepositoryMock.Setup(r => r.GetRegistrationCountAsync(TournamentId))
                .ReturnsAsync(registrationCount);
        }

        [Fact]
        public async Task RegisterPlayerAsync_RegisteredPlayer_ReturnsSuccessAndSavesRegistration()
        {
            // Arrange
            SetupTournamentAndPlayer();

            // Act
            var result = await _tournamentService.RegisterPlayerAsync(TournamentId, PlayerId);

            // Assert
            Assert.Equal(RegistrationResult.Success, result);
            _tournamentRepositoryMock.Verify(r => r.AddRegistrationAsync(
                It.Is<TournamentRegistration>(tr => tr.TournamentId == TournamentId && tr.PlayerId == PlayerId)), Times.Once);
        }

        [Fact]
        public async Task RegisterPlayerAsync_PlayerNotFound_ReturnsPlayerNotFound()
        {
            // Arrange
            SetupTournamentAndPlayer();
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(PlayerId)).ReturnsAsync((Player?)null);

            // Act
            var result = await _tournamentService.RegisterPlayerAsync(TournamentId, PlayerId);

            // Assert
            Assert.Equal(RegistrationResult.PlayerNotFound, result);
            _tournamentRepositoryMock.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_TournamentNotFound_ReturnsTournamentNotFound()
        {
            // Arrange
            SetupTournamentAndPlayer();
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(TournamentId)).ReturnsAsync((Tournament?)null);

            // Act
            var result = await _tournamentService.RegisterPlayerAsync(TournamentId, PlayerId);

            // Assert
            Assert.Equal(RegistrationResult.TournamentNotFound, result);
            _tournamentRepositoryMock.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_PlayerAlreadyRegistered_ReturnsAlreadyRegistered()
        {
            // Arrange
            SetupTournamentAndPlayer(alreadyRegistered: true);

            // Act
            var result = await _tournamentService.RegisterPlayerAsync(TournamentId, PlayerId);

            // Assert
            Assert.Equal(RegistrationResult.AlreadyRegistered, result);
            _tournamentRepositoryMock.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(8)]
        [InlineData(15)]
        public async Task RegisterPlayerAsync_TournamentNotFull_ReturnsSuccess(int registrationCount)
        {
            // Arrange
            SetupTournamentAndPlayer(registrationCount);

            // Act
            var result = await _tournamentService.RegisterPlayerAsync(TournamentId, PlayerId);

            // Assert
            Assert.Equal(RegistrationResult.Success, result);
        }

        [Theory]
        [InlineData(16)]
        [InlineData(17)]
        public async Task RegisterPlayerAsync_TournamentFull_ReturnsTournamentFull(int registrationCount)
        {
            // Arrange
            SetupTournamentAndPlayer(registrationCount);

            // Act
            var result = await _tournamentService.RegisterPlayerAsync(TournamentId, PlayerId);

            // Assert
            Assert.Equal(RegistrationResult.TournamentFull, result);
            _tournamentRepositoryMock.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        private static List<Player> CreatePlayers(int count)
        {
            return Enumerable.Range(1, count)
                .Select(i => new Player { Id = i, FirstName = $"Spelare{i}", LastName = "Test", Email = $"spelare{i}@test.se" })
                .ToList();
        }

        [Theory]
        [InlineData(8)]
        [InlineData(10)]
        [InlineData(16)]
        public async Task DrawMatchesAsync_ValidPlayerCount_CreatesHalfAsManyMatches(int playerCount)
        {
            // Arrange
            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(TournamentId)).ReturnsAsync(CreatePlayers(playerCount));

            // Act
            var matches = await _tournamentService.DrawMatchesAsync(TournamentId);

            // Assert
            Assert.Equal(playerCount / 2, matches.Count);
            Assert.All(matches, m => Assert.Equal(TournamentId, m.TournamentId));
            _tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(matches), Times.Once);
        }

        [Fact]
        public async Task DrawMatchesAsync_EightPlayers_EachPlayerAppearsExactlyOnce()
        {
            // Arrange
            var players = CreatePlayers(8);
            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(TournamentId)).ReturnsAsync(players);

            // Act
            var matches = await _tournamentService.DrawMatchesAsync(TournamentId);

            // Assert
            var drawnPlayerIds = matches.SelectMany(m => new[] { m.Player1Id, m.Player2Id }).OrderBy(id => id).ToList();
            var expectedPlayerIds = players.Select(p => p.Id).OrderBy(id => id).ToList();
            Assert.Equal(expectedPlayerIds, drawnPlayerIds);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        [InlineData(7)]
        [InlineData(9)]
        public async Task DrawMatchesAsync_InvalidPlayerCount_ThrowsAndDoesNotSave(int playerCount)
        {
            // Arrange
            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(TournamentId)).ReturnsAsync(CreatePlayers(playerCount));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _tournamentService.DrawMatchesAsync(TournamentId));
            _tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(It.IsAny<List<Match>>()), Times.Never);
        }

        [Fact]
        public async Task GetPlayersAsync_PlayersRegistered_ReturnsRegisteredPlayers()
        {
            // Arrange
            var players = CreatePlayers(3);
            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(TournamentId)).ReturnsAsync(players);

            // Act
            var result = await _tournamentService.GetPlayersAsync(TournamentId);

            // Assert
            Assert.Equal(3, result.Count);
            Assert.Equal(players, result);
        }

        [Fact]
        public async Task GetPlayersAsync_NoPlayersRegistered_ReturnsEmptyList()
        {
            // Arrange
            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(TournamentId)).ReturnsAsync(new List<Player>());

            // Act
            var result = await _tournamentService.GetPlayersAsync(TournamentId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_TournamentExists_ReturnsTournament()
        {
            // Arrange
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(TournamentId))
                .ReturnsAsync(new Tournament { Id = TournamentId, Name = "Test Open" });

            // Act
            var result = await _tournamentService.GetByIdAsync(TournamentId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Open", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_TournamentDoesNotExist_ReturnsNull()
        {
            // Arrange
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tournament?)null);

            // Act
            var result = await _tournamentService.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }
    }
}
