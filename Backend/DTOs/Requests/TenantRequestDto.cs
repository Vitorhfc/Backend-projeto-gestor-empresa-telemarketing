namespace Backend.Api.DTOs.Requests;

/// <summary>Formato da requisição. As regras de integridade vivem na camada Application.</summary>
public sealed class TenantRequestDto
{
    public long IdEmpresa { get; set; }

    public string? Bucket { get; set; }

    public bool FlgAtivo { get; set; } = true;
}
