using Microsoft.Extensions.Logging;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;

namespace Timesheet.Infrastructure.Decorators;

public class TimesheetServiceDecorator : ITimesheetService
{
    private readonly ITimesheetService _inner;
    private readonly ILogger<TimesheetServiceDecorator> _logger;

    public TimesheetServiceDecorator(
        ITimesheetService inner,
        ILogger<TimesheetServiceDecorator> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task ApproveAsync(int id)
    {
        _logger.LogInformation(
            "Approving timesheet {TimesheetId}",
            id);

        await _inner.ApproveAsync(id);

        _logger.LogInformation(
            "Approved timesheet {TimesheetId}",
            id);
    }

    public async Task RejectAsync(
        int id,
        string comment)
    {
        _logger.LogInformation(
            "Rejecting timesheet {TimesheetId}",
            id);

        await _inner.RejectAsync(id, comment);

        _logger.LogInformation(
            "Rejected timesheet {TimesheetId}",
            id);
    }

    public async Task SubmitAsync(int id)
    {
        _logger.LogInformation(
            "Submitting timesheet {TimesheetId}",
            id);

        await _inner.SubmitAsync(id);

        _logger.LogInformation(
            "Submitted timesheet {TimesheetId}",
            id);
    }

    public async Task<List<TimesheetDto>> GetAllAsync()
        => await _inner.GetAllAsync();

    public async Task<List<TimesheetDto>> GetMyTimesheetsAsync()
        => await _inner.GetMyTimesheetsAsync();

    public async Task<TimesheetDto?> GetByIdAsync(int id)
        => await _inner.GetByIdAsync(id);

    public async Task<int> CreateAsync(CreateTimesheetDto dto)
        => await _inner.CreateAsync(dto);

    public async Task<List<TimesheetDto>> GetPendingAsync()
        => await _inner.GetPendingAsync();

    public async Task AddEntryAsync(
        int timesheetId,
        AddTimesheetEntryDto dto)
    {
        await _inner.AddEntryAsync(
            timesheetId,
            dto);
    }

    public Task<List<TimesheetEntryDto>> GetEntriesAsync(int timesheetId)
    {
        return _inner.GetEntriesAsync(timesheetId);
    }
}