using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface ITenantClienteRepository
{
    Task<IReadOnlyList<TenantCliente>> ListarAsync(CancellationToken cancellationToken = default);

    Task<TenantCliente?> ObterAsync(long idTenantCliente, CancellationToken cancellationToken = default);

    Task<TenantCliente> InserirAsync(TenantCliente tenantCliente, CancellationToken cancellationToken = default);

    Task<TenantCliente> AtualizarAsync(TenantCliente tenantCliente, CancellationToken cancellationToken = default);

    Task<bool> ExcluirAsync(long idTenantCliente, CancellationToken cancellationToken = default);
}
