namespace CollegeManagement.Api.Authorization;

/// <summary>Named authorization policy constants used by controllers.</summary>
public static class AuthPolicies
{
    public const string RequireAdmin = "RequireAdmin";
    public const string RequireStaff = "RequireStaff";
}
