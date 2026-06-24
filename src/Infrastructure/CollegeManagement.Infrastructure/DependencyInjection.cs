using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Domain.Enums;
using CollegeManagement.Domain.Notifications;
using CollegeManagement.Domain.Storage;
using CollegeManagement.Infrastructure.Identity;
using CollegeManagement.Infrastructure.Notifications;
using CollegeManagement.Infrastructure.Persistence;
using CollegeManagement.Infrastructure.Persistence.Interceptors;
using CollegeManagement.Infrastructure.Storage;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CollegeManagement.Infrastructure;

/// <summary>
/// Registers Infrastructure services: EF Core + SQL Server, ASP.NET Identity, the
/// auditing interceptor, local file storage, and the notification channels/service.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<AuditableEntityInterceptor>();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
            options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        // JWT issuing + Identity abstraction for the Application layer.
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        // File storage (default: local volume).
        services.Configure<LocalFileStorageOptions>(configuration.GetSection(LocalFileStorageOptions.SectionName));
        services.AddSingleton<IFileStorage, LocalFileStorage>();

        // Notifications: register a logging channel per channel type as the default.
        // Real providers (SMTP/Twilio/WhatsApp) are registered after these to override.
        foreach (var channel in Enum.GetValues<NotificationChannelType>())
        {
            services.AddSingleton<INotificationChannel>(sp =>
                new LoggingNotificationChannel(
                    channel,
                    sp.GetRequiredService<ILogger<LoggingNotificationChannel>>()));
        }

        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}
