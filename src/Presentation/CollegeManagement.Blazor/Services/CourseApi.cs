using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Courses;

namespace CollegeManagement.Blazor.Services;

public class CourseApi
{
    private readonly ApiClient _api;
    public CourseApi(ApiClient api) => _api = api;

    public Task<PagedResult<CourseDto>> GetAsync(string? search, int page = 1, int pageSize = 20)
        => _api.GetAsync<PagedResult<CourseDto>>(
            $"api/courses?search={Uri.EscapeDataString(search ?? "")}&page={page}&pageSize={pageSize}");

    public Task<CourseDto> GetAsync(Guid id) => _api.GetAsync<CourseDto>($"api/courses/{id}");

    public Task<CourseDto> CreateAsync(CreateCourseRequest request)
        => _api.PostAsync<CourseDto>("api/courses", request);

    public Task<CourseDto> UpdateAsync(Guid id, UpdateCourseRequest request)
        => _api.PutAsync<CourseDto>($"api/courses/{id}", request);

    public Task DeleteAsync(Guid id) => _api.DeleteAsync($"api/courses/{id}");
}
