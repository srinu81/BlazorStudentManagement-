using System.Security.Claims;
using System.Text.Json;

namespace CollegeManagement.Blazor.Auth;

/// <summary>
/// Parses claims out of a JWT payload (client-side, no signature validation — the API
/// is the trust authority). Role claims are normalised to <see cref="ClaimTypes.Role"/>
/// so <c>AuthorizeView Roles="..."</c> and <c>IsInRole</c> work.
/// </summary>
public static class JwtParser
{
    private const string RoleClaimType = ClaimTypes.Role;
    private const string NameClaimType = ClaimTypes.Name;
    private const string NameIdClaimType = ClaimTypes.NameIdentifier;

    public static IEnumerable<Claim> ParseClaims(string jwt)
    {
        var payload = jwt.Split('.')[1];
        var bytes = ParseBase64WithoutPadding(payload);
        var pairs = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(bytes)
            ?? new Dictionary<string, JsonElement>();

        var claims = new List<Claim>();
        foreach (var (key, element) in pairs)
        {
            var claimType = key switch
            {
                RoleClaimType => ClaimTypes.Role,
                NameClaimType => ClaimTypes.Name,
                NameIdClaimType => ClaimTypes.NameIdentifier,
                _ => key
            };

            if (element.ValueKind == JsonValueKind.Array)
            {
                claims.AddRange(element.EnumerateArray().Select(e => new Claim(claimType, e.ToString())));
            }
            else
            {
                claims.Add(new Claim(claimType, element.ToString()));
            }
        }

        return claims;
    }

    /// <summary>Returns the token expiry (UTC) from the "exp" claim, or null if absent.</summary>
    public static DateTimeOffset? GetExpiry(IEnumerable<Claim> claims)
    {
        var exp = claims.FirstOrDefault(c => c.Type == "exp")?.Value;
        return long.TryParse(exp, out var seconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : null;
    }

    private static byte[] ParseBase64WithoutPadding(string base64)
    {
        base64 = base64.Replace('-', '+').Replace('_', '/');
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }

        return Convert.FromBase64String(base64);
    }
}
