using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;
using Timesheet.Domain.Enums;
using Timesheet.Infrastructure.Repositories;

namespace Timesheet.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IUserRepository _userRepository;

    public AdminController(IAdminService adminService, IUserRepository userRepository)
    {
        _adminService = adminService;
        _userRepository = userRepository;

    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpPost("create-user")]
    public async Task<IActionResult> CreateUser(CreateUserDto dto)
    {
        var id = await _adminService.CreateUserAsync(dto);
        return Ok(id);
    }


    [Authorize(Roles = "SuperAdmin")]
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _adminService.GetAllUsersAsync();
        return Ok(users);
    }


    [Authorize(Roles = "SuperAdmin")]
    [HttpPut("activate/{id}")]
    public async Task<IActionResult> Activate(int id)
    {
        await _adminService.ActivateUserAsync(id);
        return Ok("User activated");
    }


    [Authorize(Roles = "SuperAdmin")]
    [HttpPut("deactivate/{id}")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _adminService.DeactivateUserAsync(id);
        return Ok("User deactivated");
    }

    [Authorize(Roles = "SuperAdmin,Manager")]
    [HttpGet("employees")]
    public async Task<IActionResult> GetEmployees()
    {
        var users = await _adminService.GetAllUsersAsync();

        var employees = users
            .Where(u => u.Role == UserRole.Employee && u.IsActive)
            .Select(u => new
            {
                id = u.Id,
                name = u.Name,
                email = u.Email
            })
            .ToList();

        return Ok(employees);
    }

    //[Authorize(Roles = "SuperAdmin")]
    //[HttpGet("dashboard")]
    //public async Task<IActionResult> Dashboard()
    //{
    //    var data = await _adminService.GetDashboardAsync();

    //    return Ok(data);
    //}
}