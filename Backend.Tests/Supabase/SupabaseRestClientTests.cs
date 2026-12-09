using System.Net;
using System.Text.Json.Serialization;
using Backend.Infrastructure.Supabase;
using Backend.Shared.Exceptions;
using Backend.Tests.Infraestrutura;

namespace Backend.Tests.Supabase;

public class SupabaseRestClientTests
{
    private const string Tabela = "empresa";

    private const string Colunas = "id_empresa,razao_social";

    private const string RegistroVinculado = """[{"id_empresa":7,"razao_social":"Acme"}]""";

    [Fact]
    public async Task ListarAsync_MontaConsultaComSelectEOrdem()
    {
        var (cliente, manipulador) = CriarCliente();
        manipulador.ResponderJson(RegistroVinculado);

        var itens = await cliente.ListarAsync<EmpresaJson>(Tabela, Colunas, ordem: "id_empresa.asc");

        Assert.Equal(7, Assert.Single(itens).Id);
        var requisicao = Assert.Single(manipulador.Requisicoes);
        Assert.Equal("GET", requisicao.Metodo);
        Assert.EndsWith($"{Tabela}?select={Colunas}&order=id_empresa.asc", requisicao.Url);
    }

    [Fact]
    public async Task PrimeiroAsync_RetornaNuloQuandoNaoExisteLinha()
    {
        var (cliente, manipulador) = CriarCliente();
        manipulador.ResponderJson("[]");

        Assert.Null(await cliente.PrimeiroAsync<EmpresaJson>(Tabela, Colunas, "id_empresa=eq.99"));
        Assert.Contains("id_empresa=eq.99", Assert.Single(manipulador.Requisicoes).Url);
    }

    [Fact]
    public async Task InserirAsync_EnviaSomenteColunasInformadasComRepresentacaoEstrita()
    {
        var (cliente, manipulador) = CriarCliente();
        manipulador.Responder(HttpStatusCode.Created, RegistroVinculado);

        var inserido = await cliente.InserirAsync<EmpresaJson>(
            Tabela,
            Colunas,
            new Dictionary<string, object?> { ["razao_social"] = "Acme" });

        Assert.Equal(7, inserido.Id);
        var requisicao = Assert.Single(manipulador.Requisicoes);
        Assert.Equal("POST", requisicao.Metodo);
        Assert.Equal("return=representation, handling=strict", requisicao.Prefer);
        Assert.Equal("""{"razao_social":"Acme"}""", requisicao.Corpo);
        Assert.Equal("chave-de-teste", requisicao.ChaveDeAcesso);
    }

    [Fact]
    public async Task Escrita_ViolacaoDeUnicidadeViraConflitoComNomeDaConstraint()
    {
        var (cliente, manipulador) = CriarCliente();
        manipulador.ResponderErro(
            HttpStatusCode.Conflict,
            "23505",
            @"duplicate key value violates unique constraint ""ux_empresa_cnpj""");

        var ex = await Assert.ThrowsAsync<ConflitoIntegridadeException>(() =>
            cliente.AtualizarAsync<EmpresaJson>(Tabela, Colunas, "id_empresa=eq.7",
                new Dictionary<string, object?> { ["cnpj"] = "12345678901234" }));

        Assert.Equal("ux_empresa_cnpj", ex.Restricao);
        Assert.Equal("CONFLITO_INTEGRIDADE", ex.Codigo);
        Assert.DoesNotContain("duplicate key", ex.Message);
    }

    [Fact]
    public async Task Escrita_ChaveEstrangeiraViraConflitoDeVinculo()
    {
        var (cliente, manipulador) = CriarCliente();
        manipulador.ResponderErro(
            HttpStatusCode.Conflict,
            "23503",
            @"violates foreign key constraint ""fk_tenant_empresa""");

        var ex = await Assert.ThrowsAsync<ConflitoIntegridadeException>(() =>
            cliente.AtualizarAsync<EmpresaJson>(Tabela, Colunas, "id_empresa=eq.7",
                new Dictionary<string, object?> { ["razao_social"] = "Acme" }));

        Assert.Equal("CONFLITO_VINCULO", ex.Codigo);
        Assert.Equal("fk_tenant_empresa", ex.Restricao);
    }

    [Fact]
    public async Task Escrita_RestricaoCheckViraRegraDeDominio()
    {
        var (cliente, manipulador) = CriarCliente();
        manipulador.ResponderErro(HttpStatusCode.BadRequest, "23514", "new row violates check constraint");

        await Assert.ThrowsAsync<RegraDeDominioException>(() =>
            cliente.AtualizarAsync<EmpresaJson>(Tabela, Colunas, "id_empresa=eq.7",
                new Dictionary<string, object?> { ["cnpj"] = "1" }));
    }

    [Fact]
    public async Task CredencialRecusadaViraDependenciaIndisponivelSemRevelarAChave()
    {
        var (cliente, manipulador) = CriarCliente();
        manipulador.ResponderErro(HttpStatusCode.Forbidden, "42501", "permission denied");

        var ex = await Assert.ThrowsAsync<DependenciaIndisponivelException>(() => cliente.ListarAsync<EmpresaJson>(Tabela, Colunas));

        Assert.DoesNotContain("chave-de-teste", ex.Message);
        Assert.Equal("DEPENDENCIA_INDISPONIVEL", ex.Codigo);
    }

    [Fact]
    public async Task FalhaDeRedeViraDependenciaIndisponivel()
    {
        var (cliente, manipulador) = CriarCliente();
        manipulador.Lancar = new HttpRequestException("conexão recusada");

        var ex = await Assert.ThrowsAsync<DependenciaIndisponivelException>(() => cliente.ListarAsync<EmpresaJson>(Tabela, Colunas));

        Assert.Equal("DEPENDENCIA_INDISPONIVEL", ex.Codigo);
    }

    [Fact]
    public async Task SemConfiguracao_NaoEnviaRequisicaoEReclamaEmTermosSeguros()
    {
        var manipulador = new ManipuladorHttpFalso();
        var semConfiguracao = new SupabaseRestClient(new HttpClient(manipulador));

        var ex = await Assert.ThrowsAsync<DependenciaIndisponivelException>(() => semConfiguracao.ListarAsync<EmpresaJson>(Tabela, Colunas));

        Assert.Contains("SUPABASE_SERVER_KEY", ex.DetalheTecnico);
        Assert.Empty(manipulador.Requisicoes);
    }

    [Fact]
    public async Task ExcluirAsync_SoConfirmaQuandoOUmaLinhaFoiRemovida()
    {
        var (comLinha, manipuladorComLinha) = CriarCliente();
        var (semLinha, _) = CriarCliente();
        manipuladorComLinha.Responder(HttpStatusCode.OK, RegistroVinculado);

        Assert.True(await comLinha.ExcluirAsync(Tabela, "id_empresa=eq.7"));
        Assert.False(await semLinha.ExcluirAsync(Tabela, "id_empresa=eq.8"));
        Assert.Equal("DELETE", Assert.Single(manipuladorComLinha.Requisicoes).Metodo);
    }

    private static (SupabaseRestClient Cliente, ManipuladorHttpFalso Manipulador) CriarCliente()
    {
        var manipulador = new ManipuladorHttpFalso();
        var http = new HttpClient(manipulador) { BaseAddress = new Uri("http://localhost/rest/v1/") };
        http.DefaultRequestHeaders.Add("apikey", "chave-de-teste");

        return (new SupabaseRestClient(http), manipulador);
    }

    private sealed class EmpresaJson
    {
        [JsonPropertyName("id_empresa")]
        public long Id { get; set; }
    }
}
