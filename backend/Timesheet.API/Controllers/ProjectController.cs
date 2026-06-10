using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;

namespace Timesheet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectController(
        IProjectService projectService)
    {
        _projectService = projectService;
    }

    [Authorize(Roles = "Manager")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateProjectDto dto)
    {
        var id = await _projectService
            .CreateAsync(dto);

        return Ok(id);
    }

    [Authorize(Roles = "Manager")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
    int id,
    UpdateProjectDto dto)
    {
        await _projectService
            .UpdateAsync(id, dto);

        return Ok("Project updated");
    }

    [Authorize(Roles = "Manager")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result =
            await _projectService.GetAllAsync();

        return Ok(result);
    }

    [Authorize(Roles = "Manager")]
    [HttpPut("{id}/activate")]
    public async Task<IActionResult>
    Activate(int id)
    {
        await _projectService
            .ActivateAsync(id);

        return Ok("Project activated");
    }

    [Authorize(Roles = "Manager")]
    [HttpPut("{id}/deactivate")]
    public async Task<IActionResult>
    Deactivate(int id)
    {
        await _projectService
            .DeactivateAsync(id);

        return Ok("Project deactivated");
    }
}