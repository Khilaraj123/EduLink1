using FluentValidation;

namespace EduLink.Application.DTOs.Auth
{
    public class ForgotPasswordDto
    {
        public string Email { get; init; } = string.Empty;
    }

    public class ForgotPasswordDtoValidator : AbstractValidator<ForgotPasswordDto>
    {
        public ForgotPasswordDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
