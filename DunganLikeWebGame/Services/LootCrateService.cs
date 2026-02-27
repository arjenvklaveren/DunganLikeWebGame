using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;

namespace DunganLikeWebGame.Services
{
    public class LootCrateService(ILootCrateRepository lootCrateRepository, IInventoryRepository inventoryRepository) : ILootCrateService
    {
        public async Task<List<LootCrate>> GetAllLootCrates()
        {
            return (await lootCrateRepository.GetAll()).ToList();
        }

        public async Task<List<PuckOwned>> OpenLootCrate(int lootCrateId, int userId)
        {
            LootCrate? lootCrate = await lootCrateRepository.GetById(lootCrateId);
            if (lootCrate == null) throw new Exception("Lootcrate not found!");

            List<PuckLootCrate> lootCrateContents = DetermineLootCrateContents(lootCrate);

            List<PuckOwned> newOwnedPucks = new List<PuckOwned>();
            foreach (PuckLootCrate cratePuck in lootCrateContents)
            {
                PuckOwned ownedPuck = new PuckOwned
                {
                    OwnerId = userId,
                    PuckDefinitionId = cratePuck.PuckDefinitionId
                };

                ownedPuck = await inventoryRepository.CreatePuck(ownedPuck);
                newOwnedPucks.Add(ownedPuck);
            }

            return newOwnedPucks;
        }

        List<PuckLootCrate> DetermineLootCrateContents(LootCrate lootCrate)
        {
            List<PuckLootCrate> rewardPucks = new List<PuckLootCrate>();
            Dictionary<PuckLootCrate, (int, int)> lootCratePuckOddsMap = new Dictionary<PuckLootCrate, (int, int)>();

            int totalTicketCount = 0;
            int currentTicketIndex = 0;
            foreach (PuckLootCrate lootCratePuck in lootCrate.LootCratePucks)
            {
                lootCratePuckOddsMap.Add(lootCratePuck, (currentTicketIndex, currentTicketIndex + lootCratePuck.OddsTickets - 1));
                currentTicketIndex += lootCratePuck.OddsTickets;
                totalTicketCount += lootCratePuck.OddsTickets;
            }

            if (totalTicketCount == 0) return rewardPucks;

            for(int i = 0; i < lootCrate.RewardAmount; i++)
            {
                int randomTicketIndex = Random.Shared.Next(0, totalTicketCount);

                foreach(var lootCrateMapItem in lootCratePuckOddsMap)
                {
                    if(randomTicketIndex >= lootCrateMapItem.Value.Item1 && randomTicketIndex <= lootCrateMapItem.Value.Item2)
                    {
                        rewardPucks.Add(lootCrateMapItem.Key);
                        break;
                    }
                }
            }

            return rewardPucks;
        }
    }
}