using Timesheet.Domain.Common;

namespace Timesheet.Domain.Entities;

public class Approval : BaseEntity
{
    public int TimesheetId { get; set; }

    public Timesheet Timesheet { get; set; } = null!;

    public int ManagerId { get; set; }

    public User Manager { get; set; } = null!;

    public bool IsApproved { get; set; }

    public string? Comment { get; set; }

    public DateTime ActionDate { get; set; }
}