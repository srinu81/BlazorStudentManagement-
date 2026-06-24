using CollegeManagement.Application.Attendance;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace CollegeManagement.Application.Tests.Attendance;

public class AttendanceTests
{
    private static async Task<Guid> SeedStudentAsync(Infrastructure.Persistence.ApplicationDbContext db)
    {
        var student = new Student { AdmissionNumber = "ADM-A1", FirstName = "Att", LastName = "Endee" };
        db.Students.Add(student);
        await db.SaveChangesAsync();
        return student.Id;
    }

    [Fact]
    public async Task Re_marking_same_day_updates_in_place_no_duplicate()
    {
        using var db = TestDb.Create();
        var studentId = await SeedStudentAsync(db);
        var handler = new MarkAttendanceHandler(db);
        var date = new DateOnly(2026, 6, 1);

        await handler.Handle(new MarkAttendanceCommand(studentId, date, AttendanceStatus.Present, null, null), default);
        await handler.Handle(new MarkAttendanceCommand(studentId, date, AttendanceStatus.Absent, null, "correction"), default);

        var summary = await new GetStudentAttendanceHandler(db)
            .Handle(new GetStudentAttendanceQuery(studentId), default);

        summary.TotalRecords.Should().Be(1);
        summary.AbsentCount.Should().Be(1);
        summary.Records.Single().Status.Should().Be(AttendanceStatus.Absent);
    }

    [Fact]
    public async Task Percentage_counts_present_and_late_over_total()
    {
        using var db = TestDb.Create();
        var studentId = await SeedStudentAsync(db);
        var handler = new MarkAttendanceHandler(db);

        var marks = new (int day, AttendanceStatus status)[]
        {
            (1, AttendanceStatus.Present),
            (2, AttendanceStatus.Present),
            (3, AttendanceStatus.Absent),
            (4, AttendanceStatus.Late),
        };
        foreach (var (day, status) in marks)
        {
            await handler.Handle(new MarkAttendanceCommand(studentId, new DateOnly(2026, 6, day), status, null, null), default);
        }

        var summary = await new GetStudentAttendanceHandler(db)
            .Handle(new GetStudentAttendanceQuery(studentId), default);

        summary.TotalRecords.Should().Be(4);
        summary.PresentCount.Should().Be(2);
        summary.LateCount.Should().Be(1);
        // (2 present + 1 late) / 4 = 75%
        summary.AttendancePercentage.Should().Be(75.0);
    }
}
