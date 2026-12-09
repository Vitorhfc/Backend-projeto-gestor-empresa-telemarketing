using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Registros;
using Backend.Infrastructure.Supabase;
using Backend.Shared.Exceptions;

namespace Backend.Infrastructure.Repositories;

public sealed class EmpresaRepository(SupabaseRestClient cliente) : IEmpresaRepository
{
    private const string Tabela = "empresa";

    private const string Colunas = "id_empresa,razao_social,nome_fantasia,cnpj,email,telefone,flg_ativo,dt_criacao,dt_atualizacao";

    public async Task<IReadOnlyList<Empresa>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var registros = await cliente.ListarAsync<EmpresaRegistro>(Tabela, Colunas, ordem: "id_empresa.asc", cancellationToken: cancellationToken);

        return [.. registros.Select(registro => registro.ParaEntidade())];
    }

    public async Task<Empresa?> ObterAsync(long idEmpresa, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.PrimeiroAsync<EmpresaRegistro>(Tabela, Colunas, FiltroPorId(idEmpresa), cancellationToken: cancellationToken);

        return registro?.ParaEntidade();
    }

    public async Task<Empresa> InserirAsync(Empresa empresa, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.InserirAsync<EmpresaRegistro>(
            Tabela,
            Colunas,
            new Dictionary<string, object?>
            {
                ["razao_social"] = empresa.RazaoSocial,
                ["nome_fantasia"] = empresa.NomeFantasia,
                ["cnpj"] = empresa.Cnpj,
                ["email"] = empresa.Email,
                ["telefone"] = empresa.Telefone,
                ["flg_ativo"] = empresa.FlgAtivo
            },
            cancellationToken: cancellationToken);

        return registro.ParaEntidade();
    }

    public async Task<Empresa> AtualizarAsync(Empresa empresa, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.AtualizarAsync<EmpresaRegistro>(
            Tabela,
            Colunas,
            FiltroPorId(empresa.IdEmpresa),
            new Dictionary<string, object?>
            {
                ["razao_social"] = empresa.RazaoSocial,
                ["nome_fantasia"] = empresa.NomeFantasia,
                ["cnpj"] = empresa.Cnpj,
                ["email"] = empresa.Email,
                ["telefone"] = empresa.Telefone,
                ["flg_ativo"] = empresa.FlgAtivo,
                ["dt_atualizacao"] = empresa.DtAtualizacao
            },
            cancellationToken: cancellationToken);

        return registro?.ParaEntidade() ?? throw new RegistroNaoEncontradoException("empresa", empresa.IdEmpresa);
    }

    public Task<bool> ExcluirAsync(long idEmpresa, CancellationToken cancellationToken = default)
    {
        return cliente.ExcluirAsync(Tabela, FiltroPorId(idEmpresa), cancellationToken: cancellationToken);
    }

    private static string FiltroPorId(long idEmpresa) => $"id_empresa=eq.{idEmpresa}";
}
