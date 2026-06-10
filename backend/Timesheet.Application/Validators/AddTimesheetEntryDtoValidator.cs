using FluentValidation;
using Timesheet.Application.DTOs;

namespace Timesheet.Application.Validators;

public class AddTimesheetEntryDtoValidator
    : AbstractValidator<AddTimesheetEntryDto>
{
    public AddTimesheetEntryDtoValidator()
    {
        RuleFor(x => x.ProjectId)
            .GreaterThan(0);

        RuleFor(x => x.WorkDate)
            .NotEmpty();

        RuleFor(x => x.Hours)
            .GreaterThan(0)
            .LessThanOrEqualTo(24);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(500);
    }
}