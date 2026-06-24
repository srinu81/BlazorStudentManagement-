using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Attendance;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Attendance;

// --- Mark a single student (upsert per student/date/course) ---

public record MarkAttendanceCommand(
    Guid StudentId, DateOnly Date, AttendanceStatus Status, Guid? CourseId, string? Remarks)
    : IRequest<AttendanceRecordDto>;

public class MarkAttendanceValidator : AbstractValidator<MarkAttendanceCommand>
{
    public MarkAttendanceValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Remarks).MaximumLength(500);
    }
}

public class MarkAttendanceHandler : IRequestHandler<MarkAttendanceCommand, AttendanceRecordDto>
{
    private readonly IApplicationDbContext _context;
    public MarkAttendanceHandler(IApplicationDbContext context) => _context = context;

    public async Task<AttendanceRecordDto> Handle(MarkAttendanceCommand request, CancellationToken ct)
    {
        var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == request.StudentId, ct)
            ?? throw new NotFoundException(nameof(Student), request.StudentId);

        string? courseName = null;
        if (request.CourseId is { } courseId)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId, ct)
                ?? throw new NotFoundException(nameof(Course), courseId);
            courseName = course.Name;
        }

        var record = await _context.AttendanceRecords.FirstOrDefaultAsync(
            a => a.StudentId == request.StudentId && a.Date == request.Date && a.CourseId == request.CourseId, ct);

        if (record is null)
        {
            record = new AttendanceRecord
            {
                StudentId = request.StudentId,
                Date = request.Date,
                CourseId = request.CourseId,
                Status = request.Status,
                Remarks = request.Remarks?.Trim()
            };
            _context.AttendanceRecords.Add(record);
        }
        else
        {
            record.Status = request.Status;
            record.Remarks = request.Remarks?.Trim();
        }

        await _context.SaveChangesAsync(ct);

        return new AttendanceRecordDto(
            record.Id, student.Id, student.FullName, record.Date, record.Status,
            record.CourseId, courseName, record.Remarks);
    }
}

// --- Mark a whole roster for a date/course in one go (upsert each) ---

public record MarkBulkAttendanceCommand(DateOnly Date, Guid? CourseId, IReadOnlyList<AttendanceEntry> Entries)
    : IRequest<int>;

public class MarkBulkAttendanceValidator : AbstractValidator<MarkBulkAttendanceCommand>
{
    public MarkBulkAttendanceValidator()
    {
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.Entries).NotEmpty();
        RuleForEach(x => x.Entries).ChildRules(e =>
        {
            e.RuleFor(x => x.StudentId).NotEmpty();
            e.RuleFor(x => x.Status).IsInEnum();
        });
    }
}

public class MarkBulkAttendanceHandler : IRequestHandler<MarkBulkAttendanceCommand, int>
{
    private readonly IApplicationDbContext _context;
    public MarkBulkAttendanceHandler(IApplicationDbContext context) => _context = context;

    public async Task<int> Handle(MarkBulkAttendanceCommand request, CancellationToken ct)
    {
        if (request.CourseId is { } courseId && !await _context.Courses.AnyAsync(c => c.Id == courseId, ct))
        {
            throw new NotFoundException(nameof(Course), courseId);
        }

        var studentIds = request.Entries.Select(e => e.StudentId).Distinct().ToList();

        // Pull any existing records for this date/course so we update rather than duplicate.
        var existing = await _context.AttendanceRecords
            .Where(a => a.Date == request.Date && a.CourseId == request.CourseId && studentIds.Contains(a.StudentId))
            .ToListAsync(ct);

        foreach (var entry in request.Entries)
        {
            var record = existing.FirstOrDefault(a => a.StudentId == entry.StudentId);
            if (record is null)
            {
                _context.AttendanceRecords.Add(new AttendanceRecord
                {
                    StudentId = entry.StudentId,
                    Date = request.Date,
                    CourseId = request.CourseId,
                    Status = entry.Status,
                    Remarks = entry.Remarks?.Trim()
                });
            }
            else
            {
                record.Status = entry.Status;
                record.Remarks = entry.Remarks?.Trim();
            }
        }

        return await _context.SaveChangesAsync(ct);
    }
}
