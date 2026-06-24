using CollegeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CollegeManagement.Infrastructure.Persistence.Configurations;

public class FeeCategoryConfiguration : IEntityTypeConfiguration<FeeCategory>
{
    public void Configure(EntityTypeBuilder<FeeCategory> builder)
    {
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.HasIndex(c => c.Name).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class CourseFeeStructureConfiguration : IEntityTypeConfiguration<CourseFeeStructure>
{
    public void Configure(EntityTypeBuilder<CourseFeeStructure> builder)
    {
        builder.Property(s => s.Amount).HasPrecision(18, 2);

        builder.HasOne(s => s.Course)
            .WithMany()
            .HasForeignKey(s => s.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.FeeCategory)
            .WithMany()
            .HasForeignKey(s => s.FeeCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => new { s.CourseId, s.FeeCategoryId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}

public class StudentFeeAssignmentConfiguration : IEntityTypeConfiguration<StudentFeeAssignment>
{
    public void Configure(EntityTypeBuilder<StudentFeeAssignment> builder)
    {
        builder.Property(a => a.Amount).HasPrecision(18, 2);
        builder.Property(a => a.AcademicYear).IsRequired().HasMaxLength(20);

        builder.HasOne(a => a.Student)
            .WithMany()
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.FeeCategory)
            .WithMany()
            .HasForeignKey(a => a.FeeCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // One assignment per student/category/year.
        builder.HasIndex(a => new { a.StudentId, a.FeeCategoryId, a.AcademicYear })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}

public class FeePaymentConfiguration : IEntityTypeConfiguration<FeePayment>
{
    public void Configure(EntityTypeBuilder<FeePayment> builder)
    {
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.Mode).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Reference).HasMaxLength(100);

        builder.HasOne(p => p.StudentFeeAssignment)
            .WithMany(a => a.Payments)
            .HasForeignKey(p => p.StudentFeeAssignmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class FeeReceiptConfiguration : IEntityTypeConfiguration<FeeReceipt>
{
    public void Configure(EntityTypeBuilder<FeeReceipt> builder)
    {
        builder.Property(r => r.ReceiptNumber).IsRequired().HasMaxLength(40);
        builder.Property(r => r.Amount).HasPrecision(18, 2);
        builder.HasIndex(r => r.ReceiptNumber).IsUnique().HasFilter("[IsDeleted] = 0");

        builder.HasOne(r => r.FeePayment)
            .WithOne(p => p.Receipt)
            .HasForeignKey<FeeReceipt>(r => r.FeePaymentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
