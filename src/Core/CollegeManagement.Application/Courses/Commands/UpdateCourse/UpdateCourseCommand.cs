using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Courses;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Courses.Commands.UpdateCourse;

public record UpdateCourseCommand(
    Guid Id,
    string Name,
    string Code,
    int DurationMonths,
    string? Description,
    CourseStatus Status) : IRequest<CourseDto>;

public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, CourseDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateCourseCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CourseDto> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Course), request.Id);

        var code = request.Code.Trim();
        if (await _context.Courses.AnyAsync(c => c.Code == code && c.Id != request.Id, cancellationToken))
        {
            throw new ConflictException($"A course with code '{code}' already exists.");
        }

        course.Name = request.Name.Trim();
        course.Code = code;
        course.DurationMonths = request.DurationMonths;
        course.Description = request.Description;
        course.Status = request.Status;

        await _context.SaveChangesAsync(cancellationToken);

        return course.ToDto();
    }
}
