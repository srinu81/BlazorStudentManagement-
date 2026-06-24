using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Contracts.Attendance;

public record AttendanceRecordDto(
    Guid Id,
    Guid StudentId,
    string StudentName,
    DateOnly Date,
    AttendanceStatus Status,
    Guid? CourseId,
    string? CourseName,
    string? Remarks);

public record MarkAttendanceRequest(
    Guid StudentId,
    DateOnly Date,
    AttendanceStatus Status,
    Guid? CourseId,
    string? Remarks);

/// <summary>One student's status within a bulk (roster) marking.</summary>
public record AttendanceEntry(Guid StudentId, AttendanceStatus Status, string? Remarks = null);

public record MarkBulkAttendanceRequest(
    DateOnly Date,
    Guid? CourseId,
    IReadOnlyList<AttendanceEntry> Entries);

public record BulkAttendanceResult(int Affected);

public record StudentAttendanceSummaryDto(
    Guid StudentId,
    string StudentName,
    DateOnly? From,
    DateOnly? To,
    int TotalRecords,
    int PresentCount,
    int AbsentCount,
    int LateCount,
    int ExcusedCount,
    double AttendancePercentage,
    IReadOnlyList<AttendanceRecordDto> Records);
