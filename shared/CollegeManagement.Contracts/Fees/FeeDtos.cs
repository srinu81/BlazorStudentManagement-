using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Contracts.Fees;

// --- Fee categories ---

public record FeeCategoryDto(Guid Id, string Name, string? Description, bool IsActive);

public record CreateFeeCategoryRequest(string Name, string? Description);

public record UpdateFeeCategoryRequest(string Name, string? Description, bool IsActive);

// --- Course fee structure (templates) ---

public record CourseFeeStructureLineDto(Guid FeeCategoryId, string FeeCategoryName, decimal Amount);

public record SetCourseFeeStructureRequest(Guid FeeCategoryId, decimal Amount);

// --- Student fee assignments ---

public record AssignFeeRequest(Guid StudentId, Guid FeeCategoryId, decimal Amount, DateOnly DueDate, string AcademicYear);

public record AssignFeesFromCourseRequest(Guid StudentId, Guid CourseId, string AcademicYear, DateOnly DueDate);

public record FeeAssignmentDto(
    Guid Id,
    Guid StudentId,
    Guid FeeCategoryId,
    string FeeCategoryName,
    decimal Amount,
    decimal Paid,
    decimal Due,
    FeeAssignmentStatus Status,
    DateOnly DueDate,
    string AcademicYear,
    bool IsWaived);

public record StudentFeeSummaryDto(
    Guid StudentId,
    string StudentName,
    decimal TotalAmount,
    decimal TotalPaid,
    decimal TotalDue,
    IReadOnlyList<FeeAssignmentDto> Assignments);

// --- Payments & receipts ---

public record RecordPaymentRequest(Guid AssignmentId, decimal Amount, PaymentMode Mode, string? Reference, DateOnly PaymentDate);

public record PaymentDto(
    Guid Id,
    Guid AssignmentId,
    decimal Amount,
    PaymentMode Mode,
    string? Reference,
    DateOnly PaymentDate,
    Guid ReceiptId,
    string ReceiptNumber);

public record ReceiptDto(
    Guid Id,
    string ReceiptNumber,
    string StudentName,
    string FeeCategoryName,
    decimal Amount,
    DateOnly IssuedDate,
    PaymentMode Mode,
    string AcademicYear);
