using System.Net;
using Backend.Domain.Entities;
using Backend.Infrastructure.Repositories;
using Backend.Infrastructure.Supabase;
using Backend.Shared.Exceptions;
using Backend.Tests.Infraestrutura;

namespace Backend.Tests.Integracao;

/// <summary>
/// Testes da tradução entidade ↔ Data API usando o handler falso: nenhuma requisição
/// sai da máquina e nenhuma credencial real é necessária.
/// </summary>
public class RepositorioSupabaseTests
{
    private const string EmpresaJson =
        """[{"id_empresa":7,"razao_social":"Acme","nome_fantasia":"Á","cnpj":"12345678901234","email":"a@a.com","telefone":"11 4000","flg_ativo":true,"dt_criacao":"2026-01-10T12:00:00+00:00","dt_atualizacao":"2026-02-11T13:14:15+00:00"}]""";

    [Fact]
    public async Task Empresa_ListarAsync_PedeSomenteAsColunasDoEsquemaComOrdemEstavel()
    {
        var (repositorio, manipulador) = CriarEmpresa();
        manipulador.ResponderJson(EmpresaJson);

        var empresas = await repositorio.ListarAsync();

        Assert.EndsWith(
            "empresa?select=id_empresa,razao_social,nome_fantasia,cnpj,email,telefone,flg_ativo,dt_criacao,dt_atualizacao&order=id_empresa.asc",
            Assert.Single(manipulador.Requisicoes).Url);

        var empresa = Assert.Single(empresas);
        Assert.Equal(7, empresa.IdEmpresa);
        Assert.Equal(new DateTimeOffset(2026, 2, 11, 13, 14, 15, TimeSpan.Zero), empresa.DtAtualizacao);
    }

    [Fact]
    public async Task Empresa_ObterAsync_FiltraPelaChavePrimaria()
    {
        var (repositorio, manipulador) = CriarEmpresa();
        manipulador.ResponderJson(EmpresaJson);

        await repositorio.ObterAsync(7);

        Assert.Contains("id_empresa=eq.7", Assert.Single(manipulador.Requisicoes).Url);
    }

