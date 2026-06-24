using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Courses;
using CollegeManagement.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Courses.Commands.CreateCourse;

public record CreateCourseCommand(string Name, string Code, int DurationMonths, string? Description)
    : IRequest<CourseDto>;

public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, CourseDto>
{
    private readonly IApplicationDbContext _context;

    public CreateCourseCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CourseDto> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code.Trim();
        if (await _context.Courses.AnyAsync(c => c.Code == code, cancellationToken))
        {
            throw new ConflictException($"A course with code '{code}' already exists.");
        }

        var course = new Course
        {
            Name = request.Name.Trim(),
            Code = code,
            DurationMonths = request.DurationMonths,
            Description = request.Description
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync(cancellationToken);

        return course.ToDto();
    }
}
