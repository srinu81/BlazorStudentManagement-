using CollegeManagement.Domain.Common;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// Audit record for a single notification send attempt, written by the notification service
/// regardless of outcome. The attempt time is the audit <c>CreatedAt</c>.
/// </summary>
public class NotificationLog : AuditableEntity
{
    public NotificationChannelType Channel { get; set; }

    public required string Recipient { get; set; }

    public string? Subject { get; set; }

    public required string Body { get; set; }

    public NotificationStatus Status { get; set; }

    public string? ProviderMessageId { get; set; }

    public string? Error { get; set; }
}
