using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Contracts.Documents;

public record DocumentDto(
    Guid Id,
    DocumentOwnerType OwnerType,
    Guid OwnerId,
    DocumentCategory Category,
    string OriginalFileName,
    string ContentType,
    long SizeBytes,
    string? Description,
    DateTimeOffset UploadedAt);
