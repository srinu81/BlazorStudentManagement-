using CollegeManagement.Domain.Common;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// Metadata for an uploaded file belonging to a student or employee. The bytes live in
/// <c>IFileStorage</c> (mounted volume) — only the <see cref="StorageKey"/> and metadata are
/// stored here. A single table serves both owner kinds via <see cref="OwnerType"/>/<see cref="OwnerId"/>.
/// </summary>
public class Document : AuditableEntity
{
    public DocumentOwnerType OwnerType { get; set; }

    public Guid OwnerId { get; set; }

    public DocumentCategory Category { get; set; }

    public required string OriginalFileName { get; set; }

    /// <summary>Opaque key used to fetch the bytes from <c>IFileStorage</c>.</summary>
    public required string StorageKey { get; set; }

    public required string ContentType { get; set; }

    public long SizeBytes { get; set; }

    public string? Description { get; set; }
}
