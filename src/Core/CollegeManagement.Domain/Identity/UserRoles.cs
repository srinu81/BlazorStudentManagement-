namespace CollegeManagement.Domain.Identity;

/// <summary>
/// Canonical role names. These mirror the ASP.NET Identity role records that are
/// seeded at startup and are referenced by authorization policies.
/// </summary>
public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";

    public static readonly IReadOnlyList<string> All = new[] { Admin, Staff };
}
