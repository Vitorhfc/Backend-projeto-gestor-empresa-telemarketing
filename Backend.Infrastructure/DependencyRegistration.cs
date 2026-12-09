using Backend.Application.Interfaces;
using Backend.Infrastructure.Repositories;
using Backend.Infrastructure.Supabase;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Infrastructure;

public static class DependencyRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var opcoes = LerOpcoes(configuration);

        services.AddSingleton(opcoes);

        services.AddHttpClient<SupabaseRestClient>(http => ConfigurarHttpClient(http, opcoes));

        services.AddScoped<ITesteRepository, TesteRepository>();
        services.AddScoped<IEmpresaRepository, EmpresaRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<ITenantClienteRepository, TenantClienteRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        return services;
    }

    private static SupabaseOptions LerOpcoes(IConfiguration configuration)
    {
        return new SupabaseOptions
        {
            Url = configuration[$"{SupabaseOptions.SecaoConfig}:Url"]
                  ?? configuration[SupabaseOptions.ChaveAmbienteUrl]
                  ?? string.Empty,
            ServerKey = configuration[$"{SupabaseOptions.SecaoConfig}:ServerKey"]
                        ?? configuration[SupabaseOptions.ChaveAmbienteServerKey]
                        ?? string.Empty
        };
    }

    /// <summary>
    /// Sem configuração a aplicação continua iniciando (o endpoint de teste não depende do banco);
    /// a falha aparece apenas na primeira operação que exigir o Supabase.
    /// </summary>
    private static void ConfigurarHttpClient(HttpClient http, SupabaseOptions opcoes)
    {
        if (!opcoes.Configurado)
        {
            return;
        }

        try
        {
            http.BaseAddress = MontarBaseAddress(opcoes.Url);
        }
        catch (UriFormatException)
        {
            return;
        }

        http.DefaultRequestHeaders.Add("apikey", opcoes.ServerKey);
        http.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {opcoes.ServerKey}");
        http.Timeout = TimeSpan.FromSeconds(30);
    }

    private static Uri MontarBaseAddress(string url)
    {
        var normalizado = url.TrimEnd('/');

        if (!normalizado.EndsWith("/rest/v1", StringComparison.OrdinalIgnoreCase))
        {
            normalizado += "/rest/v1";
        }

        return new Uri($"{normalizado}/");
    }
}
