using System.Security.Claims;
using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;
using DunganLikeWebGame.Objects.DTOs;
using DunganLikeWebGame.Repositories;
using Isopoh.Cryptography.Argon2;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;

namespace DunganLikeWebGame.Services
{
    public class AccountService(IAccountRepository accountRepository, IUserRepository userRepository) : IAccountService
    {
        public async Task CreateNewAccount(AccountDTO accountDTO)
        {
            Account account = new Account
            {
                Username = accountDTO.Username,
                Password = Argon2.Hash(accountDTO.Password),
                CreatedAt = DateTime.UtcNow
            };

            await accountRepository.Create(account);
            await userRepository.Create(account.Id);
        }

        public async Task<LoginDTO> LoginWithAccount(LoginDTO loginDTO)
        {
            Account? account = await accountRepository.GetByUsername(loginDTO.Username) ?? throw new Exception("Account not found!");

            //TODO REPLACE WITH TOKEN
            if (Argon2.Verify(account.Password, loginDTO.Password))
            {
                int userId = (await userRepository.GetByAccountId(account.Id))!.Id;
                loginDTO.Id = userId;
                return loginDTO;
            }
            else throw new Exception("Wrong password!");

        }
    }
}