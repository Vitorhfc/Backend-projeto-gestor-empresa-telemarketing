using Backend.Application.Interfaces;
using Backend.Application.Mappers;
using Backend.Shared.Contracts;

namespace Backend.Application.Services;

public sealed class TesteService : ITesteService
{
    private readonly ITesteRepository _repository;

    public TesteService(ITesteRepository repository)
    {
        _repository = repository;
    }

    public async Task<TesteResultadoContrato> ExecutarAsync(TesteEntradaContrato entrada, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entrada);

        var operacao = await _repository.ConfirmarOperacaoAsync(entrada.CorrelacaoId, cancellationToken);

        return operacao.ParaContrato();
    }
}
