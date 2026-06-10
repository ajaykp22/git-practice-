using Microsoft.EntityFrameworkCore;
using Timesheet.Application.Interfaces;
using Timesheet.Domain.Entities;
using Timesheet.Domain.Enums;
using Timesheet.Infrastructure.Persistence;

namespace Timesheet.Infrastructure.Seed
{
    public class DatabaseSeeder
    {
        public static async Task SeedAsync(AppDbContext context, IAuthService authService)
        {
            await context.Database.MigrateAsync();

            // Prevent duplicate seeding
            if (await context.Users.AnyAsync())
                return;

            var superAdmin = new User
            {
                Name = "System Admin",
                Email = "admin@timesheet.com",
                PasswordHash = authService.HashPassword("Admin@123"),
                Role = UserRole.SuperAdmin
            };

            var manager = new User
            {
                Name = "System Manager",
                Email = "manager@timesheet.com",
                PasswordHash = authService.HashPassword("Manager@123"),
                Role = UserRole.Manager
            };

            var employee = new User
            {
                Name = "Default Employee",
                Email = "employee@timesheet.com",
                PasswordHash = authService.HashPassword("User@123"),
                Role = UserRole.Employee
            };

            await context.Users.AddRangeAsync(superAdmin, manager, employee);
            var project1 = new Project
            {
                ProjectCode = "PRJ001",
                ProjectName = "Timesheet Portal",
                ClientName = "Internal",
                IsBillable = true,
                Status = ProjectStatus.Active
            };

            var project2 = new Project
            {
                ProjectCode = "PRJ002",
                ProjectName = "HR System",
                ClientName = "ABC Corp",
                IsBillable = false,
                Status = ProjectStatus.Active
            };

            await context.Projects.AddRangeAsync(
                project1,
                project2);

            await context.SaveChangesAsync();

            await context.ProjectAssignments.AddAsync(
                new ProjectAssignment
                {
                    EmployeeId = employee.Id,
                    ProjectId = project1.Id,
                    StartDate = DateOnly.FromDateTime(DateTime.Today),
                    EndDate = DateOnly.FromDateTime(
                        DateTime.Today.AddMonths(6))
                });

            await context.SaveChangesAsync();
        }
    }
}
//admin@timesheet.com / Admin@123
//manager@timesheet.com / Manager@123
//employee@timesheet.com / User@123