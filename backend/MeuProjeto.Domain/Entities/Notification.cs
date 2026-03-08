using MeuProjeto.Domain.Enums;

namespace MeuProjeto.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }

    public NotificationChannel Channel { get; set; } = NotificationChannel.WhatsApp;
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    public DateTime ScheduledAtUtc { get; set; }
    public DateTime? SentAtUtc { get; set; }
    public int Attempts { get; set; }
    public string? ProviderMessageId { get; set; }
    public string? LastError { get; set; }
    public string? PayloadJson { get; set; }
}
