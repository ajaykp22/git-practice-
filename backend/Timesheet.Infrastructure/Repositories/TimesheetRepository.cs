using Microsoft.EntityFrameworkCore;
using Timesheet.Application.Interfaces;
using Timesheet.Infrastructure.Persistence;

namespace Timesheet.Infrastructure.Repositories;

public class TimesheetRepository
    : GenericRepository<Timesheet.Domain.Entities.Timesheet>,
      ITimesheetRepository
{
    public TimesheetRepository(
        AppDbContext context)
        : base(context)
    {
    }

    public async Task<
        List<Timesheet.Domain.Entities.Timesheet>>
        GetPendingTimesheetsAsync()
    {
        return await _context.Timesheets
            .Include(x => x.Employee)
            .Where(x =>
                x.Status ==
                Timesheet.Domain.Enums.TimesheetStatus.Submitted)
            .ToListAsync();
    }

    public async Task<
        List<Timesheet.Domain.Entities.Timesheet>>
        GetEmployeeTimesheetsAsync(
            int employeeId)
    {
        return await _context.Timesheets
            .Include(x => x.Employee)
            .Include(x => x.Entries)
            .Where(x =>
                x.EmployeeId == employeeId)
            .ToListAsync();
    }

    public async Task<bool>
        ExistsForWeekAsync(
            int employeeId,
            DateOnly weekStartDate)
    {
        return await _context.Timesheets
            .AnyAsync(x =>
                x.EmployeeId == employeeId &&
                x.WeekStartDate ==
                weekStartDate);
    }

    public async Task<List<Timesheet.Domain.Entities.Timesheet>> GetAllWithDetailsAsync()
    {
        return await _context.Timesheets
            .Include(x => x.Employee)
            .Include(x => x.Entries)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalHoursForDateAsync(
    int employeeId,
    DateOnly workDate)
    {
        return await _context.TimesheetEntries
            .Where(x =>
                x.Timesheet.EmployeeId == employeeId &&
                x.WorkDate == workDate)
            .SumAsync(x => x.Hours);
    }

    public async Task<bool> ExistsEntryForProjectAndDateAsync(
    int employeeId,
    int projectId,
    DateOnly workDate)
    {
        return await _context.TimesheetEntries
            .AnyAsync(x =>
                x.Timesheet.EmployeeId == employeeId &&
                x.ProjectId == projectId &&
                x.WorkDate == workDate);
    }

    public async Task<Timesheet.Domain.Entities.Timesheet?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Timesheets
            .Include(x => x.Employee)
            .Include(x => x.Entries)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Timesheet.Domain.Entities.TimesheetEntry>> GetEntriesByTimesheetIdAsync(int timesheetId)
    {
        return await _context.TimesheetEntries
            .Include(x => x.Project)
            .Where(x => x.TimesheetId == timesheetId)
            .ToListAsync();
    }
}