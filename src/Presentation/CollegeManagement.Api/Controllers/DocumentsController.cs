using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Documents;
using CollegeManagement.Contracts.Documents;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly ISender _mediator;

    public DocumentsController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Uploads a file for a student or employee (multipart/form-data).</summary>
    [HttpPost]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<ActionResult<DocumentDto>> Upload(
        [FromForm] DocumentOwnerType ownerType,
        [FromForm] Guid ownerId,
        [FromForm] DocumentCategory category,
        [FromForm] string? description,
        IFormFile file,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("A non-empty file is required.");
        }

        await using var stream = file.OpenReadStream();
        var dto = await _mediator.Send(new UploadDocumentCommand(
            ownerType, ownerId, category, file.FileName, file.ContentType, file.Length, stream, description), ct);

        return Ok(dto);
    }

    /// <summary>Lists documents for a given owner.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DocumentDto>>> GetForOwner(
        [FromQuery] DocumentOwnerType ownerType, [FromQuery] Guid ownerId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetDocumentsForOwnerQuery(ownerType, ownerId), ct));

    /// <summary>Streams the file bytes with the original content type and file name.</summary>
    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var download = await _mediator.Send(new DownloadDocumentQuery(id), ct);
        return File(download.Content, download.ContentType, download.FileName);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteDocumentCommand(id), ct);
        return NoContent();
    }
}
