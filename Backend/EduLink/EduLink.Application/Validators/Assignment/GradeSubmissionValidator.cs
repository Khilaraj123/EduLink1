using EduLink.Application.DTOs.Assignment;
using FluentValidation;

namespace EduLink.Application.Validators.Assignment
{
    public class GradeSubmissionValidator : AbstractValidator<GradeSubmissionDto>
    {
        public GradeSubmissionValidator()
        {
            RuleFor(x => x.SubmissionId)
            .NotEmpty().WithMessage("Submission is required.");

            RuleFor(x => x.Score)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Score can not be negetive");

            RuleFor(x => x.Feedback)
            .MaximumLength(1000).WithMessage("Feedback cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Feedback));
        }
    }
}
