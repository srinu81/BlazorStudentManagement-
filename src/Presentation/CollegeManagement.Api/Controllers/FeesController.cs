using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Fees.Assignments;
using CollegeManagement.Application.Fees.CourseFeeStructures;
using CollegeManagement.Application.Fees.Payments;
using CollegeManagement.Contracts.Fees;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

/// <summary>
/// Fee operations: course fee structures, per-student assignments, payments and receipts.
/// Uses absolute route templates so related resources read naturally under /api/students
/// and /api/courses as well as /api/fees.
/// </summary>
[ApiController]
[Authorize]
public class FeesController : ControllerBase
{
    private readonly ISender _mediator;

    public FeesController(ISender mediator)
    {
        _mediator = mediator;
    }

    // --- Course fee structure ---

    [HttpGet("api/courses/{courseId:guid}/fee-structure")]
    public async Task<ActionResult<IReadOnlyList<CourseFeeStructureLineDto>>> GetCourseStructure(
        Guid courseId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetCourseFeeStructureQuery(courseId), ct));

    [HttpPut("api/courses/{courseId:guid}/fee-structure")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<CourseFeeStructureLineDto>> SetCourseStructure(
        Guid courseId, SetCourseFeeStructureRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new SetCourseFeeStructureCommand(courseId, request.FeeCategoryId, request.Amount), ct));

    // --- Student fee summary ---

    [HttpGet("api/students/{studentId:guid}/fees")]
    public async Task<ActionResult<StudentFeeSummaryDto>> GetStudentFees(
        Guid studentId, [FromQuery] string? academicYear, CancellationToken ct)
        => Ok(await _mediator.Send(new GetStudentFeeSummaryQuery(studentId, academicYear), ct));

    // --- Assignments ---

    [HttpPost("api/fees/assign")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<FeeAssignmentDto>> Assign(AssignFeeRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new AssignFeeCommand(
            request.StudentId, request.FeeCategoryId, request.Amount, request.DueDate, request.AcademicYear), ct));

    [HttpPost("api/fees/assign-from-course")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<IReadOnlyList<FeeAssignmentDto>>> AssignFromCourse(
        AssignFeesFromCourseRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new AssignFeesFromCourseCommand(
            request.StudentId, request.CourseId, request.AcademicYear, request.DueDate), ct));

    [HttpPost("api/fees/assignments/{assignmentId:guid}/waive")]
    [Authorize(Policy = AuthPolicies.RequireAdmin)]
    public async Task<ActionResult<FeeAssignmentDto>> Waive(
        Guid assignmentId, [FromQuery] bool isWaived = true, CancellationToken ct = default)
        => Ok(await _mediator.Send(new WaiveFeeCommand(assignmentId, isWaived), ct));

    // --- Payments & receipts ---

    [HttpPost("api/fees/payments")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<PaymentDto>> RecordPayment(RecordPaymentRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new RecordPaymentCommand(
            request.AssignmentId, request.Amount, request.Mode, request.Reference, request.PaymentDate), ct));

    [HttpGet("api/fees/assignments/{assignmentId:guid}/payments")]
    public async Task<ActionResult<IReadOnlyList<PaymentDto>>> GetPayments(Guid assignmentId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetPaymentsForAssignmentQuery(assignmentId), ct));

    [HttpGet("api/fees/receipts/{receiptId:guid}")]
    public async Task<ActionResult<ReceiptDto>> GetReceipt(Guid receiptId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetReceiptQuery(receiptId), ct));
}
