namespace Timesheet.Application.DTOs;

public class ReportFilterDto
{
    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }
}