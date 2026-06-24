using CollegeManagement.Contracts.Enrollments;

namespace CollegeManagement.Blazor.Services;

public class EnrollmentApi
{
    private readonly ApiClient _api;
    public EnrollmentApi(ApiClient api) => _api = api;

    public Task<EnrollmentDto> EnrollAsync(EnrollStudentRequest request)
        => _api.PostAsync<EnrollmentDto>("api/enrollments", request);

    public Task<EnrollmentDto> UpdateStatusAsync(Guid id, UpdateEnrollmentStatusRequest request)
        => _api.PutAsync<EnrollmentDto>($"api/enrollments/{id}/status", request);
}
