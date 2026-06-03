namespace MeuProjeto.Domain.Entities;

public class Agendamento : BaseEntity
{
    public Guid PacienteId { get; set; }
    public Patient? Paciente { get; set; }

    // 1 = Segunda, 7 = Domingo
    public byte DiaSemana { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
    public DateOnly DataInicio { get; set; }
    public DateOnly? DataFim { get; set; }
    public bool Ativo { get; set; } = true;
    public string? Observacoes { get; set; }
}
