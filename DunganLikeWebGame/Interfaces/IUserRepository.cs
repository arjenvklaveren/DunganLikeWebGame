using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IUserRepository
    {
        public Task<User> Create(int accountId);
        public Task<User?> Find(int id);
        public Task<User?> GetByAccountId(int id);
        public Task<List<User>?> GetTopRated(int amount);
    }
}