using System.Text.Json.Serialization;
using Backend.Domain.Entities;

namespace Backend.Infrastructure.Registros;

internal sealed class TenantRegistro
{
    [JsonPropertyName("id_tenant")]
    public long IdTenant { get; set; }

    [JsonPropertyName("id_empresa")]
    public long IdEmpresa { get; set; }

    [JsonPropertyName("bucket")]
    public string? Bucket { get; set; }

    [JsonPropertyName("flg_ativo")]
    public bool FlgAtivo { get; set; } = true;

    [JsonPropertyName("dt_criacao")]
    public DateTimeOffset DtCriacao { get; set; }

    public Tenant ParaEntidade() => new(
        IdTenant: IdTenant,
        IdEmpresa: IdEmpresa,
        Bucket: Bucket,
        FlgAtivo: FlgAtivo,
        DtCriacao: DtCriacao);
}
