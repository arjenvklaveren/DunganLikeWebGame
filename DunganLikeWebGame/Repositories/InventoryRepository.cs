using DunganLikeWebGame.Contexts;
using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DunganLikeWebGame.Repositories
{
    public class InventoryRepository(MainDbContext context) : IInventoryRepository
    {
        public async Task<IReadOnlyList<Puck>> GetAllUserPucks(User user)
        {
            return await context.Pucks
                .Where(x => x.OwnerId == user.Id)
                .Include(o => o.Owner)
                .Include(d => d.PuckDefinition)
                .ToListAsync();
        }

        public async Task<Puck> CreatePuck(Puck puck)
        {
            throw new NotImplementedException();
        }

        public async Task<Puck> AssignPuck(Puck puck, User user)
        {
            throw new NotImplementedException();
        }
    }
}