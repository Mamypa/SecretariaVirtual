using FluentValidation;
using MeuProjeto.Application.DTOs.Agendamentos;

namespace MeuProjeto.Application.Validators.Agendamentos;

public class UpdateAgendamentoDtoValidator : AbstractValidator<UpdateAgendamentoDto>
{
    public UpdateAgendamentoDtoValidator()
    {
        RuleFor(x => x.PacienteId).NotEmpty();

        RuleFor(x => x.DiaSemana)
            .InclusiveBetween((byte)1, (byte)7);

        RuleFor(x => x.HoraFim)
            .GreaterThan(x => x.HoraInicio)
            .WithMessage("HoraFim deve ser maior que HoraInicio.");

        RuleFor(x => x.Observacoes)
            .MaximumLength(2000);
    }
}
