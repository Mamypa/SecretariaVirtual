using AutoMapper;
using MeuProjeto.Application.DTOs.Pacientes;
using MeuProjeto.Application.Interfaces.Repositories;
using MeuProjeto.Application.Interfaces.Services;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Application.Services;

public class PacienteService : IPacienteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PacienteService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PacienteDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var pacientes = await _unitOfWork.Pacientes.ListAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<PacienteDto>>(pacientes);
    }

    public async Task<PacienteDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var paciente = await _unitOfWork.Pacientes.GetByIdAsync(id, cancellationToken);
        return paciente is null ? null : _mapper.Map<PacienteDto>(paciente);
    }

    public async Task<PacienteDto> CreateAsync(CreatePacienteDto dto, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(dto.Cpf))
        {
            var exists = await _unitOfWork.Pacientes.ExistsByCpfAsync(dto.Cpf, cancellationToken);
            if (exists)
            {
                throw new InvalidOperationException("CPF já cadastrado.");
            }
        }

        var paciente = _mapper.Map<Patient>(dto);
        await _unitOfWork.Pacientes.AddAsync(paciente, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<PacienteDto>(paciente);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdatePacienteDto dto, CancellationToken cancellationToken = default)
    {
        var paciente = await _unitOfWork.Pacientes.GetByIdAsync(id, cancellationToken);
        if (paciente is null)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(dto.Cpf) && dto.Cpf != paciente.Cpf)
        {
            var exists = await _unitOfWork.Pacientes.ExistsByCpfAsync(dto.Cpf, cancellationToken);
            if (exists)
            {
                throw new InvalidOperationException("CPF já cadastrado.");
            }
        }

        _mapper.Map(dto, paciente);
        paciente.UpdatedAtUtc = DateTime.UtcNow;
        _unitOfWork.Pacientes.Update(paciente);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var paciente = await _unitOfWork.Pacientes.GetByIdAsync(id, cancellationToken);
        if (paciente is null)
        {
            return false;
        }

        var agendamentos = await _unitOfWork.Agendamentos.ListByPacienteIdAsync(id, cancellationToken);
        foreach (var agendamento in agendamentos)
        {
            _unitOfWork.Agendamentos.Delete(agendamento);
        }

        paciente.Ativo = false;
        paciente.UpdatedAtUtc = DateTime.UtcNow;
        _unitOfWork.Pacientes.Update(paciente);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
