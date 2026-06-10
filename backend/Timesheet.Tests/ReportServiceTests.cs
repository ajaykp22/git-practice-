using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Timesheet.Domain.Entities;
using Timesheet.Infrastructure.Persistence;
using Timesheet.Infrastructure.Services;
using Timesheet.Application.DTOs;

namespace Timesheet.Tests;

public class ReportServiceTests
{
    private AppDbContext _context;
    private ReportService _service;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _service = new ReportService(_context);
    }
    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task EmployeeHoursSummary_Should_Return_Total_Hours_Per_Employee()
    {
        // Arrange
        var employee = new User { Id = 1, Name = "John" };

        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            Employee = employee
        };

        _context.TimesheetEntries.AddRange(
            new TimesheetEntry
            {
                WorkDate = new DateOnly(2025, 1, 1),
                Hours = 5,
                Timesheet = timesheet
            },
            new TimesheetEntry
            {
                WorkDate = new DateOnly(2025, 1, 2),
                Hours = 3,
                Timesheet = timesheet
            }
        );

        await _context.SaveChangesAsync();

        var dto = new ReportFilterDto
        {
            StartDate = new DateOnly(2025, 1, 1),
            EndDate = new DateOnly(2025, 1, 31)
        };

        // Act
        var result = await _service.GetEmployeeHoursSummaryAsync(dto);

        // Assert
        Assert.That(result.First().TotalHours, Is.EqualTo(8));
    }
    [Test]
    public async Task ProjectHoursSummary_Should_Return_Total_Hours_Per_Project()
    {
        // Arrange
        var project = new Project
        {
            Id = 10,
            ProjectName = "Banking Portal"
        };

        _context.TimesheetEntries.AddRange(
            new TimesheetEntry
            {
                Project = project,
                WorkDate = new DateOnly(2025, 1, 1),
                Hours = 6
            },
            new TimesheetEntry
            {
                Project = project,
                WorkDate = new DateOnly(2025, 1, 2),
                Hours = 2
            }
        );

        await _context.SaveChangesAsync();

        var dto = new ReportFilterDto
        {
            StartDate = new DateOnly(2025, 1, 1),
            EndDate = new DateOnly(2025, 1, 31)
        };

        // Act
        var result =
            await _service.GetProjectHoursSummaryAsync(dto);

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));

        Assert.That(
            result.First().ProjectName,
            Is.EqualTo("Banking Portal"));

        Assert.That(
            result.First().TotalHours,
            Is.EqualTo(8));
    }

    [Test]
    public async Task BillableSummary_Should_Return_Billable_And_NonBillable_Hours()
    {
        // Arrange
        var billableProject = new Project
        {
            Id = 1,
            ProjectName = "Client Project",
            IsBillable = true
        };

        var internalProject = new Project
        {
            Id = 2,
            ProjectName = "Internal Work",
            IsBillable = false
        };

        _context.TimesheetEntries.AddRange(
            new TimesheetEntry
            {
                Project = billableProject,
                WorkDate = new DateOnly(2025, 1, 1),
                Hours = 6
            },
            new TimesheetEntry
            {
                Project = internalProject,
                WorkDate = new DateOnly(2025, 1, 2),
                Hours = 4
            }
        );

        await _context.SaveChangesAsync();

        var dto = new ReportFilterDto
        {
            StartDate = new DateOnly(2025, 1, 1),
            EndDate = new DateOnly(2025, 1, 31)
        };

        // Act
        var result =
            await _service.GetBillableSummaryAsync(dto);

        // Assert
        Assert.That(result.BillableHours, Is.EqualTo(6));

        Assert.That(result.NonBillableHours, Is.EqualTo(4));
    }
}