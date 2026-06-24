using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using CollegeManagement.Domain.Notifications;
using Microsoft.Extensions.Logging;

namespace CollegeManagement.Infrastructure.Notifications;

/// <summary>
/// Application-facing notification entry point. Resolves the registered
/// <see cref="INotificationChannel"/> matching the message's channel, delegates delivery, and
/// writes a <see cref="NotificationLog"/> audit row for every attempt (success or failure).
/// </summary>
public class NotificationService : INotificationService
{
    private readonly IReadOnlyDictionary<NotificationChannelType, INotificationChannel> _channels;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        IEnumerable<INotificationChannel> channels,
        IApplicationDbContext context,
        ILogger<NotificationService> logger)
    {
        // Last registration wins per channel, so real providers can override the
        // logging defaults simply by being registered after them.
        _channels = channels
            .GroupBy(c => c.Channel)
            .ToDictionary(g => g.Key, g => g.Last());
        _context = context;
        _logger = logger;
    }

    public async Task<NotificationResult> SendAsync(NotificationMessage message, CancellationToken ct = default)
    {
        NotificationResult result;

        if (_channels.TryGetValue(message.Channel, out var channel))
        {
            try
            {
                result = await channel.SendAsync(message, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Notification channel {Channel} threw.", message.Channel);
                result = NotificationResult.Failed(ex.Message);
            }
        }
        else
        {
            var error = $"No notification channel registered for {message.Channel}.";
            _logger.LogError(error);
            result = NotificationResult.Failed(error);
        }

        await WriteLogAsync(message, result, ct);
        return result;
    }

    private async Task WriteLogAsync(NotificationMessage message, NotificationResult result, CancellationToken ct)
    {
        _context.NotificationLogs.Add(new NotificationLog
        {
            Channel = message.Channel,
            Recipient = message.To,
            Subject = message.Subject,
            Body = message.Body,
            Status = result.Success ? NotificationStatus.Sent : NotificationStatus.Failed,
            ProviderMessageId = result.ProviderMessageId,
            Error = result.Error
        });

        await _context.SaveChangesAsync(ct);
    }
}
