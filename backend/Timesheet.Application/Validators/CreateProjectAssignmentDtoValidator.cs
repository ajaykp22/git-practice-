using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using Timesheet.Application.DTOs;

namespace Timesheet.Application.Validators;

public class CreateProjectAssignmentDtoValidator
    : AbstractValidator<CreateProjectAssignmentDto>
{
    public CreateProjectAssignmentDtoValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0);

        RuleFor(x => x.ProjectId)
            .GreaterThan(0);

        RuleFor(x => x.StartDate)
            .LessThan(x => x.EndDate);
    }
}