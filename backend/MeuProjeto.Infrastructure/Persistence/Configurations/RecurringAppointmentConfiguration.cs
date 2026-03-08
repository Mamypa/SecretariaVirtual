using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Infrastructure.Persistence.Configurations;

public class RecurringAppointmentConfiguration : IEntityTypeConfiguration<RecurringAppointment>
{
    public void Configure(EntityTypeBuilder<RecurringAppointment> builder)
    {
        builder.ToTable("RecurringAppointments");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DayOfWeek)
            .IsRequired();

        builder.Property(x => x.StartTime)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.DurationMinutes)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.HasIndex(x => new { x.PatientId, x.DayOfWeek, x.StartTime });
    }
}
