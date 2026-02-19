using DunganLikeWebGame.Contexts;
using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;

namespace DunganLikeWebGame.Repositories
{
    public class MoveRepository(MainDbContext context) : IMoveRepository
    {
        public async Task<Move?> Add(Move move)
        {
            await context.AddAsync(move);
            await context.SaveChangesAsync();
            return move;
        }
    }
}