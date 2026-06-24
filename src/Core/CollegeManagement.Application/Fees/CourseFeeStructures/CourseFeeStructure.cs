using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Fees;
using CollegeManagement.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Fees.CourseFeeStructures;

// --- Upsert a single structure line ---

public record SetCourseFeeStructureCommand(Guid CourseId, Guid FeeCategoryId, decimal Amount)
    : IRequest<CourseFeeStructureLineDto>;

public class SetCourseFeeStructureValidator : AbstractValidator<SetCourseFeeStructureCommand>
{
    public SetCourseFeeStructureValidator()
    {
        RuleFor(x => x.CourseId).NotEmpty();
        RuleFor(x => x.FeeCategoryId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
    }
}

public class SetCourseFeeStructureHandler : IRequestHandler<SetCourseFeeStructureCommand, CourseFeeStructureLineDto>
{
    private readonly IApplicationDbContext _context;
    public SetCourseFeeStructureHandler(IApplicationDbContext context) => _context = context;

    public async Task<CourseFeeStructureLineDto> Handle(SetCourseFeeStructureCommand request, CancellationToken ct)
    {
        if (!await _context.Courses.AnyAsync(c => c.Id == request.CourseId, ct))
        {
            throw new NotFoundException(nameof(Course), request.CourseId);
        }

        var category = await _context.FeeCategories.FirstOrDefaultAsync(c => c.Id == request.FeeCategoryId, ct)
            ?? throw new NotFoundException(nameof(FeeCategory), request.FeeCategoryId);

        var line = await _context.CourseFeeStructures
            .FirstOrDefaultAsync(s => s.CourseId == request.CourseId && s.FeeCategoryId == request.FeeCategoryId, ct);

        if (line is null)
        {
            line = new CourseFeeStructure
            {
                CourseId = request.CourseId,
                FeeCategoryId = request.FeeCategoryId,
                Amount = request.Amount
            };
            _context.CourseFeeStructures.Add(line);
        }
        else
        {
            line.Amount = request.Amount;
        }

        await _context.SaveChangesAsync(ct);
        return new CourseFeeStructureLineDto(category.Id, category.Name, line.Amount);
    }
}

// --- Get all lines for a course ---

public record GetCourseFeeStructureQuery(Guid CourseId) : IRequest<IReadOnlyList<CourseFeeStructureLineDto>>;

public class GetCourseFeeStructureHandler
    : IRequestHandler<GetCourseFeeStructureQuery, IReadOnlyList<CourseFeeStructureLineDto>>
{
    private readonly IApplicationDbContext _context;
    public GetCourseFeeStructureHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<CourseFeeStructureLineDto>> Handle(
        GetCourseFeeStructureQuery request, CancellationToken ct)
    {
        return await _context.CourseFeeStructures
            .AsNoTracking()
            .Where(s => s.CourseId == request.CourseId)
            .OrderBy(s => s.FeeCategory.Name)
            .Select(s => new CourseFeeStructureLineDto(s.FeeCategoryId, s.FeeCategory.Name, s.Amount))
            .ToListAsync(ct);
    }
}
