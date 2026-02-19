using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;

namespace DunganLikeWebGame.Services
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        public async Task<User> FindUser(int id)
        {
            User? user = await userRepository.Find(id);
            if (user != null) return user;
            else throw new Exception("User not found");
        }
    }
}