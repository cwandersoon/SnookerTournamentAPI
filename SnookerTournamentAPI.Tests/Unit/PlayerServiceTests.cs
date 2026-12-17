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
    }
}
