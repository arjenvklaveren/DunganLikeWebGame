using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IInventoryRepository
    {
        public Task<IReadOnlyList<PuckOwned>> GetAllUserPucks(User user);
        public Task<PuckOwned> CreatePuck(PuckOwned puck);
        public Task<PuckOwned> AssignPuck(PuckOwned puck, User user);
    }
}