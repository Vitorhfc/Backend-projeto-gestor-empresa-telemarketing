namespace Backend.Shared.Contracts;

public interface ITenantService
{
    Task<IReadOnlyList<TenantContrato>> ListarAsync(CancellationToken cancellationToken = default);

    Task<TenantContrato> ObterAsync(long idTenant, CancellationToken cancellationToken = default);

    Task<TenantContrato> CriarAsync(TenantEntradaContrato entrada, CancellationToken cancellationToken = default);

    Task<TenantContrato> AtualizarAsync(long idTenant, TenantEntradaContrato entrada, CancellationToken cancellationToken = default);

    Task ExcluirAsync(long idTenant, CancellationToken cancellationToken = default);
}
