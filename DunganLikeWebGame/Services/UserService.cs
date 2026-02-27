using System.Security.Claims;
using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;

namespace DunganLikeWebGame.Services
{
    public class UserService(IUserRepository userRepository, AuthenticationStateProvider authenticationStateProvider) : IUserService
    {
        public async Task<User> FindUser(int id)
        {
            User? user = await userRepository.Find(id);
            if (user != null) return user;
            else throw new Exception("User not found");
        }

        public async Task<int?> GetCurrentAuthUserId()
        {
            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            if (authState.User == null) return null;
            return int.Parse(authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        }

        public async Task<List<User>> GetLeaderBoard(int userAmount)
        {
            return await userRepository.GetTopRated(userAmount) ?? [];
        }
    }
}