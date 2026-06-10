namespace Timesheet.Application.DTOs;

public class EmployeeHoursReportDto
{
    public string EmployeeName { get; set; }
        = string.Empty;

    public decimal TotalHours { get; set; }
}