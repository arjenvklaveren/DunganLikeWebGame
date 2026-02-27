using DunganLikeWebGame.Contexts;
using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DunganLikeWebGame.Repositories
{
    public class LootCrateRepository(MainDbContext context) : ILootCrateRepository
    {
        public async Task<IReadOnlyList<LootCrate>> GetAll()
        {
            return await context.LootCrates.ToListAsync();
        }

        public async Task<LootCrate?> GetById(int id)
        {
            return await context.LootCrates
                .Include(l => l.LootCratePucks!)
                .ThenInclude(p => p.PuckDefinition)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}