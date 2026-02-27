using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IInventoryService
    {
        public Task<List<PuckOwned>> GetAllUserPucks(User user);
    }
}