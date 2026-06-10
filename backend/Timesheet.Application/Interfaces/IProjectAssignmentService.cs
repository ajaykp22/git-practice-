using Timesheet.Application.DTOs;

namespace Timesheet.Application.Interfaces;

public interface IProjectAssignmentService
{
    Task<int> AssignAsync(
        CreateProjectAssignmentDto dto);

    Task<List<ProjectAssignmentDto>> GetAllAsync();

    Task<List<ProjectAssignmentDto>> GetMyAssignmentsAsync();
}