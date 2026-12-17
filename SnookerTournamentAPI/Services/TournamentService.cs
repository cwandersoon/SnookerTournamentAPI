using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;

namespace SnookerTournamentAPI.Services
{
    public class TournamentService : ITournamentService
    {
        private const int MaxPlayers = 16;
        private const int MinPlayersForDraw = 8;

        private readonly ITournamentRepository _tournamentRepository;
        private readonly IPlayerRepository _playerRepository;

        public TournamentService(ITournamentRepository tournamentRepository,
        IPlayerRepository playerRepository)
        {
            _tournamentRepository = tournamentRepository;
            _playerRepository = playerRepository;
        }

        public async Task<List<Tournament>> GetAllAsync()
        {
            return await _tournamentRepository.GetAllAsync();
        }

        public async Task<Tournament?> GetByIdAsync(int id)
        {
            return await _tournamentRepository.GetByIdAsync(id);
        }

        public async Task<RegistrationResult> RegisterPlayerAsync(
            int tournamentId, int playerId)
        {
            var tournament =
                await _tournamentRepository.GetByIdAsync(tournamentId);

            if (tournament is null)
                return RegistrationResult.TournamentNotFound;

            var player =
                await _playerRepository.GetByIdAsync(playerId);

            if (player is null)
                return RegistrationResult.PlayerNotFound;

            if (await _tournamentRepository.IsPlayerRegisteredAsync(tournamentId, playerId))
                return RegistrationResult.AlreadyRegistered;

            if (await _tournamentRepository.GetRegistrationCountAsync(tournamentId) >= MaxPlayers)
                return RegistrationResult.TournamentFull;

            var registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                PlayerId = playerId
            };

            await _tournamentRepository.AddRegistrationAsync(registration);

            return RegistrationResult.Success;
        }

        public async Task<List<Player>> GetPlayersAsync(int tournamentId)
        {
            return await _tournamentRepository.GetPlayersAsync(tournamentId);
        }

        public async Task<List<Match>> DrawMatchesAsync(int tournamentId)
        {
            var players = await _tournamentRepository.GetPlayersAsync(tournamentId);

            var matches = CreateDraw(tournamentId, players);

            await _tournamentRepository.AddMatchesAsync(matches);

            return matches;
        }

        private static List<Match> CreateDraw(int tournamentId, List<Player> players)
        {
            if (players.Count < MinPlayersForDraw || players.Count % 2 != 0)
                throw new InvalidOperationException("Lottning kräver minst 8 spelare och ett jämnt antal.");

            var shuffledPlayers = players.OrderBy(p => Random.Shared.Next()).ToList();
            var matches = new List<Match>();

            for (int i = 0; i < shuffledPlayers.Count; i += 2)
            {
                matches.Add(new Match
                {
                    TournamentId = tournamentId,
                    Player1Id = shuffledPlayers[i].Id,
                    Player2Id = shuffledPlayers[i + 1].Id
                });
            }

            return matches;
        }
    }
}
