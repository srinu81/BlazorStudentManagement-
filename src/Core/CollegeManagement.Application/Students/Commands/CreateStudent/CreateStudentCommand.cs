using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Students;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Students.Commands.CreateStudent;

public record CreateStudentCommand(
    string AdmissionNumber,
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth,
    Gender Gender,
    string? Email,
    string? Phone,
    string? Address) : IRequest<StudentDto>;

public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, StudentDto>
{
    private readonly IApplicationDbContext _context;

    public CreateStudentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StudentDto> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        var admissionNumber = request.AdmissionNumber.Trim();
        if (await _context.Students.AnyAsync(s => s.AdmissionNumber == admissionNumber, cancellationToken))
        {
            throw new ConflictException($"A student with admission number '{admissionNumber}' already exists.");
        }

        var student = new Student
        {
            AdmissionNumber = admissionNumber,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Email = request.Email?.Trim(),
            Phone = request.Phone?.Trim(),
            Address = request.Address?.Trim()
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync(cancellationToken);

        return student.ToDto();
    }
}
