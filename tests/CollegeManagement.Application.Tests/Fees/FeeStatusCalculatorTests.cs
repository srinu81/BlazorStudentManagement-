using CollegeManagement.Application.Fees;
using CollegeManagement.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace CollegeManagement.Application.Tests.Fees;

public class FeeStatusCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 24);
    private static readonly DateOnly Future = Today.AddDays(10);
    private static readonly DateOnly Past = Today.AddDays(-10);

    [Fact]
    public void Unpaid_before_due_date_is_Pending()
        => FeeStatusCalculator.Resolve(1000m, 0m, Future, isWaived: false, Today)
            .Should().Be(FeeAssignmentStatus.Pending);

    [Fact]
    public void Unpaid_after_due_date_is_Overdue()
        => FeeStatusCalculator.Resolve(1000m, 0m, Past, isWaived: false, Today)
            .Should().Be(FeeAssignmentStatus.Overdue);

    [Fact]
    public void Part_paid_is_PartiallyPaid_regardless_of_due_date()
        => FeeStatusCalculator.Resolve(1000m, 400m, Past, isWaived: false, Today)
            .Should().Be(FeeAssignmentStatus.PartiallyPaid);

    [Fact]
    public void Fully_paid_is_Paid()
        => FeeStatusCalculator.Resolve(1000m, 1000m, Future, isWaived: false, Today)
            .Should().Be(FeeAssignmentStatus.Paid);

    [Fact]
    public void Overpaid_is_still_Paid()
        => FeeStatusCalculator.Resolve(1000m, 1200m, Future, isWaived: false, Today)
            .Should().Be(FeeAssignmentStatus.Paid);

    [Fact]
    public void Waived_wins_over_overdue()
        => FeeStatusCalculator.Resolve(1000m, 0m, Past, isWaived: true, Today)
            .Should().Be(FeeAssignmentStatus.Waived);
}
