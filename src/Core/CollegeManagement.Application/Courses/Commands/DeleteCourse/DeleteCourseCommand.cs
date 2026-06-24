using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Courses.Commands.DeleteCourse;

public record DeleteCourseCommand(Guid Id) : IRequest;

public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteCourseCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _context.Courses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Course), request.Id);

        if (course.Enrollments.Any())
        {
            throw new ConflictException("Cannot delete a course that has enrollments. Archive it instead.");
        }

        // Soft-deleted via the auditing interceptor.
        _context.Courses.Remove(course);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
