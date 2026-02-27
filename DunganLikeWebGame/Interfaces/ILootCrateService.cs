using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface ILootCrateService
    {
        public Task<List<LootCrate>> GetAllLootCrates();
        public Task<List<PuckOwned>> OpenLootCrate(int lootCrateId, int userId);
    }
}