using AutoMapper;
using Moq;
using NUnit.Framework;
using Timesheet.Application.Common.Exceptions;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;
using Timesheet.Application.Patterns.TimesheetActions;
using Timesheet.Domain.Entities;
using Timesheet.Domain.Enums;
using Timesheet.Infrastructure.Patterns.TimesheetActions;
using Timesheet.Infrastructure.Services;

namespace Timesheet.Tests;

public class TimesheetServiceTests
{
    private Mock<ITimesheetRepository> _repoMock;
    private Mock<ICurrentUserService> _userMock;
    private Mock<ITimesheetActionFactory> _factoryMock;
    private Mock<IProjectAssignmentRepository> _assignmentRepoMock;
    private Mock<IMapper> _mapperMock;

    private TimesheetService _service;

    

    [SetUp]
    public void Setup()
    {
        _repoMock = new Mock<ITimesheetRepository>();
        _userMock = new Mock<ICurrentUserService>();
        _factoryMock = new Mock<ITimesheetActionFactory>();
        _assignmentRepoMock = new Mock<IProjectAssignmentRepository>();
        _mapperMock = new Mock<IMapper>();

        _userMock
            .Setup(x => x.UserId)
            .Returns(1);

        _factoryMock
            .Setup(x =>
                x.GetAction(TimesheetStatus.Approved))
            .Returns(new ApproveTimesheetAction());

        _factoryMock
            .Setup(x =>
                x.GetAction(TimesheetStatus.Rejected))
            .Returns(new RejectTimesheetAction());
        _mapperMock
            .Setup(m => m.Map<List<TimesheetDto>>(It.IsAny<List<Timesheet.Domain.Entities.Timesheet>>()))
            .Returns(new List<TimesheetDto>());

        _service = new TimesheetService(
        _repoMock.Object,
        null!,
        _userMock.Object,
        _assignmentRepoMock.Object,
        _factoryMock.Object
);
    }

