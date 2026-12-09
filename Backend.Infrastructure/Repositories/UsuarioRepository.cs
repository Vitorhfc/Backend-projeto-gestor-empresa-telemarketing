using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Registros;
using Backend.Infrastructure.Supabase;
using Backend.Shared.Exceptions;

namespace Backend.Infrastructure.Repositories;

public sealed class UsuarioRepository(SupabaseRestClient cliente) : IUsuarioRepository
{
    private const string Tabela = "usuarios";

    private const string Colunas = "id_usuario,id_tenant,id_empresa,nome,login,senha_hash,perfil,flg_ativo,dt_ultimo_login,dt_criacao,dt_atualizacao";

    public async Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var registros = await cliente.ListarAsync<UsuarioRegistro>(Tabela, Colunas, ordem: "id_usuario.asc", cancellationToken: cancellationToken);

        return [.. registros.Select(registro => registro.ParaEntidade())];
    }

    public async Task<Usuario?> ObterAsync(long idUsuario, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.PrimeiroAsync<UsuarioRegistro>(Tabela, Colunas, FiltroPorId(idUsuario), cancellationToken: cancellationToken);

        return registro?.ParaEntidade();
    }

    public async Task<Usuario> InserirAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.InserirAsync<UsuarioRegistro>(
            Tabela,
            Colunas,
            new Dictionary<string, object?>
            {
                ["id_tenant"] = usuario.IdTenant,
                ["id_empresa"] = usuario.IdEmpresa,
                ["nome"] = usuario.Nome,
                ["login"] = usuario.Login,
                ["senha_hash"] = usuario.SenhaHash,
                ["perfil"] = usuario.Perfil,
                ["flg_ativo"] = usuario.FlgAtivo
            },
            cancellationToken: cancellationToken);

        return registro.ParaEntidade();
    }

    public async Task<Usuario> AtualizarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        var registro = await cliente.AtualizarAsync<UsuarioRegistro>(
            Tabela,
            Colunas,
            FiltroPorId(usuario.IdUsuario),
            new Dictionary<string, object?>
            {
                ["id_tenant"] = usuario.IdTenant,
                ["id_empresa"] = usuario.IdEmpresa,
                ["nome"] = usuario.Nome,
                ["login"] = usuario.Login,
                ["senha_hash"] = usuario.SenhaHash,
                ["perfil"] = usuario.Perfil,
                ["flg_ativo"] = usuario.FlgAtivo,
                ["dt_atualizacao"] = usuario.DtAtualizacao
            },
            cancellationToken: cancellationToken);

        return registro?.ParaEntidade() ?? throw new RegistroNaoEncontradoException("usuário", usuario.IdUsuario);
    }

    public Task<bool> ExcluirAsync(long idUsuario, CancellationToken cancellationToken = default)
    {
        return cliente.ExcluirAsync(Tabela, FiltroPorId(idUsuario), cancellationToken: cancellationToken);
    }

    private static string FiltroPorId(long idUsuario) => $"id_usuario=eq.{idUsuario}";
}
