using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Application.Fees;

/// <summary>
/// Derives a <see cref="FeeAssignmentStatus"/> from the assignment amount, the total paid,
/// the due date and the waiver flag. Status is never stored — always computed — so it cannot
/// drift out of sync with the payments.
/// </summary>
public static class FeeStatusCalculator
{
    public static FeeAssignmentStatus Resolve(decimal amount, decimal paid, DateOnly dueDate, bool isWaived, DateOnly today)
    {
        if (isWaived)
        {
            return FeeAssignmentStatus.Waived;
        }

        if (paid >= amount)
        {
            return FeeAssignmentStatus.Paid;
        }

        if (paid > 0)
        {
            return FeeAssignmentStatus.PartiallyPaid;
        }

        return dueDate < today ? FeeAssignmentStatus.Overdue : FeeAssignmentStatus.Pending;
    }
}
