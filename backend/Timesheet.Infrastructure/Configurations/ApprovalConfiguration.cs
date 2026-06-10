using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timesheet.Domain.Entities;

namespace Timesheet.Infrastructure.Configurations;

public class ApprovalConfiguration
    : IEntityTypeConfiguration<Approval>
{
    public void Configure(
        EntityTypeBuilder<Approval> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Timesheet)
            .WithMany()
            .HasForeignKey(x => x.TimesheetId);

        builder.HasOne(x => x.Manager)
            .WithMany()
            .HasForeignKey(x => x.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.IsApproved)
            .IsRequired();

        builder.Property(x => x.Comment)
            .HasMaxLength(500);
    }
}