using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IMoveRepository
    {
        public Task<Move?> Add(Move move);
    }
}