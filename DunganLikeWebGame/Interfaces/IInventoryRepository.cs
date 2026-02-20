using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IInventoryRepository
    {
        public Task<IReadOnlyList<Puck>> GetAllUserPucks(User user);
        public Task<Puck> CreatePuck(Puck puck);
        public Task<Puck> AssignPuck(Puck puck, User user);
    }
}