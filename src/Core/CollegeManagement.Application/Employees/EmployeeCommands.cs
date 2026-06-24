using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Employees;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Employees;

internal static class EmployeeMappings
{
    public static EmployeeDto ToDto(this Employee e) => new(
        e.Id, e.EmployeeCode, e.FirstName, e.LastName, e.Type, e.Designation,
        e.Gender, e.Email, e.Phone, e.Address, e.DateOfJoining, e.Status);
}

// --- Create ---

public record CreateEmployeeCommand(
    string EmployeeCode, string FirstName, string LastName, EmployeeType Type, string? Designation,
    Gender Gender, string? Email, string? Phone, string? Address, DateOnly? DateOfJoining)
    : IRequest<EmployeeDto>;

public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeValidator()
    {
        RuleFor(x => x.EmployeeCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Gender).IsInEnum();
        RuleFor(x => x.Designation).MaximumLength(100);
        RuleFor(x => x.Email).MaximumLength(256).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.Phone).MaximumLength(20);
        RuleFor(x => x.Address).MaximumLength(500);
    }
}

public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, EmployeeDto>
{
    private readonly IApplicationDbContext _context;
    public CreateEmployeeHandler(IApplicationDbContext context) => _context = context;

    public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken ct)
    {
        var code = request.EmployeeCode.Trim();
        if (await _context.Employees.AnyAsync(e => e.EmployeeCode == code, ct))
        {
            throw new ConflictException($"An employee with code '{code}' already exists.");
        }

        var employee = new Employee
        {
            EmployeeCode = code,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Type = request.Type,
            Designation = request.Designation?.Trim(),
            Gender = request.Gender,
            Email = request.Email?.Trim(),
            Phone = request.Phone?.Trim(),
            Address = request.Address?.Trim(),
            DateOfJoining = request.DateOfJoining
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync(ct);
        return employee.ToDto();
    }
}

// --- Update ---

public record UpdateEmployeeCommand(
    Guid Id, string EmployeeCode, string FirstName, string LastName, EmployeeType Type, string? Designation,
    Gender Gender, string? Email, string? Phone, string? Address, DateOnly? DateOfJoining, EmployeeStatus Status)
    : IRequest<EmployeeDto>;

public class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.EmployeeCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Gender).IsInEnum();
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Designation).MaximumLength(100);
        RuleFor(x => x.Email).MaximumLength(256).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.Phone).MaximumLength(20);
        RuleFor(x => x.Address).MaximumLength(500);
    }
}

public class UpdateEmployeeHandler : IRequestHandler<UpdateEmployeeCommand, EmployeeDto>
{
    private readonly IApplicationDbContext _context;
    public UpdateEmployeeHandler(IApplicationDbContext context) => _context = context;

    public async Task<EmployeeDto> Handle(UpdateEmployeeCommand request, CancellationToken ct)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Employee), request.Id);

        var code = request.EmployeeCode.Trim();
        if (await _context.Employees.AnyAsync(e => e.EmployeeCode == code && e.Id != request.Id, ct))
        {
            throw new ConflictException($"An employee with code '{code}' already exists.");
        }

        employee.EmployeeCode = code;
        employee.FirstName = request.FirstName.Trim();
        employee.LastName = request.LastName.Trim();
        employee.Type = request.Type;
        employee.Designation = request.Designation?.Trim();
        employee.Gender = request.Gender;
        employee.Email = request.Email?.Trim();
        employee.Phone = request.Phone?.Trim();
        employee.Address = request.Address?.Trim();
        employee.DateOfJoining = request.DateOfJoining;
        employee.Status = request.Status;

        await _context.SaveChangesAsync(ct);
        return employee.ToDto();
    }
}

// --- Delete ---

public record DeleteEmployeeCommand(Guid Id) : IRequest;

public class DeleteEmployeeHandler : IRequestHandler<DeleteEmployeeCommand>
{
    private readonly IApplicationDbContext _context;
    public DeleteEmployeeHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(DeleteEmployeeCommand request, CancellationToken ct)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Employee), request.Id);

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync(ct);
    }
}
