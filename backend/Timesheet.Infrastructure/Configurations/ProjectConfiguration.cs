using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timesheet.Domain.Entities;

namespace Timesheet.Infrastructure.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProjectCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.ProjectCode)
            .IsUnique();

        builder.Property(x => x.ProjectName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.ClientName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.IsBillable)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();
    }
}