using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Enrollments;
using CollegeManagement.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Enrollments.Commands.EnrollStudent;

public record EnrollStudentCommand(Guid StudentId, Guid CourseId, DateOnly EnrollmentDate, string AcademicYear)
    : IRequest<EnrollmentDto>;

public class EnrollStudentCommandHandler : IRequestHandler<EnrollStudentCommand, EnrollmentDto>
{
    private readonly IApplicationDbContext _context;

    public EnrollStudentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EnrollmentDto> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == request.StudentId, cancellationToken)
            ?? throw new NotFoundException(nameof(Student), request.StudentId);

        var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == request.CourseId, cancellationToken)
            ?? throw new NotFoundException(nameof(Course), request.CourseId);

        var academicYear = request.AcademicYear.Trim();
        var duplicate = await _context.Enrollments.AnyAsync(
            e => e.StudentId == request.StudentId
                 && e.CourseId == request.CourseId
                 && e.AcademicYear == academicYear,
            cancellationToken);

        if (duplicate)
        {
            throw new ConflictException(
                $"{student.FullName} is already enrolled in {course.Name} for {academicYear}.");
        }

        var enrollment = new Enrollment
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            EnrollmentDate = request.EnrollmentDate,
            AcademicYear = academicYear
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync(cancellationToken);

        return new EnrollmentDto(
            enrollment.Id, student.Id, student.FullName, course.Id, course.Name,
            enrollment.EnrollmentDate, enrollment.AcademicYear, enrollment.Status);
    }
}
