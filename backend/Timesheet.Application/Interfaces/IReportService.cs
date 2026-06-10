using Timesheet.Application.DTOs;

namespace Timesheet.Application.Interfaces;

public interface IReportService
{
    Task<List<EmployeeHoursReportDto>>
        GetEmployeeHoursSummaryAsync(
        ReportFilterDto dto);

    Task<List<ProjectHoursReportDto>>
        GetProjectHoursSummaryAsync(
            ReportFilterDto dto);

    Task<BillableHoursReportDto>
        GetBillableSummaryAsync(
            ReportFilterDto dto);
}