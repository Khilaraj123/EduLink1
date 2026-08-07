using FluentValidation;

namespace EduLink.Application.Validators.Course
{
    public sealed class PublishCourseValidator : AbstractValidator<Guid>
    {
        public PublishCourseValidator()
        {
            RuleFor(x => x)
                .NotEmpty()
                .WithMessage("Course Id is required.");
        }
    }
}