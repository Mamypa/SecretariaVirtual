using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Infrastructure.Persistence.Configurations;

public class TimeOffConfiguration : IEntityTypeConfiguration<TimeOff>
{
    public void Configure(EntityTypeBuilder<TimeOff> builder)
    {
        builder.ToTable("TimeOffs");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartsAtUtc)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.EndsAtUtc)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(500);

        builder.HasIndex(x => x.StartsAtUtc);
        builder.HasCheckConstraint("CK_TimeOffs_EndsAfterStart", "\"EndsAtUtc\" > \"StartsAtUtc\"");
    }
}
