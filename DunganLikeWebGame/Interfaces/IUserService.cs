using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IUserService
    {
        public Task<User> FindUser(int id);
        public Task<int?> GetCurrentAuthUserId();
        public Task<List<User>> GetLeaderBoard(int userAmount); 
    }
}