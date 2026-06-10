using Timesheet.Application.DTOs;

namespace Timesheet.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync(string role);
}