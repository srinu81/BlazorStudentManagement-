namespace CollegeManagement.Domain.Common;

/// <summary>
/// Marks an entity whose create/modify metadata is stamped automatically by the
/// persistence layer (see the auditing SaveChanges interceptor in Infrastructure).
/// </summary>
public interface IAuditable
{
    DateTimeOffset CreatedAt { get; set; }
    string? CreatedBy { get; set; }
    DateTimeOffset? ModifiedAt { get; set; }
    string? ModifiedBy { get; set; }
}

/// <summary>
/// Marks an entity that is soft-deleted (hidden via a global query filter) rather
/// than physically removed.
/// </summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
    DateTimeOffset? DeletedAt { get; set; }
}
