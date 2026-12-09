namespace Backend.Shared.Contracts;

public interface ITenantClienteService
{
    Task<IReadOnlyList<TenantClienteContrato>> ListarAsync(CancellationToken cancellationToken = default);

    Task<TenantClienteContrato> ObterAsync(long idTenantCliente, CancellationToken cancellationToken = default);

    Task<TenantClienteContrato> CriarAsync(TenantClienteEntradaContrato entrada, CancellationToken cancellationToken = default);

    Task<TenantClienteContrato> AtualizarAsync(long idTenantCliente, TenantClienteEntradaContrato entrada, CancellationToken cancellationToken = default);

    Task ExcluirAsync(long idTenantCliente, CancellationToken cancellationToken = default);
}
