using System.Text.Json.Serialization;
using Backend.Domain.Entities;

namespace Backend.Infrastructure.Registros;

internal sealed class UsuarioRegistro
{
    [JsonPropertyName("id_usuario")]
    public long IdUsuario { get; set; }

    [JsonPropertyName("id_tenant")]
    public long? IdTenant { get; set; }

    [JsonPropertyName("id_empresa")]
    public long? IdEmpresa { get; set; }

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("login")]
    public string Login { get; set; } = string.Empty;

    [JsonPropertyName("senha_hash")]
    public string SenhaHash { get; set; } = string.Empty;

    [JsonPropertyName("perfil")]
    public string Perfil { get; set; } = string.Empty;

    [JsonPropertyName("flg_ativo")]
    public bool FlgAtivo { get; set; } = true;

    [JsonPropertyName("dt_ultimo_login")]
    public DateTimeOffset? DtUltimoLogin { get; set; }

    [JsonPropertyName("dt_criacao")]
    public DateTimeOffset DtCriacao { get; set; }

    [JsonPropertyName("dt_atualizacao")]
    public DateTimeOffset DtAtualizacao { get; set; }

    public Usuario ParaEntidade() => new(
        IdUsuario: IdUsuario,
        IdTenant: IdTenant,
        IdEmpresa: IdEmpresa,
        Nome: Nome,
        Login: Login,
        SenhaHash: SenhaHash,
        Perfil: Perfil,
        FlgAtivo: FlgAtivo,
        DtUltimoLogin: DtUltimoLogin,
        DtCriacao: DtCriacao,
        DtAtualizacao: DtAtualizacao);
}
