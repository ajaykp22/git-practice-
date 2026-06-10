using Microsoft.EntityFrameworkCore;
using Timesheet.Application.Interfaces;
using Timesheet.Domain.Entities;
using Timesheet.Domain.Enums;
using Timesheet.Infrastructure.Persistence;

namespace Timesheet.Infrastructure.Repositories;

public class ProjectAssignmentRepository
    : GenericRepository<ProjectAssignment>,
      IProjectAssignmentRepository
{
    public ProjectAssignmentRepository(
        AppDbContext context)
        : base(context)
    {
    }

    public async Task<bool>
    IsProjectAssignedAsync(
    int employeeId,
    int projectId,
    DateOnly workDate)
    {
        return await _context.ProjectAssignments
            .Include(x => x.Project)
            .AnyAsync(x =>
                x.EmployeeId == employeeId &&
                x.ProjectId == projectId &&
                x.StartDate <= workDate &&
                x.EndDate >= workDate &&
                x.Project.Status == ProjectStatus.Active);
    }

    public async Task<List<ProjectAssignment>> GetAllWithDetailsAsync()
    {
        return await _context.ProjectAssignments
            .Include(x => x.Employee)
            .Include(x => x.Project)
            .ToListAsync();
    }

    public async Task<bool>
    HasOverlappingAssignmentAsync(
    int employeeId,
    int projectId,
    DateOnly startDate,
    DateOnly endDate)
    {
        return await _context.ProjectAssignments
            .AnyAsync(x =>
                x.EmployeeId == employeeId &&
                x.ProjectId == projectId &&
                x.StartDate <= endDate &&
                x.EndDate >= startDate);
    }

    public async Task<List<ProjectAssignment>> GetEmployeeAssignmentsAsync(int employeeId)
    {
        return await _context.ProjectAssignments
            .Include(x => x.Project)
            .Include(x => x.Employee)
            .Where(x => x.EmployeeId == employeeId)
            .ToListAsync();
    }
}