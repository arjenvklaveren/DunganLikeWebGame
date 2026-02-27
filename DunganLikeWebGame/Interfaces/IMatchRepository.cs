using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IMatchRepository
    {
        public Task<Match?> Create(Match match);
        public Task<Match?> FindInRange(User rating);
        public Task<IReadOnlyList<Match>?> GetAllByUserId(int id, bool includeConcluded = false);
        public Task<Match?> GetById(int id);
        public Task<Match> Update(Match match);
    }
}