using Timesheet.Domain.Entities;

namespace Timesheet.Application.Interfaces;

public interface ITimesheetRepository
    : IGenericRepository<Timesheet.Domain.Entities.Timesheet>
{
    Task<List<Timesheet.Domain.Entities.Timesheet>>
        GetPendingTimesheetsAsync();

    Task<List<Timesheet.Domain.Entities.Timesheet>>
        GetEmployeeTimesheetsAsync(
            int employeeId);
    Task<List<Timesheet.Domain.Entities.Timesheet>> 
        GetAllWithDetailsAsync();

    Task<bool>
        ExistsForWeekAsync(
            int employeeId,
            DateOnly weekStartDate);
    Task<decimal> GetTotalHoursForDateAsync(
        int employeeId,
        DateOnly workDate);

    Task<bool> ExistsEntryForProjectAndDateAsync(
        int employeeId,
        int projectId,
        DateOnly workDate);

    Task<Timesheet.Domain.Entities.Timesheet?> GetByIdWithDetailsAsync(int id);
    Task<List<TimesheetEntry>> GetEntriesByTimesheetIdAsync(int timesheetId);
}