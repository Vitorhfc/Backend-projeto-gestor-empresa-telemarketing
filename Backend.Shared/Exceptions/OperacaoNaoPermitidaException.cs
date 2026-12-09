namespace Backend.Shared.Exceptions;

/// <summary>Operação que a regra da entidade não permite expor (ex.: exclusão física de EMPRESA).</summary>
public sealed class OperacaoNaoPermitidaException(string mensagem, string? detalheTecnico = null)
    : BackendException("OPERACAO_NAO_PERMITIDA", mensagem, detalheTecnico);
