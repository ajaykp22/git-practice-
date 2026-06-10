using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Timesheet.Application.Interfaces;

namespace Timesheet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        var result = await _service.GetStatsAsync(role!);

        return Ok(result);
    }


}