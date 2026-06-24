using CollegeManagement.Domain.Common;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// Default fee amount for a category on a given course. Acts as a template: when fees are
/// assigned to a student "from the course", one assignment is created per structure line.
/// </summary>
public class CourseFeeStructure : AuditableEntity
{
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public Guid FeeCategoryId { get; set; }
    public FeeCategory FeeCategory { get; set; } = null!;

    public decimal Amount { get; set; }
}
