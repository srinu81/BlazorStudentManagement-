using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Fees;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Fees.FeeCategories;

public record GetFeeCategoriesQuery(bool ActiveOnly = false) : IRequest<IReadOnlyList<FeeCategoryDto>>;

public class GetFeeCategoriesHandler : IRequestHandler<GetFeeCategoriesQuery, IReadOnlyList<FeeCategoryDto>>
{
    private readonly IApplicationDbContext _context;
    public GetFeeCategoriesHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<FeeCategoryDto>> Handle(GetFeeCategoriesQuery request, CancellationToken ct)
    {
        var query = _context.FeeCategories.AsNoTracking();
        if (request.ActiveOnly)
        {
            query = query.Where(c => c.IsActive);
        }

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new FeeCategoryDto(c.Id, c.Name, c.Description, c.IsActive))
            .ToListAsync(ct);
    }
}
