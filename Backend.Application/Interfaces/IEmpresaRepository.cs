using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface IEmpresaRepository
{
    Task<IReadOnlyList<Empresa>> ListarAsync(CancellationToken cancellationToken = default);

    Task<Empresa?> ObterAsync(long idEmpresa, CancellationToken cancellationToken = default);

    Task<Empresa> InserirAsync(Empresa empresa, CancellationToken cancellationToken = default);

    Task<Empresa> AtualizarAsync(Empresa empresa, CancellationToken cancellationToken = default);

    Task<bool> ExcluirAsync(long idEmpresa, CancellationToken cancellationToken = default);
}
