namespace Timesheet.Application.DTOs;

public class CreateProjectAssignmentDto
{
    public int EmployeeId { get; set; }

    public int ProjectId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }
}