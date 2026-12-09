namespace Backend.Api.DTOs.Responses;

public sealed class UsuarioResponseDto
{
    public long IdUsuario { get; init; }

    public long? IdTenant { get; init; }

    public long? IdEmpresa { get; init; }

    public string Nome { get; init; } = string.Empty;

    public string Login { get; init; } = string.Empty;

    public string Perfil { get; init; } = string.Empty;

    public bool FlgAtivo { get; init; }

    public DateTimeOffset? DtUltimoLogin { get; init; }

    public DateTimeOffset DtCriacao { get; init; }

    public DateTimeOffset DtAtualizacao { get; init; }
}
