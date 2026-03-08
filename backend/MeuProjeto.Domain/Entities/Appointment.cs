using MeuProjeto.Domain.Enums;

namespace MeuProjeto.Domain.Entities;

public class Appointment : BaseEntity
{
    public Guid PatientId { get; set; }
    public Patient? Patient { get; set; }

    public Guid? RecurringAppointmentId { get; set; }
    public RecurringAppointment? RecurringAppointment { get; set; }

    public DateOnly OccurrenceDate { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    public bool IsException { get; set; }
    public string? CancellationReason { get; set; }
    public string? Notes { get; set; }

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
