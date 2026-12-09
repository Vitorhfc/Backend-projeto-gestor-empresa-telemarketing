using System.Net;
using System.Text.Json;
using Backend.Api.Middlewares;
using Backend.Shared.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Backend.Tests.Api;

/// <summary>
/// O middleware é a única fronteira entre as exceções internas e o HTTP:
/// aqui se verifica o status de cada falha e que nada técnico vaza na resposta.
/// </summary>
public class TratamentoDeErrosMiddlewareTests
{
    private static readonly JsonSerializerOptions LeituraWeb = new(JsonSerializerDefaults.Web);

    public static TheoryData<BackendException, string, int> FalhasConhecidas { get; } = new()
    {
        { new RegistroNaoEncontradoException("empresa", 7), "REGISTRO_NAO_ENCONTRADO", (int)HttpStatusCode.NotFound },
        { new ConflitoIntegridadeException("conflito", "detalhe técnico", "ux_empresa_cnpj"), "CONFLITO_INTEGRIDADE", (int)HttpStatusCode.Conflict },
        { new OperacaoNaoPermitidaException("não permitido", "detalhe técnico"), "OPERACAO_NAO_PERMITIDA", (int)HttpStatusCode.Conflict },
        { new RegraDeDominioException("regra violada", "detalhe técnico"), "REGRA_DE_DOMINIO", (int)HttpStatusCode.BadRequest },
        { new DependenciaIndisponivelException("banco indisponível", "detalhe técnico"), "DEPENDENCIA_INDISPONIVEL", (int)HttpStatusCode.ServiceUnavailable },
    };

    [Theory]
    [MemberData(nameof(FalhasConhecidas))]
    public async Task CadaFalhaConhecidaViraUmStatusEUMCodigoEstavel(BackendException excecao, string codigoEsperado, int statusEsperado)
    {
        var resposta = await ExecutarAsync(excecao);

        Assert.Equal(statusEsperado, resposta.Status);
        Assert.Equal(codigoEsperado, resposta.Codigo);
    }

    [Fact]
    public async Task DetalheTecnicoNuncaApareceNaResposta()
    {
        var excecao = new ConflitoIntegridadeException(
            "O CNPJ já está cadastrado em outra empresa.",
            "409 Conflict: duplicate key value violates unique constraint \"ux_empresa_cnpj\"",
            "ux_empresa_cnpj");

        var resposta = await ExecutarAsync(excecao);

        Assert.Equal(StatusCodes.Status409Conflict, resposta.Status);
        Assert.Equal("O CNPJ já está cadastrado em outra empresa.", resposta.Mensagem);
        Assert.DoesNotContain("duplicate key", resposta.Json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ux_empresa_cnpj", resposta.Json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CredencialDoSupabaseNaoEFEchoNaResposta()
    {
        var excecao = new DependenciaIndisponivelException(
            "O provedor de dados recusou a credencial informada.",
            "401 Unauthorized: apikey token-falso-que-nao-pode-aparecer");

        var resposta = await ExecutarAsync(excecao);

        Assert.DoesNotContain("apikey", resposta.Json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("token-falso", resposta.Json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task FalhaNaoPrevistaViraErroGenericoSemVazarOTipoInterno()
    {
        var resposta = await ExecutarAsync(new InvalidOperationException("detalhe interno da consulta"));

        Assert.Equal(StatusCodes.Status500InternalServerError, resposta.Status);
        Assert.Equal("ERRO_INTERNO", resposta.Codigo);
        Assert.DoesNotContain("InvalidOperationException", resposta.Json, StringComparison.Ordinal);
        Assert.DoesNotContain("detalhe interno", resposta.Json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TodaRespostaDeErroTrazUmIdentificadorDeCorrelacao()
    {
        var resposta = await ExecutarAsync(new RegraDeDominioException("regra violada"));

        Assert.False(string.IsNullOrWhiteSpace(resposta.CorrelacaoId));
    }

    private static async Task<RespostaDeErro> ExecutarAsync(Exception excecao)
    {
        var contexto = new DefaultHttpContext();
        var memoria = new MemoryStream();
        contexto.Response.Body = memoria;
        contexto.TraceIdentifier = "correlacao-0001";

        var middleware = new TratamentoDeErrosMiddleware(
            _ => throw excecao,
            NullLogger<TratamentoDeErrosMiddleware>.Instance);

        await middleware.InvokeAsync(contexto);

        memoria.Position = 0;
        var json = await new StreamReader(memoria).ReadToEndAsync();
        var corpo = JsonSerializer.Deserialize<CorpoDeErro>(json, LeituraWeb)!;

        return new RespostaDeErro(contexto.Response.StatusCode, json, corpo.Codigo, corpo.Mensagem, corpo.CorrelacaoId);
    }

    private sealed record CorpoDeErro(string Codigo, string Mensagem, string CorrelacaoId);

    private sealed record RespostaDeErro(int Status, string Json, string Codigo, string Mensagem, string CorrelacaoId);
}
