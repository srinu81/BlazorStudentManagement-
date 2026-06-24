using CollegeManagement.Domain.Enums;
using CollegeManagement.Domain.Notifications;
using Microsoft.Extensions.Logging;

namespace CollegeManagement.Infrastructure.Notifications;

/// <summary>
/// Development/no-credential channel: "delivers" by logging. Registered for every
/// channel type at the skeleton stage so the system runs without real Email/SMS/WhatsApp
/// providers. Real providers replace these registrations one-by-one later.
/// </summary>
public class LoggingNotificationChannel : INotificationChannel
{
    private readonly ILogger<LoggingNotificationChannel> _logger;

    public LoggingNotificationChannel(NotificationChannelType channel, ILogger<LoggingNotificationChannel> logger)
    {
        Channel = channel;
        _logger = logger;
    }

    public NotificationChannelType Channel { get; }

    public Task<NotificationResult> SendAsync(NotificationMessage message, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "[{Channel}] -> {To} | {Subject}: {Body}",
            Channel, message.To, message.Subject, message.Body);

        return Task.FromResult(NotificationResult.Sent($"log-{Guid.NewGuid():N}"));
    }
}
