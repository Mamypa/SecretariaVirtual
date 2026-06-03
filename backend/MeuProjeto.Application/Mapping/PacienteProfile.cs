using AutoMapper;
using MeuProjeto.Application.DTOs.Pacientes;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Application.Mapping;

public class PacienteProfile : Profile
{
    public PacienteProfile()
    {
        CreateMap<Patient, PacienteDto>()
            .ForMember(dest => dest.DataCadastro, opt => opt.MapFrom(src => src.CreatedAtUtc));
        CreateMap<CreatePacienteDto, Patient>();
        CreateMap<UpdatePacienteDto, Patient>();
    }
}
