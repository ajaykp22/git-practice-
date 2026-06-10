using Timesheet.Domain.Entities;

namespace Timesheet.Application.Patterns.TimesheetActions;

public interface ITimesheetAction
{
    Task ExecuteAsync(Timesheet.Domain.Entities.Timesheet timesheet, string? comment);
}