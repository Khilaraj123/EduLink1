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

            RuleFor(x => x.ContentType)
                .IsInEnum()
                .WithMessage("Content type is invalid");

            RuleFor(x => x.Content)
                .NotEmpty()
                .WithMessage("Content is required");
        }
    }
}
