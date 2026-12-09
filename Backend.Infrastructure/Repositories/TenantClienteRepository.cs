using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Registros;
using Backend.Infrastructure.Supabase;
using Backend.Shared.Exceptions;

namespace Backend.Infrastructure.Repositories;

public sealed class TenantClienteRepository(SupabaseRestClient cliente) : ITenantClienteRepository
{
    private const string Tabela = "tenant_clientes";

    private const string Colunas = "id_tenant_cliente,id_tenant,id_empresa,flg_ativo,dt_criacao";

    public async Task<IReadOnlyList<TenantCliente>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var registros = await cliente.ListarAsync<TenantClienteRegistro>(Tabela, Colunas, ordem: "id_tenant_cliente.asc", cancellationToken: cancellationToken);

        return [.. registros.Select(registro => registro.ParaEntidade())];
    }

    public async Task<TenantCliente?> ObterAsync(long idTenantCliente, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.PrimeiroAsync<TenantClienteRegistro>(Tabela, Colunas, FiltroPorId(idTenantCliente), cancellationToken: cancellationToken);

        return registro?.ParaEntidade();
    }

    public async Task<TenantCliente> InserirAsync(TenantCliente vinculo, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.InserirAsync<TenantClienteRegistro>(
            Tabela,
            Colunas,
            new Dictionary<string, object?>
            {
                ["id_tenant"] = vinculo.IdTenant,
                ["id_empresa"] = vinculo.IdEmpresa,
                ["flg_ativo"] = vinculo.FlgAtivo
            },
            cancellationToken: cancellationToken);

        return registro.ParaEntidade();
    }

    public async Task<TenantCliente> AtualizarAsync(TenantCliente vinculo, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.AtualizarAsync<TenantClienteRegistro>(
            Tabela,
            Colunas,
            FiltroPorId(vinculo.IdTenantCliente),
            new Dictionary<string, object?>
            {
                ["id_tenant"] = vinculo.IdTenant,
                ["id_empresa"] = vinculo.IdEmpresa,
                ["flg_ativo"] = vinculo.FlgAtivo
            },
            cancellationToken: cancellationToken);

        return registro?.ParaEntidade() ?? throw new RegistroNaoEncontradoException("vínculo tenant-cliente", vinculo.IdTenantCliente);
    }

    public Task<bool> ExcluirAsync(long idTenantCliente, CancellationToken cancellationToken = default)
    {
        return cliente.ExcluirAsync(Tabela, FiltroPorId(idTenantCliente), cancellationToken: cancellationToken);
    }

    private static string FiltroPorId(long idTenantCliente) => $"id_tenant_cliente=eq.{idTenantCliente}";
}
