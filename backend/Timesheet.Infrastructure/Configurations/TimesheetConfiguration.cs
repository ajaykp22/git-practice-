using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timesheet.Domain.Entities;

namespace Timesheet.Infrastructure.Configurations;

public class TimesheetConfiguration
    : IEntityTypeConfiguration<Timesheet.Domain.Entities.Timesheet>
{
    public void Configure(
        EntityTypeBuilder<Timesheet.Domain.Entities.Timesheet> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Employee)
            .WithMany()
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.WeekStartDate)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.EmployeeId,
            x.WeekStartDate
        })
        .IsUnique();
    }
}