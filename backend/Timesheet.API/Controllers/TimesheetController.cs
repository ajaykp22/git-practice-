using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;

namespace Timesheet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // 🔥 GLOBAL AUTH (important fix)
public class TimesheetController : ControllerBase
{
    private readonly ITimesheetService _timesheetService;

    public TimesheetController(ITimesheetService timesheetService)
    {
        _timesheetService = timesheetService;
    }


    [Authorize(Roles = "Manager")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _timesheetService.GetAllAsync();
        return Ok(result);
    }

    [Authorize(Roles = "Employee")]
    [HttpGet("my")]
    public async Task<IActionResult> GetMy()
    {
        var result =
            await _timesheetService
                .GetMyTimesheetsAsync();

        return Ok(result);
    }

    [Authorize(Roles = "Employee,Manager")]
    [HttpGet("{id}/entries")]
    public async Task<IActionResult> GetEntries(int id)
    {
        var result = await _timesheetService.GetEntriesAsync(id);
        return Ok(result);
    }


    [Authorize(Roles = "Employee,Manager")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _timesheetService.GetByIdAsync(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    

    // 🔥 EMPLOYEE ONLY ACTION
    [Authorize(Roles = "Employee")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateTimesheetDto dto)
    {
        var id = await _timesheetService.CreateAsync(dto);
        return Ok(id);
    }


    [Authorize(Roles = "Employee")]
    [HttpPost("{id}/entry")]
    public async Task<IActionResult> AddEntry(
    int id,
    AddTimesheetEntryDto dto)
    {
        await _timesheetService
            .AddEntryAsync(id, dto);

        return Ok(new
        {
            message = "Entry added"
        });
    }

    [Authorize(Roles = "Employee")]
    [HttpPost("submit/{id}")]
    public async Task<IActionResult> Submit(int id)
    {
        await _timesheetService.SubmitAsync(id);
        return Ok(new
        {
            message = "Timesheet submitted"
        });
    }

    // 🔥 MANAGER ONLY
    [Authorize(Roles = "Manager")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var result = await _timesheetService.GetPendingAsync();
        return Ok(result);
    }

    [Authorize(Roles = "Manager")]
    [HttpPost("approve/{id}")]
    public async Task<IActionResult> Approve(int id)
    {
        await _timesheetService.ApproveAsync(id);
        return Ok(new
        {
            message = "Timesheet approved"
        });
    }

    [Authorize(Roles = "Manager")]
    [HttpPost("reject/{id}")]
    public async Task<IActionResult> Reject(int id, [FromBody] RejectTimesheetDto dto)
    {
        await _timesheetService.RejectAsync(id, dto.Comment);
        return Ok(new
        {
            message = "Timesheet rejected"
        });
    }
}