using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MeuProjeto.Application.Interfaces.Services;
using MeuProjeto.Application.Services;

namespace MeuProjeto.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(DependencyInjection).Assembly);
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IPacienteService, PacienteService>();
        services.AddScoped<IAgendamentoService, AgendamentoService>();
        return services;
    }
}
