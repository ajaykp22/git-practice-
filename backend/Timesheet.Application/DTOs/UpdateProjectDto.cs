namespace Timesheet.Application.DTOs;

public class UpdateProjectDto
{
    public string ProjectCode { get; set; }
        = string.Empty;

    public string ProjectName { get; set; }
        = string.Empty;

    public string ClientName { get; set; }
        = string.Empty;

    public bool IsBillable { get; set; }
}