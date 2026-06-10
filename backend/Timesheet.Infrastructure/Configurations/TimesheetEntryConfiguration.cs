using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timesheet.Domain.Entities;

namespace Timesheet.Infrastructure.Configurations;

public class TimesheetEntryConfiguration
    : IEntityTypeConfiguration<TimesheetEntry>
{
    public void Configure(
        EntityTypeBuilder<TimesheetEntry> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Timesheet)
            .WithMany(x => x.Entries)
            .HasForeignKey(x => x.TimesheetId);

        builder.HasOne(x => x.Project)
            .WithMany()
            .HasForeignKey(x => x.ProjectId);

        builder.Property(x => x.Hours)
            .HasPrecision(5, 2);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.HasIndex(x => new
        {
            x.TimesheetId,
            x.ProjectId,
            x.WorkDate
        })
        .IsUnique();
    }
}