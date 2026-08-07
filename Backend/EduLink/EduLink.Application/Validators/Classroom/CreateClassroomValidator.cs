using EduLink.Application.DTOs.Classroom;
using FluentValidation;

namespace EduLink.Application.Validators.Classroom
{
    public class CreateClassroomValidator : AbstractValidator<CreateClassroomDto>
    {
        public CreateClassroomValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Classroom Name is required")
                .MinimumLength(5)
                .WithMessage("Classroom name must contain atleast 5 letters");
        }
    }
}
