namespace Backend.Shared.Contracts;

public sealed record TenantClienteContrato(
    long IdTenantCliente,
    long IdTenant,
    long IdEmpresa,
    bool FlgAtivo,
    DateTimeOffset DtCriacao);
