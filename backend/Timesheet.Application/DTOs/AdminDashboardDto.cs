namespace Timesheet.Application.DTOs;

public class AdminDashboardDto
{
    public int TotalUsers { get; set; }

    public int Employees { get; set; }

    public int Managers { get; set; }

    public int ActiveUsers { get; set; }
}