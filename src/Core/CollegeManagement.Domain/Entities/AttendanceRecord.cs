using CollegeManagement.Domain.Common;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// A student's attendance for a single day, optionally scoped to a course/session. At most one
/// record exists per (student, date, course). "Marked by" is captured via the audit CreatedBy.
/// </summary>
public class AttendanceRecord : AuditableEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public DateOnly Date { get; set; }

    public AttendanceStatus Status { get; set; }

    /// <summary>Optional course/session this attendance applies to.</summary>
    public Guid? CourseId { get; set; }
    public Course? Course { get; set; }

    public string? Remarks { get; set; }
}
