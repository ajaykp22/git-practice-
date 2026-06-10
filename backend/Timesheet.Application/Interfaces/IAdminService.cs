using Timesheet.Application.DTOs;

namespace Timesheet.Application.Interfaces;

public interface IAdminService
{
    Task<int> CreateUserAsync(CreateUserDto dto);

    Task<List<UserDto>> GetAllUsersAsync();

    Task ActivateUserAsync(int userId);

    Task DeactivateUserAsync(int userId);
    //Task<AdminDashboardDto> GetDashboardAsync();
}