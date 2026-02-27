using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Objects.DTOs;

namespace DunganLikeWebGame.Interfaces
{
    public interface IMatchService
    {
        public Task<Match> EstablishMatch(User user);
        public Task<List<Match>> GetAllMatchesByUserId(int id);
        public Task<MatchDTO?> GetMatchById(int id);

        public Task<Move> MakeMove(Move move);
        public Task<IReadOnlyList<Move>> GetMatchMoves(int matchId, int? userId = null);
    }
}