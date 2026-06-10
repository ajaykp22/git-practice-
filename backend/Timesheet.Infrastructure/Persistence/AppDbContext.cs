using Microsoft.EntityFrameworkCore;
using Timesheet.Domain.Common;
using Timesheet.Domain.Entities;

namespace Timesheet.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<UserAddress> UserAddresses { get; set; }

    public DbSet<Project> Projects { get; set; }

    public DbSet<ProjectAssignment> ProjectAssignments { get; set; }

    public DbSet<Timesheet.Domain.Entities.Timesheet> Timesheets { get; set; }

    public DbSet<TimesheetEntry> TimesheetEntries { get; set; }

    public DbSet<Approval> Approvals { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
    public override async Task<int>
        SaveChangesAsync(
        CancellationToken cancellationToken
        = default)
    {
        var entries =
            ChangeTracker
            .Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State ==
                EntityState.Added)
            {
                entry.Entity.CreatedDate =
                    DateTime.UtcNow;
            }

            if (entry.State ==
                EntityState.Modified)
            {
                entry.Entity.ModifiedDate =
                    DateTime.UtcNow;
            }
        }

        return await base
            .SaveChangesAsync(
                cancellationToken);
    }
}