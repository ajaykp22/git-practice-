using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;

namespace Timesheet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectAssignmentController
    : ControllerBase
{
    private readonly
        IProjectAssignmentService
        _service;

    public ProjectAssignmentController(
        IProjectAssignmentService
        service)
    {
        _service = service;
    }

    [Authorize(Roles = "Manager")]
    [HttpPost]
    public async Task<IActionResult>
        Assign(
        CreateProjectAssignmentDto dto)
    {
        var id =
            await _service
            .AssignAsync(dto);

        return Ok(id);
    }


    [Authorize(Roles = "Manager")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _service.GetAllAsync();
        return Ok(data);
    }

    [Authorize(Roles = "Employee")]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyAssignments()
    {
        var result = await _service.GetMyAssignmentsAsync();
        return Ok(result);
    }

}