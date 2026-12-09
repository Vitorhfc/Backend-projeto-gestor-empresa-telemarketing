namespace Backend.Shared.Exceptions;

/// <summary>Regra de integridade do domínio violada antes de alcançar o banco.</summary>
public sealed class RegraDeDominioException(string mensagem, string? detalheTecnico = null)
    : BackendException("REGRA_DE_DOMINIO", mensagem, detalheTecnico);
