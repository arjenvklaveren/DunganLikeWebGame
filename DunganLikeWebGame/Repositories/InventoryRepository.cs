using DunganLikeWebGame.Contexts;
using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DunganLikeWebGame.Repositories
{
    public class InventoryRepository(MainDbContext context) : IInventoryRepository
    {
        public async Task<IReadOnlyList<PuckOwned>> GetAllUserPucks(User user)
        {
            //TEMP 
            user.Id = 0;

            return await context.OwnedPucks
                .Where(x => x.OwnerId == user.Id)
                .Include(o => o.Owner)
                .Include(d => d.PuckDefinition)
                .OrderBy(x => x.PuckDefinitionId)
                .ToListAsync();
        }

        public async Task<PuckOwned> CreatePuck(PuckOwned puck)
        {
            await context.OwnedPucks.AddAsync(puck);
            await context.SaveChangesAsync();
            return puck;
        }

        public async Task<PuckOwned> AssignPuck(PuckOwned puck, User user)
        {
            throw new NotImplementedException();
        }
    }
}