    [Test]
    public async Task SubmitAsync_Should_Change_Status_From_Draft_To_Submitted()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Draft
        };

        _repoMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(timesheet);

        await _service.SubmitAsync(1);

        Assert.That(
            timesheet.Status,
            Is.EqualTo(
                TimesheetStatus.Submitted));
    }

    [Test]
    public void SubmitAsync_Should_Throw_Exception_If_Not_Draft()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Approved
        };

        _repoMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(timesheet);

        var ex =
            Assert.ThrowsAsync<BusinessException>(
                () => _service.SubmitAsync(1));

        Assert.That(
            ex.Message,
            Is.EqualTo(
                "Only draft can be submitted"));
    }

    [Test]
    public async Task ApproveAsync_Should_Change_Status_From_Submitted_To_Approved()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Submitted
        };

        _repoMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(timesheet);

        await _service.ApproveAsync(1);

        Assert.That(
            timesheet.Status,
            Is.EqualTo(
                TimesheetStatus.Approved));
    }

    [Test]
    public void ApproveAsync_Should_Throw_If_Not_Submitted()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Draft
        };

        _repoMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(timesheet);

        var ex =
            Assert.ThrowsAsync<BusinessException>(
                () => _service.ApproveAsync(1));

        Assert.That(
            ex.Message,
            Is.EqualTo(
                "Only submitted can be approved"));
    }

    [Test]
    public void RejectAsync_Should_Require_Comment()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Submitted
        };

        _repoMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(timesheet);

        var ex =
            Assert.ThrowsAsync<BusinessException>(
                () => _service.RejectAsync(1, ""));

        Assert.That(
            ex.Message,
            Is.EqualTo(
                "Comment required"));
    }

    [Test]
    public async Task RejectAsync_Should_Change_Status_To_Rejected()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Submitted
        };

        _repoMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(timesheet);

        await _service.RejectAsync(
            1,
            "Incorrect hours");

        Assert.That(
            timesheet.Status,
            Is.EqualTo(
                TimesheetStatus.Rejected));
    }

    [Test]
    public async Task AddEntryAsync_Should_Add_Entry_Successfully()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Draft,
            Entries = new List<TimesheetEntry>()
        };

        _repoMock.Setup(x => x.GetByIdAsync(1))
                 .ReturnsAsync(timesheet);

        _assignmentRepoMock.Setup(x =>
            x.IsProjectAssignedAsync(1, 10, It.IsAny<DateOnly>()))
            .ReturnsAsync(true);

        _repoMock.Setup(x =>
            x.ExistsEntryForProjectAndDateAsync(1, 10, It.IsAny<DateOnly>()))
            .ReturnsAsync(false);

        _repoMock.Setup(x =>
            x.GetTotalHoursForDateAsync(1, It.IsAny<DateOnly>()))
            .ReturnsAsync(2);

        var dto = new AddTimesheetEntryDto
        {
            ProjectId = 10,
            WorkDate = new DateOnly(2025, 1, 1),
            Hours = 3,
            Description = "Work"
        };

        await _service.AddEntryAsync(1, dto);

        Assert.That(timesheet.Entries.Count, Is.EqualTo(1));
    }

    // ---------------- DUPLICATE ENTRY ----------------
    [Test]
    public void AddEntryAsync_Should_Throw_On_Duplicate_Entry()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Draft,
            Entries = new List<TimesheetEntry>()
        };

        _repoMock.Setup(x => x.GetByIdAsync(1))
                 .ReturnsAsync(timesheet);

        _assignmentRepoMock.Setup(x =>
            x.IsProjectAssignedAsync(1, 10, It.IsAny<DateOnly>()))
            .ReturnsAsync(true);

        _repoMock.Setup(x =>
            x.ExistsEntryForProjectAndDateAsync(1, 10, It.IsAny<DateOnly>()))
            .ReturnsAsync(true);

        var dto = new AddTimesheetEntryDto
        {
            ProjectId = 10,
            WorkDate = new DateOnly(2025, 1, 1),
            Hours = 3
        };

        var ex = Assert.ThrowsAsync<BusinessException>(() =>
            _service.AddEntryAsync(1, dto));

        Assert.That(ex.Message,
            Is.EqualTo("Duplicate project entry for this date"));
    }

    // ---------------- 24 HOUR LIMIT ----------------
    [Test]
    public void AddEntryAsync_Should_Throw_When_Daily_Hours_Exceed_24()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Draft,
            Entries = new List<TimesheetEntry>()
        };

        _repoMock.Setup(x => x.GetByIdAsync(1))
                 .ReturnsAsync(timesheet);

        _assignmentRepoMock.Setup(x =>
            x.IsProjectAssignedAsync(1, 10, It.IsAny<DateOnly>()))
            .ReturnsAsync(true);

        _repoMock.Setup(x =>
            x.ExistsEntryForProjectAndDateAsync(1, 10, It.IsAny<DateOnly>()))
            .ReturnsAsync(false);

        _repoMock.Setup(x =>
            x.GetTotalHoursForDateAsync(1, It.IsAny<DateOnly>()))
            .ReturnsAsync(22);

        var dto = new AddTimesheetEntryDto
        {
            ProjectId = 10,
            WorkDate = new DateOnly(2025, 1, 1),
            Hours = 5
        };

        var ex = Assert.ThrowsAsync<BusinessException>(() =>
            _service.AddEntryAsync(1, dto));

        Assert.That(ex.Message,
            Is.EqualTo("Maximum 24 hours per day exceeded"));
    }

    // ---------------- ASSIGNMENT FAIL ----------------
    [Test]
    public void AddEntryAsync_Should_Throw_When_Project_Not_Assigned()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 1,
            Status = TimesheetStatus.Draft,
            Entries = new List<TimesheetEntry>()
        };

        _repoMock.Setup(x => x.GetByIdAsync(1))
                 .ReturnsAsync(timesheet);

        _assignmentRepoMock.Setup(x =>
            x.IsProjectAssignedAsync(1, 10, It.IsAny<DateOnly>()))
            .ReturnsAsync(false);

        var dto = new AddTimesheetEntryDto
        {
            ProjectId = 10,
            WorkDate = new DateOnly(2025, 1, 1),
            Hours = 3
        };

        var ex = Assert.ThrowsAsync<BusinessException>(() =>
            _service.AddEntryAsync(1, dto));

        Assert.That(ex.Message,
            Is.EqualTo("Project not assigned or assignment inactive"));
    }

    [Test]
    public async Task GetMyTimesheetsAsync_Should_Return_User_Timesheets()
    {
        // Arrange
        var userId = 1;

        var timesheets = new List<Timesheet.Domain.Entities.Timesheet>
    {
        new() { Id = 1, EmployeeId = userId },
        new() { Id = 2, EmployeeId = userId }
    };

        _repoMock
            .Setup(x => x.GetEmployeeTimesheetsAsync(userId))
            .ReturnsAsync(timesheets);


        _mapperMock
            .Setup(m => m.Map<List<TimesheetDto>>(timesheets))
            .Returns(new List<TimesheetDto>
            {
                new(), new()
            });

        var service = new TimesheetService(
            _repoMock.Object,
            _mapperMock.Object,
            _userMock.Object,
            _assignmentRepoMock.Object,
            _factoryMock.Object
        );

        // Act
        var result = await service.GetMyTimesheetsAsync();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
    }

    [Test]
    public void AddEntryAsync_Should_Throw_When_User_Not_Owner()
    {
        var timesheet = new Timesheet.Domain.Entities.Timesheet
        {
            Id = 1,
            EmployeeId = 2, // different user
            Status = TimesheetStatus.Draft,
            Entries = new List<TimesheetEntry>()
        };

        _repoMock.Setup(x => x.GetByIdAsync(1))
                 .ReturnsAsync(timesheet);

        var dto = new AddTimesheetEntryDto
        {
            ProjectId = 10,
            WorkDate = new DateOnly(2025, 1, 1),
            Hours = 3
        };

        var ex = Assert.ThrowsAsync<BusinessException>(() =>
            _service.AddEntryAsync(1, dto));

        Assert.That(ex.Message, Is.EqualTo("Not allowed"));
    }

    [Test]
    public async Task AddEntryAsync_Should_Throw_When_Timesheet_Not_Found()
    {
        _repoMock.Setup(x => x.GetByIdAsync(1))
                 .ReturnsAsync((Timesheet.Domain.Entities.Timesheet)null);

        var dto = new AddTimesheetEntryDto
        {
            ProjectId = 10,
            WorkDate = new DateOnly(2025, 1, 1),
            Hours = 3
        };

        var ex = Assert.ThrowsAsync<BusinessException>(() =>
            _service.AddEntryAsync(1, dto));

        Assert.That(ex.Message, Is.EqualTo("Timesheet not found"));
    }
}