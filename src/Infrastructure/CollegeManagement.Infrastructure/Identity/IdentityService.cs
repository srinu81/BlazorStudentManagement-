using CollegeManagement.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CollegeManagement.Infrastructure.Identity;

/// <summary>
/// ASP.NET Core Identity-backed implementation of <see cref="IIdentityService"/>.
/// Keeps Identity types out of the Application layer.
/// </summary>
public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserAuthInfo?> ValidateCredentialsAsync(
        string email, string password, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, password))
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return new UserAuthInfo(user.Id.ToString(), user.Email!, user.FullName, roles.ToList());
    }

    public async Task<IdentityResultDto> CreateUserAsync(
        string email, string password, string? fullName, string role, CancellationToken ct = default)
    {
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            return IdentityResultDto.Failure(new[] { $"A user with email '{email}' already exists." });
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            return IdentityResultDto.Failure(createResult.Errors.Select(e => e.Description).ToList());
        }

        var roleResult = await _userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            return IdentityResultDto.Failure(roleResult.Errors.Select(e => e.Description).ToList());
        }

        return IdentityResultDto.Success(user.Id.ToString());
    }
}
