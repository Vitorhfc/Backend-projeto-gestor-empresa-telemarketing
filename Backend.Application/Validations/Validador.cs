using Backend.Shared.Exceptions;

namespace Backend.Application.Validations;

internal static class Validador
{
    public static void Obrigatorio(string? valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new RegraDeDominioException($"O campo {campo} é obrigatório.");
        }
    }

    public static void TamanhoMaximo(string? valor, int maximo, string campo)
    {
        if (valor?.Length > maximo)
        {
            throw new RegraDeDominioException($"O campo {campo} admite no máximo {maximo} caracteres.");
        }
    }

    public static void Condicao(bool condicaoValida, string mensagem)
    {
        if (!condicaoValida)
        {
            throw new RegraDeDominioException(mensagem);
        }
    }
}
