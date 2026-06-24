using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Fees.FeeCategories;
using CollegeManagement.Contracts.Fees;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

[ApiController]
[Route("api/fee-categories")]
[Authorize]
public class FeeCategoriesController : ControllerBase
{
    private readonly ISender _mediator;

    public FeeCategoriesController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FeeCategoryDto>>> GetAll(
        [FromQuery] bool activeOnly = false, CancellationToken ct = default)
        => Ok(await _mediator.Send(new GetFeeCategoriesQuery(activeOnly), ct));

    [HttpPost]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<FeeCategoryDto>> Create(CreateFeeCategoryRequest request, CancellationToken ct)
    {
        var dto = await _mediator.Send(new CreateFeeCategoryCommand(request.Name, request.Description), ct);
        return CreatedAtAction(nameof(GetAll), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<FeeCategoryDto>> Update(Guid id, UpdateFeeCategoryRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateFeeCategoryCommand(id, request.Name, request.Description, request.IsActive), ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthPolicies.RequireAdmin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteFeeCategoryCommand(id), ct);
        return NoContent();
    }
}
