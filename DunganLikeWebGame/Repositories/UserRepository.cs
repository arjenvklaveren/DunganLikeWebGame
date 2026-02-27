using DunganLikeWebGame.Contexts;
using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DunganLikeWebGame.Repositories
{
    public class UserRepository(MainDbContext context) : IUserRepository
    {
        public async Task<User> Create(int accountId)
        {
            User newUser = new User
            {
                Rating = 1000,
                Currency = 1000,
                AccountId = accountId
            };

            context.Users.Add(newUser);
            await context.SaveChangesAsync();

            return newUser;
        }

        public async Task<User?> Find(int id)
        {
            User? user = await context.Users
                .Include(u => u.Account)
                .FirstOrDefaultAsync(u => u.Id == id);
            return user;
        }

        public async Task<User?> GetByAccountId(int id)
        {
            return await context.Users.Where(x => x.AccountId == id).FirstOrDefaultAsync();
        }

        public async Task<List<User>?> GetTopRated(int amount)
        {
            return await context.Users.OrderByDescending(x => x.Rating).Take(amount).ToListAsync();
        }
    }
}