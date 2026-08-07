using FluentValidation;

namespace EduLink.Application.DTOs.Certificate
{
    public sealed record IssueCertificateDto
    {
        public Guid UserId { get; init; }
        public Guid CourseId { get; init; }
    }

    public class IssueCertificateDtoValidator : AbstractValidator<IssueCertificateDto>
    {
        public IssueCertificateDtoValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required.");

            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage("Course ID is required.");
        }
    }
}
