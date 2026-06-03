namespace MeuProjeto.Application.DTOs.Agendamentos;

public class AgendamentoDto
{
    public Guid Id { get; set; }
    public Guid PacienteId { get; set; }
    public byte DiaSemana { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
    public bool Ativo { get; set; }
    public string? Observacoes { get; set; }
}
