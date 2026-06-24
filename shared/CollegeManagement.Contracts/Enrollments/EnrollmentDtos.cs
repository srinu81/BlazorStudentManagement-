using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Contracts.Enrollments;

public record EnrollmentDto(
    Guid Id,
    Guid StudentId,
    string StudentName,
    Guid CourseId,
    string CourseName,
    DateOnly EnrollmentDate,
    string AcademicYear,
    EnrollmentStatus Status);

public record EnrollStudentRequest(
    Guid StudentId,
    Guid CourseId,
    DateOnly EnrollmentDate,
    string AcademicYear);

public record UpdateEnrollmentStatusRequest(EnrollmentStatus Status);
