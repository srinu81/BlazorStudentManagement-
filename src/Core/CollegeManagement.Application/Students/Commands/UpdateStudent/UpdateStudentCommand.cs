using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Students;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Students.Commands.UpdateStudent;

public record UpdateStudentCommand(
    Guid Id,
    string AdmissionNumber,
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth,
    Gender Gender,
    string? Email,
    string? Phone,
    string? Address,
    StudentStatus Status) : IRequest<StudentDto>;

public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, StudentDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateStudentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StudentDto> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Student), request.Id);

        var admissionNumber = request.AdmissionNumber.Trim();
        if (await _context.Students.AnyAsync(
                s => s.AdmissionNumber == admissionNumber && s.Id != request.Id, cancellationToken))
        {
            throw new ConflictException($"A student with admission number '{admissionNumber}' already exists.");
        }

        student.AdmissionNumber = admissionNumber;
        student.FirstName = request.FirstName.Trim();
        student.LastName = request.LastName.Trim();
        student.DateOfBirth = request.DateOfBirth;
        student.Gender = request.Gender;
        student.Email = request.Email?.Trim();
        student.Phone = request.Phone?.Trim();
        student.Address = request.Address?.Trim();
        student.Status = request.Status;

        await _context.SaveChangesAsync(cancellationToken);

        return student.ToDto();
    }
}
