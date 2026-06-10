using Timesheet.Domain.Common;

namespace Timesheet.Domain.Entities;

public class ProjectAssignment : BaseEntity
{
    public int EmployeeId { get; set; }

    public User Employee { get; set; } = null!;

    public int ProjectId { get; set; }

    public Project Project { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }
}