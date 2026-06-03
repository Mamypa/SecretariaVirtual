using AutoMapper;
using MeuProjeto.Application.DTOs.Agendamentos;
using MeuProjeto.Application.Interfaces.Repositories;
using MeuProjeto.Application.Interfaces.Services;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Application.Services;

public class AgendamentoService : IAgendamentoService
{
    private static readonly DateOnly FixedScheduleStartDate = new(2000, 1, 1);

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AgendamentoService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AgendamentoDto>> GetAllAsync(Guid? pacienteId = null, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Agendamento> agendamentos = pacienteId.HasValue
            ? await _unitOfWork.Agendamentos.ListByPacienteIdAsync(pacienteId.Value, cancellationToken)
            : await _unitOfWork.Agendamentos.ListAsync(cancellationToken);

        return _mapper.Map<IReadOnlyList<AgendamentoDto>>(agendamentos);
    }

    public async Task<AgendamentoDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var agendamento = await _unitOfWork.Agendamentos.GetByIdAsync(id, cancellationToken);
        return agendamento is null ? null : _mapper.Map<AgendamentoDto>(agendamento);
    }

    public async Task<AgendamentoDto> CreateAsync(CreateAgendamentoDto dto, CancellationToken cancellationToken = default)
    {
        var paciente = await _unitOfWork.Pacientes.GetByIdAsync(dto.PacienteId, cancellationToken);
        if (paciente is null)
        {
            throw new InvalidOperationException("Paciente não encontrado.");
        }

        await ValidateConflictAsync(
            dto.DiaSemana,
            dto.HoraInicio,
            dto.HoraFim,
            null,
            dto.Ativo,
            cancellationToken);

        var agendamento = _mapper.Map<Agendamento>(dto);
        agendamento.DataInicio = FixedScheduleStartDate;
        agendamento.DataFim = null;
        await _unitOfWork.Agendamentos.AddAsync(agendamento, cancellationToken);
        await SaveChangesHandlingConflictAsync(cancellationToken);
        return _mapper.Map<AgendamentoDto>(agendamento);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateAgendamentoDto dto, CancellationToken cancellationToken = default)
    {
        var agendamento = await _unitOfWork.Agendamentos.GetByIdAsync(id, cancellationToken);
        if (agendamento is null)
        {
            return false;
        }

        var paciente = await _unitOfWork.Pacientes.GetByIdAsync(dto.PacienteId, cancellationToken);
        if (paciente is null)
        {
            throw new InvalidOperationException("Paciente não encontrado.");
        }

        await ValidateConflictAsync(
            dto.DiaSemana,
            dto.HoraInicio,
            dto.HoraFim,
            id,
            dto.Ativo,
            cancellationToken);

        _mapper.Map(dto, agendamento);
        agendamento.DataInicio = FixedScheduleStartDate;
        agendamento.DataFim = null;
        agendamento.UpdatedAtUtc = DateTime.UtcNow;
        _unitOfWork.Agendamentos.Update(agendamento);
        await SaveChangesHandlingConflictAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var agendamento = await _unitOfWork.Agendamentos.GetByIdAsync(id, cancellationToken);
        if (agendamento is null)
        {
            return false;
        }

        if (agendamento.Ativo)
        {
            agendamento.Ativo = false;
            agendamento.UpdatedAtUtc = DateTime.UtcNow;
            _unitOfWork.Agendamentos.Update(agendamento);
        }
        else
        {
            _unitOfWork.Agendamentos.Delete(agendamento);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task ValidateConflictAsync(
        byte diaSemana,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        Guid? ignoreId,
        bool ativo,
        CancellationToken cancellationToken)
    {
        if (!ativo)
        {
            return;
        }

        var hasConflict = await _unitOfWork.Agendamentos.ExistsConflictAsync(
            diaSemana,
            horaInicio,
            horaFim,
            ignoreId,
            cancellationToken);

        if (hasConflict)
        {
            throw new InvalidOperationException("Ja existe uma consulta nesse mesmo horario.");
        }
    }

    private async Task SaveChangesHandlingConflictAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) when (IsOverlappingScheduleConstraint(ex))
        {
            throw new InvalidOperationException("Ja existe uma consulta nesse mesmo horario.", ex);
        }
    }

    private static bool IsOverlappingScheduleConstraint(Exception ex)
    {
        return ex.ToString().Contains("EX_Agendamentos_SemSobreposicao", StringComparison.Ordinal);
    }
}
