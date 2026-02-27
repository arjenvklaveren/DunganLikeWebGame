using System.Security.Claims;
using DunganLikeWebGame.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;

namespace DunganLikeWebGame.Objects.Misc
{
    public class CurrentAuthUser(AuthenticationStateProvider authenticationStateProvider) : ICurrentAuthUser
    {
        public int? AuthUserId { get; set; }   
        public bool IsAuthenticated { get; set; }  

        public async Task InitializeAsync()
        {
            var state = await authenticationStateProvider.GetAuthenticationStateAsync();
            var user = state.User;

            IsAuthenticated = user.Identity?.IsAuthenticated ?? false;

            var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(idClaim, out var parsedId)) AuthUserId = parsedId;
        }
    }
}