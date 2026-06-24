using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Notifications;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Notifications;

public record GetNotificationLogsQuery(
    NotificationChannelType? Channel = null, NotificationStatus? Status = null, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<NotificationLogDto>>;

public class GetNotificationLogsHandler : IRequestHandler<GetNotificationLogsQuery, PagedResult<NotificationLogDto>>
{
    private readonly IApplicationDbContext _context;
    public GetNotificationLogsHandler(IApplicationDbContext context) => _context = context;

    public async Task<PagedResult<NotificationLogDto>> Handle(GetNotificationLogsQuery request, CancellationToken ct)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.NotificationLogs.AsNoTracking();

        if (request.Channel is { } channel) query = query.Where(n => n.Channel == channel);
        if (request.Status is { } status) query = query.Where(n => n.Status == status);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new NotificationLogDto(
                n.Id, n.Channel, n.Recipient, n.Subject, n.Body, n.Status,
                n.ProviderMessageId, n.Error, n.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<NotificationLogDto>(items, total, page, pageSize);
    }
}
