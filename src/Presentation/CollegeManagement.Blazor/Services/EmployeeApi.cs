using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Employees;
using CollegeManagement.Domain.Enums;

namespace CollegeManagement.Blazor.Services;

public class EmployeeApi
{
    private readonly ApiClient _api;
    public EmployeeApi(ApiClient api) => _api = api;

    public Task<PagedResult<EmployeeDto>> GetAsync(string? search, EmployeeType? type, int page = 1, int pageSize = 20)
    {
        var url = $"api/employees?search={Uri.EscapeDataString(search ?? "")}&page={page}&pageSize={pageSize}";
        if (type is { } t) url += $"&type={t}";
        return _api.GetAsync<PagedResult<EmployeeDto>>(url);
    }

    public Task<EmployeeDto> GetAsync(Guid id) => _api.GetAsync<EmployeeDto>($"api/employees/{id}");

    public Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request)
        => _api.PostAsync<EmployeeDto>("api/employees", request);

    public Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeRequest request)
        => _api.PutAsync<EmployeeDto>($"api/employees/{id}", request);

    public Task DeleteAsync(Guid id) => _api.DeleteAsync($"api/employees/{id}");
}
