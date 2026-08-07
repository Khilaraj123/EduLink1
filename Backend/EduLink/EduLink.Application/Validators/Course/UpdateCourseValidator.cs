using EduLink.Application.DTOs.Course;
using FluentValidation;

namespace EduLink.Application.Validators.Course
{
    public sealed class UpdateCourseValidator : AbstractValidator<UpdateCourseDto>
    {
        public UpdateCourseValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Course title is required.")
                .MaximumLength(200)
                .WithMessage("Course title cannot exceed 200 characters.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Course description is required.")
                .MinimumLength(20)
                .WithMessage("Course description must be at least 20 characters.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Price cannot be negative.");

            RuleFor(x => x.Language)
                .NotEmpty()
                .WithMessage("Language is required.");

            RuleFor(x => x.Level)
                .NotEmpty()
                .WithMessage("Course level is required.");
        }
    }
}