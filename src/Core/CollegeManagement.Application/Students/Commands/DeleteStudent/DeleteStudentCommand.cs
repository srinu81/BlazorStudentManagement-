using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Students.Commands.DeleteStudent;

public record DeleteStudentCommand(Guid Id) : IRequest;

public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteStudentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Student), request.Id);

        // Soft-deleted via the auditing interceptor; enrollments remain for history.
        _context.Students.Remove(student);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
