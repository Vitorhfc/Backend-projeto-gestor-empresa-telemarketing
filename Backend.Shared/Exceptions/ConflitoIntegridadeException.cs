namespace Backend.Shared.Exceptions;

/// <summary>
/// Violação de unicidade ou de chave estrangeira imposta pelo banco.
/// Restricao recebe o nome da constraint (ex.: ux_empresa_cnpj) para que a
/// camada de aplicação escolha a mensagem; nunca é exposta na resposta HTTP.
/// </summary>
public sealed class ConflitoIntegridadeException(
    string mensagem,
    string? detalheTecnico = null,
    string? restricao = null,
    string codigo = "CONFLITO_INTEGRIDADE")
    : BackendException(codigo, mensagem, detalheTecnico)
{
    public string? Restricao { get; } = restricao;
}
