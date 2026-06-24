using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Contracts.Students;

public record StudentDto(
    Guid Id,
    string AdmissionNumber,
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth,
    Gender Gender,
    string? Email,
    string? Phone,
    string? Address,
    StudentStatus Status);

public record CreateStudentRequest(
    string AdmissionNumber,
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth,
    Gender Gender,
    string? Email,
    string? Phone,
    string? Address);

public record UpdateStudentRequest(
    string AdmissionNumber,
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth,
    Gender Gender,
    string? Email,
    string? Phone,
    string? Address,
    StudentStatus Status);
