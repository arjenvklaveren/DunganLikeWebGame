using System.Security.Claims;
using DunganLikeWebGame.Objects.DTOs;
using Microsoft.AspNetCore.Authentication;

namespace DunganLikeWebGame.Extensions
{
    public static class WebAppExtensions
    {
        public static void MapMinimalApiEndpoints(this WebApplication app)
        {
            app.MapPost("/login", async (
             HttpContext httpContext,
             LoginDTO request) =>
             {
                 var claims = new List<Claim>
                 {
                    new Claim(ClaimTypes.Name, request.Username)
                 };

                 var identity = new ClaimsIdentity(claims, "AuthCookie");
                 var principal = new ClaimsPrincipal(identity);

                 await httpContext.SignInAsync("AuthCookie", principal);

                 return Results.Ok();
             });
        }
    }
}