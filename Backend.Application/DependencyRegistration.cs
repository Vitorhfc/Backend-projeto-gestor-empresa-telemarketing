using Backend.Application.Services;
using Backend.Shared.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Application;

public static class DependencyRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITesteService, TesteService>();
        services.AddScoped<IEmpresaService, EmpresaService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<ITenantClienteService, TenantClienteService>();
        services.AddScoped<IUsuarioService, UsuarioService>();

        return services;
    }
}
