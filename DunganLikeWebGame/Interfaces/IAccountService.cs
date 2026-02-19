using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Objects.DTOs;

namespace DunganLikeWebGame.Interfaces
{
    public interface IAccountService
    {
        public Task CreateNewAccount(AccountDTO accountDTO);
        public Task<LoginDTO> LoginWithAccount(LoginDTO accountDTO);
    }
}