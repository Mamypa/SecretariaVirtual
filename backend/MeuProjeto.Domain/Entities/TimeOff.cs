namespace MeuProjeto.Domain.Entities;

public class TimeOff : BaseEntity
{
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public bool IsAllDay { get; set; }
    public string? Reason { get; set; }
}
