using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests.Unit
{
    public class PlayerServiceTests
    {
        private readonly Mock<IPlayerRepository> _playerRepositoryMock = new();
        private readonly PlayerService _playerService;

        public PlayerServiceTests()
        {
            _playerService = new PlayerService(_playerRepositoryMock.Object);
        }

        [Fact]
        public async Task CreateAsync_EmailAlreadyExists_ReturnsNullAndDoesNotSave()
        {
            // Arrange
            var player = new Player { FirstName = "Anna", LastName = "Svensson", Email = "anna@test.se" };
            _playerRepositoryMock.Setup(r => r.EmailExistsAsync(player.Email)).ReturnsAsync(true);

            // Act
            var result = await _playerService.CreateAsync(player);

            // Assert
            Assert.Null(result);
            _playerRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Player>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_NewEmail_SavesAndReturnsPlayer()
        {
            // Arrange
            var player = new Player { FirstName = "Erik", LastName = "Berg", Email = "erik@test.se" };
            _playerRepositoryMock.Setup(r => r.EmailExistsAsync(player.Email)).ReturnsAsync(false);

            // Act
            var result = await _playerService.CreateAsync(player);

            // Assert
            Assert.Equal(player, result);
            _playerRepositoryMock.Verify(r => r.AddAsync(player), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_PlayersExist_ReturnsAllPlayers()
        {
            // Arrange
            var players = new List<Player>
            {
                new() { Id = 1, FirstName = "Anna", LastName = "Svensson", Email = "anna@test.se" },
                new() { Id = 2, FirstName = "Erik", LastName = "Berg", Email = "erik@test.se" }
            };
            _playerRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(players);

            // Act
            var result = await _playerService.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal(players, result);
        }

        [Fact]
        public async Task GetAllAsync_NoPlayers_ReturnsEmptyList()
        {
            // Arrange
            _playerRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Player>());

            // Act
            var result = await _playerService.GetAllAsync();

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_PlayerExists_ReturnsPlayer()
        {
            // Arrange
            var player = new Player { Id = 1, FirstName = "Anna", LastName = "Svensson", Email = "anna@test.se" };
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(player);

            // Act
            var result = await _playerService.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("anna@test.se", result.Email);
        }

        [Fact]
        public async Task GetByIdAsync_PlayerDoesNotExist_ReturnsNull()
        {
            // Arrange
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Player?)null);

            // Act
            var result = await _playerService.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }
    }
}
