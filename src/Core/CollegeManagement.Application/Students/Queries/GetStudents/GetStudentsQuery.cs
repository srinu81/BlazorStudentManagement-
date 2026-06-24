using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Students;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Students.Queries.GetStudents;

/// <summary>Paged, optionally-filtered list of students.</summary>
public record GetStudentsQuery(string? Search = null, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<StudentDto>>;

public class GetStudentsQueryHandler : IRequestHandler<GetStudentsQuery, PagedResult<StudentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetStudentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<StudentDto>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(s =>
                s.FirstName.Contains(term) ||
                s.LastName.Contains(term) ||
                s.AdmissionNumber.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(s => s.AdmissionNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StudentDto(
                s.Id, s.AdmissionNumber, s.FirstName, s.LastName, s.DateOfBirth,
                s.Gender, s.Email, s.Phone, s.Address, s.Status))
            .ToListAsync(cancellationToken);

        return new PagedResult<StudentDto>(items, total, page, pageSize);
    }
}
