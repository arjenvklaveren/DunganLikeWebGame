using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IUserRepository
    {
        public Task<User> Create(int accountId);
        public Task<User?> Find(int id);
    }
}