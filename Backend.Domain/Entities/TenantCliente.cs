namespace Backend.Domain.Entities;

public sealed record TenantCliente(
    long IdTenantCliente,
    long IdTenant,
    long IdEmpresa,
    bool FlgAtivo,
    DateTimeOffset DtCriacao);
