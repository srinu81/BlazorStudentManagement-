using System.Net.Http.Json;
using CollegeManagement.Contracts.Auth;

namespace CollegeManagement.Blazor.Auth;

/// <summary>
/// Front-end auth operations: calls the API login endpoint, persists the token, and
/// notifies the authentication state provider so the UI updates.
/// </summary>
public class AuthClient
{
    private readonly HttpClient _http;
    private readonly TokenStore _tokenStore;
    private readonly JwtAuthenticationStateProvider _authStateProvider;

    public AuthClient(
        HttpClient http,
        TokenStore tokenStore,
        JwtAuthenticationStateProvider authStateProvider)
    {
        _http = http;
        _tokenStore = tokenStore;
        _authStateProvider = authStateProvider;
    }

    public async Task<(bool Success, string? Error)> LoginAsync(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", new LoginRequest(email, password));
        if (!response.IsSuccessStatusCode)
        {
            var error = response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                ? "Invalid email or password."
                : $"Login failed ({(int)response.StatusCode}).";
            return (false, error);
        }

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        if (auth is null)
        {
            return (false, "Unexpected response from server.");
        }

        await _tokenStore.SetTokenAsync(auth.AccessToken);
        _authStateProvider.NotifyAuthenticationStateChanged();
        return (true, null);
    }

    public async Task LogoutAsync()
    {
        await _tokenStore.RemoveTokenAsync();
        _authStateProvider.NotifyAuthenticationStateChanged();
    }
}
