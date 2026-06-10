using Timesheet.Domain.Entities;

namespace Timesheet.Application.Interfaces;

public interface IProjectAssignmentRepository
    : IGenericRepository<ProjectAssignment>
{
    Task<bool> IsProjectAssignedAsync(
    int employeeId,
    int projectId,
    DateOnly workDate);
    Task<List<ProjectAssignment>> GetAllWithDetailsAsync();

    Task<bool> HasOverlappingAssignmentAsync(
    int employeeId,
    int projectId,
    DateOnly startDate,
    DateOnly endDate);

    Task<List<ProjectAssignment>> GetEmployeeAssignmentsAsync(int employeeId);
}   