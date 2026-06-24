using CollegeManagement.Domain.Common;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// A single payment made against a <see cref="StudentFeeAssignment"/>. Partial payments are
/// modelled as multiple rows; the assignment is fully paid when the payments sum to its amount.
/// Each payment produces one <see cref="FeeReceipt"/>.
/// </summary>
public class FeePayment : AuditableEntity
{
    public Guid StudentFeeAssignmentId { get; set; }
    public StudentFeeAssignment StudentFeeAssignment { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateOnly PaymentDate { get; set; }

    public PaymentMode Mode { get; set; }

    /// <summary>External reference (UPI txn id, cheque number, …).</summary>
    public string? Reference { get; set; }

    public FeeReceipt? Receipt { get; set; }
}