    [Fact]
    public async Task Empresa_InserirAsync_NaoEnviaIdentidadeNemTimestamps()
    {
        var (repositorio, manipulador) = CriarEmpresa();
        manipulador.Responder(HttpStatusCode.Created, EmpresaJson);

        await repositorio.InserirAsync(NovaEmpresa());

        var corpo = Assert.Single(manipulador.Requisicoes).Corpo!;

        Assert.DoesNotContain("id_empresa", corpo, StringComparison.Ordinal);
        Assert.DoesNotContain("dt_criacao", corpo, StringComparison.Ordinal);
        Assert.DoesNotContain("dt_atualizacao", corpo, StringComparison.Ordinal);
        Assert.Contains("\"razao_social\":\"Acme\"", corpo, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Empresa_AtualizarAsync_MarcaOHorarioDeEdicaoEUsaPatch()
    {
        var (repositorio, manipulador) = CriarEmpresa();
        manipulador.ResponderJson(EmpresaJson);

        await repositorio.AtualizarAsync(NovaEmpresa() with { IdEmpresa = 7, DtAtualizacao = new DateTimeOffset(2026, 3, 1, 8, 0, 0, TimeSpan.Zero) });

        var requisicao = Assert.Single(manipulador.Requisicoes);

        Assert.Equal("PATCH", requisicao.Metodo);
        Assert.Contains("id_empresa=eq.7", requisicao.Url);
        Assert.Contains("\"dt_atualizacao\":\"2026-03-01T08:00:00+00:00\"", requisicao.Corpo!);
    }

    [Fact]
    public async Task Empresa_AtualizarAsync_SemLinhaDevolvida_ReclamaDeRegistroInexistente()
    {
        var (repositorio, manipulador) = CriarEmpresa();
        manipulador.ResponderJson("[]");

        await Assert.ThrowsAsync<RegistroNaoEncontradoException>(() => repositorio.AtualizarAsync(NovaEmpresa() with { IdEmpresa = 7 }));
    }

    [Fact]
    public async Task Tenant_UsaATabelaDoEsquemaEONomeDaColunaDeEmpresa()
    {
        var (repositorio, manipulador) = CriarTenant();
        manipulador.Responder(HttpStatusCode.Created,
            """[{"id_tenant":3,"id_empresa":8,"bucket":"bucket-3","flg_ativo":true,"dt_criacao":"2026-01-10T12:00:00+00:00"}]""");

        var gravado = await repositorio.InserirAsync(new Tenant(0, 8, "bucket-3", true, DateTimeOffset.UtcNow));

        var requisicao = Assert.Single(manipulador.Requisicoes);

        Assert.Contains("/tenant?select=id_tenant,id_empresa,bucket,flg_ativo,dt_criacao", requisicao.Url);
        Assert.Equal("""{"id_empresa":8,"bucket":"bucket-3","flg_ativo":true}""", requisicao.Corpo!);
        Assert.Equal(3, gravado.IdTenant);
    }

    [Fact]
    public async Task TenantCliente_ApontaParaTenantClientesEOMparDeChaves()
    {
        var (repositorio, manipulador) = CriarTenantCliente();
        manipulador.Responder(HttpStatusCode.Created,
            """[{"id_tenant_cliente":5,"id_tenant":1,"id_empresa":2,"flg_ativo":true,"dt_criacao":"2026-01-10T12:00:00+00:00"}]""");

        await repositorio.InserirAsync(new TenantCliente(0, 1, 2, true, DateTimeOffset.UtcNow));

        var requisicao = Assert.Single(manipulador.Requisicoes);

        Assert.Contains("tenant_clientes?", requisicao.Url);
        Assert.Equal("""{"id_tenant":1,"id_empresa":2,"flg_ativo":true}""", requisicao.Corpo!);
    }

    [Fact]
    public async Task TenantCliente_ExcluirAsync_UsaAChaveDoProprioVinculo()
    {
        var (repositorio, manipulador) = CriarTenantCliente();
        manipulador.ResponderJson("""[{"id_tenant_cliente":5}]""");

        Assert.True(await repositorio.ExcluirAsync(5));

        var requisicao = Assert.Single(manipulador.Requisicoes);
        Assert.Equal("DELETE", requisicao.Metodo);
        Assert.Contains("id_tenant_cliente=eq.5", requisicao.Url);
    }

    [Fact]
    public async Task Usuario_InserirAsync_EnviaOHArmazenadoENaoAIdentidade()
    {
        var (repositorio, manipulador) = CriarUsuario();
        manipulador.Responder(HttpStatusCode.Created,
            """[{"id_usuario":9,"id_tenant":1,"id_empresa":2,"nome":"João","login":"joao","senha_hash":"$2a$11$abc","perfil":"OPERADOR","flg_ativo":true,"dt_ultimo_login":null,"dt_criacao":"2026-01-10T12:00:00+00:00","dt_atualizacao":"2026-01-10T12:00:00+00:00"}]""");

        var gravado = await repositorio.InserirAsync(new Usuario(
            IdUsuario: 0, IdTenant: 1, IdEmpresa: 2, Nome: "João", Login: "joao",
            SenhaHash: "$2a$11$abc", Perfil: "OPERADOR", FlgAtivo: true, DtUltimoLogin: null,
            DtCriacao: DateTimeOffset.UtcNow, DtAtualizacao: DateTimeOffset.UtcNow));

        var corpo = Assert.Single(manipulador.Requisicoes).Corpo!;

        Assert.Contains("\"senha_hash\":\"$2a$11$abc\"", corpo, StringComparison.Ordinal);
        Assert.DoesNotContain("\"id_usuario\"", corpo, StringComparison.Ordinal);
        Assert.Null(gravado.DtUltimoLogin);
    }

    [Fact]
    public async Task Usuario_ExcluirAsync_FiltraPelaChaveDoUsuario()
    {
        var (repositorio, manipulador) = CriarUsuario();
        manipulador.ResponderJson("[]");

        Assert.False(await repositorio.ExcluirAsync(9));

        Assert.Contains("/usuarios?id_usuario=eq.9", Assert.Single(manipulador.Requisicoes).Url);
    }

    private static (EmpresaRepository Repositorio, ManipuladorHttpFalso Manipulador) CriarEmpresa()
        => Criar(cliente => new EmpresaRepository(cliente));

    private static (TenantRepository Repositorio, ManipuladorHttpFalso Manipulador) CriarTenant()
        => Criar(cliente => new TenantRepository(cliente));

    private static (TenantClienteRepository Repositorio, ManipuladorHttpFalso Manipulador) CriarTenantCliente()
        => Criar(cliente => new TenantClienteRepository(cliente));

    private static (UsuarioRepository Repositorio, ManipuladorHttpFalso Manipulador) CriarUsuario()
        => Criar(cliente => new UsuarioRepository(cliente));

    private static (TRepositorio, ManipuladorHttpFalso) Criar<TRepositorio>(
        Func<SupabaseRestClient, TRepositorio> criarRepositorio)
    {
        var manipulador = new ManipuladorHttpFalso();
        var http = new HttpClient(manipulador) { BaseAddress = new Uri("https://supabase.local/rest/v1/") };
        http.DefaultRequestHeaders.Add("apikey", "chave-falsa-de-teste");

        return (criarRepositorio(new SupabaseRestClient(http)), manipulador);
    }

    private static Empresa NovaEmpresa() => new(
        IdEmpresa: 0,
        RazaoSocial: "Acme",
        NomeFantasia: "Á",
        Cnpj: "12345678901234",
        Email: "a@a.com",
        Telefone: "11 4000",
        FlgAtivo: true,
        DtCriacao: DateTimeOffset.UtcNow,
        DtAtualizacao: DateTimeOffset.UtcNow);
}
