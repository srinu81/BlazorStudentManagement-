using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Employees;
using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Employees;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly ISender _mediator;

    public EmployeesController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<EmployeeDto>>> GetAll(
        [FromQuery] string? search, [FromQuery] EmployeeType? type,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _mediator.Send(new GetEmployeesQuery(search, type, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EmployeeDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetEmployeeByIdQuery(id), ct));

    [HttpPost]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeRequest request, CancellationToken ct)
    {
        var dto = await _mediator.Send(new CreateEmployeeCommand(
            request.EmployeeCode, request.FirstName, request.LastName, request.Type, request.Designation,
            request.Gender, request.Email, request.Phone, request.Address, request.DateOfJoining), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<EmployeeDto>> Update(Guid id, UpdateEmployeeRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateEmployeeCommand(
            id, request.EmployeeCode, request.FirstName, request.LastName, request.Type, request.Designation,
            request.Gender, request.Email, request.Phone, request.Address, request.DateOfJoining, request.Status), ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthPolicies.RequireAdmin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteEmployeeCommand(id), ct);
        return NoContent();
    }
}
