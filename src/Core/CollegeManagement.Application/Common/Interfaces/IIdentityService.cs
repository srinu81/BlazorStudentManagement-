namespace CollegeManagement.Application.Common.Interfaces;

/// <summary>Authenticated user details resolved from the Identity store.</summary>
public record UserAuthInfo(string UserId, string Email, string? FullName, IReadOnlyList<string> Roles);

/// <summary>Outcome of an Identity mutation (e.g. user creation).</summary>
public record IdentityResultDto(bool Succeeded, string? UserId, IReadOnlyList<string> Errors)
{
    public static IdentityResultDto Success(string userId) => new(true, userId, Array.Empty<string>());

    public static IdentityResultDto Failure(IReadOnlyList<string> errors) => new(false, null, errors);
}

/// <summary>
/// Abstraction over ASP.NET Core Identity used by Application handlers, so the
/// Application layer does not depend on Identity types directly.
/// </summary>
public interface IIdentityService
{
    /// <summary>Validates credentials and returns user info (with roles), or null if invalid.</summary>
    Task<UserAuthInfo?> ValidateCredentialsAsync(string email, string password, CancellationToken ct = default);

    /// <summary>Creates a user in the given role.</summary>
    Task<IdentityResultDto> CreateUserAsync(
        string email, string password, string? fullName, string role, CancellationToken ct = default);
}
