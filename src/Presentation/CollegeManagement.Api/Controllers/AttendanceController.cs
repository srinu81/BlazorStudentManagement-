using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Attendance;
using CollegeManagement.Contracts.Attendance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

[ApiController]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly ISender _mediator;

    public AttendanceController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Marks (or corrects) a single student's attendance.</summary>
    [HttpPost("api/attendance")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<AttendanceRecordDto>> Mark(MarkAttendanceRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new MarkAttendanceCommand(
            request.StudentId, request.Date, request.Status, request.CourseId, request.Remarks), ct));

    /// <summary>Marks a whole roster for a date/course in one request.</summary>
    [HttpPost("api/attendance/bulk")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<BulkAttendanceResult>> MarkBulk(MarkBulkAttendanceRequest request, CancellationToken ct)
    {
        var affected = await _mediator.Send(
            new MarkBulkAttendanceCommand(request.Date, request.CourseId, request.Entries), ct);
        return Ok(new BulkAttendanceResult(affected));
    }

    /// <summary>Roster for a date (optionally filtered to a course).</summary>
    [HttpGet("api/attendance")]
    public async Task<ActionResult<IReadOnlyList<AttendanceRecordDto>>> GetByDate(
        [FromQuery] DateOnly date, [FromQuery] Guid? courseId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetAttendanceByDateQuery(date, courseId), ct));

    /// <summary>Attendance summary for a student over an optional date range.</summary>
    [HttpGet("api/students/{studentId:guid}/attendance")]
    public async Task<ActionResult<StudentAttendanceSummaryDto>> GetForStudent(
        Guid studentId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
        => Ok(await _mediator.Send(new GetStudentAttendanceQuery(studentId, from, to), ct));
}
