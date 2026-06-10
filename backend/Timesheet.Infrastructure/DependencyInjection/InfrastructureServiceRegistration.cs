using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Timesheet.Application.Interfaces;
using Timesheet.Application.Patterns.TimesheetActions;
using Timesheet.Infrastructure.Decorators;
using Timesheet.Infrastructure.Patterns.TimesheetActions;
using Timesheet.Infrastructure.Persistence;
using Timesheet.Infrastructure.Repositories;
using Timesheet.Infrastructure.Services;

namespace Timesheet.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString(
                    "DefaultConnection")));

        // Generic Repository
        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));

        // Repositories
        services.AddScoped<
            ITimesheetRepository,
            TimesheetRepository>();

        services.AddScoped<
            IUserRepository,
            UserRepository>();

        services.AddScoped<
            IProjectRepository,
            ProjectRepository>();

        services.AddScoped<
            IProjectAssignmentRepository,
            ProjectAssignmentRepository>();

        // Services

        services.AddScoped<
            IAuthService,
            AuthService>();

        services.AddScoped<
            IJwtTokenService,
            JwtTokenService>();

        services.AddScoped<
            IProjectService,
            ProjectService>();

        services.AddScoped<
            IProjectAssignmentService,
            ProjectAssignmentService>();

        services.AddScoped<
            IReportService,
            ReportService>();

        services.AddScoped<
            IAdminService,
            AdminService>();

        // Current User
        services.AddHttpContextAccessor();

        services.AddScoped<
            ICurrentUserService,
            CurrentUserService>();

        // Timesheet Actions
        services.AddScoped<ApproveTimesheetAction>();

        services.AddScoped<RejectTimesheetAction>();

        services.AddScoped<
            ITimesheetActionFactory,
            TimesheetActionFactory>();

        // Real implementation
        services.AddScoped<TimesheetService>();

        services.AddScoped<IDashboardService, DashboardService>();

        // Decorator chain
        services.AddScoped<ITimesheetService>(sp =>
        {
            var inner =
                sp.GetRequiredService<TimesheetService>();

            var logger =
                sp.GetRequiredService<
                    ILogger<TimesheetServiceDecorator>>();

            return new TimesheetServiceDecorator(
                inner,
                logger);
        });

        return services;
    }
}