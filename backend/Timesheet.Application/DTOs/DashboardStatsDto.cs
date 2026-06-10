namespace Timesheet.Application.DTOs;

public class DashboardStatsDto
{
    // Admin
    public int TotalUsers { get; set; }

    public int Employees { get; set; }

    public int Managers { get; set; }

    public int ActiveUsers { get; set; }

    // Manager
    public int PendingReviews { get; set; }

    public int Approved { get; set; }

    public int Rejected { get; set; }

    // Employee
    public int Submitted { get; set; }

    public int Pending { get; set; }

    // Common
    public int Projects { get; set; }

    public int Assignments { get; set; }

    public int Timesheets { get; set; }
}