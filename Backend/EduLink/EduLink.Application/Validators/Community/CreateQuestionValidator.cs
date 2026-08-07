using EduLink.Application.DTOs.Community;
using FluentValidation;

namespace EduLink.Application.Validators.Community
{
    public sealed class CreateQuestionValidator : AbstractValidator<CreateQuestionDto>
    {
        public CreateQuestionValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Question title is required.")
                .MaximumLength(200)
                .WithMessage("Question title cannot exceed 200 characters.");

            RuleFor(x => x.Content)
                .NotEmpty()
                .WithMessage("Question content is required.")
                .MinimumLength(10)
                .WithMessage("Question content must be at least 10 characters long.");

            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("User is required.");
        }
    }
}