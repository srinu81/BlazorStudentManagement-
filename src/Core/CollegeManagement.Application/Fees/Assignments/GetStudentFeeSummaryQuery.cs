using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Fees;
using CollegeManagement.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Fees.Assignments;

/// <summary>Per-category fee picture for a student: amount, paid, derived due and status.</summary>
public record GetStudentFeeSummaryQuery(Guid StudentId, string? AcademicYear = null)
    : IRequest<StudentFeeSummaryDto>;

public class GetStudentFeeSummaryHandler : IRequestHandler<GetStudentFeeSummaryQuery, StudentFeeSummaryDto>
{
    private readonly IApplicationDbContext _context;
    public GetStudentFeeSummaryHandler(IApplicationDbContext context) => _context = context;

    public async Task<StudentFeeSummaryDto> Handle(GetStudentFeeSummaryQuery request, CancellationToken ct)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.StudentId, ct)
            ?? throw new NotFoundException(nameof(Student), request.StudentId);

        var query = _context.StudentFeeAssignments
            .AsNoTracking()
            .Where(a => a.StudentId == request.StudentId);

        if (!string.IsNullOrWhiteSpace(request.AcademicYear))
        {
            var year = request.AcademicYear.Trim();
            query = query.Where(a => a.AcademicYear == year);
        }

        // Project with the paid sum computed in SQL; status/due derived in memory.
        var rows = await query
            .OrderBy(a => a.AcademicYear).ThenBy(a => a.FeeCategory.Name)
            .Select(a => new
            {
                Assignment = a,
                CategoryName = a.FeeCategory.Name,
                Paid = a.Payments.Sum(p => (decimal?)p.Amount) ?? 0m
            })
            .ToListAsync(ct);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var assignments = rows
            .Select(r => r.Assignment.ToDto(r.Paid, r.CategoryName, today))
            .ToList();

        return new StudentFeeSummaryDto(
            student.Id,
            $"{student.FirstName} {student.LastName}",
            assignments.Sum(a => a.Amount),
            assignments.Sum(a => a.Paid),
            assignments.Sum(a => a.Due),
            assignments);
    }
}
