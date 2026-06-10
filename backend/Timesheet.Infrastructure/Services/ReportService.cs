using Microsoft.EntityFrameworkCore;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;
using Timesheet.Infrastructure.Persistence;

namespace Timesheet.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<
        List<EmployeeHoursReportDto>>
        GetEmployeeHoursSummaryAsync(
        ReportFilterDto dto)
    {
        return await _context
            .TimesheetEntries

            .Where(x =>
                x.WorkDate >= dto.StartDate &&
                x.WorkDate <= dto.EndDate)

            .GroupBy(x =>
                x.Timesheet.Employee.Name)

            .Select(x =>
                new EmployeeHoursReportDto
                {
                    EmployeeName = x.Key,

                    TotalHours =
                        x.Sum(y => y.Hours)
                })

            .ToListAsync();
    }

    public async Task<
    List<ProjectHoursReportDto>>
    GetProjectHoursSummaryAsync(
    ReportFilterDto dto)
    {
        return await _context.TimesheetEntries
            .Where(x =>
                x.WorkDate >= dto.StartDate &&
                x.WorkDate <= dto.EndDate)

            .GroupBy(x => x.Project.ProjectName)

            .Select(x => new ProjectHoursReportDto
            {
                ProjectName = x.Key,
                TotalHours = x.Sum(y => y.Hours)
            })

            .ToListAsync();
    }

    public async Task<BillableHoursReportDto>
    GetBillableSummaryAsync(
        ReportFilterDto dto)
    {
        var billable = await _context.TimesheetEntries
            .Where(x =>
                x.WorkDate >= dto.StartDate &&
                x.WorkDate <= dto.EndDate &&
                x.Project.IsBillable)
            .SumAsync(x => x.Hours);

        var nonBillable = await _context.TimesheetEntries
            .Where(x =>
                x.WorkDate >= dto.StartDate &&
                x.WorkDate <= dto.EndDate &&
                !x.Project.IsBillable)
            .SumAsync(x => x.Hours);

        return new BillableHoursReportDto
        {
            BillableHours = billable,
            NonBillableHours = nonBillable
        };
    }
}