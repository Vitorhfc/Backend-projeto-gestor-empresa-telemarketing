namespace Backend.Shared.Contracts;

public interface IUsuarioService
{
    Task<IReadOnlyList<UsuarioContrato>> ListarAsync(CancellationToken cancellationToken = default);

    Task<UsuarioContrato> ObterAsync(long idUsuario, CancellationToken cancellationToken = default);

    Task<UsuarioContrato> CriarAsync(UsuarioEntradaContrato entrada, CancellationToken cancellationToken = default);

    Task<UsuarioContrato> AtualizarAsync(long idUsuario, UsuarioEntradaContrato entrada, CancellationToken cancellationToken = default);

    Task ExcluirAsync(long idUsuario, CancellationToken cancellationToken = default);
}
