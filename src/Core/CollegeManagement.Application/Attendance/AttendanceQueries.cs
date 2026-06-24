using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Attendance;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Attendance;

// --- Per-student attendance summary over an optional date range ---

public record GetStudentAttendanceQuery(Guid StudentId, DateOnly? From = null, DateOnly? To = null)
    : IRequest<StudentAttendanceSummaryDto>;

public class GetStudentAttendanceHandler : IRequestHandler<GetStudentAttendanceQuery, StudentAttendanceSummaryDto>
{
    private readonly IApplicationDbContext _context;
    public GetStudentAttendanceHandler(IApplicationDbContext context) => _context = context;

    public async Task<StudentAttendanceSummaryDto> Handle(GetStudentAttendanceQuery request, CancellationToken ct)
    {
        var student = await _context.Students.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.StudentId, ct)
            ?? throw new NotFoundException(nameof(Student), request.StudentId);

        var query = _context.AttendanceRecords.AsNoTracking()
            .Where(a => a.StudentId == request.StudentId);

        if (request.From is { } from) query = query.Where(a => a.Date >= from);
        if (request.To is { } to) query = query.Where(a => a.Date <= to);

        var records = await query
            .OrderByDescending(a => a.Date)
            .Select(a => new AttendanceRecordDto(
                a.Id, a.StudentId, student.FirstName + " " + student.LastName, a.Date, a.Status,
                a.CourseId, a.Course != null ? a.Course.Name : null, a.Remarks))
            .ToListAsync(ct);

        var total = records.Count;
        var present = records.Count(r => r.Status == AttendanceStatus.Present);
        var absent = records.Count(r => r.Status == AttendanceStatus.Absent);
        var late = records.Count(r => r.Status == AttendanceStatus.Late);
        var excused = records.Count(r => r.Status == AttendanceStatus.Excused);

        // Present and Late count as "attended"; percentage is over all recorded days.
        var percentage = total == 0 ? 0 : Math.Round((present + late) * 100.0 / total, 1);

        return new StudentAttendanceSummaryDto(
            student.Id, $"{student.FirstName} {student.LastName}", request.From, request.To,
            total, present, absent, late, excused, percentage, records);
    }
}

// --- Roster for a date (optionally a course) ---

public record GetAttendanceByDateQuery(DateOnly Date, Guid? CourseId = null)
    : IRequest<IReadOnlyList<AttendanceRecordDto>>;

public class GetAttendanceByDateHandler
    : IRequestHandler<GetAttendanceByDateQuery, IReadOnlyList<AttendanceRecordDto>>
{
    private readonly IApplicationDbContext _context;
    public GetAttendanceByDateHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<AttendanceRecordDto>> Handle(GetAttendanceByDateQuery request, CancellationToken ct)
    {
        var query = _context.AttendanceRecords.AsNoTracking().Where(a => a.Date == request.Date);
        if (request.CourseId is { } courseId) query = query.Where(a => a.CourseId == courseId);

        return await query
            .OrderBy(a => a.Student.AdmissionNumber)
            .Select(a => new AttendanceRecordDto(
                a.Id, a.StudentId, a.Student.FirstName + " " + a.Student.LastName, a.Date, a.Status,
                a.CourseId, a.Course != null ? a.Course.Name : null, a.Remarks))
            .ToListAsync(ct);
    }
}
