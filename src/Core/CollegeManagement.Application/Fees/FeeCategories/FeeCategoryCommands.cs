using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Fees;
using CollegeManagement.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Fees.FeeCategories;

internal static class FeeCategoryMappings
{
    public static FeeCategoryDto ToDto(this FeeCategory c) => new(c.Id, c.Name, c.Description, c.IsActive);
}

// --- Create ---

public record CreateFeeCategoryCommand(string Name, string? Description) : IRequest<FeeCategoryDto>;

public class CreateFeeCategoryValidator : AbstractValidator<CreateFeeCategoryCommand>
{
    public CreateFeeCategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public class CreateFeeCategoryHandler : IRequestHandler<CreateFeeCategoryCommand, FeeCategoryDto>
{
    private readonly IApplicationDbContext _context;
    public CreateFeeCategoryHandler(IApplicationDbContext context) => _context = context;

    public async Task<FeeCategoryDto> Handle(CreateFeeCategoryCommand request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        if (await _context.FeeCategories.AnyAsync(c => c.Name == name, ct))
        {
            throw new ConflictException($"A fee category named '{name}' already exists.");
        }

        var category = new FeeCategory { Name = name, Description = request.Description?.Trim() };
        _context.FeeCategories.Add(category);
        await _context.SaveChangesAsync(ct);
        return category.ToDto();
    }
}

// --- Update ---

public record UpdateFeeCategoryCommand(Guid Id, string Name, string? Description, bool IsActive) : IRequest<FeeCategoryDto>;

public class UpdateFeeCategoryValidator : AbstractValidator<UpdateFeeCategoryCommand>
{
    public UpdateFeeCategoryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public class UpdateFeeCategoryHandler : IRequestHandler<UpdateFeeCategoryCommand, FeeCategoryDto>
{
    private readonly IApplicationDbContext _context;
    public UpdateFeeCategoryHandler(IApplicationDbContext context) => _context = context;

    public async Task<FeeCategoryDto> Handle(UpdateFeeCategoryCommand request, CancellationToken ct)
    {
        var category = await _context.FeeCategories.FirstOrDefaultAsync(c => c.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(FeeCategory), request.Id);

        var name = request.Name.Trim();
        if (await _context.FeeCategories.AnyAsync(c => c.Name == name && c.Id != request.Id, ct))
        {
            throw new ConflictException($"A fee category named '{name}' already exists.");
        }

        category.Name = name;
        category.Description = request.Description?.Trim();
        category.IsActive = request.IsActive;
        await _context.SaveChangesAsync(ct);
        return category.ToDto();
    }
}

// --- Delete ---

public record DeleteFeeCategoryCommand(Guid Id) : IRequest;

public class DeleteFeeCategoryHandler : IRequestHandler<DeleteFeeCategoryCommand>
{
    private readonly IApplicationDbContext _context;
    public DeleteFeeCategoryHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(DeleteFeeCategoryCommand request, CancellationToken ct)
    {
        var category = await _context.FeeCategories.FirstOrDefaultAsync(c => c.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(FeeCategory), request.Id);

        var inUse = await _context.StudentFeeAssignments.AnyAsync(a => a.FeeCategoryId == request.Id, ct)
            || await _context.CourseFeeStructures.AnyAsync(s => s.FeeCategoryId == request.Id, ct);
        if (inUse)
        {
            throw new ConflictException("Cannot delete a fee category that is in use. Deactivate it instead.");
        }

        _context.FeeCategories.Remove(category);
        await _context.SaveChangesAsync(ct);
    }
}
