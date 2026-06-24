using FluentValidation;

namespace CollegeManagement.Application.Enrollments.Commands.EnrollStudent;

public class EnrollStudentCommandValidator : AbstractValidator<EnrollStudentCommand>
{
    public EnrollStudentCommandValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.CourseId).NotEmpty();
        RuleFor(x => x.EnrollmentDate).NotEmpty();
        RuleFor(x => x.AcademicYear)
            .NotEmpty()
            .MaximumLength(20)
            .Matches(@"^\d{4}-\d{4}$")
            .WithMessage("Academic year must be in the format 'YYYY-YYYY' (e.g. 2025-2026).");
    }
}
