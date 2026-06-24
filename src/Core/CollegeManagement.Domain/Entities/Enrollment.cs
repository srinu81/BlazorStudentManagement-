using CollegeManagement.Domain.Common;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// Associates a <see cref="Student"/> with a <see cref="Course"/> for an academic year.
/// A student may not be enrolled in the same course/year twice.
/// </summary>
public class Enrollment : AuditableEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateOnly EnrollmentDate { get; set; }

    /// <summary>Academic year label, e.g. "2025-2026".</summary>
    public required string AcademicYear { get; set; }

    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Enrolled;
}
