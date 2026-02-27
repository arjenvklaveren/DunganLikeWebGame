using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;

namespace DunganLikeWebGame.Services
{
    public class InventoryService(IInventoryRepository inventoryRepository) : IInventoryService
    {
        public async Task<List<PuckOwned>> GetAllUserPucks(User user)
        {
            return (await inventoryRepository.GetAllUserPucks(user)).ToList();            
        }
    }
}