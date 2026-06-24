using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Enrollments;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Enrollments.Commands.UpdateEnrollmentStatus;

public record UpdateEnrollmentStatusCommand(Guid Id, EnrollmentStatus Status) : IRequest<EnrollmentDto>;

public class UpdateEnrollmentStatusCommandHandler : IRequestHandler<UpdateEnrollmentStatusCommand, EnrollmentDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateEnrollmentStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EnrollmentDto> Handle(UpdateEnrollmentStatusCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Enrollment), request.Id);

        enrollment.Status = request.Status;
        await _context.SaveChangesAsync(cancellationToken);

        return new EnrollmentDto(
            enrollment.Id, enrollment.StudentId, enrollment.Student.FullName,
            enrollment.CourseId, enrollment.Course.Name,
            enrollment.EnrollmentDate, enrollment.AcademicYear, enrollment.Status);
    }
}
