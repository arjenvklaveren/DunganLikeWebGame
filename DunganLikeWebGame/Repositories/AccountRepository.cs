using DunganLikeWebGame.Contexts;
using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;
using DunganLikeWebGame.Objects.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DunganLikeWebGame.Repositories
{
    public class AccountRepository(MainDbContext dbContext) : IAccountRepository
    {
        public async Task<Account> Create(Account account)
        {
            if(await dbContext.Accounts.AnyAsync(a => a.Username.ToLower() == account.Username.ToLower()))
            {
               throw new Exception("Username already exists!");
            }

            await dbContext.Accounts.AddAsync(account);
            await dbContext.SaveChangesAsync();
            return account;
        }

        public Task<Account> LoginAccount(Account account)
        {
            throw new NotImplementedException();
        }

        public async Task<Account?> GetById(int Id)
        {
            Account? account = await dbContext.Accounts.FirstOrDefaultAsync(x => x.Id == Id);
            return account;
        }

        public async Task<Account?> GetByUsername(string Username)
        {
            Account? account = await dbContext.Accounts.FirstOrDefaultAsync(x => x.Username.ToLower() == Username.ToLower());
            return account;
        }

    }
}