using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Fees;
using CollegeManagement.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Fees.Assignments;

internal static class AssignmentMappings
{
    /// <summary>Builds a DTO with derived paid/due/status. <paramref name="today"/> drives Overdue.</summary>
    public static FeeAssignmentDto ToDto(this StudentFeeAssignment a, decimal paid, string categoryName, DateOnly today)
    {
        // A waived assignment owes nothing; otherwise due is the (non-negative) balance.
        var due = a.IsWaived ? 0m : Math.Max(0m, a.Amount - paid);
        var status = FeeStatusCalculator.Resolve(a.Amount, paid, a.DueDate, a.IsWaived, today);
        return new FeeAssignmentDto(
            a.Id, a.StudentId, a.FeeCategoryId, categoryName,
            a.Amount, paid, due, status, a.DueDate, a.AcademicYear, a.IsWaived);
    }
}

// --- Assign a single fee ---

public record AssignFeeCommand(Guid StudentId, Guid FeeCategoryId, decimal Amount, DateOnly DueDate, string AcademicYear)
    : IRequest<FeeAssignmentDto>;

public class AssignFeeValidator : AbstractValidator<AssignFeeCommand>
{
    public AssignFeeValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.FeeCategoryId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.AcademicYear).NotEmpty().Matches(@"^\d{4}-\d{4}$")
            .WithMessage("Academic year must be in the format 'YYYY-YYYY'.");
    }
}

public class AssignFeeHandler : IRequestHandler<AssignFeeCommand, FeeAssignmentDto>
{
    private readonly IApplicationDbContext _context;
    public AssignFeeHandler(IApplicationDbContext context) => _context = context;

    public async Task<FeeAssignmentDto> Handle(AssignFeeCommand request, CancellationToken ct)
    {
        if (!await _context.Students.AnyAsync(s => s.Id == request.StudentId, ct))
        {
            throw new NotFoundException(nameof(Student), request.StudentId);
        }

        var category = await _context.FeeCategories.FirstOrDefaultAsync(c => c.Id == request.FeeCategoryId, ct)
            ?? throw new NotFoundException(nameof(FeeCategory), request.FeeCategoryId);

        var year = request.AcademicYear.Trim();
        var duplicate = await _context.StudentFeeAssignments.AnyAsync(
            a => a.StudentId == request.StudentId && a.FeeCategoryId == request.FeeCategoryId && a.AcademicYear == year, ct);
        if (duplicate)
        {
            throw new ConflictException($"This student already has a '{category.Name}' fee assigned for {year}.");
        }

        var assignment = new StudentFeeAssignment
        {
            StudentId = request.StudentId,
            FeeCategoryId = request.FeeCategoryId,
            Amount = request.Amount,
            DueDate = request.DueDate,
            AcademicYear = year
        };
        _context.StudentFeeAssignments.Add(assignment);
        await _context.SaveChangesAsync(ct);

        return assignment.ToDto(0m, category.Name, DateOnly.FromDateTime(DateTime.UtcNow));
    }
}

// --- Assign all fees from a course's structure ---

public record AssignFeesFromCourseCommand(Guid StudentId, Guid CourseId, string AcademicYear, DateOnly DueDate)
    : IRequest<IReadOnlyList<FeeAssignmentDto>>;

public class AssignFeesFromCourseValidator : AbstractValidator<AssignFeesFromCourseCommand>
{
    public AssignFeesFromCourseValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.CourseId).NotEmpty();
        RuleFor(x => x.AcademicYear).NotEmpty().Matches(@"^\d{4}-\d{4}$")
            .WithMessage("Academic year must be in the format 'YYYY-YYYY'.");
    }
}

public class AssignFeesFromCourseHandler : IRequestHandler<AssignFeesFromCourseCommand, IReadOnlyList<FeeAssignmentDto>>
{
    private readonly IApplicationDbContext _context;
    public AssignFeesFromCourseHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<FeeAssignmentDto>> Handle(AssignFeesFromCourseCommand request, CancellationToken ct)
    {
        if (!await _context.Students.AnyAsync(s => s.Id == request.StudentId, ct))
        {
            throw new NotFoundException(nameof(Student), request.StudentId);
        }

        var year = request.AcademicYear.Trim();

        var structures = await _context.CourseFeeStructures
            .Where(s => s.CourseId == request.CourseId)
            .Select(s => new { s.FeeCategoryId, s.FeeCategory.Name, s.Amount })
            .ToListAsync(ct);

        if (structures.Count == 0)
        {
            throw new ConflictException("The course has no fee structure defined.");
        }

        var alreadyAssigned = await _context.StudentFeeAssignments
            .Where(a => a.StudentId == request.StudentId && a.AcademicYear == year)
            .Select(a => a.FeeCategoryId)
            .ToListAsync(ct);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var created = new List<FeeAssignmentDto>();

        foreach (var s in structures.Where(s => !alreadyAssigned.Contains(s.FeeCategoryId)))
        {
            var assignment = new StudentFeeAssignment
            {
                StudentId = request.StudentId,
                FeeCategoryId = s.FeeCategoryId,
                Amount = s.Amount,
                DueDate = request.DueDate,
                AcademicYear = year
            };
            _context.StudentFeeAssignments.Add(assignment);
            created.Add(assignment.ToDto(0m, s.Name, today));
        }

        await _context.SaveChangesAsync(ct);
        return created;
    }
}

// --- Waive / un-waive an assignment ---

public record WaiveFeeCommand(Guid AssignmentId, bool IsWaived) : IRequest<FeeAssignmentDto>;

public class WaiveFeeHandler : IRequestHandler<WaiveFeeCommand, FeeAssignmentDto>
{
    private readonly IApplicationDbContext _context;
    public WaiveFeeHandler(IApplicationDbContext context) => _context = context;

    public async Task<FeeAssignmentDto> Handle(WaiveFeeCommand request, CancellationToken ct)
    {
        var assignment = await _context.StudentFeeAssignments
            .Include(a => a.FeeCategory)
            .FirstOrDefaultAsync(a => a.Id == request.AssignmentId, ct)
            ?? throw new NotFoundException(nameof(StudentFeeAssignment), request.AssignmentId);

        assignment.IsWaived = request.IsWaived;
        await _context.SaveChangesAsync(ct);

        var paid = await _context.FeePayments
            .Where(p => p.StudentFeeAssignmentId == assignment.Id)
            .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m;

        return assignment.ToDto(paid, assignment.FeeCategory.Name, DateOnly.FromDateTime(DateTime.UtcNow));
    }
}
