using FluentValidation;
using Timesheet.Application.DTOs;

namespace Timesheet.Application.Validators;

public class CreateProjectDtoValidator
    : AbstractValidator<CreateProjectDto>
{
    public CreateProjectDtoValidator()
    {
        RuleFor(x => x.ProjectCode)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.ProjectName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.ClientName)
            .NotEmpty()
            .MaximumLength(100);
    }
}