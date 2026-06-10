using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Timesheet.Domain.Enums;

namespace Timesheet.Application.Patterns.TimesheetActions;

public interface ITimesheetActionFactory
{
    ITimesheetAction GetAction(
        TimesheetStatus status);
}
