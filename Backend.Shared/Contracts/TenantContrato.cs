namespace Backend.Shared.Contracts;

public sealed record TenantContrato(
    long IdTenant,
    long IdEmpresa,
    string? Bucket,
    bool FlgAtivo,
    DateTimeOffset DtCriacao);
