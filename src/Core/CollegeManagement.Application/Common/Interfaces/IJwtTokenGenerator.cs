namespace CollegeManagement.Application.Common.Interfaces;

/// <summary>A signed access token plus its expiry.</summary>
public record AccessToken(string Value, DateTimeOffset ExpiresAt);

/// <summary>Issues signed JWT access tokens for authenticated users.</summary>
public interface IJwtTokenGenerator
{
    AccessToken Generate(UserAuthInfo user);
}
