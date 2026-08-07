using EduLink.Application.DTOs.Community;
using FluentValidation;

namespace EduLink.Application.Validators.Community
{
    public class CreateAnswerValidator : AbstractValidator<CreateAnswerDto>
    {
        public CreateAnswerValidator()
        {
            RuleFor(x => x.QuestionId)
                .NotEmpty().WithMessage("Question is required");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required");

            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("User is required");
        }
    }
}
