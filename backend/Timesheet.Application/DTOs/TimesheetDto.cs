namespace Timesheet.Application.DTOs;

public class TimesheetDto
{
    public int Id { get; set; }

    public string EmployeeName { get; set; }
        = string.Empty;

    public DateOnly WeekStartDate { get; set; }

    public string Status { get; set; }
        = string.Empty;

    public decimal TotalHours { get; set; }
}