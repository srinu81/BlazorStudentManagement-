namespace CollegeManagement.Contracts.Auth;

/// <summary>Credentials submitted to the login endpoint.</summary>
public record LoginRequest(string Email, string Password);

/// <summary>Payload for creating a new staff/admin user (admin-only operation).</summary>
public record RegisterRequest(string Email, string Password, string FullName, string Role);

/// <summary>Successful authentication result returned to the client.</summary>
public record AuthResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    string UserId,
    string Email,
    string? FullName,
    IReadOnlyList<string> Roles);
