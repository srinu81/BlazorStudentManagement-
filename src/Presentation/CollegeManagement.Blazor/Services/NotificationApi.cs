using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Notifications;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Blazor.Services;

public class NotificationApi
{
    private readonly ApiClient _api;
    public NotificationApi(ApiClient api) => _api = api;

    public Task<NotificationResultDto> SendAsync(SendNotificationRequest request)
        => _api.PostAsync<NotificationResultDto>("api/notifications/send", request);

    public Task<PagedResult<NotificationLogDto>> GetLogsAsync(
        NotificationChannelType? channel = null, NotificationStatus? status = null, int page = 1, int pageSize = 20)
    {
        var url = $"api/notifications/logs?page={page}&pageSize={pageSize}";
        if (channel is { } c) url += $"&channel={c}";
        if (status is { } s) url += $"&status={s}";
        return _api.GetAsync<PagedResult<NotificationLogDto>>(url);
    }
}
