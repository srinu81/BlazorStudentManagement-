using CollegeManagement.Domain.Common;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// A programme of study offered by the institution. Fee templates and student
/// enrollments reference courses.
/// </summary>
public class Course : AuditableEntity
{
    public required string Name { get; set; }

    /// <summary>Unique short code (e.g. "BCA", "BCOM-CA"). Case-insensitive unique.</summary>
    public required string Code { get; set; }

    public int DurationMonths { get; set; }

    public string? Description { get; set; }

    public CourseStatus Status { get; set; } = CourseStatus.Active;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
