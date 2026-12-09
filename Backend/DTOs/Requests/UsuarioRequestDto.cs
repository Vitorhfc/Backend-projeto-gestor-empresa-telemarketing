namespace Backend.Api.DTOs.Requests;

/// <summary>Formato da requisição. As regras de integridade vivem na camada Application.</summary>
public sealed class UsuarioRequestDto
{
    public long? IdTenant { get; set; }

    public long? IdEmpresa { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Login { get; set; } = string.Empty;

    /// <summary>Credencial: aceita apenas na entrada; no cadastro é obrigatória e na edição troca a senha atual.</summary>
    public string? Senha { get; set; }

    public string? Perfil { get; set; }

    public bool FlgAtivo { get; set; } = true;
}
