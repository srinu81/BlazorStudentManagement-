using CollegeManagement.Api.Authorization;
using CollegeManagement.Application.Notifications;
using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Notifications;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly ISender _mediator;

    public NotificationsController(ISender mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Sends a notification through the selected channel and records an audit log.</summary>
    [HttpPost("send")]
    [Authorize(Policy = AuthPolicies.RequireStaff)]
    public async Task<ActionResult<NotificationResultDto>> Send(SendNotificationRequest request, CancellationToken ct)
        => Ok(await _mediator.Send(new SendNotificationCommand(
            request.Channel, request.To, request.Subject, request.Body), ct));

    /// <summary>Lists notification audit logs (most recent first).</summary>
    [HttpGet("logs")]
    public async Task<ActionResult<PagedResult<NotificationLogDto>>> GetLogs(
        [FromQuery] NotificationChannelType? channel, [FromQuery] NotificationStatus? status,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _mediator.Send(new GetNotificationLogsQuery(channel, status, page, pageSize), ct));
}
