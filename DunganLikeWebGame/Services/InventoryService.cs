using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;

namespace DunganLikeWebGame.Services
{
    public class InventoryService(IInventoryRepository inventoryRepository) : IInventoryService
    {
        public async Task<List<Puck>> GetAllUserPucks(User user)
        {
            return (await inventoryRepository.GetAllUserPucks(user)).ToList();
        }
    }
}