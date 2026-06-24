using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Contracts.Employees;

public record EmployeeDto(
    Guid Id,
    string EmployeeCode,
    string FirstName,
    string LastName,
    EmployeeType Type,
    string? Designation,
    Gender Gender,
    string? Email,
    string? Phone,
    string? Address,
    DateOnly? DateOfJoining,
    EmployeeStatus Status);

public record CreateEmployeeRequest(
    string EmployeeCode,
    string FirstName,
    string LastName,
    EmployeeType Type,
    string? Designation,
    Gender Gender,
    string? Email,
    string? Phone,
    string? Address,
    DateOnly? DateOfJoining);

public record UpdateEmployeeRequest(
    string EmployeeCode,
    string FirstName,
    string LastName,
    EmployeeType Type,
    string? Designation,
    Gender Gender,
    string? Email,
    string? Phone,
    string? Address,
    DateOnly? DateOfJoining,
    EmployeeStatus Status);
