using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Enrollments.Commands.EnrollStudent;
using CollegeManagement.Application.Enrollments.Commands.UpdateEnrollmentStatus;
using CollegeManagement.Contracts.Enrollments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AuthPolicies.RequireStaff)]
public class EnrollmentsController : ControllerBase
{
    private readonly ISender _mediator;

    public EnrollmentsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<EnrollmentDto>> Enroll(EnrollStudentRequest request, CancellationToken ct)
    {
        var dto = await _mediator.Send(new EnrollStudentCommand(
            request.StudentId, request.CourseId, request.EnrollmentDate, request.AcademicYear), ct);
        return Ok(dto);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<ActionResult<EnrollmentDto>> UpdateStatus(
        Guid id, UpdateEnrollmentStatusRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateEnrollmentStatusCommand(id, request.Status), ct));
}
