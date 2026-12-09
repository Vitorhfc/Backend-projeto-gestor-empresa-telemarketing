using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Registros;
using Backend.Infrastructure.Supabase;
using Backend.Shared.Exceptions;

namespace Backend.Infrastructure.Repositories;

public sealed class TenantRepository(SupabaseRestClient cliente) : ITenantRepository
{
    private const string Tabela = "tenant";

    private const string Colunas = "id_tenant,id_empresa,bucket,flg_ativo,dt_criacao";

    public async Task<IReadOnlyList<Tenant>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var registros = await cliente.ListarAsync<TenantRegistro>(Tabela, Colunas, ordem: "id_tenant.asc", cancellationToken: cancellationToken);

        return [.. registros.Select(registro => registro.ParaEntidade())];
    }

    public async Task<Tenant?> ObterAsync(long idTenant, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.PrimeiroAsync<TenantRegistro>(Tabela, Colunas, FiltroPorId(idTenant), cancellationToken: cancellationToken);

        return registro?.ParaEntidade();
    }

    public async Task<Tenant> InserirAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.InserirAsync<TenantRegistro>(
            Tabela,
            Colunas,
            new Dictionary<string, object?>
            {
                ["id_empresa"] = tenant.IdEmpresa,
                ["bucket"] = tenant.Bucket,
                ["flg_ativo"] = tenant.FlgAtivo
            },
            cancellationToken: cancellationToken);

        return registro.ParaEntidade();
    }

    public async Task<Tenant> AtualizarAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.AtualizarAsync<TenantRegistro>(
            Tabela,
            Colunas,
            FiltroPorId(tenant.IdTenant),
            new Dictionary<string, object?>
            {
                ["id_empresa"] = tenant.IdEmpresa,
                ["bucket"] = tenant.Bucket,
                ["flg_ativo"] = tenant.FlgAtivo
            },
            cancellationToken: cancellationToken);

        return registro?.ParaEntidade() ?? throw new RegistroNaoEncontradoException("tenant", tenant.IdTenant);
    }

    public Task<bool> ExcluirAsync(long idTenant, CancellationToken cancellationToken = default)
    {
        return cliente.ExcluirAsync(Tabela, FiltroPorId(idTenant), cancellationToken: cancellationToken);
    }

    private static string FiltroPorId(long idTenant) => $"id_tenant=eq.{idTenant}";
}
