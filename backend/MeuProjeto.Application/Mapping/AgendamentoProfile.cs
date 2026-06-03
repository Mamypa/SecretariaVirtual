using AutoMapper;
using MeuProjeto.Application.DTOs.Agendamentos;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Application.Mapping;

public class AgendamentoProfile : Profile
{
    public AgendamentoProfile()
    {
        CreateMap<Agendamento, AgendamentoDto>();
        CreateMap<CreateAgendamentoDto, Agendamento>();
        CreateMap<UpdateAgendamentoDto, Agendamento>();
    }
}
