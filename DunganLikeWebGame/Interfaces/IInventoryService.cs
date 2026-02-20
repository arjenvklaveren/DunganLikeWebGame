using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IInventoryService
    {
        public Task<List<Puck>> GetAllUserPucks(User user);
    }
}