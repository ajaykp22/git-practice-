using Microsoft.EntityFrameworkCore;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;
using Timesheet.Infrastructure.Persistence;

namespace Timesheet.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatsDto> GetStatsAsync(string role)
    {
        var dto = new DashboardStatsDto();

        // COMMON
        dto.Projects = await _context.Projects.CountAsync();

        dto.Assignments = await _context.ProjectAssignments.CountAsync();

        dto.Timesheets = await _context.Timesheets.CountAsync();

        // ======================
        // SUPER ADMIN
        // ======================

        if (role == "SuperAdmin")
        {
            dto.TotalUsers = await _context.Users.CountAsync();

            dto.Employees = await _context.Users
                .CountAsync(x => x.Role == Domain.Enums.UserRole.Employee);

            dto.Managers = await _context.Users
                .CountAsync(x => x.Role == Domain.Enums.UserRole.Manager);

            dto.ActiveUsers = await _context.Users
                .CountAsync(x => x.IsActive);
        }

        // ======================
        // MANAGER
        // ======================

        if (role == "Manager")
        {
            dto.PendingReviews = await _context.Timesheets
                .CountAsync(x => x.Status == Domain.Enums.TimesheetStatus.Submitted);

            dto.Approved = await _context.Timesheets
                .CountAsync(x => x.Status == Domain.Enums.TimesheetStatus.Approved);

            dto.Rejected = await _context.Timesheets
                .CountAsync(x => x.Status == Domain.Enums.TimesheetStatus.Rejected);
        }

        // ======================
        // EMPLOYEE
        // ======================

        if (role == "Employee")
        {
            dto.Submitted = await _context.Timesheets.CountAsync();

            dto.Pending = await _context.Timesheets
                .CountAsync(x => x.Status == Domain.Enums.TimesheetStatus.Submitted);

            dto.Approved = await _context.Timesheets
                .CountAsync(x => x.Status == Domain.Enums.TimesheetStatus.Approved);

            dto.Rejected = await _context.Timesheets
                .CountAsync(x => x.Status == Domain.Enums.TimesheetStatus.Rejected);
        }

        return dto;
    }
}