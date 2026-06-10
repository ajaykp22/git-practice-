using Timesheet.Application.Common.Exceptions;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;
using Timesheet.Domain.Entities;
using Timesheet.Domain.Enums;

namespace Timesheet.Infrastructure.Services;

using Timesheet.Application.Common.Exceptions;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(
        IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<int> CreateAsync(
        CreateProjectDto dto)
    {

        var exists = await _projectRepository.AnyAsync(
        x => x.ProjectCode == dto.ProjectCode);

        if (exists)
        {
            throw new BusinessException(
                "Project code already exists");
        }
        var project = new Project
        {
            ProjectCode = dto.ProjectCode,
            ProjectName = dto.ProjectName,
            ClientName = dto.ClientName,
            IsBillable = dto.IsBillable,

            Status = ProjectStatus.Active
        };

        await _projectRepository
            .AddAsync(project);

        await _projectRepository
            .SaveChangesAsync();

        return project.Id;
    }

    public async Task UpdateAsync(
    int id,
    UpdateProjectDto dto)
    {
        var project =
            await _projectRepository
                .GetByIdAsync(id);

        if (project == null)
            throw new BusinessException(
                "Project not found");

        project.ProjectCode =
            dto.ProjectCode;

        project.ProjectName =
            dto.ProjectName;

        project.ClientName =
            dto.ClientName;

        project.IsBillable =
            dto.IsBillable;

        _projectRepository
            .Update(project);

        await _projectRepository
            .SaveChangesAsync();
    }

    public async Task<List<ProjectDto>> GetAllAsync()
    {
        var projects =
            await _projectRepository.GetAllAsync();

        return projects.Select(p => new ProjectDto
        {
            Id = p.Id,
            ProjectCode = p.ProjectCode,
            ProjectName = p.ProjectName,
            ClientName = p.ClientName,
            IsBillable = p.IsBillable,
            Status = p.Status.ToString()
        }).ToList();
    }

    public async Task ActivateAsync(int id)
    {
        var project = await _projectRepository
            .GetByIdAsync(id);

        if (project == null)
            throw new BusinessException(
                "Project not found");

        project.Status = ProjectStatus.Active;

        _projectRepository.Update(project);

        await _projectRepository
            .SaveChangesAsync();
    }

    public async Task DeactivateAsync(int id)
    {
        var project = await _projectRepository
            .GetByIdAsync(id);

        if (project == null)
            throw new BusinessException(
                "Project not found");

        project.Status = ProjectStatus.Inactive;

        _projectRepository.Update(project);

        await _projectRepository
            .SaveChangesAsync();
    }

    
}