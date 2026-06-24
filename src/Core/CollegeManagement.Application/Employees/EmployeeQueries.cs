using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Common;
using CollegeManagement.Contracts.Employees;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Employees;

// --- Get by id ---

public record GetEmployeeByIdQuery(Guid Id) : IRequest<EmployeeDto>;

public class GetEmployeeByIdHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto>
{
    private readonly IApplicationDbContext _context;
    public GetEmployeeByIdHandler(IApplicationDbContext context) => _context = context;

    public async Task<EmployeeDto> Handle(GetEmployeeByIdQuery request, CancellationToken ct)
    {
        var employee = await _context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Employee), request.Id);

        return employee.ToDto();
    }
}

// --- Paged, filtered list ---

public record GetEmployeesQuery(string? Search = null, EmployeeType? Type = null, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<EmployeeDto>>;

public class GetEmployeesHandler : IRequestHandler<GetEmployeesQuery, PagedResult<EmployeeDto>>
{
    private readonly IApplicationDbContext _context;
    public GetEmployeesHandler(IApplicationDbContext context) => _context = context;

    public async Task<PagedResult<EmployeeDto>> Handle(GetEmployeesQuery request, CancellationToken ct)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.Employees.AsNoTracking();

        if (request.Type is { } type)
        {
            query = query.Where(e => e.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(e =>
                e.FirstName.Contains(term) || e.LastName.Contains(term) || e.EmployeeCode.Contains(term));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(e => e.EmployeeCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EmployeeDto(
                e.Id, e.EmployeeCode, e.FirstName, e.LastName, e.Type, e.Designation,
                e.Gender, e.Email, e.Phone, e.Address, e.DateOfJoining, e.Status))
            .ToListAsync(ct);

        return new PagedResult<EmployeeDto>(items, total, page, pageSize);
    }
}
