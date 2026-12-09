using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken cancellationToken = default);

    Task<Usuario?> ObterAsync(long idUsuario, CancellationToken cancellationToken = default);

    Task<Usuario> InserirAsync(Usuario usuario, CancellationToken cancellationToken = default);

    Task<Usuario> AtualizarAsync(Usuario usuario, CancellationToken cancellationToken = default);

    Task<bool> ExcluirAsync(long idUsuario, CancellationToken cancellationToken = default);
}
