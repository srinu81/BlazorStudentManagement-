using CollegeManagement.Domain.Common;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// A member of staff — teaching or non-teaching. <see cref="Type"/> distinguishes
/// Lecturers, Guest Lecturers, Admin, Non-teaching, etc.
/// </summary>
public class Employee : AuditableEntity
{
    /// <summary>Institution-assigned employee code. Unique.</summary>
    public required string EmployeeCode { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public EmployeeType Type { get; set; }

    /// <summary>Free-text designation/title, e.g. "Assistant Professor".</summary>
    public string? Designation { get; set; }

    public Gender Gender { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public DateOnly? DateOfJoining { get; set; }

    public string? PhotoStorageKey { get; set; }

    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

    public string FullName => $"{FirstName} {LastName}";
}
