using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Notifications;

/// <summary>
/// A concrete delivery provider for a single channel type (e.g. SMTP email, Twilio SMS,
/// WhatsApp Cloud API). Infrastructure registers one implementation per channel; new
/// channels/vendors are added by implementing this interface plus one DI registration.
/// </summary>
public interface INotificationChannel
{
    NotificationChannelType Channel { get; }

    Task<NotificationResult> SendAsync(NotificationMessage message, CancellationToken ct = default);
}

/// <summary>
/// Application-facing entry point for sending notifications. Selects the right
/// <see cref="INotificationChannel"/> for <see cref="NotificationMessage.Channel"/>,
/// delivers, and records an audit log entry for every attempt.
/// </summary>
public interface INotificationService
{
    Task<NotificationResult> SendAsync(NotificationMessage message, CancellationToken ct = default);
}
