namespace Backend.Domain.Entities;

public sealed record ResultadoOperacao(
    string Status,
    string Descricao,
    string CorrelacaoId,
    string DetalheInterno,
    DateTimeOffset RegistradoEmUtc);
