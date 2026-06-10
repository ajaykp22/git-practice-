using Timesheet.Domain.Common;

namespace Timesheet.Domain.Entities;

public class TimesheetEntry : BaseEntity
{
    public int TimesheetId { get; set; }

    public Timesheet Timesheet { get; set; } = null!;

    public int ProjectId { get; set; }

    public Project Project { get; set; } = null!;

    public DateOnly WorkDate { get; set; }

    public decimal Hours { get; set; }

    public string Description { get; set; } = string.Empty;
}