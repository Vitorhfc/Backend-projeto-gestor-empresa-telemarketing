using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface ITenantRepository
{
    Task<IReadOnlyList<Tenant>> ListarAsync(CancellationToken cancellationToken = default);

    Task<Tenant?> ObterAsync(long idTenant, CancellationToken cancellationToken = default);

    Task<Tenant> InserirAsync(Tenant tenant, CancellationToken cancellationToken = default);

    Task<Tenant> AtualizarAsync(Tenant tenant, CancellationToken cancellationToken = default);

    Task<bool> ExcluirAsync(long idTenant, CancellationToken cancellationToken = default);
}
