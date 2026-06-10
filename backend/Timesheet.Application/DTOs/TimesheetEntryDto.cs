namespace Timesheet.Application.DTOs;

public class TimesheetEntryDto
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;

    public DateOnly WorkDate { get; set; }

    public decimal Hours { get; set; }

    public string Description { get; set; } = string.Empty;
}