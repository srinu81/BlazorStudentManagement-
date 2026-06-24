using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Courses.Commands.CreateCourse;
using CollegeManagement.Application.Courses.Commands.DeleteCourse;
using CollegeManagement.Application.Courses.Commands.UpdateCourse;
using CollegeManagement.Application.Courses.Queries.GetCourseById;
using CollegeManagement.Application.Courses.Queries.GetCourses;
using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Courses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CoursesController : ControllerBase
{
    private readonly ISender _mediator;

    public CoursesController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CourseDto>>> GetAll(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await _mediator.Send(new GetCoursesQuery(search, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CourseDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetCourseByIdQuery(id), ct));

    [HttpPost]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<CourseDto>> Create(CreateCourseRequest request, CancellationToken ct)
    {
        var dto = await _mediator.Send(
            new CreateCourseCommand(request.Name, request.Code, request.DurationMonths, request.Description), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<CourseDto>> Update(Guid id, UpdateCourseRequest request, CancellationToken ct)
    {
        var dto = await _mediator.Send(new UpdateCourseCommand(
            id, request.Name, request.Code, request.DurationMonths, request.Description, request.Status), ct);
        return Ok(dto);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthPolicies.RequireAdmin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteCourseCommand(id), ct);
        return NoContent();
    }
}
