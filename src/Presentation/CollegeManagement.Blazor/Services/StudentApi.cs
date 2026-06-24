using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Enrollments;
using CollegeManagement.Contracts.Students;

namespace CollegeManagement.Blazor.Services;

public class StudentApi
{
    private readonly ApiClient _api;
    public StudentApi(ApiClient api) => _api = api;

    public Task<PagedResult<StudentDto>> GetAsync(string? search, int page = 1, int pageSize = 20)
        => _api.GetAsync<PagedResult<StudentDto>>(
            $"api/students?search={Uri.EscapeDataString(search ?? "")}&page={page}&pageSize={pageSize}");

    public Task<StudentDto> GetAsync(Guid id) => _api.GetAsync<StudentDto>($"api/students/{id}");

    public Task<IReadOnlyList<EnrollmentDto>> GetEnrollmentsAsync(Guid id)
        => _api.GetAsync<IReadOnlyList<EnrollmentDto>>($"api/students/{id}/enrollments");

    public Task<StudentDto> CreateAsync(CreateStudentRequest request)
        => _api.PostAsync<StudentDto>("api/students", request);

    public Task<StudentDto> UpdateAsync(Guid id, UpdateStudentRequest request)
        => _api.PutAsync<StudentDto>($"api/students/{id}", request);

    public Task DeleteAsync(Guid id) => _api.DeleteAsync($"api/students/{id}");
}
