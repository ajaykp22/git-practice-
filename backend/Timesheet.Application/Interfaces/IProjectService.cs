using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Timesheet.Application.DTOs;
using Timesheet.Domain.Entities;

namespace Timesheet.Application.Interfaces;

public interface IProjectService
{
    Task<int> CreateAsync(
        CreateProjectDto dto);

    Task UpdateAsync(
        int id,
        UpdateProjectDto dto);

    Task<List<ProjectDto>> GetAllAsync();
    Task ActivateAsync(int id);

    Task DeactivateAsync(int id);
}