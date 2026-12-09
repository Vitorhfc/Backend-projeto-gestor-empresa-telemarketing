using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface ITesteRepository
{
    Task<ResultadoOperacao> ConfirmarOperacaoAsync(string correlacaoId, CancellationToken cancellationToken = default);
}
