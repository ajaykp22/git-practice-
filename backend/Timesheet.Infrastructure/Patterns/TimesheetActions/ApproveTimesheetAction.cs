using Timesheet.Application.Common.Exceptions;
using Timesheet.Application.Patterns.TimesheetActions;
using Timesheet.Domain.Enums;

namespace Timesheet.Infrastructure.Patterns.TimesheetActions;

public class ApproveTimesheetAction : ITimesheetAction
{
    public Task ExecuteAsync(
        Domain.Entities.Timesheet timesheet,
        string? comment)
    {
        if (timesheet.Status != TimesheetStatus.Submitted)
        {
            throw new BusinessException(
                "Only submitted can be approved");
        }

        timesheet.Status =
            TimesheetStatus.Approved;

        return Task.CompletedTask;
    }
}