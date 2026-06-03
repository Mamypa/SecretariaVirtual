using FluentValidation;
using MeuProjeto.Application.DTOs.Pacientes;

namespace MeuProjeto.Application.Validators.Pacientes;

public class CreatePacienteDtoValidator : AbstractValidator<CreatePacienteDto>
{
    public CreatePacienteDtoValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Cpf)
            .MaximumLength(14);

        RuleFor(x => x.Telefone)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.Email)
            .MaximumLength(150)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.Observacoes)
            .MaximumLength(2000);
    }
}
