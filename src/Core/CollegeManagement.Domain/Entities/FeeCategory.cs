using CollegeManagement.Domain.Common;

namespace CollegeManagement.Domain.Entities;

/// <summary>
/// A configurable kind of fee (Course Fee, Bus Fee, Books Fee, …). Modelled as an entity
/// — not an enum — so institutions can add categories without code changes.
/// </summary>
public class FeeCategory : AuditableEntity
{
    public required string Name { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
