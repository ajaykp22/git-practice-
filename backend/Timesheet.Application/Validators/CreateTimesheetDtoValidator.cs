using FluentValidation;
using Timesheet.Application.DTOs;

namespace Timesheet.Application.Validators;

public class CreateTimesheetDtoValidator
    : AbstractValidator<CreateTimesheetDto>
{
    public CreateTimesheetDtoValidator()
    {
        RuleFor(x => x.WeekStartDate)
            .NotEmpty();
    }
}