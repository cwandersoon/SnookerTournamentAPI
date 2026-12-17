using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Tests.Integration
{
    public class ApiIntegrationTests : IClassFixture<TestWebApplicationFactory>, IAsyncLifetime
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public ApiIntegrationTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        public async Task InitializeAsync()
        {
            await _factory.ResetDatabaseAsync();
        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }

        private async Task<int> CreateTournamentAsync()
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var tournament = new Tournament { Name = "Test Open" };
            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            return tournament.Id;
        }

        private async Task<Player> CreatePlayerAsync(int number)
        {
            var player = new Player { FirstName = $"Spelare{number}", LastName = "Test", Email = $"spelare{number}@test.se" };
            var response = await _client.PostAsJsonAsync("/api/players", player);
            return (await response.Content.ReadFromJsonAsync<Player>())!;
        }

        private async Task RegisterPlayersAsync(int tournamentId, int count)
        {
            for (int i = 1; i <= count; i++)
            {
                var player = await CreatePlayerAsync(i);
                await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", player.Id);
            }
        }

        [Fact]
        public async Task PostPlayer_ValidPlayer_ReturnsCreatedAndPlayerCanBeFetched()
        {
            // Arrange
            var player = new Player { FirstName = "Anna", LastName = "Svensson", Email = "anna@test.se" };

            // Act
            var postResponse = await _client.PostAsJsonAsync("/api/players", player);
            var createdPlayer = await postResponse.Content.ReadFromJsonAsync<Player>();
            var getResponse = await _client.GetAsync($"/api/players/{createdPlayer!.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            var fetchedPlayer = await getResponse.Content.ReadFromJsonAsync<Player>();
            Assert.Equal("anna@test.se", fetchedPlayer!.Email);
        }

        [Fact]
        public async Task PostPlayer_DuplicateEmail_ReturnsConflict()
        {
            // Arrange
            var player = new Player { FirstName = "Anna", LastName = "Svensson", Email = "anna@test.se" };
            await _client.PostAsJsonAsync("/api/players", player);
            var duplicate = new Player { FirstName = "Erik", LastName = "Berg", Email = "anna@test.se" };

            // Act
            var response = await _client.PostAsJsonAsync("/api/players", duplicate);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task GetPlayers_TwoPlayersCreated_ReturnsBothPlayers()
        {
            // Arrange
            await CreatePlayerAsync(1);
            await CreatePlayerAsync(2);

            // Act
            var response = await _client.GetAsync("/api/players");
            var players = await response.Content.ReadFromJsonAsync<List<Player>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(2, players!.Count);
        }

        [Fact]
        public async Task GetPlayerById_UnknownId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/players/999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task RegisterPlayer_RegisteredPlayer_PlayerAppearsInParticipantList()
        {
            // Arrange
            var tournamentId = await CreateTournamentAsync();
            var player = await CreatePlayerAsync(1);

            // Act
            var registerResponse = await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", player.Id);
            var participantsResponse = await _client.GetAsync($"/api/tournaments/{tournamentId}/players");
            var participants = await participantsResponse.Content.ReadFromJsonAsync<List<Player>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
            Assert.Equal(HttpStatusCode.OK, participantsResponse.StatusCode);
            Assert.Contains(participants!, p => p.Id == player.Id);
        }

        [Fact]
        public async Task RegisterPlayer_UnknownPlayer_ReturnsNotFound()
        {
            // Arrange
            var tournamentId = await CreateTournamentAsync();

            // Act
            var response = await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", 999);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task RegisterPlayer_SamePlayerTwice_ReturnsConflict()
        {
            // Arrange
            var tournamentId = await CreateTournamentAsync();
            var player = await CreatePlayerAsync(1);
            await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", player.Id);

            // Act
            var response = await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", player.Id);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task RegisterPlayer_TournamentHas16Players_ReturnsConflict()
        {
            // Arrange
            var tournamentId = await CreateTournamentAsync();
            await RegisterPlayersAsync(tournamentId, 16);
            var extraPlayer = await CreatePlayerAsync(17);

            // Act
            var response = await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", extraPlayer.Id);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task Draw_EightPlayersRegistered_ReturnsFourMatches()
        {
            // Arrange
            var tournamentId = await CreateTournamentAsync();
            await RegisterPlayersAsync(tournamentId, 8);

            // Act
            var response = await _client.PostAsync($"/api/tournaments/{tournamentId}/draw", null);
            var matches = await response.Content.ReadFromJsonAsync<List<Match>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(4, matches!.Count);
        }

        [Fact]
        public async Task Draw_SevenPlayersRegistered_ReturnsBadRequest()
        {
            // Arrange
            var tournamentId = await CreateTournamentAsync();
            await RegisterPlayersAsync(tournamentId, 7);

            // Act
            var response = await _client.PostAsync($"/api/tournaments/{tournamentId}/draw", null);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
