using Timesheet.Domain.Common;
using Timesheet.Domain.Enums;

namespace Timesheet.Domain.Entities;

public class Timesheet : BaseEntity
{
    public int EmployeeId { get; set; }

    public User Employee { get; set; } = null!;

    public DateOnly WeekStartDate { get; set; }

    public TimesheetStatus Status { get; set; }

    public ICollection<TimesheetEntry> Entries { get; set; }
        = new List<TimesheetEntry>();
}