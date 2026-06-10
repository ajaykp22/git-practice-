using Timesheet.Domain.Entities;

namespace Timesheet.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<User?> GetByIdAsync(int id);

    Task<List<User>> GetAllAsync();

    Task AddAsync(User user);
}