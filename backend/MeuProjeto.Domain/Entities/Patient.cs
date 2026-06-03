namespace MeuProjeto.Domain.Entities;

public class Patient : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public DateOnly? DataNascimento { get; set; }
    public string Telefone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Observacoes { get; set; }
    public bool Ativo { get; set; } = true;

    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
}
