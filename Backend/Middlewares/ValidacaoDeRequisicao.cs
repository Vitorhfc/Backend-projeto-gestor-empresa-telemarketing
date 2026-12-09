using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Backend.Api.Middlewares;

/// <summary>
/// Faz a validação automática de modelo responder com o mesmo envelope do middleware.
/// O corpo recebido nunca é ecoado; falha de formato vira mensagem genérica por campo.
/// </summary>
internal static class ValidacaoDeRequisicao
{
    public static IServiceCollection ConfigurarRespostasDeErro(this IServiceCollection services)
        => services.Configure<ApiBehaviorOptions>(opcoes =>
            opcoes.InvalidModelStateResponseFactory = contexto =>
                new ObjectResult(new RespostaErro(
                    "REGRA_DE_DOMINIO",
                    PrimeiraMensagem(contexto.ModelState),
                    contexto.HttpContext.TraceIdentifier))
                {
                    StatusCode = StatusCodes.Status400BadRequest
                });

    private static string PrimeiraMensagem(ModelStateDictionary modelState)
    {
        foreach (var entrada in modelState.Where(e => e.Value?.ValidationState == ModelValidationState.Invalid))
        {
            var campo = entrada.Key;

            foreach (var erro in entrada.Value!.Errors)
            {
                // A string "request" é o nome do parâmetro do corpo: o JSON inteiro não bindingou.
                if (campo.Length == 0 || campo.Equals("request", StringComparison.OrdinalIgnoreCase))
                {
                    return "A requisição não contém o corpo JSON esperado.";
                }

                if (erro.Exception is not null)
                {
                    return $"O campo {campo} foi enviado em formato inesperado.";
                }

                if (!string.IsNullOrWhiteSpace(erro.ErrorMessage))
                {
                    return erro.ErrorMessage;
                }
            }
        }

        return "A requisição não contém os dados esperados.";
    }
}
