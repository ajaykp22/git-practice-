using Microsoft.Extensions.DependencyInjection;
using Timesheet.Application.Patterns.TimesheetActions;
using Timesheet.Domain.Enums;

namespace Timesheet.Infrastructure.Patterns.TimesheetActions;

public class TimesheetActionFactory : ITimesheetActionFactory
{
    private readonly IServiceProvider _provider;

    public TimesheetActionFactory(
        IServiceProvider provider)
    {
        _provider = provider;
    }

    public ITimesheetAction GetAction(
        TimesheetStatus status)
    {
        return status switch
        {
            TimesheetStatus.Approved =>
                _provider.GetRequiredService<ApproveTimesheetAction>(),

            TimesheetStatus.Rejected =>
                _provider.GetRequiredService<RejectTimesheetAction>(),

            _ => throw new InvalidOperationException(
                $"No action registered for {status}")
        };
    }
}