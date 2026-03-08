using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ScheduledAtUtc)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.SentAtUtc)
            .HasColumnType("timestamptz");

        builder.Property(x => x.PayloadJson)
            .HasColumnType("jsonb");

        builder.Property(x => x.ProviderMessageId)
            .HasMaxLength(200);

        builder.Property(x => x.LastError)
            .HasMaxLength(1000);

        builder.HasIndex(x => new { x.Status, x.ScheduledAtUtc });
        builder.HasIndex(x => x.AppointmentId);

        builder.HasOne(x => x.Appointment)
            .WithMany(x => x.Notifications)
            .HasForeignKey(x => x.AppointmentId);
    }
}
