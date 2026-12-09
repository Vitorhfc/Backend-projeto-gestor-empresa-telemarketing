namespace Backend.Api.DTOs.Requests;

/// <summary>Formato da requisição. As regras de integridade vivem na camada Application.</summary>
public sealed class EmpresaRequestDto
{
    public string RazaoSocial { get; set; } = string.Empty;

    public string? NomeFantasia { get; set; }

    public string? Cnpj { get; set; }

    public string? Email { get; set; }

    public string? Telefone { get; set; }

    public bool FlgAtivo { get; set; } = true;
}
