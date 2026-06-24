using CollegeManagement.Contracts.Courses;
using CollegeManagement.Domain.Entities;

namespace CollegeManagement.Application.Courses;

/// <summary>Projections between <see cref="Course"/> and its DTOs.</summary>
public static class CourseMappings
{
    public static CourseDto ToDto(this Course c) =>
        new(c.Id, c.Name, c.Code, c.DurationMonths, c.Description, c.Status);
}
