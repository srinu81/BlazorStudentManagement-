using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Enrollments;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Enrollments.Queries.GetEnrollmentsByStudent;

public record GetEnrollmentsByStudentQuery(Guid StudentId) : IRequest<IReadOnlyList<EnrollmentDto>>;

public class GetEnrollmentsByStudentQueryHandler
    : IRequestHandler<GetEnrollmentsByStudentQuery, IReadOnlyList<EnrollmentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetEnrollmentsByStudentQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<EnrollmentDto>> Handle(
        GetEnrollmentsByStudentQuery request, CancellationToken cancellationToken)
    {
        return await _context.Enrollments
            .AsNoTracking()
            .Where(e => e.StudentId == request.StudentId)
            .OrderByDescending(e => e.EnrollmentDate)
            .Select(e => new EnrollmentDto(
                e.Id, e.StudentId, e.Student.FirstName + " " + e.Student.LastName,
                e.CourseId, e.Course.Name, e.EnrollmentDate, e.AcademicYear, e.Status))
            .ToListAsync(cancellationToken);
    }
}
