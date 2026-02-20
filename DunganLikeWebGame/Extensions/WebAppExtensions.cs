using System.Security.Claims;
using DunganLikeWebGame.Components.Pages.Credentials;
using DunganLikeWebGame.Interfaces;
using DunganLikeWebGame.Objects.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace DunganLikeWebGame.Extensions
{
    public static class WebAppExtensions
    {
        public static void MapMinimalApiEndpoints(this WebApplication app)
        {
            app.MapPost("/api/login", async (HttpContext httpContext, [FromForm] LoginDTO loginDTO) =>
            {
                IAccountService? accountService = httpContext.RequestServices.GetService<IAccountService>();
                if (accountService == null) return Results.BadRequest("Account service not available");

                try
                {
                    await accountService!.LoginWithAccount(loginDTO);
                    var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, loginDTO.Username),
                    new Claim(ClaimTypes.NameIdentifier, loginDTO.Id!.ToString()!)
                };

                    var identity = new ClaimsIdentity(claims, "AuthCookie");
                    var principal = new ClaimsPrincipal(identity);

                    await httpContext.SignInAsync("AuthCookie", principal);

                    //TEMP SETTING CURRENT USER (TODO, MOVE TO SERVER OR STORE USER OBJECT SOMEWHERE)
                    AppConstants.CurrentTestUserId = (int)loginDTO.Id!;

                    return Results.Redirect("/");
                }
                catch
                {
                    return Results.BadRequest("Wrong credentials!");
                }
            });

            app.MapGet("/api/logout", async (HttpContext httpContext) =>
            {
                await httpContext.SignOutAsync();
                return Results.Redirect("/login");
            });

            app.MapGet("/api/test", () => "Hello World!");

        }
    }
}