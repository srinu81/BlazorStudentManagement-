using Microsoft.AspNetCore.Identity;

namespace CollegeManagement.Infrastructure.Identity;

/// <summary>
/// Application user backed by ASP.NET Core Identity. Optionally linked to an
/// <c>Employee</c> record (set once the Employees module lands) so staff logins map
/// to an HR identity.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string? FullName { get; set; }

    /// <summary>Optional link to the Employee aggregate (no hard FK at the skeleton stage).</summary>
    public Guid? EmployeeId { get; set; }
}
