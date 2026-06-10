using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Timesheet.Application.Common.Exceptions;
using Timesheet.Application.DTOs;
using Timesheet.Application.Interfaces;
using Timesheet.Domain.Entities;
using Timesheet.Domain.Enums;
using Timesheet.Infrastructure.Persistence;
using Timesheet.Infrastructure.Repositories;

namespace Timesheet.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<User> _hasher;
    

    public AdminService(AppDbContext context)
    {
        _context = context;
        _hasher = new PasswordHasher<User>();
    }

    public async Task<int> CreateUserAsync(CreateUserDto dto)
    {
        var exists = await _context.Users
            .AnyAsync(x => x.Email == dto.Email);

        if (exists)
            throw new BusinessException("User already exists");

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Role = Enum.Parse<UserRole>(dto.Role, true),
            IsActive = true
        };

        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return user.Id;
    }

    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        return await _context.Users
            .Select(x => new UserDto
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Role = x.Role,
                IsActive = x.IsActive
            })
            .ToListAsync();
    }

    public async Task ActivateUserAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            throw new BusinessException("User not found");

        user.IsActive = true;

        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeactivateUserAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            throw new BusinessException("User not found");

        user.IsActive = false;

        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    //public async Task<AdminDashboardDto> GetDashboardAsync()
    //{
    //    var users = await _context.Users.ToListAsync();

    //    return new AdminDashboardDto
    //    {
    //        TotalUsers = users.Count,

    //        Employees = users.Count(x => x.Role == UserRole.Employee),

    //        Managers = users.Count(x => x.Role == UserRole.Manager),

    //        ActiveUsers = users.Count(x => x.IsActive)
    //    };
    //}
}