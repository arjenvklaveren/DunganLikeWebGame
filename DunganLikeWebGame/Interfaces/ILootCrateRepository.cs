using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface ILootCrateRepository
    {
        public Task<IReadOnlyList<LootCrate>> GetAll();
        public Task<LootCrate?> GetById(int id);
    }
}