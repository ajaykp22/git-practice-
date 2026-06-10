using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;

namespace Timesheet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Manager")]
public class ReportController
    : ControllerBase
{
    private readonly
        IReportService
        _reportService;

    public ReportController(
        IReportService
        reportService)
    {
        _reportService =
            reportService;
    }

    [HttpPost("employee-summary")]
    public async Task<IActionResult>
        EmployeeSummary(
        ReportFilterDto dto)
    {
        var result =
            await _reportService
            .GetEmployeeHoursSummaryAsync(
                dto);

        return Ok(result);
    }

    [HttpPost("project-summary")]
    public async Task<IActionResult>
    ProjectSummary(
    ReportFilterDto dto)
    {
        var result =
            await _reportService
            .GetProjectHoursSummaryAsync(dto);

        return Ok(result);
    }

    [HttpPost("billable-summary")]
    public async Task<IActionResult>
    BillableSummary(
    ReportFilterDto dto)
    {
        var result =
            await _reportService
            .GetBillableSummaryAsync(dto);

        return Ok(result);
    }
}