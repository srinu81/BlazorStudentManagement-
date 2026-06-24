using CollegeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the EF Core context exposed to command/query handlers. Module DbSets
/// are added here as features land; the generic <see cref="Set{TEntity}"/> keeps handlers
/// working against the seam without referencing the concrete context.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Course> Courses { get; }
    DbSet<Student> Students { get; }
    DbSet<Enrollment> Enrollments { get; }
    DbSet<FeeCategory> FeeCategories { get; }
    DbSet<CourseFeeStructure> CourseFeeStructures { get; }
    DbSet<StudentFeeAssignment> StudentFeeAssignments { get; }
    DbSet<FeePayment> FeePayments { get; }
    DbSet<FeeReceipt> FeeReceipts { get; }
    DbSet<AttendanceRecord> AttendanceRecords { get; }
    DbSet<Employee> Employees { get; }
    DbSet<Document> Documents { get; }
    DbSet<NotificationLog> NotificationLogs { get; }

    DbSet<TEntity> Set<TEntity>() where TEntity : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
