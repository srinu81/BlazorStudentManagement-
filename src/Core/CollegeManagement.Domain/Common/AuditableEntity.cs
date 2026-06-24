namespace CollegeManagement.Domain.Common;

/// <summary>
/// Base type for entities that carry audit metadata and participate in soft delete.
/// Most domain entities derive from this rather than <see cref="BaseEntity"/> directly.
/// </summary>
public abstract class AuditableEntity : BaseEntity, IAuditable, ISoftDeletable
{
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
