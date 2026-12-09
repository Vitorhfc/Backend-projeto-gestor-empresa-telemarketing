namespace Backend.Api.DTOs.Responses;

public sealed class EmpresaResponseDto
{
    public long IdEmpresa { get; init; }

    public string RazaoSocial { get; init; } = string.Empty;

    public string? NomeFantasia { get; init; }

    public string? Cnpj { get; init; }

    public string? Email { get; init; }

    public string? Telefone { get; init; }

    public bool FlgAtivo { get; init; }

    public DateTimeOffset DtCriacao { get; init; }

    public DateTimeOffset DtAtualizacao { get; init; }
}
