using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Courses;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Courses.Queries.GetCourses;

/// <summary>Paged, optionally-filtered list of courses.</summary>
public record GetCoursesQuery(string? Search = null, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<CourseDto>>;

public class GetCoursesQueryHandler : IRequestHandler<GetCoursesQuery, PagedResult<CourseDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCoursesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CourseDto>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.Courses.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(c => c.Name.Contains(term) || c.Code.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CourseDto(c.Id, c.Name, c.Code, c.DurationMonths, c.Description, c.Status))
            .ToListAsync(cancellationToken);

        return new PagedResult<CourseDto>(items, total, page, pageSize);
    }
}
