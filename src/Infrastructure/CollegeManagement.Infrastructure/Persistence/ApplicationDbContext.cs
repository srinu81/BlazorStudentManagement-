using System.Linq.Expressions;
using System.Reflection;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Domain.Common;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Infrastructure.Persistence;

/// <summary>
/// The application's EF Core context. Extends the Identity schema (users/roles in
/// SQL Server) and implements <see cref="IApplicationDbContext"/> so handlers depend
/// on the seam, not the concrete type. Module DbSets are added as features land.
/// </summary>
public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<FeeCategory> FeeCategories => Set<FeeCategory>();
    public DbSet<CourseFeeStructure> CourseFeeStructures => Set<CourseFeeStructure>();
    public DbSet<StudentFeeAssignment> StudentFeeAssignments => Set<StudentFeeAssignment>();
    public DbSet<FeePayment> FeePayments => Set<FeePayment>();
    public DbSet<FeeReceipt> FeeReceipts => Set<FeeReceipt>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    DbSet<TEntity> IApplicationDbContext.Set<TEntity>() => base.Set<TEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply all IEntityTypeConfiguration<T> in this assembly.
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        ApplySoftDeleteQueryFilter(builder);
    }

    /// <summary>
    /// Adds a global query filter excluding soft-deleted rows for every entity that
    /// implements <see cref="ISoftDeletable"/>.
    /// </summary>
    private static void ApplySoftDeleteQueryFilter(ModelBuilder builder)
    {
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (!typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var property = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
            var filter = Expression.Lambda(Expression.Not(property), parameter);
            entityType.SetQueryFilter(filter);
        }
    }
}
