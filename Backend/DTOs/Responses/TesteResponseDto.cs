namespace Backend.Api.DTOs.Responses;

public sealed class TesteResponseDto
{
    public string Resultado { get; init; } = string.Empty;

    public string Descricao { get; init; } = string.Empty;

    public string CorrelacaoId { get; init; } = string.Empty;
}
