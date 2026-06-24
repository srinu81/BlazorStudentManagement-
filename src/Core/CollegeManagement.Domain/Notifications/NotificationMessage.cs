using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Notifications;

/// <summary>
/// A channel-agnostic notification request. <see cref="Channel"/> selects which
/// provider implementation handles delivery (Email/SMS/WhatsApp are interchangeable).
/// </summary>
/// <param name="To">Recipient address — email, phone number, or WhatsApp id depending on channel.</param>
/// <param name="Subject">Optional subject line (used by Email; ignored by SMS/WhatsApp).</param>
/// <param name="Body">Message body / template-rendered content.</param>
/// <param name="Channel">The channel to deliver through.</param>
/// <param name="Metadata">Optional provider-specific hints (template id, media url, etc.).</param>
public record NotificationMessage(
    string To,
    string? Subject,
    string Body,
    NotificationChannelType Channel,
    IReadOnlyDictionary<string, string>? Metadata = null);

/// <summary>
/// Outcome of a single delivery attempt. Captured in the notification audit log
/// regardless of success.
/// </summary>
public record NotificationResult(bool Success, string? ProviderMessageId = null, string? Error = null)
{
    public static NotificationResult Sent(string? providerMessageId = null) => new(true, providerMessageId);

    public static NotificationResult Failed(string error) => new(false, null, error);
}
