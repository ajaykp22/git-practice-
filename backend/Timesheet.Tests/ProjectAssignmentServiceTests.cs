using Moq;
using NUnit.Framework;
using Timesheet.Application.Common.Exceptions;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;
using Timesheet.Domain.Entities;
using Timesheet.Infrastructure.Services;

namespace Timesheet.Tests;

public class ProjectAssignmentServiceTests
{
    private Mock<IProjectAssignmentRepository> _repoMock;
    
    private ProjectAssignmentService _service;
    private Mock<IUserRepository> _userRepoMock;
    private Mock<ICurrentUserService> _currentUserMock;

    private Mock<IProjectRepository> _projectRepoMock;
    [SetUp]
    public void Setup()
    {
        _repoMock = new Mock<IProjectAssignmentRepository>();

        _userRepoMock = new Mock<IUserRepository>();

        _projectRepoMock = new Mock<IProjectRepository>();
        _currentUserMock = new Mock<ICurrentUserService>();

        _repoMock
            .Setup(x => x.AddAsync(It.IsAny<ProjectAssignment>()))
            .Returns(Task.CompletedTask);

        _repoMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        _service = new ProjectAssignmentService(
            _repoMock.Object,
            _userRepoMock.Object,
            _projectRepoMock.Object,
            _currentUserMock.Object);
    }

    // ---------------- SUCCESS CASE ----------------
    [Test]
    public async Task AssignAsync_Should_Create_Assignment_Successfully()
    {
        var dto = new CreateProjectAssignmentDto
        {
            EmployeeId = 1,
            ProjectId = 10,
            StartDate = new DateOnly(2025, 1, 1),
            EndDate = new DateOnly(2025, 1, 10)
        };

        _repoMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<ProjectAssignment>());

        var result = await _service.AssignAsync(dto);

        Assert.That(result, Is.EqualTo(0));
    }

    // ---------------- INVALID DATE RANGE ----------------
    [Test]
    public void AssignAsync_Should_Throw_When_StartDate_Greater_Than_EndDate()
    {
        var dto = new CreateProjectAssignmentDto
        {
            EmployeeId = 1,
            ProjectId = 10,
            StartDate = new DateOnly(2025, 1, 10),
            EndDate = new DateOnly(2025, 1, 1)
        };

        var ex = Assert.ThrowsAsync<BusinessException>(() =>
            _service.AssignAsync(dto));

        Assert.That(ex.Message, Is.EqualTo("Invalid date range"));
    }

    [Test]
    public void AssignAsync_Should_Throw_When_Overlapping_Assignment_Exists()
    {
        var dto = new CreateProjectAssignmentDto
        {
            EmployeeId = 1,
            ProjectId = 10,
            StartDate = new DateOnly(2025, 1, 1),
            EndDate = new DateOnly(2025, 1, 10)
        };

        _repoMock.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<ProjectAssignment>
            {
            new ProjectAssignment
            {
                EmployeeId = 1,
                ProjectId = 10,
                StartDate = new DateOnly(2025, 1, 5),
                EndDate = new DateOnly(2025, 1, 15)
            }
            });

        var ex = Assert.ThrowsAsync<BusinessException>(() =>
            _service.AssignAsync(dto));

        Assert.That(ex.Message,
            Is.EqualTo("Overlapping project assignment exists for this employee"));
    }
}