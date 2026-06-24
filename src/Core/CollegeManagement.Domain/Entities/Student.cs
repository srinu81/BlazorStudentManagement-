using CollegeManagement.Domain.Common;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// A student enrolled at the institution. Fees, attendance, documents and enrollments
/// all hang off the student aggregate.
/// </summary>
public class Student : AuditableEntity
{
    /// <summary>Institution-assigned admission number. Unique.</summary>
    public required string AdmissionNumber { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    /// <summary>Storage key of the student's photo in <c>IFileStorage</c> (optional).</summary>
    public string? PhotoStorageKey { get; set; }

    public StudentStatus Status { get; set; } = StudentStatus.Active;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public string FullName => $"{FirstName} {LastName}";
}
