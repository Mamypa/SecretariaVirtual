using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Infrastructure.Persistence.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.OccurrenceDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.StartsAtUtc)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.EndsAtUtc)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.CancellationReason)
            .HasMaxLength(500);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.StartsAtUtc);
        builder.HasIndex(x => new { x.Status, x.StartsAtUtc });
        builder.HasIndex(x => x.PatientId);

        builder.HasIndex(x => new { x.RecurringAppointmentId, x.OccurrenceDate })
            .IsUnique();

        builder.HasCheckConstraint("CK_Appointments_EndsAfterStart", "\"EndsAtUtc\" > \"StartsAtUtc\"");

        builder.HasOne(x => x.RecurringAppointment)
            .WithMany(x => x.Appointments)
            .HasForeignKey(x => x.RecurringAppointmentId);
    }
}
