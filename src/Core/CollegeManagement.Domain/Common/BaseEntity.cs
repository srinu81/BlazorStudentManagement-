namespace CollegeManagement.Domain.Common;

/// <summary>
/// Base type for all persistent entities. Uses a GUID surrogate key generated
/// on construction so entities have a stable identity before they are saved.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}
