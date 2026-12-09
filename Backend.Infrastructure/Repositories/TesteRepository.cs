using Backend.Application.Interfaces;
using Backend.Domain.Entities;

namespace Backend.Infrastructure.Repositories;

public sealed class TesteRepository : ITesteRepository
{
    public Task<ResultadoOperacao> ConfirmarOperacaoAsync(string correlacaoId, CancellationToken cancellationToken = default)
    {
        var operacao = new ResultadoOperacao(
            Status: "OK",
            Descricao: "Fluxo de teste executado em todas as camadas.",
            CorrelacaoId: correlacaoId,
            DetalheInterno: "TesteRepository.ConfirmarOperacaoAsync",
            RegistradoEmUtc: DateTimeOffset.UtcNow);

        return Task.FromResult(operacao);
    }
}
