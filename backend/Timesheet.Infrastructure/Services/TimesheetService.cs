using AutoMapper;
using Timesheet.Application.Common.Exceptions;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;
using Timesheet.Application.Patterns.TimesheetActions;
using Timesheet.Domain.Entities;
using Timesheet.Domain.Enums;

namespace Timesheet.Infrastructure.Services;

public class TimesheetService : ITimesheetService
{
    private readonly ITimesheetRepository _timesheetRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly IProjectAssignmentRepository _assignmentRepository;
    private readonly ITimesheetActionFactory _factory;

    public TimesheetService(
        ITimesheetRepository timesheetRepository,
        IMapper mapper,
        ICurrentUserService currentUser,
        IProjectAssignmentRepository assignmentRepository,
        ITimesheetActionFactory factory)
    {
        _timesheetRepository = timesheetRepository;
        _mapper = mapper;
        _currentUser = currentUser;
        _assignmentRepository = assignmentRepository;
        _factory = factory;
    }

    public async Task<List<TimesheetDto>> GetAllAsync()
    {
        var timesheets = await _timesheetRepository.GetAllWithDetailsAsync();

        return _mapper.Map<List<TimesheetDto>>(timesheets);
    }

    public async Task<List<TimesheetDto>>
    GetMyTimesheetsAsync()
    {
        var userId =
            _currentUser.UserId;

        var timesheets =
            await _timesheetRepository
                .GetEmployeeTimesheetsAsync(
                    userId);

        return _mapper.Map<
            List<TimesheetDto>>(
                timesheets);
    }
    public async Task<TimesheetDto?> GetByIdAsync(int id)
    {
        var timesheet = await _timesheetRepository.GetByIdWithDetailsAsync(id);

        if (timesheet == null)
            return null;

        return _mapper.Map<TimesheetDto>(timesheet);
    }

    

    public async Task<int> CreateAsync(CreateTimesheetDto dto)
    {
        var userId = _currentUser.UserId;

        if (userId <= 0)
            throw new BusinessException("Invalid user context");

        var weekStart = dto.WeekStartDate;

        var exists = await _timesheetRepository
            .ExistsForWeekAsync(userId, weekStart);

        if (exists)
            throw new BusinessException(
                "Timesheet already exists for this week");

        var timesheet = new Domain.Entities.Timesheet
        {
            EmployeeId = userId,
            WeekStartDate = weekStart,
            Status = TimesheetStatus.Draft
        };

        await _timesheetRepository.AddAsync(timesheet);
        await _timesheetRepository.SaveChangesAsync();

        return timesheet.Id;
    }

    public async Task AddEntryAsync(
        int timesheetId,
        AddTimesheetEntryDto dto)
    {
        var userId = _currentUser.UserId;

        var timesheet =
            await _timesheetRepository.GetByIdAsync(timesheetId);

        if (timesheet == null)
            throw new BusinessException("Timesheet not found");

        if (timesheet.EmployeeId != userId)
            throw new BusinessException("Not allowed");

        if (timesheet.Status != TimesheetStatus.Draft)
            throw new BusinessException(
                "Only draft timesheets can be edited");

        var assigned =
            await _assignmentRepository
                .IsProjectAssignedAsync(
                    userId,
                    dto.ProjectId,
                    dto.WorkDate);

        if (!assigned)
        {
            throw new BusinessException(
                "Project not assigned or assignment inactive");
        }

        var duplicate =
            await _timesheetRepository
                .ExistsEntryForProjectAndDateAsync(
                    userId,
                    dto.ProjectId,
                    dto.WorkDate);

        if (duplicate)
        {
            throw new BusinessException(
                "Duplicate project entry for this date");
        }

        var existingHours =
            await _timesheetRepository
                .GetTotalHoursForDateAsync(
                    userId,
                    dto.WorkDate);

        if (existingHours + dto.Hours > 24)
        {
            throw new BusinessException(
                "Maximum 24 hours per day exceeded");
        }

        var entry = new TimesheetEntry
        {
            TimesheetId = timesheetId,
            ProjectId = dto.ProjectId,
            WorkDate = dto.WorkDate,
            Hours = dto.Hours,
            Description = dto.Description
        };

        timesheet.Entries.Add(entry);

        _timesheetRepository.Update(timesheet);

        await _timesheetRepository.SaveChangesAsync();
    }

    public async Task SubmitAsync(int id)
    {
        var userId = _currentUser.UserId;

        var timesheet =
            await _timesheetRepository.GetByIdAsync(id);

        if (timesheet == null)
            throw new BusinessException(
                "Timesheet not found");

        if (timesheet.EmployeeId != userId)
            throw new BusinessException(
                "Not allowed to submit this timesheet");

        if (timesheet.Status != TimesheetStatus.Draft)
            throw new BusinessException(
                "Only draft can be submitted");

        timesheet.Status = TimesheetStatus.Submitted;

        _timesheetRepository.Update(timesheet);

        await _timesheetRepository.SaveChangesAsync();
    }

    public async Task<List<TimesheetDto>> GetPendingAsync()
    {
        var pending =
            await _timesheetRepository.GetAllWithDetailsAsync();

        var filtered = pending
            .Where(x => x.Status == TimesheetStatus.Submitted)
            .ToList();

        return _mapper.Map<List<TimesheetDto>>(filtered);
    }

    public async Task ApproveAsync(int id)
    {
        var timesheet =
            await _timesheetRepository.GetByIdAsync(id);

        if (timesheet == null)
            throw new BusinessException(
                "Timesheet not found");

        var action =
            _factory.GetAction(
                TimesheetStatus.Approved);

        await action.ExecuteAsync(timesheet, null);

        _timesheetRepository.Update(timesheet);

        await _timesheetRepository.SaveChangesAsync();
    }

    public async Task RejectAsync(
        int id,
        string comment)
    {
        var timesheet =
            await _timesheetRepository.GetByIdAsync(id);

        if (timesheet == null)
            throw new BusinessException(
                "Timesheet not found");

        var action =
            _factory.GetAction(
                TimesheetStatus.Rejected);

        await action.ExecuteAsync(
            timesheet,
            comment);

        _timesheetRepository.Update(timesheet);

        await _timesheetRepository.SaveChangesAsync();
    }

    public async Task<List<TimesheetEntryDto>> GetEntriesAsync(int timesheetId)
    {
        var userId = _currentUser.UserId;

        var timesheet =
            await _timesheetRepository
                .GetByIdAsync(timesheetId);

        if (timesheet == null)
            throw new BusinessException("Timesheet not found");

        // manager bypass
        var isManager =
            _currentUser.Role == "Manager";

        if (!isManager &&
            timesheet.EmployeeId != userId)
        {
            throw new BusinessException("Not allowed");
        }

        var entries =
            await _timesheetRepository
                .GetEntriesByTimesheetIdAsync(timesheetId);

        return _mapper.Map<List<TimesheetEntryDto>>(entries);
    }
}