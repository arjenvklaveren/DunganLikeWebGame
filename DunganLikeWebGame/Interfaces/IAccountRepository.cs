using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Interfaces
{
    public interface IAccountRepository
    {
        public Task<Account> Create(Account account);
        public Task<Account?> GetByUsername(string Username);
        public Task<Account?> GetById(int Id);
    }
}