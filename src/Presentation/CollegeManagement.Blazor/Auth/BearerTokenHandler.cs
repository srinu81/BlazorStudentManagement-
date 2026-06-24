using System.Net.Http.Headers;

namespace CollegeManagement.Blazor.Auth;

/// <summary>
/// Attaches the stored JWT as a bearer token on outgoing API requests.
/// </summary>
public class BearerTokenHandler : DelegatingHandler
{
    private readonly TokenStore _tokenStore;

    public BearerTokenHandler(TokenStore tokenStore)
    {
        _tokenStore = tokenStore;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _tokenStore.GetTokenAsync();
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
