namespace Backend.Shared.Exceptions;

/// <summary>
/// Falha de negócio/persistência com vocabulário estável para a camada HTTP.
/// DetalheTecnico é apenas para log; nunca deve ser serializado na resposta.
/// </summary>
public abstract class BackendException(
    string codigo,
    string mensagem,
    string? detalheTecnico = null,
    Exception? innerException = null) : Exception(mensagem, innerException)
{
    public string Codigo { get; } = codigo;

    public string? DetalheTecnico { get; } = detalheTecnico;
}
