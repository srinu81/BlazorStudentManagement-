using CollegeManagement.Contracts.Attendance;

namespace CollegeManagement.Blazor.Services;

public class AttendanceApi
{
    private readonly ApiClient _api;
    public AttendanceApi(ApiClient api) => _api = api;

    public Task<BulkAttendanceResult> MarkBulkAsync(MarkBulkAttendanceRequest request)
        => _api.PostAsync<BulkAttendanceResult>("api/attendance/bulk", request);

    public Task<AttendanceRecordDto> MarkAsync(MarkAttendanceRequest request)
        => _api.PostAsync<AttendanceRecordDto>("api/attendance", request);

    public Task<IReadOnlyList<AttendanceRecordDto>> GetByDateAsync(DateOnly date, Guid? courseId = null)
    {
        var url = $"api/attendance?date={date:yyyy-MM-dd}";
        if (courseId is { } id) url += $"&courseId={id}";
        return _api.GetAsync<IReadOnlyList<AttendanceRecordDto>>(url);
    }

    public Task<StudentAttendanceSummaryDto> GetForStudentAsync(Guid studentId, DateOnly? from = null, DateOnly? to = null)
    {
        var url = $"api/students/{studentId}/attendance?";
        if (from is { } f) url += $"from={f:yyyy-MM-dd}&";
        if (to is { } t) url += $"to={t:yyyy-MM-dd}";
        return _api.GetAsync<StudentAttendanceSummaryDto>(url);
    }
}
