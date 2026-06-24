using CollegeManagement.Domain.Common;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// A specific fee owed by a student for one category in an academic year. The amount due is
/// always <see cref="Amount"/> minus the sum of <see cref="Payments"/> — the due is never
/// stored, so it cannot drift. Status is likewise derived in queries (see fee summary).
/// </summary>
public class StudentFeeAssignment : AuditableEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public Guid FeeCategoryId { get; set; }
    public FeeCategory FeeCategory { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateOnly DueDate { get; set; }

    /// <summary>Academic year label, e.g. "2025-2026".</summary>
    public required string AcademicYear { get; set; }

    /// <summary>When true the balance is waived and no further payment is expected.</summary>
    public bool IsWaived { get; set; }

    public ICollection<FeePayment> Payments { get; set; } = new List<FeePayment>();
}
