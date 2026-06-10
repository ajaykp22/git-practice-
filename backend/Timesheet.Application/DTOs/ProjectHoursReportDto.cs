namespace Timesheet.Application.DTOs;

public class ProjectHoursReportDto
{
    public string ProjectName { get; set; }
        = string.Empty;

    public decimal TotalHours { get; set; }
}