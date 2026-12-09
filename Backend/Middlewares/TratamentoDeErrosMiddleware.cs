using System.Net.Mime;
using System.Text.Json;
using Backend.Shared.Exceptions;

namespace Backend.Api.Middlewares;

/// <summary>
/// Converte as exceções da aplicação em respostas HTTP estáveis.
/// Apenas código e mensagem seguros são serializados; DetalheTecnico vai para o log.
/// </summary>
public sealed class TratamentoDeErrosMiddleware(
    RequestDelegate proximaAcao,
    ILogger<TratamentoDeErrosMiddleware> logger)
{
    private static readonly JsonSerializerOptions OpcoesResposta = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await proximaAcao(contexto);
        }
        catch (BackendException ex) when (!contexto.Response.HasStarted)
        {
            Logar(contexto, ex);
            await ResponderAsync(contexto, MapearStatus(ex), ex.Codigo, ex.Message);
        }
        catch (Exception ex) when (!contexto.Response.HasStarted)
        {
            logger.LogError(ex, "Falha não tratada na requisição {CorrelacaoId}.", contexto.TraceIdentifier);
            await ResponderAsync(contexto, StatusCodes.Status500InternalServerError, "ERRO_INTERNO",
                "Não foi possível processar a solicitação.");
        }
    }

    private void Logar(HttpContext contexto, BackendException ex)
    {
        var status = MapearStatus(ex);

        if (status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError("Falha de dependência ({Codigo}) na requisição {CorrelacaoId}: {Detalhe}",
                ex.Codigo, contexto.TraceIdentifier, ex.DetalheTecnico);
            return;
        }

        logger.LogWarning("Requisição {CorrelacaoId} rejeitada ({Codigo}): {Detalhe}",
            contexto.TraceIdentifier, ex.Codigo, ex.DetalheTecnico);
    }

    private static int MapearStatus(BackendException ex) => ex switch
    {
        RegistroNaoEncontradoException => StatusCodes.Status404NotFound,
        ConflitoIntegridadeException => StatusCodes.Status409Conflict,
        OperacaoNaoPermitidaException => StatusCodes.Status409Conflict,
        RegraDeDominioException => StatusCodes.Status400BadRequest,
        DependenciaIndisponivelException => StatusCodes.Status503ServiceUnavailable,
        _ => StatusCodes.Status500InternalServerError
    };

    private static async Task ResponderAsync(HttpContext contexto, int status, string codigo, string mensagem)
    {
        contexto.Response.StatusCode = status;
        contexto.Response.ContentType = MediaTypeNames.Application.Json;

        await contexto.Response.WriteAsJsonAsync(
            new RespostaErro(codigo, mensagem, contexto.TraceIdentifier),
            OpcoesResposta,
            contexto.RequestAborted);
    }
}

/// <summary>Envelope único de erro da API: código estável, mensagem segura e id de correlação.</summary>
internal sealed record RespostaErro(string Codigo, string Mensagem, string CorrelacaoId);
