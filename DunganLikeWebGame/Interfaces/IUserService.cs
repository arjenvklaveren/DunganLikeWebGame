using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IUserService
    {
        public Task<User> FindUser(int id);
    }
}