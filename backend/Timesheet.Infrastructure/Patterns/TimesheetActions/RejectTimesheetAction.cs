using Timesheet.Application.Common.Exceptions;
using Timesheet.Application.Patterns.TimesheetActions;
using Timesheet.Domain.Enums;

namespace Timesheet.Infrastructure.Patterns.TimesheetActions;

public class RejectTimesheetAction : ITimesheetAction
{
    public Task ExecuteAsync(
        Domain.Entities.Timesheet timesheet,
        string? comment)
    {
        if (timesheet.Status != TimesheetStatus.Submitted)
        {
            throw new BusinessException(
                "Only submitted can be rejected");
        }

        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new BusinessException(
                "Comment required");
        }

        timesheet.Status =
            TimesheetStatus.Rejected;

        return Task.CompletedTask;
    }
}