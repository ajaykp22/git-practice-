using Timesheet.Application.DTOs;

namespace Timesheet.Application.Interfaces;

public interface ITimesheetService
{
    Task<List<TimesheetDto>> GetAllAsync();

    Task<List<TimesheetDto>> GetMyTimesheetsAsync();

    Task<TimesheetDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateTimesheetDto dto);

    Task AddEntryAsync(int timesheetId, AddTimesheetEntryDto dto);

    Task SubmitAsync(int id);

    Task<List<TimesheetDto>> GetPendingAsync();

    Task ApproveAsync(int id);

    Task RejectAsync(int id, string comment);

    // NEW
    Task<List<TimesheetEntryDto>> GetEntriesAsync(int timesheetId);

}