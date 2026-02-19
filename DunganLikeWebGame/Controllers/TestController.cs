using DunganLikeWebGame.Interfaces;
using DunganLikeWebGame.Objects.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DunganLikeWebGame.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController(
        IAccountService accountService
        ) : ControllerBase
    {

        [HttpGet("TestCreate")]
        public async Task<IActionResult> TestCreateAccount()
        {
            AccountDTO accountDTO = new AccountDTO
            {
                Username = "Arjen",
                Password = "123456"
            };

            await accountService.CreateNewAccount(accountDTO);

            return Ok("Hey");
        }

        [HttpGet("TestLogin")]
        public async Task<IActionResult> TestLoginAccount()
        {
            LoginDTO loginDTO = new LoginDTO
            {
                Username = "Arjen",
                Password = "123456"
            };

            await accountService.LoginWithAccount(loginDTO);
            
            return Ok("Hello");

        }

    }
}