namespace Backend.Shared.Exceptions;

/// <summary>Configuração ausente ou falha de comunicação/indisponibilidade do provedor de dados.</summary>
public sealed class DependenciaIndisponivelException(string mensagem, string? detalheTecnico = null, Exception? innerException = null)
    : BackendException("DEPENDENCIA_INDISPONIVEL", mensagem, detalheTecnico, innerException);
