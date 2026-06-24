using CollegeManagement.Domain.Common;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// A receipt issued for a single <see cref="FeePayment"/>. Carries a human-readable,
/// unique receipt number for printing and lookup.
/// </summary>
public class FeeReceipt : AuditableEntity
{
    public required string ReceiptNumber { get; set; }

    public Guid FeePaymentId { get; set; }
    public FeePayment FeePayment { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateOnly IssuedDate { get; set; }
}
