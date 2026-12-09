using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Shared.Exceptions;

namespace Backend.Tests.Aplicacao;

/// <summary>
/// Substituto do banco para testes de camada: obedece às mesmas assinaturas dos
/// repositórios reais, mas nunca abre conexão. Permite injetar a falha de escrita
/// que se quer observar.
/// </summary>
internal sealed class BancoFalso<TEntidade>(Func<TEntidade, long> obterId, Func<TEntidade, long, TEntidade> definirId)
{
    private readonly Dictionary<long, TEntidade> _linhas = [];

    private long _sequencia;

    public Exception? FalhaAoEscrever { get; set; }

    public IReadOnlyList<TEntidade> Linhas => [.. _linhas.Values];

    public TEntidade? this[long id] => _linhas.TryGetValue(id, out var linha) ? linha : default;

    public void Adicionar(TEntidade linha)
    {
        var id = obterId(linha);
        _linhas[id] = linha;
        _sequencia = Math.Max(_sequencia, id);
    }

    public TEntidade Inserir(TEntidade linha)
    {
        ValidarEscrita();

        var id = ++_sequencia;
        var gravada = definirId(linha, id);
        _linhas[id] = gravada;

        return gravada;
    }

    public TEntidade Atualizar(TEntidade linha)
    {
        ValidarEscrita();

        var id = obterId(linha);
        _linhas[id] = linha;

        return linha;
    }

    public bool Excluir(long id)
    {
        ValidarEscrita();

        return _linhas.Remove(id);
    }

    private void ValidarEscrita()
    {
        if (FalhaAoEscrever is not null)
        {
            throw FalhaAoEscrever;
        }
    }
}

internal sealed class RepositorioEmpresaFalso : IEmpresaRepository
{
    private readonly BancoFalso<Empresa> _banco = new(e => e.IdEmpresa, (e, id) => e with { IdEmpresa = id });

    public BancoFalso<Empresa> Banco => _banco;

    public Task<IReadOnlyList<Empresa>> ListarAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Linhas);

    public Task<Empresa?> ObterAsync(long idEmpresa, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco[idEmpresa]);

    public Task<Empresa> InserirAsync(Empresa empresa, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Inserir(empresa));

    public Task<Empresa> AtualizarAsync(Empresa empresa, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Atualizar(empresa));

    public Task<bool> ExcluirAsync(long idEmpresa, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Excluir(idEmpresa));
}

internal sealed class RepositorioTenantFalso : ITenantRepository
{
    private readonly BancoFalso<Tenant> _banco = new(t => t.IdTenant, (t, id) => t with { IdTenant = id });

    public BancoFalso<Tenant> Banco => _banco;

    public Task<IReadOnlyList<Tenant>> ListarAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Linhas);

    public Task<Tenant?> ObterAsync(long idTenant, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco[idTenant]);

    public Task<Tenant> InserirAsync(Tenant tenant, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Inserir(tenant));

    public Task<Tenant> AtualizarAsync(Tenant tenant, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Atualizar(tenant));

    public Task<bool> ExcluirAsync(long idTenant, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Excluir(idTenant));
}

internal sealed class RepositorioTenantClienteFalso : ITenantClienteRepository
{
    private readonly BancoFalso<TenantCliente> _banco = new(v => v.IdTenantCliente, (v, id) => v with { IdTenantCliente = id });

    public BancoFalso<TenantCliente> Banco => _banco;

    public Task<IReadOnlyList<TenantCliente>> ListarAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Linhas);

    public Task<TenantCliente?> ObterAsync(long idTenantCliente, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco[idTenantCliente]);

    public Task<TenantCliente> InserirAsync(TenantCliente tenantCliente, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Inserir(tenantCliente));

    public Task<TenantCliente> AtualizarAsync(TenantCliente tenantCliente, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Atualizar(tenantCliente));

    public Task<bool> ExcluirAsync(long idTenantCliente, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Excluir(idTenantCliente));
}

internal sealed class RepositorioUsuarioFalso : IUsuarioRepository
{
    private readonly BancoFalso<Usuario> _banco = new(u => u.IdUsuario, (u, id) => u with { IdUsuario = id });

    public BancoFalso<Usuario> Banco => _banco;

    public Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Linhas);

    public Task<Usuario?> ObterAsync(long idUsuario, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco[idUsuario]);

    public Task<Usuario> InserirAsync(Usuario usuario, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Inserir(usuario));

    public Task<Usuario> AtualizarAsync(Usuario usuario, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Atualizar(usuario));

    public Task<bool> ExcluirAsync(long idUsuario, CancellationToken cancellationToken = default)
        => Task.FromResult(_banco.Excluir(idUsuario));
}

internal static class FabricaDeEntidades
{
    internal static Empresa Empresa(long id = 1, string? cnpj = null) => new(
        IdEmpresa: id,
        RazaoSocial: "Empresa Antiga",
        NomeFantasia: "Antiga",
        Cnpj: cnpj,
        Email: "contato@antiga.com.br",
        Telefone: "1140028922",
        FlgAtivo: true,
        DtCriacao: new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.Zero),
        DtAtualizacao: new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.Zero));

    internal static TenantCliente Vinculo(long id = 1) => new(
        IdTenantCliente: id,
        IdTenant: 1,
        IdEmpresa: 2,
        FlgAtivo: true,
        DtCriacao: new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.Zero));

    internal static Usuario Usuario(long id = 1, string senhaHash = "hash-antigo") => new(
        IdUsuario: id,
        IdTenant: 1,
        IdEmpresa: 2,
        Nome: "Operador Antigo",
        Login: "operador",
        SenhaHash: senhaHash,
        Perfil: PerfilUsuario.Operador,
        FlgAtivo: true,
        DtUltimoLogin: null,
        DtCriacao: new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.Zero),
        DtAtualizacao: new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.Zero));

    /// <summary>Simula o erro que o Postgres devolve quando uma constraint é violada.</summary>
    internal static ConflitoIntegridadeException Violacao(string constraint, string mensagemTecnica)
        => new("Os dados enviados violam uma regra de integridade do banco de dados.", mensagemTecnica, constraint);

    /// <summary>Mesma forma que a infraestrutura marca uma violação de chave estrangeira.</summary>
    internal static ConflitoIntegridadeException ViolacaoDeVinculo(string constraint, string mensagemTecnica)
        => new("O registro referencia um dado inexistente ou ainda está em uso por outros registros.",
            mensagemTecnica, constraint, "CONFLITO_VINCULO");
}
