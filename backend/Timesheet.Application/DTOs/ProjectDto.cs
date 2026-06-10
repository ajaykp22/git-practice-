namespace Timesheet.Application.DTOs;

public class ProjectDto
{
    public int Id { get; set; }

    public string ProjectCode { get; set; } = string.Empty;

    public string ProjectName { get; set; } = string.Empty;

    public string ClientName { get; set; } = string.Empty;

    public bool IsBillable { get; set; }

    public string Status { get; set; } = string.Empty;
}