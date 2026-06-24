using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Fees.Assignments;
using CollegeManagement.Application.Fees.Payments;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace CollegeManagement.Application.Tests.Fees;

public class RecordPaymentHandlerTests
{
    private static async Task<(Guid studentId, Guid assignmentId)> SeedAssignmentAsync(
        Infrastructure.Persistence.ApplicationDbContext db, decimal amount)
    {
        var student = new Student { AdmissionNumber = "ADM-T1", FirstName = "Test", LastName = "Student" };
        var category = new FeeCategory { Name = "Bus Fee" };
        db.Students.Add(student);
        db.FeeCategories.Add(category);

        var assignment = new StudentFeeAssignment
        {
            StudentId = student.Id,
            FeeCategoryId = category.Id,
            Amount = amount,
            DueDate = new DateOnly(2026, 12, 31),
            AcademicYear = "2025-2026"
        };
        db.StudentFeeAssignments.Add(assignment);
        await db.SaveChangesAsync();
        return (student.Id, assignment.Id);
    }

    [Fact]
    public async Task Two_partial_payments_drive_due_to_zero_and_status_to_Paid()
    {
        using var db = TestDb.Create();
        var (studentId, assignmentId) = await SeedAssignmentAsync(db, 1000m);

        var pay = new RecordPaymentHandler(db);
        await pay.Handle(new RecordPaymentCommand(assignmentId, 400m, PaymentMode.Upi, "UPI-1", new DateOnly(2026, 7, 1)), default);
        await pay.Handle(new RecordPaymentCommand(assignmentId, 600m, PaymentMode.Cash, null, new DateOnly(2026, 8, 1)), default);

        var summary = await new GetStudentFeeSummaryHandler(db)
            .Handle(new GetStudentFeeSummaryQuery(studentId), default);

        var line = summary.Assignments.Single();
        line.Paid.Should().Be(1000m);
        line.Due.Should().Be(0m);
        line.Status.Should().Be(FeeAssignmentStatus.Paid);
        summary.TotalDue.Should().Be(0m);
    }

    [Fact]
    public async Task Payment_exceeding_outstanding_is_rejected()
    {
        using var db = TestDb.Create();
        var (_, assignmentId) = await SeedAssignmentAsync(db, 1000m);

        var pay = new RecordPaymentHandler(db);
        await pay.Handle(new RecordPaymentCommand(assignmentId, 700m, PaymentMode.Cash, null, new DateOnly(2026, 7, 1)), default);

        var overpay = () => pay.Handle(
            new RecordPaymentCommand(assignmentId, 400m, PaymentMode.Cash, null, new DateOnly(2026, 7, 2)), default);

        await overpay.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Each_payment_produces_a_receipt_number()
    {
        using var db = TestDb.Create();
        var (_, assignmentId) = await SeedAssignmentAsync(db, 1000m);

        var dto = await new RecordPaymentHandler(db).Handle(
            new RecordPaymentCommand(assignmentId, 250m, PaymentMode.Card, null, new DateOnly(2026, 7, 1)), default);

        dto.ReceiptNumber.Should().StartWith("RCP-");
        dto.ReceiptId.Should().NotBeEmpty();
    }
}
