using CollegeManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Tests;

/// <summary>Builds a fresh in-memory <see cref="ApplicationDbContext"/> per test.</summary>
public static class TestDb
{
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"test-{Guid.NewGuid():N}")
            .EnableSensitiveDataLogging()
            .Options;

        return new ApplicationDbContext(options);
    }
}
