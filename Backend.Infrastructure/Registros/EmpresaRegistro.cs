using System.Text.Json.Serialization;
using Backend.Domain.Entities;

namespace Backend.Infrastructure.Registros;

internal sealed class EmpresaRegistro
{
    [JsonPropertyName("id_empresa")]
    public long IdEmpresa { get; set; }

    [JsonPropertyName("razao_social")]
    public string RazaoSocial { get; set; } = string.Empty;

    [JsonPropertyName("nome_fantasia")]
    public string? NomeFantasia { get; set; }

    [JsonPropertyName("cnpj")]
    public string? Cnpj { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("telefone")]
    public string? Telefone { get; set; }

    [JsonPropertyName("flg_ativo")]
    public bool FlgAtivo { get; set; } = true;

    [JsonPropertyName("dt_criacao")]
    public DateTimeOffset DtCriacao { get; set; }

    [JsonPropertyName("dt_atualizacao")]
    public DateTimeOffset DtAtualizacao { get; set; }

    public Empresa ParaEntidade() => new(
        IdEmpresa: IdEmpresa,
        RazaoSocial: RazaoSocial,
        NomeFantasia: NomeFantasia,
        Cnpj: Cnpj,
        Email: Email,
        Telefone: Telefone,
        FlgAtivo: FlgAtivo,
        DtCriacao: DtCriacao,
        DtAtualizacao: DtAtualizacao);
}
