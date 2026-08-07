using EduLink.Application.DTOs.Assignment;
using FluentValidation;

namespace EduLink.Application.Validators.Assignment
{
    public class SubmitAssignmentValidator : AbstractValidator<CreateSubmissionDto>
    {
        public SubmitAssignmentValidator()
        {
            RuleFor(x => x.AssignmentId)
                .NotEmpty()
                .WithMessage("Assignment is required");

            RuleFor(x => x.StudentId)
                .NotEmpty()
                .WithMessage("Only students are allowed to submit assignment");

            RuleFor(x => x.TextContent)
                .MinimumLength(100)
                .WithMessage("Text content of submission should be more than 100 words");

            RuleFor(x => x.ContentType)
                .NotEmpty()
                .WithMessage("Content type is required");

            RuleFor(x => x.Content)
                .NotEmpty()
                .WithMessage("Content is required");
        }
    }
}
