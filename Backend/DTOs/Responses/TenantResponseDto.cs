namespace Backend.Api.DTOs.Responses;

public sealed class TenantResponseDto
{
    public long IdTenant { get; init; }

    public long IdEmpresa { get; init; }

    public string? Bucket { get; init; }

    public bool FlgAtivo { get; init; }

    public DateTimeOffset DtCriacao { get; init; }
}
