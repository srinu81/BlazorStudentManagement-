using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Documents;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using CollegeManagement.Domain.Storage;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Documents;

internal static class DocumentMappings
{
    public static DocumentDto ToDto(this Document d) => new(
        d.Id, d.OwnerType, d.OwnerId, d.Category, d.OriginalFileName,
        d.ContentType, d.SizeBytes, d.Description, d.CreatedAt);
}

// --- Upload ---

public record UploadDocumentCommand(
    DocumentOwnerType OwnerType,
    Guid OwnerId,
    DocumentCategory Category,
    string FileName,
    string ContentType,
    long Size,
    Stream Content,
    string? Description) : IRequest<DocumentDto>;

public class UploadDocumentValidator : AbstractValidator<UploadDocumentCommand>
{
    public const long MaxSizeBytes = 10 * 1024 * 1024; // 10 MB

    public UploadDocumentValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.OwnerType).IsInEnum();
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(260);
        RuleFor(x => x.Size).GreaterThan(0).LessThanOrEqualTo(MaxSizeBytes)
            .WithMessage($"File must be between 1 byte and {MaxSizeBytes / (1024 * 1024)} MB.");
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public class UploadDocumentHandler : IRequestHandler<UploadDocumentCommand, DocumentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorage _fileStorage;

    public UploadDocumentHandler(IApplicationDbContext context, IFileStorage fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<DocumentDto> Handle(UploadDocumentCommand request, CancellationToken ct)
    {
        await EnsureOwnerExistsAsync(request.OwnerType, request.OwnerId, ct);

        var stored = await _fileStorage.SaveAsync(request.Content, request.FileName, request.ContentType, ct);

        var document = new Document
        {
            OwnerType = request.OwnerType,
            OwnerId = request.OwnerId,
            Category = request.Category,
            OriginalFileName = request.FileName,
            StorageKey = stored.StorageKey,
            ContentType = stored.ContentType,
            SizeBytes = stored.SizeBytes,
            Description = request.Description?.Trim()
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync(ct);
        return document.ToDto();
    }

    private async Task EnsureOwnerExistsAsync(DocumentOwnerType ownerType, Guid ownerId, CancellationToken ct)
    {
        var exists = ownerType switch
        {
            DocumentOwnerType.Student => await _context.Students.AnyAsync(s => s.Id == ownerId, ct),
            DocumentOwnerType.Employee => await _context.Employees.AnyAsync(e => e.Id == ownerId, ct),
            _ => false
        };

        if (!exists)
        {
            throw new NotFoundException($"{ownerType} owner '{ownerId}' was not found.");
        }
    }
}

// --- Delete ---

public record DeleteDocumentCommand(Guid Id) : IRequest;

public class DeleteDocumentHandler : IRequestHandler<DeleteDocumentCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorage _fileStorage;

    public DeleteDocumentHandler(IApplicationDbContext context, IFileStorage fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task Handle(DeleteDocumentCommand request, CancellationToken ct)
    {
        var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Document), request.Id);

        await _fileStorage.DeleteAsync(document.StorageKey, ct);

        _context.Documents.Remove(document);
        await _context.SaveChangesAsync(ct);
    }
}
