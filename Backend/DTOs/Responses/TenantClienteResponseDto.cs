namespace Backend.Api.DTOs.Responses;

public sealed class TenantClienteResponseDto
{
    public long IdTenantCliente { get; init; }

    public long IdTenant { get; init; }

    public long IdEmpresa { get; init; }

    public bool FlgAtivo { get; init; }

    public DateTimeOffset DtCriacao { get; init; }
}
