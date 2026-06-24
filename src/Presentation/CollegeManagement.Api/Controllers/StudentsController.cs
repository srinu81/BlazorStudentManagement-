using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Enrollments.Queries.GetEnrollmentsByStudent;
using CollegeManagement.Application.Students.Commands.CreateStudent;
using CollegeManagement.Application.Students.Commands.DeleteStudent;
using CollegeManagement.Application.Students.Commands.UpdateStudent;
using CollegeManagement.Application.Students.Queries.GetStudentById;
using CollegeManagement.Application.Students.Queries.GetStudents;
using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Enrollments;
using CollegeManagement.Contracts.Students;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly ISender _mediator;

    public StudentsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<StudentDto>>> GetAll(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await _mediator.Send(new GetStudentsQuery(search, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StudentDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetStudentByIdQuery(id), ct));

    [HttpGet("{id:guid}/enrollments")]
    public async Task<ActionResult<IReadOnlyList<EnrollmentDto>>> GetEnrollments(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetEnrollmentsByStudentQuery(id), ct));

    [HttpPost]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<StudentDto>> Create(CreateStudentRequest request, CancellationToken ct)
    {
        var dto = await _mediator.Send(new CreateStudentCommand(
            request.AdmissionNumber, request.FirstName, request.LastName, request.DateOfBirth,
            request.Gender, request.Email, request.Phone, request.Address), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<StudentDto>> Update(Guid id, UpdateStudentRequest request, CancellationToken ct)
    {
        var dto = await _mediator.Send(new UpdateStudentCommand(
            id, request.AdmissionNumber, request.FirstName, request.LastName, request.DateOfBirth,
            request.Gender, request.Email, request.Phone, request.Address, request.Status), ct);
        return Ok(dto);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthPolicies.RequireAdmin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteStudentCommand(id), ct);
        return NoContent();
    }
}
