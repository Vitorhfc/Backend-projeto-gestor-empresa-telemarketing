namespace Backend.Domain.Entities;

public sealed record Tenant(
    long IdTenant,
    long IdEmpresa,
    string? Bucket,
    bool FlgAtivo,
    DateTimeOffset DtCriacao)
{
    public const int TamanhoMaximoBucket = 100;
}
