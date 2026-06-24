using CollegeManagement.Domain.Identity;
using CollegeManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CollegeManagement.Infrastructure.Persistence;

/// <summary>
/// Applies pending migrations and seeds baseline data (roles) at application startup.
/// Invoked from the API composition root.
/// </summary>
public static class ApplicationDbInitializer
{
    public static async Task InitialiseAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var logger = sp.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            var context = sp.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync(ct);

            var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
            foreach (var role in UserRoles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }

            await SeedDefaultAdminAsync(sp, logger);
            await SeedFeeCategoriesAsync(sp);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database initialisation failed.");
            throw;
        }
    }

    /// <summary>
    /// Seeds a default Admin user (dev convenience) if no users exist yet. Credentials are
    /// configurable via the "Seed:AdminEmail" / "Seed:AdminPassword" settings.
    /// </summary>
    /// <summary>Seeds a baseline set of fee categories if none exist.</summary>
    private static async Task SeedFeeCategoriesAsync(IServiceProvider sp)
    {
        var context = sp.GetRequiredService<ApplicationDbContext>();
        if (await context.FeeCategories.AnyAsync())
        {
            return;
        }

        string[] defaults = { "Course Fee", "Bus Fee", "Books Fee", "Exam Fee", "Lab Fee", "Hostel Fee" };
        context.FeeCategories.AddRange(defaults.Select(name => new Domain.Entities.FeeCategory { Name = name }));
        await context.SaveChangesAsync();
    }

    private static async Task SeedDefaultAdminAsync(IServiceProvider sp, ILogger logger)
    {
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        if (await userManager.Users.AnyAsync())
        {
            return;
        }

        var config = sp.GetRequiredService<IConfiguration>();
        var email = config["Seed:AdminEmail"] ?? "admin@college.local";
        var password = config["Seed:AdminPassword"] ?? "Admin@12345";

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = "System Administrator",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, UserRoles.Admin);
            logger.LogInformation("Seeded default admin user {Email}", email);
        }
        else
        {
            logger.LogWarning("Failed to seed default admin: {Errors}",
                string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
