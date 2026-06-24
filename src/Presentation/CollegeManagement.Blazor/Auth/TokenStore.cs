using Blazored.LocalStorage;

namespace CollegeManagement.Blazor.Auth;

/// <summary>Persists the JWT access token in browser local storage.</summary>
public class TokenStore
{
    private const string TokenKey = "access_token";
    private readonly ILocalStorageService _localStorage;

    public TokenStore(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public ValueTask<string?> GetTokenAsync() => _localStorage.GetItemAsync<string>(TokenKey);

    public ValueTask SetTokenAsync(string token) => _localStorage.SetItemAsync(TokenKey, token);

    public ValueTask RemoveTokenAsync() => _localStorage.RemoveItemAsync(TokenKey);
}
