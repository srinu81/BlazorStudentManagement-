namespace CollegeManagement.Application.Common.Interfaces;

/// <summary>
/// Provides the identity of the caller for the current request. Implemented in the
/// API layer from the authenticated <c>ClaimsPrincipal</c>; consumed by the auditing
/// interceptor and authorization-aware handlers.
/// </summary>
public interface ICurrentUser
{
    string? UserId { get; }
    string? UserName { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}
