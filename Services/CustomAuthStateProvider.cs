using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace Arena.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        // Default state: an empty identity means "Logged Out"
        private ClaimsPrincipal _currentUser = new ClaimsPrincipal(new ClaimsIdentity());

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            return Task.FromResult(new AuthenticationState(_currentUser));
        }

        public void MarkUserAsAuthenticated(string username)
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, username)
            }, "CustomAuth");

            _currentUser = new ClaimsPrincipal(identity);

            // This tells Blazor to instantly update the UI (hide login buttons, show dashboard)
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public void MarkUserAsLoggedOut()
        {
            _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }
}