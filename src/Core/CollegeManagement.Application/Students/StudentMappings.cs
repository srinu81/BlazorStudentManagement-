using CollegeManagement.Contracts.Students;
using CollegeManagement.Domain.Entities;

namespace CollegeManagement.Application.Students;

public static class StudentMappings
{
    public static StudentDto ToDto(this Student s) =>
        new(s.Id, s.AdmissionNumber, s.FirstName, s.LastName, s.DateOfBirth,
            s.Gender, s.Email, s.Phone, s.Address, s.Status);
}
