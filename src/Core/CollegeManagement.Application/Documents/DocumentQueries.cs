using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Documents;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using CollegeManagement.Domain.Storage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Documents;

// --- List documents for an owner ---

public record GetDocumentsForOwnerQuery(DocumentOwnerType OwnerType, Guid OwnerId)
    : IRequest<IReadOnlyList<DocumentDto>>;

public class GetDocumentsForOwnerHandler : IRequestHandler<GetDocumentsForOwnerQuery, IReadOnlyList<DocumentDto>>
{
    private readonly IApplicationDbContext _context;
    public GetDocumentsForOwnerHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<DocumentDto>> Handle(GetDocumentsForOwnerQuery request, CancellationToken ct)
    {
        return await _context.Documents.AsNoTracking()
            .Where(d => d.OwnerType == request.OwnerType && d.OwnerId == request.OwnerId)
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => new DocumentDto(
                d.Id, d.OwnerType, d.OwnerId, d.Category, d.OriginalFileName,
                d.ContentType, d.SizeBytes, d.Description, d.CreatedAt))
            .ToListAsync(ct);
    }
}

// --- Download (carries the byte stream; not a JSON DTO) ---

public record DocumentDownload(Stream Content, string ContentType, string FileName);

public record DownloadDocumentQuery(Guid Id) : IRequest<DocumentDownload>;

public class DownloadDocumentHandler : IRequestHandler<DownloadDocumentQuery, DocumentDownload>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorage _fileStorage;

    public DownloadDocumentHandler(IApplicationDbContext context, IFileStorage fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<DocumentDownload> Handle(DownloadDocumentQuery request, CancellationToken ct)
    {
        var document = await _context.Documents.AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Document), request.Id);

        var stream = await _fileStorage.GetAsync(document.StorageKey, ct);
        return new DocumentDownload(stream, document.ContentType, document.OriginalFileName);
    }
}
