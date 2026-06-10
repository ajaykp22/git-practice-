using Microsoft.EntityFrameworkCore;
using Timesheet.Application.Common.Exceptions;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;
using Timesheet.Domain.Entities;
using Timesheet.Domain.Enums;
using Timesheet.Infrastructure.Persistence;
using Timesheet.Infrastructure.Repositories;

namespace Timesheet.Infrastructure.Services;

public class ProjectAssignmentService
    : IProjectAssignmentService
{
    private readonly
        IProjectAssignmentRepository
        _assignmentRepository;
    private readonly IUserRepository _userRepository;

    private readonly IProjectRepository _projectRepository;
    private readonly ICurrentUserService _currentUser;

    public ProjectAssignmentService(
    IProjectAssignmentRepository assignmentRepository,
    IUserRepository userRepository,
    IProjectRepository projectRepository,
    ICurrentUserService currentUser)
    {
        _assignmentRepository = assignmentRepository;

        _userRepository = userRepository;

        _projectRepository = projectRepository;

        _currentUser = currentUser;
    }

    public async Task<int> AssignAsync(CreateProjectAssignmentDto dto)
    {
        if (dto.StartDate > dto.EndDate)
            throw new BusinessException("Invalid date range");

        // -----------------------------
        // VALIDATE EMPLOYEE
        // -----------------------------
        var employee = await _userRepository
            .GetByIdAsync(dto.EmployeeId);

        if (employee == null)
            throw new BusinessException("Employee not found");

        if (!employee.IsActive)
            throw new BusinessException("Cannot assign inactive employee");

        // -----------------------------
        // VALIDATE PROJECT
        // -----------------------------
        var project = await _projectRepository
            .GetByIdAsync(dto.ProjectId);

        if (project == null)
            throw new BusinessException("Project not found");

        if (project.Status != ProjectStatus.Active)
            throw new BusinessException("Cannot assign inactive project");

        // -----------------------------
        // OVERLAP CHECK
        // -----------------------------
        var existingAssignments =
            await _assignmentRepository.GetAllAsync();

        var hasOverlap = existingAssignments.Any(x =>
            x.EmployeeId == dto.EmployeeId &&
            x.ProjectId == dto.ProjectId &&
            x.StartDate <= dto.EndDate &&
            x.EndDate >= dto.StartDate);

        if (hasOverlap)
            throw new BusinessException(
                "Overlapping project assignment exists for this employee");

        var assignment = new ProjectAssignment
        {
            EmployeeId = dto.EmployeeId,
            ProjectId = dto.ProjectId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };

        await _assignmentRepository.AddAsync(assignment);

        await _assignmentRepository.SaveChangesAsync();

        return assignment.Id;
    }

    public async Task<List<ProjectAssignmentDto>> GetAllAsync()
    {
        var data = await _assignmentRepository.GetAllWithDetailsAsync();

        return data.Select(x => new ProjectAssignmentDto
        {
            Id = x.Id,

            EmployeeId = x.EmployeeId,
            EmployeeName = x.Employee.Name,

            ProjectId = x.ProjectId,
            ProjectName = x.Project.ProjectName,

            StartDate = x.StartDate,
            EndDate = x.EndDate,

        }).ToList();
    }

    public async Task<List<ProjectAssignmentDto>> GetMyAssignmentsAsync()
    {
        var userId = _currentUser.UserId;

        var data = await _assignmentRepository
            .GetEmployeeAssignmentsAsync(userId);

        return data.Select(x => new ProjectAssignmentDto
        {
            Id = x.Id,

            EmployeeId = x.EmployeeId,
            EmployeeName = x.Employee.Name,

            ProjectId = x.ProjectId,
            ProjectName = x.Project.ProjectName,

            StartDate = x.StartDate,
            EndDate = x.EndDate

        }).ToList();
    }
}