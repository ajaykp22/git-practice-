using Timesheet.Application.Interfaces;
using Timesheet.Domain.Entities;
using Timesheet.Infrastructure.Persistence;

namespace Timesheet.Infrastructure.Repositories;

public class ProjectRepository
    : GenericRepository<Project>,
      IProjectRepository
{
    public ProjectRepository(
        AppDbContext context)
        : base(context)
    {
    }
}