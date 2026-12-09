namespace Backend.Shared.Exceptions;

public sealed class RegistroNaoEncontradoException(string entidade, object id)
    : BackendException("REGISTRO_NAO_ENCONTRADO", $"Nenhum {entidade} encontrado para o identificador informado.")
{
    public object Id { get; } = id;
}
