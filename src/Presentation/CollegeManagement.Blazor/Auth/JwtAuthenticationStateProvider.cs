using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace CollegeManagement.Blazor.Auth;

/// <summary>
/// Supplies the app's authentication state from the JWT in local storage. Expired or
/// missing tokens yield an anonymous principal.
/// </summary>
public class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private readonly TokenStore _tokenStore;

    public JwtAuthenticationStateProvider(TokenStore tokenStore)
    {
        _tokenStore = tokenStore;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _tokenStore.GetTokenAsync();
        if (string.IsNullOrWhiteSpace(token))
        {
            return Anonymous;
        }

        var claims = JwtParser.ParseClaims(token).ToList();
        var expiry = JwtParser.GetExpiry(claims);
        if (expiry is not null && expiry <= DateTimeOffset.UtcNow)
        {
            await _tokenStore.RemoveTokenAsync();
            return Anonymous;
        }

        var identity = new ClaimsIdentity(claims, authenticationType: "jwt",
            nameType: ClaimTypes.Name, roleType: ClaimTypes.Role);
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    /// <summary>Called after login/logout to push a new state to the UI.</summary>
    public void NotifyAuthenticationStateChanged() =>
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
}
