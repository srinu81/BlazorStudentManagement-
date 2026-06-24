using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace CollegeManagement.Domain.Tests;

public class EntityTests
{
    [Fact]
    public void Student_FullName_combines_first_and_last()
    {
        var student = new Student { AdmissionNumber = "ADM-1", FirstName = "Ravi", LastName = "Kumar" };
        student.FullName.Should().Be("Ravi Kumar");
    }

    [Fact]
    public void Employee_FullName_combines_first_and_last()
    {
        var employee = new Employee
        {
            EmployeeCode = "EMP-1", FirstName = "Suresh", LastName = "Iyer", Type = EmployeeType.Lecturer
        };
        employee.FullName.Should().Be("Suresh Iyer");
    }

    [Fact]
    public void BaseEntity_gets_a_non_empty_id_on_construction()
    {
        var course = new Course { Name = "BCA", Code = "BCA" };
        course.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void New_course_defaults_to_active()
    {
        var course = new Course { Name = "BCA", Code = "BCA" };
        course.Status.Should().Be(CourseStatus.Active);
    }
}
