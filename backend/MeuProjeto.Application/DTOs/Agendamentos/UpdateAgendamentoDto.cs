namespace MeuProjeto.Application.DTOs.Agendamentos;

public class UpdateAgendamentoDto
{
    public Guid PacienteId { get; set; }
    public byte DiaSemana { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
    public bool Ativo { get; set; } = true;
    public string? Observacoes { get; set; }
}
