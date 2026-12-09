using System.Text.Json.Serialization;
using Backend.Domain.Entities;

namespace Backend.Infrastructure.Registros;

internal sealed class TenantClienteRegistro
{
    [JsonPropertyName("id_tenant_cliente")]
    public long IdTenantCliente { get; set; }

    [JsonPropertyName("id_tenant")]
    public long IdTenant { get; set; }

    [JsonPropertyName("id_empresa")]
    public long IdEmpresa { get; set; }

    [JsonPropertyName("flg_ativo")]
    public bool FlgAtivo { get; set; } = true;

    [JsonPropertyName("dt_criacao")]
    public DateTimeOffset DtCriacao { get; set; }

    public TenantCliente ParaEntidade() => new(
        IdTenantCliente: IdTenantCliente,
        IdTenant: IdTenant,
        IdEmpresa: IdEmpresa,
        FlgAtivo: FlgAtivo,
        DtCriacao: DtCriacao);
}
