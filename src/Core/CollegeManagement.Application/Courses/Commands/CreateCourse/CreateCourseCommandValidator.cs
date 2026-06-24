using FluentValidation;

namespace CollegeManagement.Application.Courses.Commands.CreateCourse;

public class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
{
    public CreateCourseCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.DurationMonths).GreaterThan(0).LessThanOrEqualTo(120);
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}
