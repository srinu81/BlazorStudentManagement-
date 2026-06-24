using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Contracts.Notifications;

public record SendNotificationRequest(
    NotificationChannelType Channel,
    string To,
    string? Subject,
    string Body);

public record NotificationResultDto(bool Success, string? ProviderMessageId, string? Error);

public record NotificationLogDto(
    Guid Id,
    NotificationChannelType Channel,
    string Recipient,
    string? Subject,
    string Body,
    NotificationStatus Status,
    string? ProviderMessageId,
    string? Error,
    DateTimeOffset CreatedAt);
