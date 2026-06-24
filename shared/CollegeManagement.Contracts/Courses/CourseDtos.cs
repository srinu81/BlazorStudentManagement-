using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Contracts.Courses;

public record CourseDto(
    Guid Id,
    string Name,
    string Code,
    int DurationMonths,
    string? Description,
    CourseStatus Status);

public record CreateCourseRequest(
    string Name,
    string Code,
    int DurationMonths,
    string? Description);

public record UpdateCourseRequest(
    string Name,
    string Code,
    int DurationMonths,
    string? Description,
    CourseStatus Status);
